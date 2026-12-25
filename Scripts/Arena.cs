using System.Collections;
using UnityEngine;

namespace Echoes
{

    // Arena bos: tutup pintu, kunci kamera, mula pertarungan
    public class Arena : MonoBehaviour
    {
        public Rect area; public Boss boss; public Door[] doors; public GameObject[] rewards; public EmotionCapsule capsule; public string musicAfter = "forest"; bool on, done;
        void Awake() { foreach (var r in rewards) if (r) r.SetActive(false); }
        void OnEnable() { LevelManager.OnRespawn += Reset_; }
        void OnDisable() { LevelManager.OnRespawn -= Reset_; }
        void OnTriggerEnter2D(Collider2D o) { if (on || done || o.gameObject.layer != Lay.Player || Player.I.Dead) return; on = true; foreach (var d in doors) d.Close(); CameraRig.I.Lock(area); AudioHub.Music("boss"); StartCoroutine(boss.Begin()); }
        void Reset_() { if (!on || done) return; StopAllCoroutines(); on = false; boss.ResetBoss(); foreach (var d in doors) d.Open(false); CameraRig.I.Unlock(); AudioHub.Music(LevelManager.I.music); }
        public void Cleared(bool instant) { done = true; foreach (var d in doors) d.Open(instant); CameraRig.I.Unlock(); if (!instant) AudioHub.Music(musicAfter); foreach (var r in rewards) if (r) r.SetActive(true); if (capsule) capsule.ready = true; }
    }
}
