using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using NAudio.Wave;

namespace spaceshooter
{
    internal class SoundPlayerNAudio
    {
        public void PlaySound(string path)
        {
            var audioFile = new AudioFileReader(path);
            var outputDevice = new WaveOutEvent();

            outputDevice.Init(audioFile);
            outputDevice.Play();

            outputDevice.PlaybackStopped += (s, e) =>
            {
                outputDevice.Dispose();
                audioFile.Dispose();
            };
        }

        // Play from a resource stream (e.g., Properties.Resources.shoot)
        public void PlayFromResource(Stream resourceStream)
        {
            var reader = new WaveFileReader(resourceStream);
            var output = new WaveOutEvent();

            output.Init(reader);
            output.Play();

            output.PlaybackStopped += (s, e) =>
            {
                output.Dispose();
                reader.Dispose();
            };
        }
    }
}
