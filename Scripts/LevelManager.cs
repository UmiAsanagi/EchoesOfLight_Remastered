using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace Echoes
{

    // Mengurus keadaan level: warna dunia, musik, checkpoint dan perpindahan scene
    public class LevelManager : MonoBehaviour
    {
        public static LevelManager I;
        public static event Action OnRespawn;
        public string levelId = "L1", title = "", subtitle = "", music = "forest", nextScene = "";
        public float minSat = .35f, maxSat = 1.12f; public bool windAmbience;
        public int totalEchoes, totalSouls;
        public int Echoes { get; private set; }
        public int Souls { get; private set; }
        void Awake() { I = this; TimeFx.Ensure(); }
        void Start()
        {
            Echoes = Save.Count(levelId + "_echo"); Souls = Save.Count(levelId + "_soul");
            var l = EchoLighting.I; if (l) { l.satTarget = Sat; l.saturation = Sat; }
            AudioHub.Music(music); AudioHub.Ambience(windAmbience); if (Hud.I) { Hud.I.SetEchoes(Echoes, totalEchoes, false); Vector2 p; if (!Save.TryCheckpoint(gameObject.scene.name, out p)) Hud.I.Title(title, subtitle); }
            StartCoroutine(ScreenFade.In(1f));
        }
        float Sat { get { return Mathf.Lerp(minSat, maxSat, (float)(Echoes + Souls * 2) / Mathf.Max(1, totalEchoes + totalSouls * 2)); } }
        void Update() { acc += Time.deltaTime; if (acc > 2) { Save.PlayTime += acc; acc = 0; } }
        float acc;
        public void AddEcho() { Echoes++; Refresh(); if (Hud.I) Hud.I.SetEchoes(Echoes, totalEchoes, true); }
        public void AddSoul() { Souls++; Refresh(); }
        void Refresh() { if (EchoLighting.I) EchoLighting.I.satTarget = Sat; }
        public static void RaiseRespawn() { if (OnRespawn != null) OnRespawn(); }
        public static void Load(string scene) { if (I && !I.loading) { I.loading = true; I.StartCoroutine(I.Go(scene)); } else if (!I) SceneManager.LoadScene(scene); }
        // Tukar scene terus tanpa tirai hitam (skrin sudah putih)
        public static void Cut(string scene) { OnRespawn = null; SceneManager.LoadScene(scene); }
        bool loading;
        IEnumerator Go(string s) { TimeFx.paused = false; if (Player.I) Player.I.locked = true; yield return ScreenFade.Out(.7f); OnRespawn = null; SceneManager.LoadScene(s); }
        void OnDestroy() { if (I == this) I = null; }
    }
}
