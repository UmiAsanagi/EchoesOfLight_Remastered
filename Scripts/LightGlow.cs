using UnityEngine;

namespace Echoes
{

    // Cahaya 2D: sprite pada layer Lighting, dirender oleh EchoLighting
    public class LightGlow : MonoBehaviour
    {
        public float flicker = .06f, flickerSpeed = 7, pulse;
        public float intensity = 1;
        SpriteRenderer sr; Color baseCol; Vector3 baseScale; float seed;
        void Awake() { sr = GetComponent<SpriteRenderer>(); baseCol = sr.color; baseScale = transform.localScale; seed = Random.value * 100; }
        public void SetColor(Color c) { baseCol = c; }
        void Update()
        {
            float n = Mathf.PerlinNoise(seed, Time.time * flickerSpeed) * 2 - 1;
            float k = 1 + n * flicker + Mathf.Sin(Time.time * 2 + seed) * pulse;
            sr.color = baseCol * intensity * k; transform.localScale = baseScale * (1 + n * flicker * .3f);
        }
        public static LightGlow Spawn(Transform parent, Vector3 pos, Color c, float radius, float intensity = 1)
        {
            var g = new GameObject("Light"); g.layer = Lay.Light; g.transform.SetParent(parent, false); g.transform.position = pos;
            var s = g.AddComponent<SpriteRenderer>(); s.sprite = Refs.I.light; s.sharedMaterial = Refs.I.lightMat; s.color = c;
            g.transform.localScale = Vector3.one * (radius * 2 / s.sprite.bounds.size.x);
            var l = g.AddComponent<LightGlow>(); l.intensity = intensity; return l;
        }
    }
}
