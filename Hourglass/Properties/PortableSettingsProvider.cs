// --------------------------------------------------------------------------------------------------------------------
// <copyright file="PortableSettingsProvider.cs" company="Chris Dziemborowicz">
//   Copyright (c) Chris Dziemborowicz. All rights reserved.
// </copyright>
// --------------------------------------------------------------------------------------------------------------------

using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.Configuration;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Xml;
using System.Xml.Serialization;

using Hourglass.Extensions;

namespace Hourglass.Properties;

/// <summary>
/// A <see cref="SettingsProvider"/> that stores settings in an XML document. In the portable build the document
/// is stored in the same directory as the assembly; otherwise it is stored in the application data directory.
/// </summary>
public sealed class PortableSettingsProvider : SettingsProvider
{
    /// <summary>
    /// The settings for reading the settings XML document, which expand the entities, so the serialized values are
    /// self-contained.
    /// </summary>
    private static readonly XmlReaderSettings DocumentReaderSettings = new()
    {
        DtdProcessing = DtdProcessing.Parse,
        XmlResolver = null,
        MaxCharactersFromEntities = 10_000_000
    };

    /// <summary>
    /// The saved values of the XML settings that cannot be read, e.g., saved by a newer version, by the setting names.
    /// The values are written back unchanged instead of being overwritten.
    /// </summary>
    private readonly Dictionary<string, string> _unreadableValues = new(StringComparer.Ordinal);

    /// <inheritdoc />
    public override string ApplicationName
    {
        get => Assembly.GetExecutingAssembly().GetName().Name;
#pragma warning disable S3237
        set { /* Do nothing */ }
#pragma warning restore S3237
    }

    /// <inheritdoc />
    public override string Name => GetType().FullName!;

    /// <inheritdoc />
    public override void Initialize(string name, NameValueCollection config)
    {
        base.Initialize(ApplicationName, config);
    }

    /// <inheritdoc />
    public override SettingsPropertyValueCollection GetPropertyValues(SettingsContext context, SettingsPropertyCollection collection)
    {
        SettingsPropertyValueCollection settingsPropertyValueCollection = GetSettingsPropertyValueCollection(collection);

        _unreadableValues.Clear();

        XmlDocument? document = TryLoadSettingsDocument();
        foreach (SettingsPropertyValue value in settingsPropertyValueCollection)
        {
            string? serializedValue = TryGetSerializedValue(document, value.Name);
            if (!string.IsNullOrWhiteSpace(serializedValue))
            {
                value.SerializedValue = serializedValue;

                if (value.Property.SerializeAs == SettingsSerializeAs.Xml && !CanDeserialize(value.Property.PropertyType, serializedValue!))
                {
                    _unreadableValues[value.Name] = serializedValue!;
                }
            }
        }

        return settingsPropertyValueCollection;
    }

    /// <summary>
    /// Returns a value indicating whether the saved value of the XML setting cannot be read, e.g., saved by a newer
    /// version, so it is kept as saved.
    /// </summary>
    /// <param name="name">The setting name.</param>
    /// <returns><see langword="true"/> if the saved value of the setting cannot be read, or <see langword="false"/>
    /// otherwise.</returns>
    public bool IsUnreadable(string name) =>
        _unreadableValues.ContainsKey(name);

    /// <inheritdoc />
    public override void SetPropertyValues(SettingsContext context, SettingsPropertyValueCollection collection)
    {
        using XmlWriter writer = GetSettingsDocumentWriter();

        // <?xml version="1.0" encoding="utf-8"?>
        writer.WriteStartDocument();

        // <configuration>
        writer.WriteStartElement("configuration");

        // <userSettings>
        writer.WriteStartElement("userSettings");

        // <{...}.Settings>
        writer.WriteStartElement(typeof(Settings).FullName!);

        foreach (SettingsPropertyValue value in GetSerializableSettingsPropertyValues(collection))
        {
            // <setting name="{...}" serializeAs="{...}">
            writer.WriteStartElement("setting");
            writer.WriteAttributeString("name", value.Name);
            writer.WriteAttributeString("serializeAs", value.Property.SerializeAs.ToString());

            // <value>
            writer.WriteStartElement("value");
            if (value.Property.SerializeAs == SettingsSerializeAs.String)
            {
                writer.WriteValue(value.SerializedValue.ToString());
            }
            else if (_unreadableValues.TryGetValue(value.Name, out string? unreadableValue))
            {
                // Write back the saved value that cannot be read instead of losing it.
                writer.WriteRaw(unreadableValue);
            }
            else
            {
                XmlSerializer serializer = new(value.Property.PropertyType);
                serializer.Serialize(writer, value.PropertyValue);
            }

            // </value>
            writer.WriteEndElement();

            // </setting>
            writer.WriteEndElement();
        }

        // </{...}.Settings>
        writer.WriteEndElement();

        // </userSettings>
        writer.WriteEndElement();

        // </configuration>
        writer.WriteEndElement();
    }

