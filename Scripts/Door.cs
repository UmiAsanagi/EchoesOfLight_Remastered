using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace Echoes
{
    public class Door : MonoBehaviour
    {
        public float height = 4.1f; public bool startOpen; Vector3 home; float k, kT; bool init;
        void Awake() { Init(); }
        void Init() { if (init) return; init = true; home = transform.position; if (startOpen) { k = kT = 1; } Apply(); }
        void Apply() { transform.position = home + Vector3.up * height * k; GetComponent<Collider2D>().enabled = k < .85f; GetComponentInChildren<SpriteRenderer>().enabled = k < .98f; }
        public void Open(bool instant) { Init(); kT = 1; if (instant) { k = 1; Apply(); } else { AudioHub.Play("door"); CameraRig.Shake(.25f); } }
        public void Close() { Init(); if (kT > 0) { kT = 0; AudioHub.Play("door"); } }
        void Update() { if (k == kT) return; k = Mathf.MoveTowards(k, kT, Time.deltaTime * (kT > k ? .8f : 3.2f)); Apply(); if (kT == 0 && k == 0) { CameraRig.Shake(.3f); Vfx.Dust(home, 12); } }
    }
}
