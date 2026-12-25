using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace Echoes
{

    // Lampu jalan / checkpoint
    public class Checkpoint : MonoBehaviour
    {
        public Sprite off, on; public SpriteRenderer sr; public LightGlow glow; bool lit;
        void Start() { Vector2 p; if (Save.TryCheckpoint(gameObject.scene.name, out p) && Vector2.Distance(p, Spot) < 1.5f) Set(); else { sr.sprite = off; glow.intensity = 0; } }
        Vector2 Spot { get { return (Vector2)transform.position + Vector2.up * .05f; } }
        void Set() { lit = true; sr.sprite = on; }
        void Update() { glow.intensity = Mathf.MoveTowards(glow.intensity, lit ? 1 : 0, Time.deltaTime * 1.5f); if (lit && UnityEngine.Random.value < Time.deltaTime * 2) Vfx.Embers((Vector2)transform.position + Vector2.up * 2.7f, Vfx.Gold, 1, .3f); }
        void OnTriggerEnter2D(Collider2D o)
        {
            if (o.gameObject.layer != Lay.Player || Player.I.Dead) return; Player.I.SetCheckpoint(Spot); Save.SetCheckpoint(gameObject.scene.name, Spot);
            if (lit) return; Set(); Player.I.Heal(30); AudioHub.Play("checkpoint", .9f); Vfx.LightBurst((Vector2)transform.position + Vector2.up * 2.7f, 6); if (Hud.I) Hud.I.Toast("Lamp rekindled. Progress saved.");
        }
    }
}
