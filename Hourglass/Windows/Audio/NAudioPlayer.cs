using System;

using NAudio.Vorbis;
using NAudio.Wave;

namespace Hourglass.Windows.Audio;

internal class NAudioPlayer : IAudioPlayer
{
    private readonly WaveOut _waveOut = new();

    private WaveStream? _audioFile;

    public NAudioPlayer(EventHandler stoppedEventHandler) =>
        _waveOut.PlaybackStopped += (s, e) => stoppedEventHandler(s, e);

    public void Open(string uri)
    {
        _audioFile?.Dispose();
        _audioFile = null;
        _audioFile = IsOgg()
            ? new VorbisWaveReader(uri)
            : new AudioFileReader(uri);

        _waveOut.Init(_audioFile);

        bool IsOgg() =>
            uri.EndsWith(".ogg", StringComparison.OrdinalIgnoreCase);
    }

    public void Play()
    {
        if (_audioFile is null)
        {
            return;
        }

        _audioFile.Position = 0;
        _waveOut.Play();
    }

    public void Stop()
    {
        _waveOut.Stop();

        _audioFile?.Dispose();
        _audioFile = null;
    }

    public void Dispose()
    {
        Stop();

        _waveOut.Dispose();
    }
}
