using System.Collections;
using UnityEngine;

namespace Echoes
{

    // Musuh biasa: ronda, kejar, amaran, serang, tersentak dan dibebaskan
    public class Enemy : MonoBehaviour, IHittable, IStunnable
    {
        public EnemyKind kind; public int hp = 75, touch = 10, attackDamage = 15; public float walk = 1.6f, chase = 3f, sight = 8, range = 2.1f, cooldown = 1.3f; public bool light2x;
        public SpriteAnim anim; public SpriteFx fx; public Transform gfx; public string saveId = "";
        enum St { Patrol, Chase, Attack, Hurt, Dead }
        St st; Rigidbody2D rb; Collider2D col; int dir = -1, max; float t, cd, stun, turnCd; bool hitDone, dazed; string atk = "attack"; Vector2 home; Vector2 diveFrom, diveTo; HpBar bar; static Collider2D[] tmp = new Collider2D[4]; bool warned;

        void Awake() { rb = GetComponent<Rigidbody2D>(); col = GetComponent<Collider2D>(); max = hp; rb.freezeRotation = true; rb.gravityScale = kind == EnemyKind.Gagak ? 0 : 3.4f; }
        void Start() { home = transform.position; dir = Random.value < .5f ? -1 : 1; cd = Random.Range(.2f, .8f); }
        float Dist { get { return Player.I ? Vector2.Distance(Player.I.Center, (Vector2)transform.position + Vector2.up * .8f) : 99; } }
        bool Sees { get { var p = Player.I; if (!p || p.Dead || p.locked) return false; if (Dist > sight || Mathf.Abs(p.transform.position.y - transform.position.y) > (kind == EnemyKind.Gagak ? 8 : 3.2f)) return false; return !Physics2D.Linecast((Vector2)transform.position + Vector2.up * 1.1f, p.Center, Lay.GroundMask) || kind == EnemyKind.Gagak; } }
        void Face(float x) { if (Mathf.Abs(x) > .05f) dir = x > 0 ? 1 : -1; }

