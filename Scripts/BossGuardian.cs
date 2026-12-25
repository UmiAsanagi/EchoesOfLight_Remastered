using System.Collections;
using UnityEngine;

namespace Echoes
{

    // Bos 1: Shadow Guardian (Forest of Memories)
    public class BossGuardian : Boss
    {
        bool shield;
        protected override bool Blocks(HitInfo h) { return shield && Mathf.Sign(h.from.x - transform.position.x) == dir; }
        protected override IEnumerator Brain()
        {
            int last = -1; yield return new WaitForSeconds(resumed ? .25f : .6f);
            while (true)
            {
                bool rage = Hp01 < .5f; FacePlayer(); float d = Mathf.Abs(Player.I.transform.position.x - transform.position.x);
                float w = 0; while (d > 4.2f && w < (rage ? .7f : 1.3f)) { FacePlayer(); anim.speed = rage ? 1.4f : 1; anim.Play("walk"); VX(dir * (rage ? 4.6f : 3f)); w += Time.deltaTime; d = Mathf.Abs(Player.I.transform.position.x - transform.position.x); yield return null; }
                VX(0); int a = Random.Range(0, 4); if (a == last) a = (a + 1) % 4; last = a; if (d > 7 && a == 1) a = 2;
                if (a == 0) yield return Slam(rage); else if (a == 1) yield return Sweep(rage); else if (a == 2) yield return Charge(rage); else yield return rage ? Summon() : Slam(false);
                anim.speed = 1; anim.Play("idle"); yield return new WaitForSeconds(rage ? .55f : .95f);
            }
        }
        IEnumerator Slam(bool rage)
        {
            int n = rage ? 2 : 1; for (int i = 0; i < n; i++)
            {
                FacePlayer(); Telegraph(4); anim.speed = .55f; anim.Play("attack", true); yield return WaitFrame(2); float dx = Mathf.Clamp(Player.I.transform.position.x - transform.position.x, -7, 7); rb.velocity = new Vector2(dx * 1.1f, 13); yield return new WaitForSeconds(.1f);
                anim.speed = 0; float t = 0; while (t < 1.2f && !(rb.velocity.y <= 0.01f && Physics2D.Raycast(transform.position + Vector3.up * .2f, Vector2.down, .5f, Lay.GroundMask))) { t += Time.deltaTime; yield return null; }
                anim.speed = 1.3f; VX(0); AudioHub.Play("slam"); CameraRig.Shake(.55f); Vfx.Dust(transform.position, 20, 90, 90); Strike(1.6f, 4.4f, 3.4f, 22); if (!Interrupted) { Shockwave.Spawn(transform.position, 1, 9, 15); Shockwave.Spawn(transform.position, -1, 9, 15); } yield return WaitDone(1.2f);
            }
            yield return new WaitForSeconds(.35f);
        }
        IEnumerator Sweep(bool rage)
        {
            FacePlayer(); Telegraph(); anim.speed = rage ? 1 : .8f; anim.Play("attack2", true); yield return WaitFrame(2); AudioHub.Play("slash1"); VX(dir * 6); bool h = false;
            while (anim.Frame <= 4) { if (!h) h = Strike(1.8f, 4, 3, 16); yield return null; } VX(0); yield return WaitFrame(8); FacePlayer(); VX(dir * 7); AudioHub.Play("slash2"); h = false; while (anim.Frame <= 9 && !anim.Done) { if (!h) h = Strike(1.8f, 4.4f, 3, 16); yield return null; } VX(0); yield return WaitDone(1);
        }
        IEnumerator Charge(bool rage)
        {
            FacePlayer(); Telegraph(); shield = true; anim.speed = 1; anim.Play("block", true); yield return new WaitForSeconds(rage ? .45f : .65f); AudioHub.Play("dash"); anim.speed = 2.2f; anim.Play("walk"); float t = 0; bool h = false;
            while (t < 1.1f) { t += Time.deltaTime; VX(dir * (rage ? 15 : 12)); if (Random.value < .5f) Vfx.Dust(transform.position, 1); if (!h) h = Strike(1, 2, 3, 20); if (Physics2D.Raycast((Vector2)transform.position + Vector2.up * 1.5f, Vector2.right * dir, 1.5f, Lay.GroundMask)) { CameraRig.Shake(.5f); AudioHub.Play("slam", .7f); VX(-dir * 4); break; } yield return null; }
            shield = false; VX(0); anim.speed = 1; anim.Play("hit", true); yield return new WaitForSeconds(.85f);
        }
        IEnumerator Summon()
        {
            anim.speed = 1; anim.Play("block", true); AudioHub.Play("roar", .6f); Vfx.Shade((Vector2)transform.position + Vector2.up, 20, 2); yield return new WaitForSeconds(.5f); int have = 0; foreach (var e in FindObjectsOfType<Enemy>()) if (e.saveId == "summon") have++;
            for (int i = have; i < 2; i++) { Vector3 p = transform.position + new Vector3(i == 0 ? -3 : 3, .4f, 0); if (Physics2D.OverlapCircle(p + Vector3.up * .5f, .4f, Lay.GroundMask)) p = transform.position; var g = Instantiate(Refs.I.dimling, p, Quaternion.identity); g.GetComponent<Enemy>().saveId = "summon"; g.GetComponent<Enemy>().sight = 30; Vfx.Shade(p, 12, .6f); }
            yield return new WaitForSeconds(.4f);
        }
        protected override void OnInterrupt() { shield = false; }
        public override void ResetBoss() { shield = false; base.ResetBoss(); }
    }
}
