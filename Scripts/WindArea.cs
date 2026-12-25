using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace Echoes
{

    // Zon angin: menolak pemain, aktif dan reda berselang-seli
    public class WindArea : MonoBehaviour
    {
        public Vector2 force = new Vector2(-4.2f, 0); public float onTime = 4.5f, offTime = 3; public ParticleSystem fx; float t; bool on = true;
        void Start() { Set(true); }
        void Set(bool v) { on = v; t = 0; var e = fx.emission; e.enabled = v; }
        void Update() { t += Time.deltaTime; if (t > (on ? onTime : offTime)) Set(!on); }
        void OnTriggerStay2D(Collider2D o) { if (on && o.gameObject.layer == Lay.Player) Player.I.wind = force; }
    }
}
