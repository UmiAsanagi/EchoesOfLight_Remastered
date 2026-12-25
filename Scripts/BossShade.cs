using System.Collections;
using UnityEngine;

namespace Echoes
{

    // Bos 2: The Shade (Village of Silence)
    // Corak: amaran jelas -> satu serangan -> The Shade penat (masa untuk menyerang)
    public class BossShade : Boss
    {
        public GameObject stalactite; public float ceiling = 9;
        [Header("Keseimbangan: masa rehat selepas serangan bagi setiap fasa")]
        public float[] rest = { 1.6f, 1.4f, 1.3f }; public float windup = .48f;
        public int thrustDamage = 18, comboDamage = 11, boltDamage = 9, plungeDamage = 18, shockDamage = 11, rainDamage = 12;
        int phase; float minX, maxX, floorY; readonly System.Collections.Generic.List<GameObject> drops = new System.Collections.Generic.List<GameObject>();
        protected override void Awake() { base.Awake(); touch = 0; }
        protected override void Start() { base.Start(); floorY = home.y; }
        protected override IEnumerator Brain()
        {
            minX = arena.area.xMin + 6; maxX = arena.area.xMax - 6; if (!resumed) phase = 0; int last = -1; yield return new WaitForSeconds(resumed ? .25f : .8f);
            while (true)
            {
                if (phase == 0 && Hp01 < .62f) { phase = 1; yield return Darkness(); } else if (phase == 1 && Hp01 < .28f) { phase = 2; yield return Hope(); }
                FacePlayer(); int n = phase == 0 ? 4 : 6, a = Random.Range(0, n); if (a == last) a = (a + 1) % n; last = a;
                switch (a) { case 0: yield return Thrust(); break; case 1: yield return Triple(); break; case 2: yield return Volley(); break; case 3: yield return Plunge(); break; case 4: yield return Rain(); break; default: yield return Ring(); break; }
                yield return Weary();
            }
        }
        // Peluang menyerang: The Shade berhenti dan tunduk keletihan
        IEnumerator Weary()
        {
            anim.speed = .5f; anim.Play("idle"); VX(0); rb.gravityScale = 4; Vfx.Ring((Vector2)transform.position + Vector2.up * 2, Vfx.Gold * .8f, 3, .5f); fx.Flash(Vfx.Gold, .5f);
            float t = 0; while (t < rest[phase]) { t += Time.deltaTime; if (Random.value < Time.deltaTime * 9) Vfx.Embers((Vector2)transform.position + Vector2.up * 2.6f, Vfx.Gold * .8f, 1, .6f); yield return null; } anim.speed = 1;
        }
        IEnumerator Blink(Vector2 to)
        {
            AudioHub.Play("dash", .6f); col.enabled = false; rb.gravityScale = 0; rb.velocity = Vector2.zero; Vfx.Shade((Vector2)transform.position + Vector2.up * 2, 14, 1); for (float k = 0; k < 1; k += Time.deltaTime * 5) { fx.dissolve = k; yield return null; } fx.dissolve = 1;
            to.x = Mathf.Clamp(to.x, minX, maxX); transform.position = to; rb.position = to; yield return new WaitForSeconds(.12f); FacePlayer(); Vfx.Shade(to + Vector2.up * 2, 14, 1); for (float k = 1; k > 0; k -= Time.deltaTime * 4) { fx.dissolve = k; yield return null; } fx.dissolve = 0; col.enabled = true; rb.gravityScale = 4;
        }
        Vector2 Side(float d) { var p = Player.I.transform.position; float s = Random.value < .5f ? -1 : 1; if (p.x + s * d < minX || p.x + s * d > maxX) s = -s; return new Vector2(p.x + s * d, floorY); }
        IEnumerator Thrust()
        {
            yield return Blink(Side(6)); Telegraph(); anim.speed = 0; anim.Play("attack", true); yield return new WaitForSeconds(windup); anim.speed = .7f; yield return WaitFrame(2); anim.speed = 1; AudioHub.Play("slash1"); float t = 0; bool h = false;
            while (t < .32f) { t += Time.deltaTime; VX(dir * 21); AfterImage.Spawn(anim.Renderer, Vfx.Red * .35f); if (!h) h = Strike(1.8f, 3.8f, 2f, thrustDamage); if (transform.position.x < minX - 1 || transform.position.x > maxX + 1) break; yield return null; } VX(0); yield return WaitDone(1);
        }
        IEnumerator Triple()
        {
            yield return Blink(Side(4.5f)); Telegraph(); anim.speed = 0; anim.Play("attack2", true); yield return new WaitForSeconds(windup); anim.speed = .65f; int[] fr = { 2, 5, 7 };
            foreach (int f in fr) { yield return WaitFrame(f); AudioHub.Play("slash2", .8f); VX(dir * 8); float t = 0; bool h = false; while (t < .13f) { t += Time.deltaTime; if (!h) h = Strike(1.9f, 4f, 2f, comboDamage); yield return null; } VX(0); } yield return WaitDone(1);
        }
        IEnumerator Volley()
        {
            yield return Blink(Side(8)); anim.speed = 1; int spread = phase == 2 ? 1 : 0;
            for (int i = 0; i < 3; i++) { FacePlayer(); anim.Play("attack", true); Telegraph(3); yield return new WaitForSeconds(.45f); Vector2 o = (Vector2)transform.position + new Vector2(dir * 1.4f, 2.2f), d = (Player.I.Center - o).normalized; AudioHub.Play("shoot", .6f, .15f); for (int k = -spread; k <= spread; k++) Projectile.Bolt(o, Quaternion.Euler(0, 0, k * 22) * d * 7f, boltDamage, .2f, this); yield return new WaitForSeconds(.35f); }
        }
        IEnumerator Plunge()
        {
            yield return Blink(new Vector2(Player.I.transform.position.x, floorY + 6)); rb.gravityScale = 0; rb.velocity = Vector2.zero; Telegraph(0); anim.Play("jump", true); yield return new WaitForSeconds(windup + .15f); rb.gravityScale = 4; rb.velocity = Vector2.down * 24; float t = 0; while (t < 1 && !Physics2D.Raycast(transform.position + Vector3.up * .3f, Vector2.down, .55f, Lay.GroundMask)) { t += Time.deltaTime; yield return null; }
            AudioHub.Play("slam"); CameraRig.Shake(.6f); Vfx.Dust(transform.position, 18); Strike(0, 2.8f, 3, plungeDamage); if (!Interrupted) { Shockwave.Spawn(transform.position, 1, 8, shockDamage); Shockwave.Spawn(transform.position, -1, 8, shockDamage); } yield return new WaitForSeconds(.4f);
        }
        IEnumerator Rain()
        {
            yield return Blink(new Vector2(Random.value < .5f ? minX : maxX, floorY)); AudioHub.Play("roar", .5f); CameraRig.Shake(.4f);
            for (int i = 0; i < 6; i++) { float x = i % 3 == 0 ? Player.I.transform.position.x : Random.Range(minX, maxX); var g = Instantiate(stalactite, new Vector3(x, floorY + ceiling, 0), Quaternion.identity); var s = g.GetComponent<FallingSpike>(); s.respawn = false; s.auto = true; s.damage = rainDamage; yield return new WaitForSeconds(.38f); } yield return new WaitForSeconds(.6f);
        }
        IEnumerator Ring()
        {
            yield return Blink(new Vector2((minX + maxX) * .5f, floorY + 2.5f)); rb.gravityScale = 0; Telegraph(); anim.Play("idle"); yield return new WaitForSeconds(windup + .1f); for (int w = 0; w < phase; w++) { int n = 8; for (int i = 0; i < n; i++) { float a = (i + w * .5f) / n * Mathf.PI * 2; Projectile.Bolt((Vector2)transform.position + Vector2.up * 1.8f, new Vector2(Mathf.Cos(a), Mathf.Sin(a)) * 5f, boltDamage, 0, this); } AudioHub.Play("shoot", .7f); yield return new WaitForSeconds(.9f); } rb.gravityScale = 4;
        }
        // Serpihan darah pada setiap pertukaran fasa
        void Drop() { float x = Mathf.Clamp(Player.I.transform.position.x + (Player.I.transform.position.x > (minX + maxX) / 2 ? -4 : 4), minX, maxX); var g = Instantiate(Refs.I.health, new Vector3(x, floorY + 1.3f, 0), Quaternion.identity); drops.Add(g); Vfx.LightBurst(g.transform.position, 5); AudioHub.Play("heal", .7f); }
        IEnumerator Darkness()
        {
            col.enabled = false; anim.Play("hit", true); AudioHub.Play("roar"); CameraRig.Shake(.7f); Drop(); DialogueUI.Say(new[] { new Line("The Shade", "shade", "You carry one small flame. Watch how easily I swallow the sky.") }); yield return Dim(.42f, 1.2f); yield return new WaitForSeconds(1f); col.enabled = true;
        }
        // Mereka yang dipulihkan memberi cahaya kembali kepada Lior
        IEnumerator Hope()
        {
            col.enabled = false; anim.Play("hit", true); AudioHub.Play("restore"); DialogueUI.Say(new[] { new Line("Tok Wan", "tok", "Lior! We remember you!"), new Line("Suria", "suria", "Take our light! All of it!") });
            for (int i = 0; i < 26; i++) { SoulMote.Spawn(Player.I.Center + new Vector2(Random.Range(-9f, 9f), Random.Range(2f, 7f))); yield return new WaitForSeconds(.06f); }
            Player.I.Heal(100); Player.I.AddEnergy(100); Vfx.LightBurst(Player.I.Center, 14); dmgMul = Assist * 1.5f; yield return Dim(.85f, 1); col.enabled = true;
        }
        IEnumerator Dim(float to, float d) { var l = EchoLighting.I; float s = l.ambientMul; for (float t = 0; t < 1; t += Time.deltaTime / d) { l.ambientMul = Mathf.Lerp(s, to, t); yield return null; } l.ambientMul = to; }
        protected override IEnumerator Die() { EchoLighting.I.ambientMul = 1; return base.Die(); }
        public override void ResetBoss() { foreach (var g in drops) if (g) Destroy(g); drops.Clear(); base.ResetBoss(); if (!dead && EchoLighting.I) EchoLighting.I.ambientMul = 1; }
    }
}
