using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace Echoes
{

    // NPC yang kehilangan emosi; cahaya lantern memulihkan mereka secara automatik
    public class Npc : MonoBehaviour
    {
        public string id; public bool needsLight = true; public Line[] before, after; public GameObject reward; public SpriteFx fx; public SpriteAnim anim; public LightGlow glow; public Transform gfx;
        bool restored, spoke; float k; LineRenderer ring; float idleT;
        void Start()
        {
            restored = !needsLight || Save.Has(id); fx.gray = restored ? 0 : 1; anim.speed = restored ? 1 : .25f; glow.intensity = restored ? .7f : 0; spoke = needsLight && restored; if (reward) reward.SetActive(restored);
            var g = new GameObject("Ring"); g.transform.SetParent(transform, false); g.transform.localPosition = Vector3.up * 2.35f; ring = g.AddComponent<LineRenderer>(); ring.useWorldSpace = false; ring.widthMultiplier = .07f; ring.sharedMaterial = Refs.I.addMat; ring.startColor = ring.endColor = Vfx.Gold; ring.positionCount = 0; ring.sortingOrder = 50;
        }
        void Update()
        {
            var p = Player.I; if (!p) return; float d = Vector2.Distance(p.transform.position, transform.position); bool near = d < 2.3f && !p.Dead;
            if (d < 7 && restored) gfx.localScale = new Vector3(p.transform.position.x > transform.position.x ? 1 : -1, 1, 1);
            if (restored) { if (near && !spoke) { spoke = true; if (needsLight == false && id != "") { } DialogueUI.Say(after); } return; }
            if (near && k == 0 && before != null && before.Length > 0 && !said) { said = true; DialogueUI.Say(before); }
            k = Mathf.Clamp01(k + (near ? Time.deltaTime / 1.7f : -Time.deltaTime * .12f)); fx.gray = 1 - k * .8f; int n = (int)(k * 32); ring.positionCount = n;
            for (int i = 0; i < n; i++) { float a = Mathf.PI * .5f - i / 31f * Mathf.PI * 2; ring.SetPosition(i, new Vector3(Mathf.Cos(a), Mathf.Sin(a)) * .32f); }
            if (near) { p.LightBoost = .5f; if (UnityEngine.Random.value < Time.deltaTime * 25) { Vector2 q = Vector2.Lerp(p.Center, (Vector2)transform.position + Vector2.up, UnityEngine.Random.value); Vfx.Embers(q, Vfx.Gold, 1, .2f); } }
            if (k >= 1) StartCoroutine(Restore());
        }
        bool said;
        IEnumerator Restore()
        {
            restored = true; spoke = true; ring.positionCount = 0; fx.gray = 0; anim.speed = 1; glow.intensity = .7f; fx.Flash(new Color(1, .85f, .5f)); Save.Set(id); AudioHub.Play("restore"); Vfx.LightBurst((Vector2)transform.position + Vector2.up, 8); LevelManager.I.AddSoul(); if (Hud.I) Hud.I.Toast("A heart remembers. Colour returns to the world."); CameraRig.Shake(.15f);
            yield return new WaitForSeconds(.5f); if (reward) reward.SetActive(true); DialogueUI.Say(after);
        }
    }
}
