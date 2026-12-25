using System.Collections;
using UnityEngine;

namespace Echoes
{
    // Kawalan utama Lior: gerakan, lompat, dash, pedang dan cahaya lantern
    public class Player : MonoBehaviour, IHittable
    {
        public static Player I;
        [Header("Gerakan")]
        public float runSpeed = 7f, accel = 75f, airAccel = 52f, jumpVel = 16.4f, doubleVel = 14f, gravity = 37f, fallMul = 1.25f, maxFall = 19f;
        public float coyote = .1f, buffer = .13f, dashSpeed = 19f, dashTime = .17f, dashCooldown = .5f;
        [Header("Tempur")]
        public int maxHp = 100, swordDamage = 25, lightDamage = 20;
        [Header("Tangkisan (Q)")]
        public float parryWindow = .2f;      // tekan Q dalam masa ini sebelum serangan kena = parry
        public float stunTime = 2f;          // tempoh musuh pening selepas parry
        public float blockCost = 15f;        // tenaga lantern bagi setiap serangan yang ditahan
        public SpriteAnim anim; public SpriteFx fx; public Transform gfx;

        public int Hp { get; private set; }
        public float Energy { get; private set; }
        public int Facing { get; private set; }
        public bool Dead { get; private set; }
        public bool Grounded { get; private set; }
        public float LightBoost;
        public bool locked;
        [HideInInspector] public Vector2 wind;
        public Vector2 LastSafe { get; private set; }
        public Vector2 Velocity { get { return rb.velocity; } }

        Rigidbody2D rb; CapsuleCollider2D col;
        float coy, buf, dashT, dashCd, atkT, inv, hurtT, stepT, comboWin, safeT, atkCd, atkBuf, squash = 1, squashV, dropT;
        public bool Blocking { get; private set; } public int Parries { get; private set; } public int Blocks { get; private set; }
        float blockT, window, lastPress = -9, parryT, blockHitT, breakT, safe; SpriteRenderer barrier; float barrierK;
        int combo; bool usedDouble, airDash, atkHit, wasGround; float peakFall;
        Vector2 checkpoint; Vector2 platVel; Collider2D[] buf2 = new Collider2D[24]; RaycastHit2D[] rh = new RaycastHit2D[8];

        void Awake()
        {
            I = this; rb = GetComponent<Rigidbody2D>(); col = GetComponent<CapsuleCollider2D>(); Facing = 1; Hp = maxHp; Energy = 100;
            Physics2D.IgnoreLayerCollision(Lay.Player, Lay.Enemy, true); Physics2D.IgnoreLayerCollision(Lay.Enemy, Lay.Enemy, true);
            rb.gravityScale = 0; rb.freezeRotation = true; rb.interpolation = RigidbodyInterpolation2D.Interpolate; rb.collisionDetectionMode = CollisionDetectionMode2D.Continuous;
        }
        void Start()
        {
            checkpoint = transform.position; Vector2 p;
            if (Save.TryCheckpoint(gameObject.scene.name, out p)) { checkpoint = p; transform.position = p; }
            LastSafe = transform.position;
            if (CameraRig.I) CameraRig.I.Snap(transform.position);
        }
        public void SetCheckpoint(Vector2 p) { checkpoint = p; }

        void Update()
        {
            if (Dead || Time.timeScale == 0) return;
            float dt = Time.deltaTime;
            coy -= dt; buf -= dt; dashCd -= dt; inv -= dt; comboWin -= dt; atkCd -= dt; dropT -= dt; safe -= dt; parryT -= dt; blockHitT -= dt; breakT -= dt;
            if (!Blocking) Energy = Mathf.Min(100, Energy + 9 * dt); LightBoost = Mathf.MoveTowards(LightBoost, 0, dt * .8f);
            if (!locked)
            {
                if (GameInput.JumpDown) buf = buffer;
                if (GameInput.AttackDown) atkBuf = .16f; atkBuf -= dt;
                Guard(dt);
                if (atkBuf > 0 && !Blocking && dashT <= 0 && hurtT <= 0 && atkT <= 0 && atkCd <= 0) { atkBuf = 0; Attack(); }
                if (GameInput.ShootDown && hurtT <= 0 && dashT <= 0 && !Blocking) Shoot();
                if (GameInput.DashDown && Save.Dash && dashCd <= 0 && hurtT <= 0 && (Grounded || !airDash)) StartDash();
                if (GameInput.Down && Grounded) dropT = .22f;
            }
            else Blocking = false;
            Barrier(dt);
            if (atkT > 0) { atkT -= dt; if (!atkHit && anim.Frame >= 2) { atkHit = true; SwordHit(); } if (anim.Done) { atkT = 0; atkCd = combo == 2 ? .2f : .02f; } }
            Animate(dt);
        }

