using UnityEngine;

namespace Echoes
{
    // Main animasi sprite daripada AnimSet
    [RequireComponent(typeof(SpriteRenderer))]
    public class SpriteAnim : MonoBehaviour
    {
        public AnimSet set;
        public string startClip = "idle";
        public float speed = 1;
        public bool randomStart;
        SpriteRenderer sr; AnimClipData cur; float t;
        public string Current { get { return cur == null ? "" : cur.name; } }
        public int Frame { get; private set; }
        public bool Done { get; private set; }
        public SpriteRenderer Renderer { get { if (!sr) sr = GetComponent<SpriteRenderer>(); return sr; } }

        void Start() { if (cur == null) Play(startClip); if (randomStart && cur != null) t = Random.value * cur.frames.Length / cur.fps; }

        public void Play(string n, bool restart = false)
        {
            if (!restart && cur != null && cur.name == n) return;
            var c = set ? set.Get(n) : null;
            if (c == null || c.frames.Length == 0) return;
            cur = c; t = 0; Frame = 0; Done = false; Renderer.sprite = c.frames[0];
        }
        void Update()
        {
            if (cur == null) return;
            t += Time.deltaTime * speed;
            int f = (int)(t * cur.fps);
            if (cur.loop) f %= cur.frames.Length;
            else if (f >= cur.frames.Length) { f = cur.frames.Length - 1; Done = true; }
            Frame = f; Renderer.sprite = cur.frames[f];
        }
    }
}
