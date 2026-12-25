using System.Collections;
using System.Collections.Generic;
using System.Text;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace Echoes
{

    // Menu jeda
    public class PauseUI : MonoBehaviour
    {
        public CanvasGroup g; public GameObject main, settings, controls; public Button first, setFirst, conFirst; bool open;
        void Awake() { g.alpha = 0; g.interactable = g.blocksRaycasts = false; }
        void Update() { if (GameInput.PauseDown && !Player_Locked) { if (open && !main.activeSelf) Back(); else Toggle(); } g.alpha = Mathf.MoveTowards(g.alpha, open ? 1 : 0, Time.unscaledDeltaTime * 7); }
        bool Player_Locked { get { return !Player.I || Player.I.Dead && !open; } }
        public void Toggle() { open = !open; TimeFx.paused = open; g.interactable = g.blocksRaycasts = open; Show(main, first); AudioListener.pause = false; }
        void Show(GameObject o, Button b) { main.SetActive(o == main); settings.SetActive(o == settings); controls.SetActive(o == controls); if (EventSystem.current) EventSystem.current.SetSelectedGameObject(open ? b.gameObject : null); }
        public void Settings() { Show(settings, setFirst); }
        public void Controls() { Show(controls, conFirst); }
        public void Back() { Show(main, first); }
        public void Restart() { TimeFx.paused = false; LevelManager.Load(SceneManager.GetActiveScene().name); }
        public void Menu() { TimeFx.paused = false; LevelManager.Load(Scenes.Menu); }
    }
}
