using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace Echoes
{

    // Pedupa yang dinyalakan dengan cahaya lantern
    public class Brazier : MonoBehaviour, IHittable
    {
        public int order; public PuzzleGate gate; public GameObject flame; public LightGlow glow; public bool Lit { get; private set; }
        void Start() { Apply(); }
        void Apply() { flame.SetActive(Lit); glow.intensity = Lit ? 1 : 0; }
        public bool Hit(HitInfo h) { if (Lit || !h.light) { return false; } Lit = true; Apply(); AudioHub.Play("brazier"); Vfx.LightBurst((Vector2)transform.position + Vector2.up * 1.3f, 4); if (gate) gate.OnLit(this); return true; }
        public void Out() { if (!Lit) return; Lit = false; Apply(); Vfx.Shade((Vector2)transform.position + Vector2.up * 1.2f, 8, .3f); }
        public void ForceLit() { Lit = true; Apply(); }
    }
}