        void Update()
        {
            if (st == St.Dead) return; float dt = Time.deltaTime; t += dt; cd -= dt; stun -= dt; turnCd -= dt; gfx.localScale = new Vector3(dir, 1, 1); var p = Player.I; if (!p) return;
            if (!p.Dead && touch > 0 && stun <= 0 && col.bounds.Intersects(p.GetComponent<Collider2D>().bounds)) p.Hit(HitInfo.Foe(touch, transform.position, 6, this, !(kind == EnemyKind.Gagak && st == St.Attack)));
            if (kind == EnemyKind.Gagak) { Fly(dt, p); return; }
            float dx = p.transform.position.x - transform.position.x;
            switch (st)
            {
                case St.Patrol:
                    anim.Play("walk"); anim.speed = .8f; if (Blocked()) { dir = -dir; turnCd = .4f; }
                    Move(dir * walk); if (Sees) { st = St.Chase; if (!warned) { warned = true; AudioHub.Play("warn", .3f); } }
                    break;
                case St.Chase:
                    anim.speed = 1.1f; Face(dx);
                    if (!Sees && Dist > sight * 1.3f || p.Dead) { st = St.Patrol; break; }
                    if (kind == EnemyKind.Pemanah && Mathf.Abs(dx) < 3.2f && !BlockedDir(-dir)) { Move(-dir * chase); anim.Play("walk"); break; }
                    if (Mathf.Abs(dx) < range && cd <= 0 && Mathf.Abs(p.transform.position.y - transform.position.y) < 2.6f) { Begin(); break; }
                    if (Mathf.Abs(dx) < range * .8f || BlockedDir(dir) || kind == EnemyKind.Pemanah && Mathf.Abs(dx) < range) { Move(0); anim.Play(kind == EnemyKind.Perisai ? "block" : "idle"); }
                    else { Move(dir * chase); anim.Play("walk"); }
                    break;
                case St.Attack: AttackUpdate(p); break;
                case St.Hurt: if (dazed) Move(0); if (stun <= 0) { dazed = false; st = St.Chase; cd = Mathf.Max(cd, .35f); anim.Play("idle"); } break;
            }
        }
        void Begin()
        {
            st = St.Attack; t = 0; hitDone = false; Move(0); atk = kind == EnemyKind.Dimling && Random.value < .5f ? "leap" : kind == EnemyKind.Moti && Random.value < .35f ? "attack2" : "attack"; anim.speed = kind == EnemyKind.Moti ? .8f : .85f; anim.Play(atk, true);
            Vfx.Flash((Vector2)transform.position + Vector2.up * 1.4f, Vfx.Red * .9f, 2.4f, .4f); if (atk == "leap") rb.velocity = new Vector2(0, 0);
        }
        void AttackUpdate(Player p)
        {
            int f = anim.Frame;
            if (kind == EnemyKind.Pemanah)
            {
                if (f >= 3 && !hitDone) { hitDone = true; Vector2 o = (Vector2)transform.position + new Vector2(dir * .7f, 1.25f); Vector2 d = p.Center - o; float T = Mathf.Max(.25f, Mathf.Abs(d.x) / 13f); Projectile.Arrow(o, new Vector2(dir * 13f, Mathf.Clamp(d.y / T + 2.5f * T, -6, 7)), attackDamage, this); AudioHub.Play("bow", .7f); }
            }
            else
            {
                int a = 4, b = 5; float w = 2.4f, off = 1.4f;
                if (kind == EnemyKind.Moti && atk == "attack2") { a = 2; b = 8; }
                if (kind == EnemyKind.Perisai) { a = 3; b = 4; w = 2.1f; off = 1.2f; }
                if (kind == EnemyKind.Dimling) { if (atk == "leap") { a = 3; b = 5; w = 1.6f; off = .6f; if (f == 2) rb.velocity = new Vector2(dir * 6.5f, 6); } else { a = 6; b = 7; w = 2.3f; off = 1.3f; } }
                if (f >= a && f <= b)
                {
                    if (!hitDone && f == a && t > 0) { AudioHub.Play("slash1", .35f); }
                    if (!hitDone && Physics2D.OverlapBox((Vector2)transform.position + new Vector2(dir * off, .9f), new Vector2(w, 1.7f), 0, Lay.PlayerMask)) hitDone = p.Hit(HitInfo.Foe(attackDamage, transform.position, 7, this));
                }
            }
            if (st != St.Attack) return;
            if (anim.Done) { cd = cooldown * Random.Range(.8f, 1.3f); st = St.Chase; anim.Play("idle"); }
        }
        void Fly(float dt, Player p)
        {
            if (st == St.Hurt) { if (stun <= 0) { dazed = false; rb.gravityScale = 0; st = St.Patrol; cd = Mathf.Max(cd, .6f); } if (dazed) { rb.velocity = new Vector2(Mathf.MoveTowards(rb.velocity.x, 0, 12 * dt), rb.velocity.y); return; } rb.velocity = Vector2.MoveTowards(rb.velocity, Vector2.zero, 12 * dt); return; }
            if (st == St.Attack)
            {
                float k = t / 1.15f; anim.Play(k < .55f ? "dive" : "idle"); Vector2 a = diveFrom, b = diveTo, c = new Vector2(diveTo.x * 2 - diveFrom.x, diveFrom.y);
                Vector2 q = Vector2.Lerp(Vector2.Lerp(a, b + (b - (a + c) * .5f), k), Vector2.Lerp(b + (b - (a + c) * .5f), c, k), k); rb.velocity = (q - rb.position) / Mathf.Max(dt, .008f) * .6f; if (rb.velocity.magnitude > 17) rb.velocity = rb.velocity.normalized * 17;
                Face(c.x - a.x); if (k >= 1 || Physics2D.OverlapCircle(transform.position, .45f, Lay.GroundMask) && t > .3f) { st = St.Patrol; cd = cooldown * 1.6f; rb.velocity = Vector2.up * 3; } return;
            }
            Vector2 tgt = home + new Vector2(Mathf.Sin(t * .8f) * 2.2f, Mathf.Sin(t * 2.1f) * .4f); if (Sees) { tgt = p.Center + new Vector2(Mathf.Sign(transform.position.x - p.Center.x) * 3.6f, 3.4f + Mathf.Sin(Time.time * 3) * .3f); }
            Vector2 v = (tgt - rb.position) * 1.8f; if (v.magnitude > chase) v = v.normalized * chase; rb.velocity = Vector2.MoveTowards(rb.velocity, v, 14 * dt); anim.Play("idle"); Face(Sees ? p.Center.x - transform.position.x : rb.velocity.x);
            if (Sees && cd <= 0 && Dist < 6.5f) { st = St.Attack; t = 0; diveFrom = rb.position; diveTo = p.Center; AudioHub.Play("warn", .35f); Vfx.Flash(transform.position, Vfx.Red, 2.2f, .35f); }
        }
        void Move(float vx) { rb.velocity = new Vector2(Mathf.MoveTowards(rb.velocity.x, vx, 40 * Time.deltaTime), rb.velocity.y); }
        bool Blocked() { return turnCd <= 0 && BlockedDir(dir); }
        bool BlockedDir(int d)
        {
            Vector2 p = transform.position; if (Physics2D.Raycast(p + Vector2.up * .7f, Vector2.right * d, .8f, Lay.GroundMask)) return true;
            return !Physics2D.Raycast(p + new Vector2(d * .7f, .3f), Vector2.down, 1.1f, Lay.GroundMask);
        }

