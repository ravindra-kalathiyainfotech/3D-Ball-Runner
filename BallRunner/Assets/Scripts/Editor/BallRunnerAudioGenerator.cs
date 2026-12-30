using System;
using System.IO;
using UnityEditor;
using UnityEngine;

namespace BallRunner.EditorTools
{
    /// <summary>
    /// Generates clean royalty-free synthesized arcade music and SFX WAV files inside
    /// Assets/Audio/Music/ and Assets/Audio/SFX/ (with 5ms fade envelopes to eliminate clicks).
    /// </summary>
    public static class BallRunnerAudioGenerator
    {
        private const string MusicDir = "Assets/Audio/Music";
        private const string SfxDir = "Assets/Audio/SFX";
        private const int SampleRate = 22050;

        [MenuItem("BallRunner/3. Generate Audio WAV Assets")]
        public static void GenerateAll()
        {
            if (!Directory.Exists(MusicDir)) Directory.CreateDirectory(MusicDir);
            if (!Directory.Exists(SfxDir)) Directory.CreateDirectory(SfxDir);

            WriteWav($"{MusicDir}/BGM_SkyRunner.wav", MakeMusicLoop());
            WriteWav($"{SfxDir}/SFX_Coin.wav", MakeSweep(880f, 1340f, 0.11f, 0.42f, false));
            WriteWav($"{SfxDir}/SFX_Gem.wav", MakeChord(new[] { 660f, 990f, 1320f }, 0.22f, 0.34f));
            WriteWav($"{SfxDir}/SFX_Diamond.wav", MakeChord(new[] { 784f, 1046f, 1318f, 1568f }, 0.32f, 0.32f));
            WriteWav($"{SfxDir}/SFX_Jump.wav", MakeSweep(240f, 560f, 0.14f, 0.38f, false));
            WriteWav($"{SfxDir}/SFX_Land.wav", MakeSweep(150f, 65f, 0.09f, 0.30f, true));
            WriteWav($"{SfxDir}/SFX_Hit.wav", MakeSweep(190f, 55f, 0.24f, 0.50f, true));
            WriteWav($"{SfxDir}/SFX_Checkpoint.wav", MakeArp(new[] { 523.25f, 659.25f, 783.99f }, 0.09f, 0.36f));
            WriteWav($"{SfxDir}/SFX_GameOver.wav", MakeArp(new[] { 392f, 349.23f, 311.13f, 261.63f }, 0.14f, 0.38f));
            WriteWav($"{SfxDir}/SFX_Victory.wav", MakeArp(new[] { 523.25f, 659.25f, 783.99f, 1046.5f }, 0.12f, 0.40f));
            WriteWav($"{SfxDir}/SFX_Button.wav", MakeSweep(950f, 480f, 0.045f, 0.28f, false));

            AssetDatabase.Refresh();
            Debug.Log("[BallRunner] Generated 11 synthesized arcade audio WAV assets!");
        }

        private static float[] MakeSweep(float f0, float f1, float dur, float amp, bool noise)
        {
            int len = Mathf.Max(64, Mathf.RoundToInt(dur * SampleRate));
            var d = new float[len];
            float phase = 0f;
            var rng = new System.Random((int)(f0 * 100f));
            for (int i = 0; i < len; i++)
            {
                float t = i / (float)len;
                float f = Mathf.Lerp(f0, f1, t);
                phase += (2f * Mathf.PI * f) / SampleRate;
                float w = Mathf.Sin(phase);
                if (noise) w = w * 0.6f + ((float)rng.NextDouble() * 2f - 1f) * 0.4f;
                d[i] = w * (1f - t) * (1f - t) * amp;
            }
            Fade(d);
            return d;
        }

        private static float[] MakeChord(float[] freqs, float dur, float amp)
        {
            int len = Mathf.Max(64, Mathf.RoundToInt(dur * SampleRate));
            var d = new float[len];
            for (int i = 0; i < len; i++)
            {
                float t = i / (float)len;
                float tm = i / (float)SampleRate;
                float s = 0f;
                for (int k = 0; k < freqs.Length; k++) s += Mathf.Sin(2f * Mathf.PI * freqs[k] * tm);
                d[i] = (s / freqs.Length) * Mathf.Pow(1f - t, 1.4f) * amp;
            }
            Fade(d);
            return d;
        }

