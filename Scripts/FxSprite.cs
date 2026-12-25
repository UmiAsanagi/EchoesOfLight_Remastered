using UnityEngine;

namespace Echoes
{

    // Objek kesan sekali guna: membesar dan pudar
    public class FxSprite : MonoBehaviour
    {
        public float life = .4f, s0 = .5f, s1 = 2; public Vector2 vel; public Color col = Color.white;
        SpriteRenderer sr; float t;
        void Awake() { sr = GetComponent<SpriteRenderer>(); }
        void Update()
        {
            t += Time.deltaTime; float k = t / life; if (k >= 1) { Destroy(gameObject); return; }
            float e = 1 - (1 - k) * (1 - k);
            transform.localScale = new Vector3(Mathf.Sign(transform.localScale.x), 1, 1) * Mathf.Lerp(s0, s1, e);
            transform.position += (Vector3)vel * Time.deltaTime; sr.color = col * (1 - k);
        }
        public static FxSprite Spawn(Sprite s, Vector3 p, Color c, float life, float s0, float s1, bool light = false)
        {
            var g = new GameObject("Fx"); g.transform.position = p; var r = g.AddComponent<SpriteRenderer>();
            r.sprite = s; r.color = c; r.sharedMaterial = light ? Refs.I.lightMat : Refs.I.addMat; if (light) g.layer = Lay.Light; r.sortingOrder = 60;
            var f = g.AddComponent<FxSprite>(); f.col = c; f.life = life; f.s0 = s0; f.s1 = s1; g.transform.localScale = Vector3.one * s0; return f;
        }
    }
}
