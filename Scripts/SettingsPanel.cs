using System.Collections;
using System.Collections.Generic;
using System.Text;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace Echoes
{

    // Tetapan bunyi dan gegaran yang dikongsi menu utama dan menu jeda
    public class SettingsPanel : MonoBehaviour
    {
        public Slider music, sfx; public Text musicT, sfxT, shakeT, fullT;
        void OnEnable() { music.onValueChanged.RemoveAllListeners(); sfx.onValueChanged.RemoveAllListeners(); music.value = AudioHub.MusicVol; sfx.value = AudioHub.SfxVol; music.onValueChanged.AddListener(v => { AudioHub.MusicVol = v; Show(); }); sfx.onValueChanged.AddListener(v => { AudioHub.SfxVol = v; AudioHub.Play("ui_move", 1, 0); Show(); }); Show(); }
        void Show() { musicT.text = Mathf.RoundToInt(music.value * 100) + "%"; sfxT.text = Mathf.RoundToInt(sfx.value * 100) + "%"; shakeT.text = "Screen Shake: " + (CameraRig.ShakeOn ? "On" : "Off"); fullT.text = "Fullscreen: " + (Screen.fullScreen ? "On" : "Off"); }
        public void ToggleShake() { CameraRig.ShakeOn = !CameraRig.ShakeOn; Show(); }
        public void ToggleFull() { bool f = !Screen.fullScreen; Screen.fullScreen = f; Show(); fullT.text = "Fullscreen: " + (f ? "On" : "Off"); }
    }
}
