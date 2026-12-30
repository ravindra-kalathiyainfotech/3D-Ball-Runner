using System;
using BallRunner.SaveSystem;
using UnityEngine;

namespace BallRunner.Audio
{
    /// <summary>
    /// Persistent audio manager with Music & SFX gain layers, pause ducking,
    /// and runtime procedural synthesis fallback so the game is never silent.
    /// </summary>
    public class AudioManager : MonoBehaviour
    {
        public static AudioManager Instance { get; private set; }

        [Header("Music & SFX Sources")]
        [SerializeField] private AudioSource musicSource;
        [SerializeField] private AudioSource sfxSource;

        [Header("Assigned Clips (optional - synthesized if null)")]
        public AudioClip musicLoop;
        public AudioClip sfxCoin;
        public AudioClip sfxGem;
        public AudioClip sfxDiamond;
        public AudioClip sfxJump;
        public AudioClip sfxLand;
        public AudioClip sfxHit;
        public AudioClip sfxCheckpoint;
        public AudioClip sfxGameOver;
        public AudioClip sfxVictory;
        public AudioClip sfxButton;
        public AudioClip sfxPowerUp;
        public AudioClip sfxShieldBreak;

        private float _musicVolume = 0.65f;
        private float _sfxVolume = 0.85f;
        private float _duckMultiplier = 1f;

        public float MusicVolume => _musicVolume;
        public float SfxVolume => _sfxVolume;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
        private static void EnsureExists()
        {
            if (Instance != null) return;
            var go = new GameObject("AudioManager");
            go.AddComponent<AudioManager>();
        }

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }
            Instance = this;
            DontDestroyOnLoad(gameObject);

            if (musicSource == null)
            {
                musicSource = gameObject.AddComponent<AudioSource>();
                musicSource.loop = true;
                musicSource.playOnAwake = false;
                musicSource.spatialBlend = 0f;
            }

            if (sfxSource == null)
            {
                sfxSource = gameObject.AddComponent<AudioSource>();
                sfxSource.loop = false;
                sfxSource.playOnAwake = false;
                sfxSource.spatialBlend = 0f;
            }

            _musicVolume = SaveManager.Data.musicVolume;
            _sfxVolume = SaveManager.Data.sfxVolume;