        void FixedUpdate()
        {
            float dt = Time.fixedDeltaTime; GroundCheck();
            if (Dead) { rb.velocity = new Vector2(0, Mathf.Max(rb.velocity.y - gravity * dt, -maxFall)); return; }
            Vector2 v = rb.velocity - new Vector2(platVel.x, 0);
            if (dashT > 0)
            {
                dashT -= dt; v = new Vector2(Facing * dashSpeed, 0); rb.velocity = v; platVel = Vector2.zero;
                AfterImage.Spawn(anim.Renderer, new Color(1f, .55f, .2f) * .6f);
                if (dashT <= 0) rb.velocity = new Vector2(Facing * runSpeed, 0);
                return;
            }
            float x = locked || hurtT > 0 ? 0 : GameInput.X;
            if (hurtT > 0) hurtT -= dt;
            else
            {
                float tgt = x * runSpeed; if (atkT > 0 && Grounded) tgt *= .25f; if ((Blocking || parryT > .1f) && Grounded) tgt = 0; tgt += wind.x;
                v.x = Mathf.MoveTowards(v.x, tgt, (Grounded ? accel : airAccel) * dt);
                if (x != 0 && atkT <= 0) Facing = x > 0 ? 1 : -1;
            }
            // lompat
            if (buf > 0 && !locked && hurtT <= 0)
            {
                if (coy > 0) { Jump(jumpVel); AudioHub.Play("jump", .7f); Vfx.Dust(Feet, 6); }
                else if (Save.DoubleJump && !usedDouble)
                {
                    usedDouble = true; Jump(doubleVel); AudioHub.Play("double", .7f); Vfx.Ring(Feet, Vfx.Cyan * .7f, 1.8f); Vfx.Embers(Feet, Vfx.Cyan, 10, .3f);
                }
                v.y = rb.velocity.y;
            }
            float g = gravity; if (v.y < 0) g *= fallMul; else if (v.y > 2 && !GameInput.JumpHeld && !locked) g *= 2.1f;
            v.y = Mathf.Max(v.y - g * dt + wind.y * dt, -maxFall);
            if (!Grounded) peakFall = Mathf.Min(peakFall, v.y);
            rb.velocity = v + new Vector2(platVel.x, 0);
            if (wind != Vector2.zero) wind = Vector2.MoveTowards(wind, Vector2.zero, 40 * dt);
        }
        void Jump(float vel) { buf = 0; coy = 0; Grounded = false; rb.velocity = new Vector2(rb.velocity.x, vel); platVel = Vector2.zero; squash = 1.25f; }
        Vector2 Feet { get { return (Vector2)transform.position + Vector2.up * .05f; } }

        void GroundCheck()
        {
            wasGround = Grounded; Grounded = false; Vector2 pv = Vector2.zero;
            if (rb.velocity.y - platVel.y < 1f)
            {
                int n = Physics2D.BoxCastNonAlloc((Vector2)transform.position + Vector2.up * .35f, new Vector2(.5f, .3f), 0, Vector2.down, rh, .28f, Lay.GroundMask);
                for (int i = 0; i < n; i++)
                {
                    if (rh[i].collider.isTrigger || rh[i].normal.y < .6f || Physics2D.GetIgnoreCollision(rh[i].collider, col)) continue;
                    bool oneWay = rh[i].collider.usedByEffector;
                    if (oneWay && dropT > 0) { StartCoroutine(Drop(rh[i].collider)); continue; }
                    if (oneWay && rh[i].point.y > transform.position.y + .12f) continue;
                    Grounded = true; var mp = rh[i].collider.GetComponentInParent<MovingPlatform>(); if (mp) pv = mp.Velocity;
                    var cr = rh[i].collider.GetComponentInParent<Crumble>(); if (cr) cr.Step();
                    if (!mp && !cr && !oneWay) safeT += Time.fixedDeltaTime;
                }
            }
            platVel = pv;
            if (Grounded)
            {
                coy = coyote; usedDouble = false; airDash = false;
                if (!wasGround) { if (peakFall < -7) { squash = .72f; AudioHub.Play("land", .6f); Vfx.Dust(Feet, 8); if (peakFall < -17) CameraRig.Shake(.18f); } peakFall = 0; }
                if (safeT > .25f && hurtT <= 0) { safeT = 0; LastSafe = transform.position; }
            }
            else safeT = 0;
        }
        IEnumerator Drop(Collider2D c) { Physics2D.IgnoreCollision(col, c, true); yield return new WaitForSeconds(.35f); if (c) Physics2D.IgnoreCollision(col, c, false); }

