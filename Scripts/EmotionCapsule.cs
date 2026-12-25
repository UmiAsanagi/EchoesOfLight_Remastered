using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace Echoes
{

    // Kapsul Emosi di penghujung Village of Silence
    public class EmotionCapsule : MonoBehaviour
    {
        public Sprite on; public SpriteRenderer sr; public LightGlow glow; public bool ready; bool used;
        void Start() { glow.intensity = 0; }
        void OnTriggerStay2D(Collider2D o) { if (!ready || used || o.gameObject.layer != Lay.Player) return; used = true; StartCoroutine(Finale()); }
        IEnumerator Finale()
        {
            Player.I.locked = true; Hud.I.cinematic = true; AudioHub.Music("ending"); CameraRig.I.Focus(transform, 12); CameraRig.I.Zoom(.8f); sr.sprite = on; AudioHub.Play("power"); Vector2 c = (Vector2)transform.position + Vector2.up * 2.5f;
            var l = EchoLighting.I; l.satTarget = 1.25f;
            for (int i = 0; i < 5; i++) { Vfx.LightBurst(c, 6 + i * 5); CameraRig.Shake(.25f); glow.intensity = 1 + i * .7f; yield return new WaitForSeconds(.7f); }
            for (float t = 0; t < 1; t += Time.deltaTime / 2.2f) { l.whiteOut = t * t; l.ambientMul = 1 + t * 1.5f; yield return null; }
            Save.Set("GAME_DONE"); if (Application.CanStreamedLevelBeLoaded(Scenes.Ending)) LevelManager.Cut(Scenes.Ending); else Hud.I.Ending();
        }
    }
}
