using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace Echoes
{

    // Stalaktit yang jatuh apabila pemain berada di bawah
    public class FallingSpike : MonoBehaviour
    {
        public int damage = 20; public float detect = 9; public bool respawn = true; public bool auto; Vector3 home; int st; float t, v; SpriteRenderer sr;
        void Start() { home = transform.position; sr = GetComponentInChildren<SpriteRenderer>(); if (auto) st = 1; }
        void Update()
        {
            t += Time.deltaTime; var p = Player.I; if (!p) return;
            if (st == 0) { float dx = Mathf.Abs(p.Center.x - home.x), dy = home.y - p.Center.y; if (dx < 1.1f && dy > 0 && dy < detect) { st = 1; t = 0; AudioHub.Play("warn", .5f); Vfx.Dust(home, 5, 270, 40); } }
            else if (st == 1) { transform.position = home + (Vector3)UnityEngine.Random.insideUnitCircle * .06f; if (t > (auto ? .75f : .45f)) { st = 2; v = 0; } }
            else if (st == 2)
            {
                v += 42 * Time.deltaTime; transform.position += Vector3.down * v * Time.deltaTime; Vector2 tip = transform.position + Vector3.down * 1.1f;
                if (Physics2D.OverlapBox(tip + Vector2.up * .4f, new Vector2(.5f, 1), 0, Lay.PlayerMask)) { p.Hit(new HitInfo(damage, transform.position, 5, false)); Break(tip); }
                else { var h = Physics2D.OverlapCircle(tip, .1f, Lay.GroundMask); if (h && transform.position.y < home.y - 1.3f || t > 5) Break(tip); }
            }
            else if (st == 3 && t > 3) { if (!respawn) { Destroy(gameObject); return; } st = 0; transform.position = home; sr.enabled = true; }
        }
        void Break(Vector2 p) { st = 3; t = 0; sr.enabled = false; Vfx.Chips(p, new Color(.55f, .45f, .75f), 14); Vfx.Dust(p, 6); AudioHub.Play("spike", .6f); CameraRig.Shake(.12f); if (!respawn) Destroy(gameObject, .1f); }
    }
}