        void StartDash()
        {
            float x = GameInput.X; if (x != 0) Facing = x > 0 ? 1 : -1;
            dashT = dashTime; dashCd = dashCooldown; if (!Grounded) airDash = true; inv = Mathf.Max(inv, dashTime + .08f); atkT = 0; Blocking = false; parryT = 0; anim.Play("dash", true);
            AudioHub.Play("dash", .8f); Vfx.Dust(Feet, 6, Facing > 0 ? 180 : 0, 40); Vfx.Flash(Center, Vfx.Gold, 3.5f, .3f); CameraRig.Shake(.08f);
        }
        public Vector2 Center { get { return (Vector2)transform.position + Vector2.up * .8f; } }

        void Attack()
        {
            parryT = 0; blockHitT = 0; combo = comboWin > 0 && combo == 1 ? 2 : 1; comboWin = .75f; atkT = .5f; atkHit = false; float x = GameInput.X; if (x != 0) Facing = x > 0 ? 1 : -1;
            anim.Play("attack" + combo, true); AudioHub.Play("slash" + combo, .8f);
            if (Grounded) rb.velocity = new Vector2(Facing * 4.5f, rb.velocity.y);
        }
        void SwordHit()
        {
            Vector2 c = Center + new Vector2(Facing * 1.35f, .1f); bool any = false;
            int n = Physics2D.OverlapBoxNonAlloc(c, new Vector2(2.7f, 1.9f), 0, buf2, Lay.EnemyMask);
            Vfx.Flash(c, Vfx.Gold * .8f, 3, .15f);
            for (int i = 0; i < n; i++)
            {
                var h = buf2[i].GetComponentInParent<IHittable>(); if (h == null) continue;
                if (h.Hit(new HitInfo(swordDamage, Center, combo == 2 ? 7 : 4.5f, false))) { any = true; Vfx.Impact(buf2[i].bounds.ClosestPoint(c), Vfx.Gold, Facing); }
            }
            if (any) { TimeFx.Stop(.055f); CameraRig.Shake(.16f); AudioHub.Play("hit", .8f); Energy = Mathf.Min(100, Energy + 12); if (!Grounded) rb.velocity = new Vector2(rb.velocity.x, Mathf.Max(rb.velocity.y, 3.5f)); }
        }
        void Shoot()
        {
            if (Energy < 20) { AudioHub.Play("ui_move", .8f); return; }
            Energy -= 20; Projectile.Light(Center + new Vector2(Facing * .7f, .05f), new Vector2(Facing, 0), lightDamage);
            AudioHub.Play("shoot", .8f); LightBoost = .5f; rb.velocity -= new Vector2(Facing * 1.5f, 0); Vfx.Sparks(Center + new Vector2(Facing * .8f, 0), Vfx.Gold, 6, Facing > 0 ? 0 : 180, 40);
        }

        void Animate(float dt)
        {
            squashV += (1 - squash) * 380 * dt; squashV *= Mathf.Exp(-16 * dt); squash += squashV * dt;
            gfx.localScale = new Vector3(Facing * (2 - squash), squash, 1);
            anim.Renderer.enabled = inv <= 0 || dashT > 0 || Mathf.Repeat(Time.time * 14, 1) < .6f;
            if (dashT > 0 || atkT > 0) return;
            if (hurtT > 0) { anim.Play("hit"); return; }
            if (parryT > 0) return;
            if (Blocking) { if (blockHitT > 0) anim.Play("blockhit"); else if (anim.Current != "block" || anim.Done) anim.Play("guard"); return; }
            if (!Grounded) { anim.Play(rb.velocity.y > 0 ? "jump" : "fall"); return; }
            if (Mathf.Abs(rb.velocity.x - platVel.x - wind.x) > .6f && Mathf.Abs(GameInput.X) > 0 && !locked)
            {
                anim.Play("run"); stepT -= dt; if (stepT <= 0) { stepT = .29f; AudioHub.Play("step", .5f, .2f); Vfx.Dust(Feet, 1, 90, 60); }
            }
            else anim.Play("idle");
        }

