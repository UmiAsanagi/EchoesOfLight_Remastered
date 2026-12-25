using System.Collections;
using UnityEngine;

namespace Echoes
{

    // Gelombang kejutan di lantai
    public class Shockwave : MonoBehaviour
    {
        int dir; float sp, t; int dmg; SpriteRenderer sr; bool hit;
        public static void Spawn(Vector2 p, int d, float speed, int dmg) { var g = new GameObject("Shockwave"); g.transform.position = p + new Vector2(d * 1.2f, 0); var s = g.AddComponent<SpriteRenderer>(); s.sprite = Refs.I.shock[0]; s.sharedMaterial = Refs.I.spriteMat; s.sortingOrder = 42; var w = g.AddComponent<Shockwave>(); w.dir = d; w.sp = speed; w.dmg = dmg; w.sr = s; LightGlow.Spawn(g.transform, g.transform.position + Vector3.up * .5f, Vfx.Red, 2.4f); }
        void Update()
        {
            t += Time.deltaTime; sr.sprite = Refs.I.shock[1 + (int)(t * 14) % 4]; transform.position += Vector3.right * dir * sp * Time.deltaTime; Vector2 p = transform.position; int hpWas = Player.I ? Player.I.Hp : 0; if (!hit && Physics2D.OverlapBox(p + Vector2.up * .45f, new Vector2(1, .9f), 0, Lay.PlayerMask)) { hit = Player.I.Hit(HitInfo.Foe(dmg, p, 6, null)); if (hit && Player.I.Hp >= hpWas) t = 9; }
            if (t > 1.5f || Physics2D.Raycast(p + Vector2.up * .5f, Vector2.right * dir, .5f, Lay.GroundMask) || !Physics2D.Raycast(p + Vector2.up * .3f, Vector2.down, .8f, Lay.GroundMask)) { Vfx.Dust(p, 5); Destroy(gameObject); }
        }
    }
}
