using System.Collections.Generic;
using UnityEngine;

// Efekte zanore të sintetizuara nga kodi (pa skedarë audio)
public class LSAudio : MonoBehaviour
{
    public static LSAudio I;
    public bool muted;
    AudioSource src;
    readonly Dictionary<string, AudioClip> clips = new Dictionary<string, AudioClip>();
    readonly Dictionary<string, float> last = new Dictionary<string, float>();

    void Awake()
    {
        I = this;
        src = gameObject.AddComponent<AudioSource>();
        src.playOnAwake = false;
        muted = PlayerPrefs.GetInt("ls_mute", 0) == 1;
        // [tipi, frekuenca fillestare, frekuenca përfundimtare, volumi, kohëzgjatja]
        Add("shoot", 2, 700, 350, .25f, .09f);
        Add("hit", 1, 220, 110, .18f, .07f);
        Add("pop", 2, 300, 90, .35f, .16f);
        Add("pick", 0, 660, 1320, .3f, .14f);
        Add("hurt", 3, 220, 70, .3f, .22f);
        Add("plant", 0, 260, 520, .35f, .3f);
        Add("water", 0, 900, 300, .3f, .3f);
        Add("open", 2, 400, 900, .3f, .25f);
        Add("dash", 0, 300, 900, .2f, .12f);
        Add("jump", 0, 300, 600, .22f, .12f);
        Add("boom", 3, 90, 30, .45f, .45f);
        Add("night", 0, 220, 110, .25f, 1.2f);
        Add("shield", 0, 500, 1200, .25f, .35f);
        AddChord("bloom", new[] { 523f, 659f, 784f }, .25f, .7f);
    }

    void Add(string name, int wave, float f0, float f1, float vol, float dur)
    {
        int rate = 44100, n = Mathf.Max(1, (int)(rate * dur));
        var data = new float[n];
        float ph = 0;
        for (int i = 0; i < n; i++)
        {
            float t = (float)i / n;
            float f = f0 * Mathf.Pow(f1 / f0, t);
            ph += f / rate;
            float x = ph - Mathf.Floor(ph);
            float s = wave == 0 ? Mathf.Sin(ph * Mathf.PI * 2)
                    : wave == 1 ? (x < .5f ? 1 : -1)
                    : wave == 2 ? 1 - 4 * Mathf.Abs(x - .5f)
                    : 2 * x - 1;
            float env = Mathf.Min(1, i / (rate * .005f)) * Mathf.Pow(1 - t, 2);
            data[i] = s * vol * env;
        }
        var c = AudioClip.Create("ls_" + name, n, 1, rate, false);
        c.SetData(data, 0);
        clips[name] = c;
    }

    void AddChord(string name, float[] fs, float vol, float dur)
    {
        int rate = 44100, n = (int)(rate * dur);
        var data = new float[n];
        for (int k = 0; k < fs.Length; k++)
            for (int i = 0; i < n; i++)
            {
                float t = (float)i / n, start = k * .06f;
                if (t < start) continue;
                float tt = (t - start) / (1 - start);
                data[i] += Mathf.Sin(i / (float)rate * fs[k] * Mathf.PI * 2) * vol * Mathf.Pow(1 - tt, 2) / fs.Length * 1.6f;
            }
        var c = AudioClip.Create("ls_" + name, n, 1, rate, false);
        c.SetData(data, 0);
        clips[name] = c;
    }

    public static void Play(string name)
    {
        if (I == null || I.muted) return;
        if (!I.clips.TryGetValue(name, out var c)) return;
        if (I.last.TryGetValue(name, out var t) && Time.unscaledTime - t < .05f) return;
        I.last[name] = Time.unscaledTime;
        I.src.PlayOneShot(c);
    }

    public void ToggleMute()
    {
        muted = !muted;
        PlayerPrefs.SetInt("ls_mute", muted ? 1 : 0);
    }
}