        private static float[] MakeArp(float[] notes, float noteDur, float amp)
        {
            int ns = Mathf.RoundToInt(noteDur * SampleRate);
            var d = new float[ns * notes.Length + ns / 2];
            for (int n = 0; n < notes.Length; n++)
            {
                int start = n * ns;
                int span = (n == notes.Length - 1) ? ns * 3 / 2 : ns;
                for (int i = 0; i < span && start + i < d.Length; i++)
                {
                    float t = i / (float)span;
                    float tm = i / (float)SampleRate;
                    float env = Mathf.Sin(Mathf.Min(1f, t * 8f) * Mathf.PI * 0.5f) * Mathf.Pow(1f - t, 0.8f);
                    d[start + i] += (Mathf.Sin(2f * Mathf.PI * notes[n] * tm) * 0.8f + Mathf.Sin(4f * Mathf.PI * notes[n] * tm) * 0.2f) * env * amp;
                }
            }
            Fade(d);
            return d;
        }

        private static float[] MakeMusicLoop()
        {
            float bpm = 124f;
            float beatSec = 60f / bpm;
            int beats = 16;
            int len = Mathf.RoundToInt(beats * beatSec * SampleRate);
            var d = new float[len];
            float[] bass = { 130.81f, 130.81f, 130.81f, 130.81f, 98.0f, 98.0f, 98.0f, 98.0f, 110.0f, 110.0f, 110.0f, 110.0f, 87.31f, 87.31f, 87.31f, 87.31f };
            float[] mel = { 523.25f, 659.25f, 783.99f, 659.25f, 587.33f, 783.99f, 987.77f, 783.99f, 523.25f, 659.25f, 880.0f, 659.25f, 523.25f, 698.46f, 880.0f, 783.99f };
            int bs = Mathf.RoundToInt(beatSec * SampleRate);

            for (int i = 0; i < len; i++)
            {
                int b = Mathf.Min(beats - 1, i / bs);
                float bt = (i % bs) / (float)bs;
                float tm = i / (float)SampleRate;
                float bassWave = Mathf.Sin(2f * Mathf.PI * bass[b] * tm) * Mathf.Pow(1f - bt, 1.8f) * 0.22f;
                float et = (bt * 2f) % 1f;
                float melWave = (Mathf.Sin(2f * Mathf.PI * mel[b] * tm) + 0.25f * Mathf.Sin(4f * Mathf.PI * mel[b] * tm)) * Mathf.Pow(1f - et, 2.5f) * 0.14f;
                float kick = Mathf.Sin(2f * Mathf.PI * Mathf.Lerp(110f, 46f, Mathf.Min(1f, bt * 6f)) * (bt * beatSec)) * Mathf.Pow(1f - bt, 5f) * 0.18f;
                d[i] = Mathf.Clamp(bassWave + melWave + kick, -0.85f, 0.85f);
            }
            Fade(d, 0.015f);
            return d;
        }

        private static void Fade(float[] d, float sec = 0.005f)
        {
            int fl = Mathf.Clamp(Mathf.RoundToInt(sec * SampleRate), 1, d.Length / 2);
            for (int i = 0; i < fl; i++)
            {
                float g = i / (float)fl;
                d[i] *= g;
                d[d.Length - 1 - i] *= g;
            }
        }

        private static void WriteWav(string path, float[] samples)
        {
            using var fs = new FileStream(path, FileMode.Create, FileAccess.Write);
            using var bw = new BinaryWriter(fs);
            int byteCount = samples.Length * 2;
            bw.Write(System.Text.Encoding.ASCII.GetBytes("RIFF"));
            bw.Write(36 + byteCount);
            bw.Write(System.Text.Encoding.ASCII.GetBytes("WAVE"));
            bw.Write(System.Text.Encoding.ASCII.GetBytes("fmt "));
            bw.Write(16);
            bw.Write((short)1); // PCM
            bw.Write((short)1); // Mono
            bw.Write(SampleRate);
            bw.Write(SampleRate * 2);
            bw.Write((short)2);
            bw.Write((short)16);
            bw.Write(System.Text.Encoding.ASCII.GetBytes("data"));
            bw.Write(byteCount);
            for (int i = 0; i < samples.Length; i++)
            {
                short s = (short)Mathf.Clamp(Mathf.RoundToInt(samples[i] * 32767f), -32768, 32767);
                bw.Write(s);
            }
        }
    }
}
