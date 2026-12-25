using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace Echoes
{
    // Pintu teka-teki: buka apabila semua pedupa menyala mengikut susunan
    public class PuzzleGate : MonoBehaviour
    {
        public string id; public Brazier[] braziers; public bool ordered; public Door door; int next = 1;
        void Awake() { foreach (var b in braziers) if (b) b.gate = this; }
        IEnumerator Start() { yield return null; if (Save.Has(id)) { foreach (var b in braziers) b.ForceLit(); door.Open(true); } }
        public void OnLit(Brazier b)
        {
            if (ordered) { if (b.order != next) { StartCoroutine(Fail()); return; } next++; }
            foreach (var x in braziers) if (!x.Lit) return;
            Save.Set(id); StartCoroutine(Win());
        }
        IEnumerator Fail() { yield return new WaitForSeconds(.35f); foreach (var x in braziers) x.Out(); next = 1; AudioHub.Play("warn"); CameraRig.Shake(.2f); if (Hud.I) Hud.I.Toast("The flames reject this order..."); }
        IEnumerator Win() { yield return new WaitForSeconds(.4f); if (Vector2.Distance(door.transform.position, Player.I.transform.position) > 6) CameraRig.I.Focus(door.transform, 1.5f); yield return new WaitForSeconds(.4f); door.Open(false); AudioHub.Play("restore", .7f); }
    }
}
