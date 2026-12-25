using System.Collections;
using UnityEngine;

namespace Echoes
{

    // Bar darah kecil di atas musuh
    public class HpBar : MonoBehaviour
    {
        Transform fill; float v = 1, show = 3; SpriteRenderer a, b; Transform owner; float h;
        public static HpBar Make(Transform o, float h)
        {
            var g = new GameObject("HpBar"); var x = g.AddComponent<HpBar>(); x.owner = o; x.h = h; x.a = Quad(g.transform, new Color(.05f, .03f, .1f, .9f), new Vector2(1.24f, .16f), 70); x.b = Quad(g.transform, new Color(1f, .42f, .38f), new Vector2(1.16f, .08f), 71); x.fill = x.b.transform; return x;
        }
        static Sprite px;
        static SpriteRenderer Quad(Transform p, Color c, Vector2 s, int o) { if (!px) { var t = new Texture2D(1, 1); t.SetPixel(0, 0, Color.white); t.Apply(); px = Sprite.Create(t, new Rect(0, 0, 1, 1), Vector2.one * .5f, 1); } var g = new GameObject("q"); g.transform.SetParent(p, false); var r = g.AddComponent<SpriteRenderer>(); r.sprite = px; r.sharedMaterial = Refs.I.addMat; r.sharedMaterial = Refs.I.spriteMat; r.color = c; r.sortingOrder = o; g.transform.localScale = s; return r; }
        public void Set(float k) { v = Mathf.Clamp01(k); show = 3; }
        void LateUpdate() { if (!owner) { Destroy(gameObject); return; } transform.position = owner.position + Vector3.up * h; show -= Time.deltaTime; a.enabled = b.enabled = show > 0; float w = Mathf.MoveTowards(fill.localScale.x, 1.16f * v, Time.deltaTime * 3); fill.localScale = new Vector3(w, .08f, 1); fill.localPosition = new Vector3(-(1.16f - w) * .5f, 0, 0); }
    }
}
