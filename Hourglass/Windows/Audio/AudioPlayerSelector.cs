using System;

using Hourglass.Properties;

namespace Hourglass.Windows.Audio;

internal static class AudioPlayerSelector
{
    public static IAudioPlayer Create(EventHandler stoppedEventHandler) =>
        Settings.Default.UseNAudio
            ? new NAudioPlayer(stoppedEventHandler)
            : new AudioPlayer(stoppedEventHandler);
}
