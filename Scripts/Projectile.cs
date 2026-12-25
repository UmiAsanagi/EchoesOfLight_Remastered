using System.Collections;
using UnityEngine;

namespace Echoes
{

    // Peluru: cahaya pemain, anak panah, dan bola gelap
    public class Projectile : MonoBehaviour
    {
        public bool Friendly { get { return friendly; } }
        Vector2 vel; int dmg; bool friendly, reflected; IStunnable owner; float life = 3, spin, grav, homing; Color col; Sprite[] fr; SpriteRenderer sr; float t, trail; IHittable skip;
        static Projectile Make(Sprite[] f, Vector2 p, Vector2 v, int d, bool fr, Color c, float glow)
        {
            var g = new GameObject("Projectile"); g.transform.position = p; var s = g.AddComponent<SpriteRenderer>(); s.sprite = f[0]; s.sharedMaterial = Refs.I.spriteMat; s.sortingOrder = 40;
            var x = g.AddComponent<Projectile>(); x.sr = s; x.fr = f; x.vel = v; x.dmg = d; x.friendly = fr; x.col = c; LightGlow.Spawn(g.transform, p, c, glow, 1.1f);
            g.transform.right = v; return x;
        }
        public static void Light(Vector2 p, Vector2 dir, int d) { Make(Refs.I.lightshot, p, dir * 17, d, true, Vfx.Gold, 3.4f).life = .85f; }
        public static void Arrow(Vector2 p, Vector2 v, int d, IStunnable by = null) { var a = Make(Refs.I.arrow, p, v, d, false, new Color(.8f, .4f, .3f), 1.2f); a.grav = 5; a.owner = by; }
        public static void Bolt(Vector2 p, Vector2 v, int d, float home = 0, IStunnable by = null) { var b = Make(Refs.I.bolt, p, v, d, false, Vfx.Red, 2.4f); b.homing = home; b.owner = by; b.life = 4.5f; b.transform.rotation = Quaternion.identity; b.spin = 1; }
        // Parry memulangkan peluru kepada pemiliknya dan membuatnya pening
        public void Reflect(Player by)
        {
            float sp = Mathf.Max(16, vel.magnitude * 1.6f); var c = owner as Component; Vector2 p = transform.position, d = c ? ((Vector2)c.transform.position + Vector2.up * (c is Boss ? 1.8f : .9f) - p).normalized : new Vector2(by.Facing, .1f).normalized;
            vel = d * sp; friendly = reflected = true; grav = 0; homing = 0; life = 2.5f; dmg *= 2; col = Vfx.Gold; skip = null; sr.color = new Color(1, .9f, .6f);
        }
        HitInfo Info(Vector2 p) { return friendly ? new HitInfo(dmg, p - vel.normalized, 3, !reflected) : HitInfo.Foe(dmg, p - vel.normalized, 6, owner, false, this); }
        void Struck(IHittable n) { var s = n as IStunnable; if (reflected && s != null && Player.I) s.Stun(Player.I.stunTime, (Vector2)transform.position - vel.normalized); }
        void Update()
        {
            float dt = Time.deltaTime; t += dt; life -= dt; trail -= dt; sr.sprite = fr[(int)(t * 14) % fr.Length]; vel.y -= grav * dt;
            if (homing > 0 && Player.I && t < 1.8f) vel = Vector3.RotateTowards(vel, (Player.I.Center - (Vector2)transform.position).normalized * vel.magnitude, homing * dt, 0);
            Vector2 p = transform.position, step = vel * dt; if (spin == 0) transform.right = vel;
            if (trail <= 0 && grav == 0) { trail = .035f; Vfx.Embers(p, col * .8f, 1, .08f); }
            // sasaran yang terlalu dekat: semak tindanan dahulu sebelum bergerak
            var near = Physics2D.OverlapCircle(p, friendly ? .3f : .2f, friendly ? Lay.EnemyMask : Lay.PlayerMask);
            if (near) { var n = near.GetComponentInParent<IHittable>(); if (n != null && n != skip) { skip = n; bool was = friendly, hit = n.Hit(Info(p)); if (was != friendly) return; if (hit || friendly && !(n is Brazier)) { if (friendly) Struck(n); Vfx.Impact(p, col, -vel.x); if (friendly) AudioHub.Play("lighthit", .6f); Destroy(gameObject); return; } } }
            var h = Physics2D.CircleCast(p, friendly ? .22f : .16f, vel.normalized, step.magnitude, Lay.GroundMask | (friendly ? Lay.EnemyMask : Lay.PlayerMask));
            if (h.collider && !h.collider.usedByEffector)
            {
                var t2 = h.collider.GetComponentInParent<IHittable>(); bool ok = true;
                if (t2 != null) { if (t2 == skip) { transform.position = p + step; return; } bool was = friendly; ok = t2.Hit(Info(p)); if (was != friendly) return; if (friendly) Struck(t2); if (!friendly && !ok) { transform.position = p + step; return; } }
                else if (h.collider.isTrigger) { transform.position = p + step; return; }
                Vfx.Impact(h.point, col, -vel.x); if (friendly) AudioHub.Play("lighthit", .6f); Destroy(gameObject); return;
            }
            transform.position = p + step; if (life <= 0) { Vfx.Embers(p, col, 6, .1f); Destroy(gameObject); }
        }
    }
}