        // Q ditahan = tangkis. Beberapa saat pertama selepas ditekan = peluang parry.
        void Guard(float dt)
        {
            bool can = hurtT <= 0 && dashT <= 0 && breakT <= 0;
            if (GameInput.BlockDown && can)
            {
                // tekan bertubi-tubi tidak memberi parry percuma
                window = Time.time - lastPress > .4f ? parryWindow : 0; lastPress = Time.time; atkT = 0; parryT = 0; StartGuard();
            }
            else if (!Blocking && GameInput.BlockHeld && can && atkT <= 0 && parryT <= 0) { window = 0; StartGuard(); }
            if (!Blocking) return; blockT += dt; float x = GameInput.X; if (x != 0) Facing = x > 0 ? 1 : -1;
            if (!can || !GameInput.BlockHeld && blockT > parryWindow + .04f) Blocking = false;
        }
        void StartGuard() { Blocking = true; blockT = 0; blockHitT = 0; anim.Play("block", true); AudioHub.Play("guard", .7f); }
        bool InFront(HitInfo h) { float dx = h.from.x - transform.position.x; return Mathf.Abs(dx) < .5f || Mathf.Sign(dx) == Facing; }

        void Parry(HitInfo h)
        {
            Parries++; Blocking = false; parryT = .36f; safe = .5f; lastPress = -9; Energy = Mathf.Min(100, Energy + 20); LightBoost = .8f; anim.Play("parry", true); Vector2 p = Center + new Vector2(Facing * .9f, .2f);
            AudioHub.Play("parry", 1); TimeFx.Stop(.11f); TimeFx.Slow(.3f, .45f); CameraRig.Shake(.3f); Vfx.Flash(p, Vfx.Gold * 1.1f, 5, .22f); Vfx.Ring(p, Vfx.Gold * .7f, 4.4f, .4f); Vfx.Ring(p, Color.white * .6f, 1.8f, .2f); Vfx.Sparks(p, new Color(1, .9f, .6f), 26, Facing > 0 ? 30 : 150, 80); fx.Flash(Vfx.Gold, .35f);
            if (Hud.I) Hud.I.Pop("PARRY!", (Vector2)transform.position + Vector2.up * 2.6f, new Color(1, .86f, .5f), 54);
            if (h.shot) h.shot.Reflect(this); else if (h.attacker != null) h.attacker.Stun(stunTime, Center);
        }
        bool Block(HitInfo h)
        {
            float cost = h.body ? blockCost * .5f : blockCost; Vector2 p = Center + new Vector2(Facing * .75f, .2f);
            if (Energy < cost)
            {
                // tenaga habis: tangkisan pecah, separuh damage tetap kena
                Energy = 0; Blocking = false; breakT = .9f; AudioHub.Play("guardbreak", .9f); Vfx.Sparks(p, Vfx.Cyan, 20); if (Hud.I) Hud.I.Pop("GUARD BROKEN", (Vector2)transform.position + Vector2.up * 2.6f, new Color(1, .5f, .5f), 40); return false;
            }
            Blocks++; Energy -= cost; safe = .3f; blockHitT = .2f; barrierK = 1.6f; anim.Play("blockhit", true); AudioHub.Play("block", .9f); CameraRig.Shake(.14f); TimeFx.Stop(.04f); Vfx.Sparks(p, new Color(.75f, .92f, 1), 12, Facing > 0 ? 0 : 180, 70); Vfx.Ring(p, Vfx.Cyan * .8f, 1.8f, .25f);
            rb.velocity = new Vector2(-Facing * Mathf.Min(h.knock, 6) * .8f, rb.velocity.y); return true;
        }
        // Perisai cahaya di hadapan Lior: emas semasa peluang parry, biru selepas itu
        void Barrier(float dt)
        {
            if (!barrier) { var g = new GameObject("Barrier"); g.transform.SetParent(transform, false); barrier = g.AddComponent<SpriteRenderer>(); barrier.sprite = Refs.I.slash; barrier.sharedMaterial = Refs.I.addMat; barrier.sortingOrder = 24; }
            barrierK = Mathf.MoveTowards(barrierK, Blocking ? .7f : 0, dt * 7); barrier.enabled = barrierK > .01f; if (!barrier.enabled) return;
            bool gold = Blocking && blockT <= window; barrier.color = (gold ? Vfx.Gold * 1.5f : Vfx.Cyan * .75f) * barrierK; float s = .36f + barrierK * .03f; barrier.transform.localScale = new Vector3(Facing * s, s, 1); barrier.transform.localPosition = new Vector3(Facing * .12f, .95f, 0);
        }