        public bool Hit(HitInfo h)
        {
            if (st == St.Dead) return false; float d = Mathf.Sign(transform.position.x - h.from.x); bool front = Mathf.Sign(-d) == dir;
            if (kind == EnemyKind.Perisai && front && st != St.Attack && st != St.Hurt && h.damage < 500)
            {
                if (h.light) { stun = 1.5f; st = St.Hurt; anim.Play("hit", true); Vfx.Ring((Vector2)transform.position + Vector2.up, Vfx.Gold, 2.5f); fx.Flash(Vfx.Gold); hp -= h.damage; Bar(); if (hp <= 0) StartCoroutine(Die(d)); return true; }
                AudioHub.Play("block", .7f); Vfx.Sparks((Vector2)transform.position + new Vector2(dir * .6f, 1), Color.white, 8, dir > 0 ? 0 : 180, 60); rb.velocity = new Vector2(d * 3, rb.velocity.y); if (cd > .4f) cd = .4f; return false;
            }
            hp -= h.damage * (light2x && h.light ? 2 : 1); fx.Flash(Color.white); rb.velocity = new Vector2(d * h.knock, kind == EnemyKind.Gagak ? 2 : Mathf.Max(rb.velocity.y, 1.5f)); Bar(); Vfx.Shade((Vector2)transform.position + Vector2.up * .8f, 3, .4f);
            if (hp <= 0) { StartCoroutine(Die(d)); return true; }
            if (st != St.Attack || kind != EnemyKind.Moti || anim.Frame < 2) { st = St.Hurt; stun = Mathf.Max(stun, .3f); anim.speed = 1; anim.Play("hit", true); }
            return true;
        }
        public bool Dazed { get { return dazed; } }
        // Pening selepas di-parry: tidak boleh bergerak atau menyerang
        public void Stun(float s, Vector2 from)
        {
            if (st == St.Dead) return; float d = Mathf.Sign(transform.position.x - from.x); dazed = true; st = St.Hurt; stun = s; hitDone = true; anim.speed = 1; anim.Play("hit", true); fx.Flash(Vfx.Gold); rb.velocity = new Vector2(d * 4, 2); if (kind == EnemyKind.Gagak) rb.gravityScale = 2.6f;
            StunStars.Show(transform, s, kind == EnemyKind.Gagak ? .75f : kind == EnemyKind.Dimling ? .95f : 2.05f, 1, () => this && dazed && st != St.Dead);
        }
        void Bar() { if (!bar) bar = HpBar.Make(transform, kind == EnemyKind.Dimling || kind == EnemyKind.Gagak ? 1.4f : 2.35f); bar.Set((float)hp / max); }
        IEnumerator Die(float d)
        {
            st = St.Dead; dazed = false; gameObject.layer = 2; if (bar) Destroy(bar.gameObject); anim.speed = 1; anim.Play("death", true); rb.velocity = new Vector2(d * 4, 3); rb.gravityScale = 3; AudioHub.Play("enemydie", .7f); CameraRig.Shake(.12f);
            yield return new WaitForSeconds(.55f); Vector2 c = (Vector2)transform.position + Vector2.up * .5f; Vfx.Embers(c, Vfx.Gold, 14, .5f); Vfx.Shade(c, 8, .5f);
            for (int i = 0; i < 3; i++) SoulMote.Spawn(c + Random.insideUnitCircle * .5f);
            for (float k = 0; k < 1; k += Time.deltaTime * 2.2f) { fx.dissolve = k; yield return null; }
            Destroy(gameObject);
        }
    }
}
