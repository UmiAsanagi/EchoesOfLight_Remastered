using System.Collections;
using UnityEngine;

namespace Echoes
{

    // Asas bos: pengenalan, bar darah, kunci arena dan set semula
    public abstract class Boss : MonoBehaviour, IHittable, IStunnable
    {
        public string id, bossName, face; public int maxHp = 420; public SpriteAnim anim; public SpriteFx fx; public Transform gfx; public float scale = 2; public Arena arena; public Line[] intro, outro;
        protected Rigidbody2D rb; protected int hp, dir = -1; protected bool active, dead, armor; protected Collider2D col; protected Vector2 home; protected float dmgMul = 1; protected int touch = 10; public static int retries; static string retryId = ""; Coroutine brain;
        // setiap kali kalah, serangan Lior jadi 15% lebih kuat (maksimum 60%)
        protected float Assist { get { return 1 + .15f * Mathf.Min(4, retries); } }
        public bool Active { get { return active; } }
        protected virtual void Awake() { rb = GetComponent<Rigidbody2D>(); col = GetComponent<Collider2D>(); rb.freezeRotation = true; rb.gravityScale = 4; home = transform.position; hp = maxHp; }
        void CheckRetry() { if (retryId != id) { retryId = id; retries = 0; } }
        protected virtual void Start() { if (Save.Has(id)) { arena.Cleared(true); gameObject.SetActive(false); } }
        public IEnumerator Begin()
        {
            CheckRetry(); dmgMul = Assist; if (retries > 0) Hud.I.Toast("Those who remember you lend their strength.  Damage +" + Mathf.RoundToInt((Assist - 1) * 100) + "%"); Player.I.locked = true; CameraRig.I.Focus(transform, 2.6f); yield return new WaitForSeconds(.5f); AudioHub.Play("roar"); CameraRig.Shake(.5f); Vfx.Shade((Vector2)transform.position + Vector2.up * 2, 25, 1.5f); Vfx.Ring((Vector2)transform.position + Vector2.up * 2, Vfx.Red, 9, .8f);
            Hud.I.BossShow(bossName); if (intro != null) DialogueUI.Say(intro); yield return new WaitForSeconds(1.7f); Player.I.locked = false; active = true; brain = StartCoroutine(Brain());
        }
        protected abstract IEnumerator Brain();
        // Parry menghentikan serangan semasa; bos pening, kemudian sambung semula pada fasa yang sama
        protected bool resumed; float stunReq; bool dazed; public bool Dazed { get { return dazed; } } protected bool Interrupted { get { return stunReq > 0; } }
        public void Stun(float s, Vector2 from) { if (active && !dead && col.enabled) stunReq = s; }
        protected virtual void OnInterrupt() { }
        IEnumerator DazedFor(float s)
        {
            dazed = true; OnInterrupt(); fx.dissolve = 0; rb.gravityScale = 4; VX(-dir * 3); anim.speed = 1; anim.Play("hit", true); fx.Flash(Vfx.Gold); AudioHub.Play("roar", .35f, .1f); StunStars.Show(transform, s, 4.1f, 2, () => this && dazed && !dead);
            for (float t = 0; t < s; t += Time.deltaTime) { VX(Mathf.MoveTowards(rb.velocity.x, 0, 14 * Time.deltaTime)); yield return null; } dazed = false; anim.Play("idle"); resumed = true; brain = StartCoroutine(Brain());
        }
        public float Health { get { return Mathf.Max(0, Hp01); } }
        protected float Hp01 { get { return (float)hp / maxHp; } }
        protected void FacePlayer() { if (Player.I) dir = Player.I.transform.position.x > transform.position.x ? 1 : -1; }
        protected virtual void Update()
        {
            gfx.localScale = new Vector3(dir * scale, scale, 1); if (!active || dead) return; var p = Player.I;
            if (stunReq > 0) { float s = stunReq; stunReq = 0; StopAllCoroutines(); StartCoroutine(DazedFor(s)); return; }
            if (p && touch > 0 && !dazed && col.enabled && !p.Dead && col.bounds.Intersects(p.GetComponent<Collider2D>().bounds)) p.Hit(HitInfo.Foe(touch, transform.position, 8, this, true));
        }
        protected bool Strike(float off, float w, float h, int dmg, float cy = 1.6f) { return Physics2D.OverlapBox((Vector2)transform.position + new Vector2(dir * off, cy), new Vector2(w, h), 0, Lay.PlayerMask) && Player.I.Hit(HitInfo.Foe(dmg, transform.position, 9, this)); }
        protected IEnumerator WaitFrame(int f, float max = 2) { float t = 0; while (anim.Frame < f && !anim.Done && t < max) { t += Time.deltaTime; yield return null; } }
        protected IEnumerator WaitDone(float max = 3) { float t = 0; while (!anim.Done && t < max) { t += Time.deltaTime; yield return null; } }
        protected void VX(float x) { rb.velocity = new Vector2(x, rb.velocity.y); }
        protected void Telegraph(float y = 2.6f) { Vector2 p = (Vector2)transform.position + new Vector2(dir * .6f, y); Vfx.Flash(p, Vfx.Red * 1.6f, 4, .45f); Vfx.Ring(p, Vfx.Red, 1.6f, .35f); AudioHub.Play("warn", .6f); }
        protected virtual bool Blocks(HitInfo h) { return false; }
        public bool Hit(HitInfo h)
        {
            if (!active || dead || !col.enabled) return false; if (Blocks(h)) { AudioHub.Play("block", .8f); Vfx.Sparks((Vector2)transform.position + new Vector2(dir * 1.2f, 1.8f), Color.white, 14, dir > 0 ? 0 : 180, 70); return false; }
            hp -= Mathf.RoundToInt(h.damage * dmgMul); fx.Flash(Color.white, .85f); Hud.I.BossHp(Hp01); Vfx.Shade((Vector2)transform.position + Vector2.up * 2, 4, .8f);
            if (hp <= 0) { dead = true; StopAllCoroutines(); StartCoroutine(Die()); } return true;
        }
        protected virtual IEnumerator Die()
        {
            active = false; rb.velocity = Vector2.zero; Hud.I.BossHp(0); TimeFx.Slow(1.1f, .25f); AudioHub.Play("roar", 1); AudioHub.Music(""); CameraRig.I.Focus(transform, 3f); anim.speed = 1; anim.Play("death", true); Save.Set(id); fx.dissolve = 0;
            foreach (var e in FindObjectsOfType<Enemy>()) if (e.saveId == "summon") e.Hit(new HitInfo(999, transform.position, 2, true));
            for (int i = 0; i < 6; i++) { Vfx.LightBurst((Vector2)transform.position + Random.insideUnitCircle * 1.5f + Vector2.up * 1.5f, 5 + i); CameraRig.Shake(.35f); AudioHub.Play("lighthit", .6f); yield return new WaitForSeconds(.28f); }
            for (float k = 0; k < 1; k += Time.deltaTime * .8f) { fx.dissolve = k; if (Random.value < .5f) Vfx.Embers((Vector2)transform.position + Vector2.up * 1.2f, Vfx.Gold, 2, 1.3f); yield return null; }
            Vfx.LightBurst((Vector2)transform.position + Vector2.up * 1.5f, 16); AudioHub.Play("restore"); Hud.I.BossHide(); arena.Cleared(false); if (outro != null && outro.Length > 0) DialogueUI.Say(outro); gameObject.SetActive(false);
        }
        public virtual void ResetBoss() { if (dead) return; retries++; StopAllCoroutines(); resumed = dazed = false; stunReq = 0; foreach (var e in FindObjectsOfType<Enemy>()) if (e.saveId == "summon") Destroy(e.gameObject); active = false; hp = maxHp; dmgMul = 1; col.enabled = true; fx.dissolve = 0; transform.position = home; rb.velocity = Vector2.zero; rb.gravityScale = 4; anim.speed = 1; anim.Play("idle", true); Hud.I.BossHide(); }
    }
}
