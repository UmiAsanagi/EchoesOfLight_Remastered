using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace Echoes
{

    // Arnab hutan: kelabu dan kaku sehingga cahaya datang
    public class Critter : MonoBehaviour
    {
        public SpriteFx fx; public SpriteAnim anim; public Transform gfx; bool awake; float t, vy; int dir = 1; Vector3 home;
        void Start() { home = transform.position; fx.gray = 1; }
        void Update()
        {
            if (!Player.I) return; if (!awake) { if (Vector2.Distance(Player.I.transform.position, transform.position) < 1.9f) { awake = true; Vfx.Embers(transform.position + Vector3.up * .4f, Vfx.Gold, 10, .3f); Vfx.Flash(transform.position, Vfx.Gold, 3, .5f); AudioHub.Play("echo", .3f); } return; }
            fx.gray = Mathf.MoveTowards(fx.gray, 0, Time.deltaTime * 2); t -= Time.deltaTime;
            if (transform.position.y <= home.y + .001f && vy <= 0) { anim.Play("idle"); vy = 0; if (t < 0) { t = UnityEngine.Random.Range(.4f, 1.6f); vy = 4.2f; dir = transform.position.x > home.x + 1.5f ? -1 : transform.position.x < home.x - 1.5f ? 1 : UnityEngine.Random.value < .5f ? -1 : 1; } }
            if (vy != 0) { anim.Play("hop"); vy -= 16 * Time.deltaTime; transform.position += new Vector3(dir * 1.7f, vy) * Time.deltaTime; if (transform.position.y < home.y) { transform.position = new Vector3(transform.position.x, home.y); vy = 0; } }
            gfx.localScale = new Vector3(dir, 1, 1);
        }
    }
}
