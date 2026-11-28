using UnityEngine;

namespace XRDiscovery.Vocabulary
{
    internal sealed class VocabularyAudioPlayer
    {
        private readonly AudioSource source;

        public VocabularyAudioPlayer(AudioSource source)
        {
            this.source = source;
            source.playOnAwake = false;
            source.spatialBlend = 0;
            source.pitch = 1f;
        }

        public bool HasRecording => source.clip != null;

        public static int NextSpeed(int percent) => percent switch
        {
            100 => 75,
            75 => 50,
            _ => 100
        };

        public void Load(string itemId, bool maleVoice, int speedPercent)
        {
            Stop();
            string voice = maleVoice ? "Male" : "Female";
            string speed = speedPercent == 100 ? "" : speedPercent + "/";
            source.clip = Resources.Load<AudioClip>($"VocabularyAudio/{voice}/{speed}{itemId}");
        }

        public void Replay()
        {
            if (!HasRecording) return;
            source.Stop();
            source.Play();
        }

        public void Stop()
        {
            if (source != null) source.Stop();
        }
    }
}