            LoadOrSynthesizeClips();
            ApplyVolumes();
            StartMusic();
        }

        private void LoadOrSynthesizeClips()
        {
            if (musicLoop == null) musicLoop = CreateUpbeatMusicLoop();
            if (sfxCoin == null) sfxCoin = CreateToneSweep("Coin", 880f, 1340f, 0.11f, 0.35f, false);
            if (sfxGem == null) sfxGem = CreateChord("Gem", new[] { 660f, 990f, 1320f }, 0.22f, 0.28f);
            if (sfxDiamond == null) sfxDiamond = CreateChord("Diamond", new[] { 784f, 1046f, 1318f, 1568f }, 0.32f, 0.26f);
            if (sfxJump == null) sfxJump = CreateToneSweep("Jump", 240f, 560f, 0.14f, 0.32f, false);
            if (sfxLand == null) sfxLand = CreateToneSweep("Land", 150f, 65f, 0.09f, 0.28f, true);
            if (sfxHit == null) sfxHit = CreateToneSweep("Hit", 190f, 55f, 0.24f, 0.45f, true);
            if (sfxCheckpoint == null) sfxCheckpoint = CreateArpeggio("Checkpoint", new[] { 523.25f, 659.25f, 783.99f }, 0.09f, 0.32f);
            if (sfxGameOver == null) sfxGameOver = CreateArpeggio("GameOver", new[] { 392f, 349.23f, 311.13f, 261.63f }, 0.14f, 0.35f);
            if (sfxVictory == null) sfxVictory = CreateArpeggio("Victory", new[] { 523.25f, 659.25f, 783.99f, 1046.5f }, 0.12f, 0.36f);
            if (sfxButton == null) sfxButton = CreateClick("Button", 0.045f, 0.24f);
            if (sfxPowerUp == null) sfxPowerUp = CreateArpeggio("PowerUp", new[] { 587.33f, 783.99f, 987.77f, 1174.66f }, 0.07f, 0.35f);
            if (sfxShieldBreak == null) sfxShieldBreak = CreateToneSweep("ShieldBreak", 420f, 110f, 0.22f, 0.42f, true);
        }

        public void StartMusic()
        {
            if (musicSource == null || musicLoop == null) return;
            if (musicSource.clip != musicLoop)
                musicSource.clip = musicLoop;
            if (!musicSource.isPlaying)
                musicSource.Play();
        }

        public void SetMusicVolume(float volume)
        {
            _musicVolume = Mathf.Clamp01(volume);
            ApplyVolumes();
            SaveManager.SetVolumes(_musicVolume, _sfxVolume);
        }

        public void SetSfxVolume(float volume)
        {
            _sfxVolume = Mathf.Clamp01(volume);
            ApplyVolumes();
            SaveManager.SetVolumes(_musicVolume, _sfxVolume);
        }

        public void SetDucked(bool ducked)
        {
            _duckMultiplier = ducked ? 0.45f : 1f;
            ApplyVolumes();
        }

        private void ApplyVolumes()
        {
            if (musicSource != null)
                musicSource.volume = _musicVolume * _duckMultiplier * 0.48f;
            if (sfxSource != null)
                sfxSource.volume = _sfxVolume;
        }

        private void PlayClip(AudioClip clip, float pitchVariance = 0f, float volumeScale = 1f)
        {
            if (clip == null || sfxSource == null || _sfxVolume <= 0.001f) return;
            sfxSource.pitch = pitchVariance > 0f ? 1f + UnityEngine.Random.Range(-pitchVariance, pitchVariance) : 1f;
            sfxSource.PlayOneShot(clip, Mathf.Clamp01(volumeScale));
        }

        public void PlayCoin() => PlayClip(sfxCoin, 0.08f, 0.9f);
        public void PlayGem() => PlayClip(sfxGem, 0.06f, 0.95f);
        public void PlayDiamond() => PlayClip(sfxDiamond, 0.04f, 1f);
        public void PlayJump() => PlayClip(sfxJump, 0.06f, 0.85f);
        public void PlayLand() => PlayClip(sfxLand, 0.08f, 0.55f);
        public void PlayHit() => PlayClip(sfxHit, 0.04f, 1f);
        public void PlayCheckpoint() => PlayClip(sfxCheckpoint, 0f, 0.95f);
        public void PlayGameOver() => PlayClip(sfxGameOver, 0f, 0.95f);
        public void PlayVictory() => PlayClip(sfxVictory, 0f, 1f);
        public void PlayButton() => PlayClip(sfxButton, 0.05f, 0.7f);
        public void PlayPowerUp() => PlayClip(sfxPowerUp, 0.03f, 0.95f);
        public void PlayShieldBreak() => PlayClip(sfxShieldBreak, 0.04f, 0.95f);

        public void PlayCombo(int comboCount)
        {
            if (sfxCoin == null || sfxSource == null || _sfxVolume <= 0.001f) return;
            float step = Mathf.Clamp(comboCount - 1, 0, 8) * 0.06f;
            sfxSource.pitch = 1.0f + step;
            sfxSource.PlayOneShot(sfxCoin, 0.92f);
        }

        private static void ApplyFadeEnvelope(float[] samples, int sampleRate, float fadeSec = 0.005f)
        {
            int fadeLen = Mathf.Max(1, Mathf.RoundToInt(fadeSec * sampleRate));
            fadeLen = Mathf.Min(fadeLen, samples.Length / 2);
            for (int i = 0; i < fadeLen; i++)
            {
                float gain = i / (float)fadeLen;
                samples[i] *= gain;
                samples[samples.Length - 1 - i] *= gain;
            }
        }

        private static AudioClip CreateToneSweep(string name, float startFreq, float endFreq, float duration, float amp, bool mixNoise)
        {
            int sr = 22050;
            int len = Mathf.Max(64, Mathf.RoundToInt(duration * sr));
            float[] data = new float[len];
            float phase = 0f;
            var rng = new System.Random(name.GetHashCode());
            for (int i = 0; i < len; i++)
            {
                float t = i / (float)len;
                float freq = Mathf.Lerp(startFreq, endFreq, t);
                phase += (2f * Mathf.PI * freq) / sr;
                float env = (1f - t) * (1f - t);
                float wave = Mathf.Sin(phase);
                if (mixNoise)
                    wave = wave * 0.6f + ((float)rng.NextDouble() * 2f - 1f) * 0.4f;
                data[i] = wave * env * amp;
            }
            ApplyFadeEnvelope(data, sr);
            var clip = AudioClip.Create(name, len, 1, sr, false);
            clip.SetData(data, 0);
            return clip;
        }

        private static AudioClip CreateChord(string name, float[] freqs, float duration, float amp)
        {
            int sr = 22050;
            int len = Mathf.Max(64, Mathf.RoundToInt(duration * sr));
            float[] data = new float[len];
            for (int i = 0; i < len; i++)
            {
                float t = i / (float)len;
                float time = i / (float)sr;
                float env = Mathf.Pow(1f - t, 1.4f);
                float sum = 0f;
                for (int f = 0; f < freqs.Length; f++)
                    sum += Mathf.Sin(2f * Mathf.PI * freqs[f] * time);
                data[i] = (sum / freqs.Length) * env * amp;
            }
            ApplyFadeEnvelope(data, sr);
            var clip = AudioClip.Create(name, len, 1, sr, false);
            clip.SetData(data, 0);
            return clip;
        }

        private static AudioClip CreateArpeggio(string name, float[] notes, float noteLen, float amp)
        {
            int sr = 22050;
            int noteSamples = Mathf.RoundToInt(noteLen * sr);
            int totalSamples = Mathf.Max(128, noteSamples * notes.Length + noteSamples / 2);
            float[] data = new float[totalSamples];
            for (int n = 0; n < notes.Length; n++)
            {
                int start = n * noteSamples;
                int span = (n == notes.Length - 1) ? noteSamples * 3 / 2 : noteSamples;
                for (int i = 0; i < span && start + i < totalSamples; i++)
                {
                    float t = i / (float)span;
                    float time = i / (float)sr;
                    float env = Mathf.Sin(Mathf.Min(1f, t * 8f) * Mathf.PI * 0.5f) * Mathf.Pow(1f - t, 0.8f);
                    float w = Mathf.Sin(2f * Mathf.PI * notes[n] * time) * 0.8f +
                              Mathf.Sin(4f * Mathf.PI * notes[n] * time) * 0.2f;
                    data[start + i] += w * env * amp;
                }
            }
            ApplyFadeEnvelope(data, sr);
            var clip = AudioClip.Create(name, totalSamples, 1, sr, false);
            clip.SetData(data, 0);
            return clip;
        }

        private static AudioClip CreateClick(string name, float duration, float amp)
        {
            int sr = 22050;
            int len = Mathf.Max(32, Mathf.RoundToInt(duration * sr));
            float[] data = new float[len];
            for (int i = 0; i < len; i++)
            {
                float t = i / (float)len;
                float time = i / (float)sr;
                float env = 1f - t;
                data[i] = Mathf.Sin(2f * Mathf.PI * Mathf.Lerp(950f, 480f, t) * time) * env * amp;
            }
            ApplyFadeEnvelope(data, sr, 0.002f);
            var clip = AudioClip.Create(name, len, 1, sr, false);
            clip.SetData(data, 0);
            return clip;
        }

        private static AudioClip CreateUpbeatMusicLoop()
        {
            int sr = 22050;
            float bpm = 124f;
            float beatSec = 60f / bpm;
            int beats = 16; // 4 bars seamless loop
            int len = Mathf.RoundToInt(beats * beatSec * sr);
            float[] data = new float[len];

            // Cheerful C-G-Am-F casual arcade chord roots & bright marimba melody
            float[] bassRoots = { 130.81f, 130.81f, 130.81f, 130.81f, 98.00f, 98.00f, 98.00f, 98.00f, 110.00f, 110.00f, 110.00f, 110.00f, 87.31f, 87.31f, 87.31f, 87.31f };
            float[] melody = { 523.25f, 659.25f, 783.99f, 659.25f, 587.33f, 783.99f, 987.77f, 783.99f, 523.25f, 659.25f, 880.00f, 659.25f, 523.25f, 698.46f, 880.00f, 783.99f };
            int beatSamples = Mathf.RoundToInt(beatSec * sr);

            for (int i = 0; i < len; i++)
            {
                int beat = Mathf.Min(beats - 1, i / beatSamples);
                float bt = (i % beatSamples) / (float)beatSamples;
                float t = i / (float)sr;

                // Soft punchy bass
                float bassEnv = Mathf.Pow(1f - bt, 1.8f);
                float bass = Mathf.Sin(2f * Mathf.PI * bassRoots[beat] * t) * bassEnv * 0.22f;

                // Light eighth-note plucks
                float eighthT = (bt * 2f) % 1f;
                float pluckEnv = Mathf.Pow(1f - eighthT, 2.5f);
                float melFreq = melody[beat] * (bt >= 0.5f ? 1.0f : 1.0f);
                float mel = (Mathf.Sin(2f * Mathf.PI * melFreq * t) + 0.25f * Mathf.Sin(4f * Mathf.PI * melFreq * t)) * pluckEnv * 0.14f;

                // Subtle kick pulse on every beat
                float kickFreq = Mathf.Lerp(110f, 46f, Mathf.Min(1f, bt * 6f));
                float kick = Mathf.Sin(2f * Mathf.PI * kickFreq * (bt * beatSec)) * Mathf.Pow(1f - bt, 5f) * 0.18f;

                data[i] = Mathf.Clamp(bass + mel + kick, -0.8f, 0.8f);
            }

            ApplyFadeEnvelope(data, sr, 0.015f);
            var clip = AudioClip.Create("BallRunner_BGM", len, 1, sr, false);
            clip.SetData(data, 0);
            return clip;
        }
    }
}
