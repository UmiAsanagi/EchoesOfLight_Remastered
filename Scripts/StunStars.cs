using System.Collections;
using UnityEngine;

namespace Echoes
{

    // Bintang yang berpusing di atas kepala musuh yang pening
    public class StunStars : MonoBehaviour
    {
        Transform who; float t, h, size; System.Func<bool> on; readonly SpriteRenderer[] s = new SpriteRenderer[4];
        public static void Show(Transform who, float dur, float height, float size, System.Func<bool> on)
        {
            foreach (var o in FindObjectsOfType<StunStars>()) if (o.who == who) Destroy(o.gameObject);
            var g = new GameObject("StunStars").AddComponent<StunStars>(); g.who = who; g.t = dur; g.h = height; g.size = size; g.on = on;
            for (int i = 0; i < 4; i++) { var r = new GameObject("Star").AddComponent<SpriteRenderer>(); r.transform.SetParent(g.transform, false); r.sprite = Refs.I.star ? Refs.I.star : Refs.I.dot; r.sharedMaterial = Refs.I.addMat; g.s[i] = r; }
            g.LateUpdate();
        }
        void LateUpdate()
        {
            t -= Time.deltaTime; if (!who || t <= 0 || !on()) { Destroy(gameObject); return; } transform.position = who.position + Vector3.up * h;
            for (int i = 0; i < 4; i++) { float a = Time.time * 5 + i * Mathf.PI / 2, z = Mathf.Sin(a); s[i].transform.localPosition = new Vector3(Mathf.Cos(a) * .55f, z * .16f) * size; s[i].transform.localScale = Vector3.one * size * (.8f - z * .25f); s[i].sortingOrder = z > 0 ? 5 : 56; s[i].color = Vfx.Gold * (1.3f - z * .4f) * Mathf.Clamp01(t * 4); }
        }
    }
}