    /// <summary>
    /// Returns the path to the settings XML document.
    /// </summary>
    /// <returns>The path to the settings XML document.</returns>
    internal static string GetSettingsFilePath()
    {
        Assembly assembly = Assembly.GetExecutingAssembly();
        FileInfo assemblyFileInfo = new(assembly.Location);
        string fileName = Path.ChangeExtension(assemblyFileInfo.Name, ".config");
#if PORTABLE
        string directoryName = assemblyFileInfo.DirectoryName ?? ".";
#else
        string applicationName = Path.GetFileNameWithoutExtension(assemblyFileInfo.Name);
        string directoryName = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), applicationName);
#endif
        return Path.Combine(directoryName, fileName);
    }

    /// <summary>
    /// Returns a <see cref="SettingsPropertyValueCollection"/> containing a <see cref="SettingsPropertyValue"/>
    /// with no value set for each <see cref="SettingsProperty"/> in the <see cref="SettingsPropertyCollection"/>.
    /// </summary>
    /// <param name="collection">A <see cref="SettingsPropertyCollection"/> containing the settings property group
    /// whose values are to be retrieved.</param>
    /// <returns>A <see cref="SettingsPropertyValueCollection"/> containing a <see cref="SettingsPropertyValue"/> for each <see cref="SettingsProperty"/> in the <see cref="SettingsPropertyCollection"/>.</returns>
    private static SettingsPropertyValueCollection GetSettingsPropertyValueCollection(SettingsPropertyCollection collection)
    {
        SettingsPropertyValueCollection values = [];

        foreach (SettingsProperty property in collection)
        {
            SettingsPropertyValue value = new(property)
            {
                SerializedValue = property.DefaultValue
            };
            values.Add(value);
        }

        return values;
    }

    /// <summary>
    /// Tries to load the settings XML document.
    /// </summary>
    /// <returns>The settings XML document, or <see langword="null"/> if the settings XML document could not be loaded.</returns>
    private static XmlDocument? TryLoadSettingsDocument()
    {
        try
        {
            string path = GetSettingsFilePath();
            using XmlReader reader = XmlReader.Create(path, DocumentReaderSettings);
            XmlDocument document = new();
            document.Load(reader);
            return document;
        }
        catch (Exception ex) when (ex.CanBeHandled())
        {
            return null;
        }
    }

    /// <summary>
    /// Returns a value indicating whether an XML serialized value can be read without losing data.
    /// </summary>
    /// <param name="type">The value type.</param>
    /// <param name="serializedValue">The XML serialized value.</param>
    /// <returns><see langword="true"/> if the value can be read, or <see langword="false"/> otherwise.</returns>
    private static bool CanDeserialize(Type type, string serializedValue)
    {
        try
        {
            XmlDocument document = new();
            document.LoadXml(serializedValue);

            object? value = new XmlSerializer(type).Deserialize(new XmlNodeReader(document));

            // The collection items that are not recognized, e.g., saved by a newer version, are silently skipped.
            return value is not ICollection collection ||
                   collection.Count == document.DocumentElement!.ChildNodes.OfType<XmlElement>().Count();
        }
        catch (Exception ex) when (ex.CanBeHandled())
        {
            return false;
        }
    }

    /// <summary>
    /// Returns the serialized value of the specified property in an XML document.
    /// </summary>
    /// <param name="document">The XML document.</param>
    /// <param name="propertyName">The name of the property whose value to get.</param>
    /// <returns>The value of the specified property, or <see langword="null"/> if a value for the specified property was not found in the XML document.</returns>
    private static string? TryGetSerializedValue(XmlDocument? document, string propertyName)
    {
        if (document is null)
        {
            return null;
        }

        string query = string.Format(CultureInfo.InvariantCulture, "//setting[@name='{0}']/value", propertyName);
        XmlNode? node = document.SelectSingleNode(query);
        return node?.InnerXml;
    }

    /// <summary>
    /// Returns a sorted enumeration of the serializable <see cref="SettingsPropertyValue"/>s.
    /// </summary>
    /// <param name="collection">A <see cref="SettingsPropertyValueCollection"/> representing the group of property
    /// settings to set.</param>
    /// <returns>A sorted enumeration of the serializable <see cref="SettingsPropertyValue"/>s.</returns>
    private static IEnumerable<SettingsPropertyValue> GetSerializableSettingsPropertyValues(SettingsPropertyValueCollection collection)
    {
        return collection
            .Cast<SettingsPropertyValue>()
            .Where(static v => v.Property.SerializeAs is SettingsSerializeAs.String or SettingsSerializeAs.Xml)
            .OrderBy(static v => v.Name, StringComparer.Create(CultureInfo.InvariantCulture, false /* ignoreCase */));
    }

    /// <summary>
    /// Returns a <see cref="XmlWriter"/> for the settings XML document.
    /// </summary>
    /// <returns>A <see cref="XmlWriter"/> for the settings XML document.</returns>
    private static XmlWriter GetSettingsDocumentWriter()
    {
        string path = GetSettingsFilePath();

#if !PORTABLE
        string? directory = Path.GetDirectoryName(path);
        if (!string.IsNullOrEmpty(directory))
        {
            Directory.CreateDirectory(directory);
        }
#endif

        return new XmlTextWriter(path, Encoding.UTF8)
        {
            Formatting = Formatting.Indented,
            IndentChar = ' ',
            Indentation = 4
        };
    }
}