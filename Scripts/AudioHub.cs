using UnityEngine;

namespace Echoes
{

    public class AudioHub : MonoBehaviour
    {
        static AudioHub inst; AudioSource[] pool; int k; AudioSource mA, mB, amb; string cur = ""; float target = 1;
        public static AudioHub I
        {
            get
            {
                if (inst) return inst;
                var g = new GameObject("AudioHub"); DontDestroyOnLoad(g); inst = g.AddComponent<AudioHub>(); inst.pool = new AudioSource[14];
                for (int i = 0; i < 14; i++) { inst.pool[i] = g.AddComponent<AudioSource>(); inst.pool[i].playOnAwake = false; }
                inst.mA = g.AddComponent<AudioSource>(); inst.mB = g.AddComponent<AudioSource>(); inst.amb = g.AddComponent<AudioSource>();
                foreach (var s in new[] { inst.mA, inst.mB, inst.amb }) { s.loop = true; s.volume = 0; s.playOnAwake = false; s.ignoreListenerPause = true; }
                return inst;
            }
        }
        public static float MusicVol { get { return PlayerPrefs.GetFloat("ER_music", .7f); } set { PlayerPrefs.SetFloat("ER_music", value); } }
        public static float SfxVol { get { return PlayerPrefs.GetFloat("ER_sfx", .85f); } set { PlayerPrefs.SetFloat("ER_sfx", value); } }
        public static void Play(string n, float v = 1, float pitchVar = .06f)
        {
            var c = Refs.I.Clip("sfx_" + n); if (!c) return;
            var s = I.pool[I.k++ % I.pool.Length]; s.clip = c; s.volume = v * SfxVol; s.pitch = 1 + Random.Range(-pitchVar, pitchVar); s.Play();
        }
        public static void Music(string n)
        {
            if (I.cur == n) return; I.cur = n;
            var t = I.mA; I.mA = I.mB; I.mB = t; I.mA.clip = n == "" ? null : Refs.I.Clip("mus_" + n); if (I.mA.clip) I.mA.Play();
        }
        public static void Ambience(bool on) { if (on && !I.amb.isPlaying) { I.amb.clip = Refs.I.Clip("amb_wind"); I.amb.Play(); } I.ambOn = on; }
        bool ambOn;
        void Update()
        {
            float d = Time.unscaledDeltaTime * .7f;
            mA.volume = Mathf.MoveTowards(mA.volume, MusicVol * target, d); mB.volume = Mathf.MoveTowards(mB.volume, 0, d);
            amb.volume = Mathf.MoveTowards(amb.volume, ambOn ? .35f * SfxVol : 0, d);
            if (mB.volume <= 0 && mB.isPlaying) mB.Stop();
        }
    }
}