        public bool Hit(HitInfo h)
        {
            if (Dead || inv > 0 || safe > 0 || locked) return false;
            if (h.blockable && Blocking && InFront(h))
            {
                if (blockT <= window && !h.body) { Parry(h); return true; }
                if (Block(h)) return true; h.damage = (h.damage + 1) / 2;
            }
            Blocking = false; parryT = 0;
            Hp = Mathf.Max(0, Hp - h.damage); inv = 1.1f; hurtT = .22f; atkT = 0; dashT = 0;
            float d = Center.x >= h.from.x ? 1 : -1; rb.velocity = new Vector2(d * Mathf.Max(h.knock, 5), 6.5f); Grounded = false; platVel = Vector2.zero;
            fx.Flash(new Color(1, .35f, .35f)); AudioHub.Play("hurt", .8f); CameraRig.Shake(.35f); TimeFx.Stop(.08f); Vfx.Sparks(Center, Vfx.Red, 12); if (Hud.I) Hud.I.DamageFlash();
            if (Hp <= 0) StartCoroutine(Die());
            return true;
        }
        public void Kill(Vector2 from) { if (Dead || locked) return; inv = safe = 0; Hit(new HitInfo(9999, from, 0, false)); }

        // Jatuh ke lubang: kurangkan darah dan kembali ke tempat selamat terakhir
        public void FallBack(int dmg)
        {
            if (Dead || locked) return; Vector2 p = LastSafe; inv = safe = 0; Hit(new HitInfo(dmg, transform.position, 0, false));
            if (!Dead) StartCoroutine(BackTo(p));
        }
        IEnumerator BackTo(Vector2 p)
        {
            locked = true; yield return ScreenFade.Out(.18f); Teleport(p); yield return new WaitForSeconds(.08f); locked = false; yield return ScreenFade.In(.25f);
        }
        void Teleport(Vector2 p) { rb.velocity = Vector2.zero; platVel = Vector2.zero; transform.position = p; rb.position = p; hurtT = 0; peakFall = 0; if (CameraRig.I) CameraRig.I.Snap(p); }

        IEnumerator Die()
        {
            Dead = true; Blocking = false; barrierK = 0; if (barrier) barrier.enabled = false; anim.Renderer.enabled = true; anim.Play("death", true); AudioHub.Play("death", .9f); Save.Deaths++; TimeFx.Slow(.7f, .35f); Vfx.Shade(Center, 20, .8f);
            yield return new WaitForSeconds(.9f);
            for (float t = 0; t < 1; t += Time.deltaTime * 1.4f) { fx.dissolve = t; yield return null; }
            yield return ScreenFade.Out(.4f);
            Teleport(checkpoint); fx.dissolve = 0; Hp = maxHp; Energy = 100; Dead = false; inv = 1.2f; hurtT = 0; anim.Play("idle", true);
            LevelManager.RaiseRespawn(); yield return new WaitForSeconds(.15f); yield return ScreenFade.In(.5f);
            Vfx.LightBurst(Center, 5);
        }
        public void Heal(int n) { Hp = Mathf.Min(maxHp, Hp + n); if (n >= 20) fx.Flash(new Color(.4f, 1, .6f), .6f); }
        public void AddEnergy(float e) { Energy = Mathf.Min(100, Energy + e); }
        void OnDestroy() { if (I == this) I = null; }
    }
}
