using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace Echoes
{

    // Sebutir cahaya yang terbang mengikut lengkung dari satu titik ke titik lain
    public class LightOrb : MonoBehaviour
    {
        Vector2 a, b, m; float t, dur, seed; Transform target; Vector2 off; Action done;
        public static LightOrb Fly(Vector2 from, Transform to, Vector2 offset, float dur, float bend, float size, Action done = null)
        {
            var o = new GameObject("LightOrb"); o.transform.position = from; var s = o.AddComponent<SpriteRenderer>(); s.sprite = Refs.I.soft; s.sharedMaterial = Refs.I.addMat; s.color = Vfx.Gold; s.sortingOrder = 58; o.transform.localScale = Vector3.one * size;
            LightGlow.Spawn(o.transform, from, Vfx.Gold, 1.4f, .8f).transform.localScale = Vector3.one * 1.5f;
            var tr = o.AddComponent<TrailRenderer>(); tr.sharedMaterial = Refs.I.addMat; tr.time = .55f; tr.startWidth = size * .8f; tr.endWidth = 0; tr.startColor = Vfx.Gold * .8f; tr.endColor = new Color(1, .5f, .1f, 0); tr.sortingOrder = 57; tr.minVertexDistance = .06f;
            var r = o.AddComponent<LightOrb>(); r.a = from; r.target = to; r.off = offset; r.b = (to ? (Vector2)to.position : Vector2.zero) + offset; r.dur = dur; r.done = done; r.seed = UnityEngine.Random.value * 9; Vector2 d = r.b - from; r.m = (from + r.b) * .5f + new Vector2(-d.y, d.x).normalized * bend * (d.x < 0 ? -1 : 1); return r;
        }
        void Update()
        {
            t += Time.deltaTime / dur; if (target) b = (Vector2)target.position + off; float k = Mathf.Clamp01(t); k = k * k * (3 - 2 * k);
            Vector2 p = Vector2.Lerp(Vector2.Lerp(a, m, k), Vector2.Lerp(m, b, k), k) + new Vector2(Mathf.Sin(Time.time * 5 + seed), Mathf.Cos(Time.time * 4 + seed)) * .12f * (1 - k); transform.position = p;
            if (t >= 1) { if (done != null) done(); Destroy(gameObject); }
        }
    }
}
