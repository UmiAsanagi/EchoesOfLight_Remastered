using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace Echoes
{
    // Item yang boleh dikutip
    public class Pickup : MonoBehaviour
    {
        public PickupKind kind; public string id = ""; Vector3 home; bool taken; float seed;
        void Start() { home = transform.position; seed = UnityEngine.Random.value * 6; if (id != "" && Save.Has(id)) Destroy(gameObject); }
        void Update()
        {
            if (taken) return; Vector3 p = home + Vector3.up * Mathf.Sin(Time.time * 2 + seed) * .14f;
            if (Player.I && kind == PickupKind.Echo) { Vector3 d = (Vector3)Player.I.Center - transform.position; if (d.magnitude < 2.4f) home += d.normalized * Time.deltaTime * (9 - d.magnitude * 2.5f); }
            transform.position = p; if (UnityEngine.Random.value < Time.deltaTime * 3) Vfx.Embers(p, C, 1, .3f);
        }
        Color C { get { return kind == PickupKind.Echo ? Vfx.Cyan : kind == PickupKind.Health ? new Color(.3f, 1, .55f) : kind == PickupKind.Dash ? Vfx.Gold : new Color(.55f, .45f, 1f); } }
        void OnTriggerStay2D(Collider2D o)
        {
            if (taken || o.gameObject.layer != Lay.Player || Player.I.Dead) return;
            if (kind == PickupKind.Health && Player.I.Hp >= Player.I.maxHp) return;
            taken = true; if (id != "") Save.Set(id); Vfx.Ring(transform.position, C, 2.6f); Vfx.Embers(transform.position, C, 16, .3f); Vfx.Flash(transform.position, C * 1.5f, 4, .5f);
            if (kind == PickupKind.Echo) { AudioHub.Play("echo", .7f, .1f); Player.I.AddEnergy(15); LevelManager.I.AddEcho(); }
            if (kind == PickupKind.Health) { AudioHub.Play("heal"); Player.I.Heal(50); }
            if (kind == PickupKind.DoubleJump) { Save.DoubleJump = true; Big("DOUBLE JUMP", "Press [SPACE] again in the air to rise once more."); }
            if (kind == PickupKind.Dash) { Save.Dash = true; Big("LANTERN DASH", "Press [SHIFT] to rush forward. You cannot be hurt while dashing."); }
            Destroy(gameObject);
        }
        void Big(string a, string b) { AudioHub.Play("power"); Vfx.LightBurst(transform.position, 9); CameraRig.Shake(.3f); TimeFx.Slow(.8f, .3f); if (Hud.I) Hud.I.Unlock(a, b, GetComponentInChildren<SpriteRenderer>().sprite); }
    }
}
