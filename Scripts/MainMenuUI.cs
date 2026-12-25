using System.Collections;
using System.Collections.Generic;
using System.Text;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace Echoes
{

    // Menu utama
    public class MainMenuUI : MonoBehaviour
    {
        public Button cont, first, level2; public GameObject main, chapters, settings, controls; public Button chFirst, setFirst, conFirst; public RectTransform logo; public Transform cam; public CanvasGroup all; bool busy; float t;
        void Start() { Time.timeScale = 1; Cursor.visible = true; cont.interactable = Save.HasGame; level2.interactable = Save.Level2Open; AudioHub.Music("menu"); AudioHub.Ambience(false); Show(main, Save.HasGame ? cont : first); StartCoroutine(ScreenFade.In(1.4f)); }
        void Update() { t += Time.deltaTime; if (cam) cam.position += Vector3.right * Time.deltaTime * .7f; logo.anchoredPosition = new Vector2(logo.anchoredPosition.x, -40 + Mathf.Sin(t * .9f) * 6); all.alpha = Mathf.Clamp01((t - .5f) * .9f); if (GameInput.PauseDown && !main.activeSelf) Back(); }
        void Show(GameObject o, Button b) { foreach (var x in new[] { main, chapters, settings, controls }) x.SetActive(x == o); logo.gameObject.SetActive(o == main); if (EventSystem.current) EventSystem.current.SetSelectedGameObject(b.gameObject); }
        public void Continue() { Go(Save.Scene); }
        public void NewGame() { Save.NewGame(Scenes.Level1); Go(Application.CanStreamedLevelBeLoaded(Scenes.Opening) ? Scenes.Opening : Scenes.Level1); }
        public void Chapters() { Show(chapters, chFirst); }
        public void PlayLevel1() { NewGame(); }
        public void PlayLevel2() { Save.NewGame(Scenes.Level2); Save.Dash = true; Go(Scenes.Level2); }
        public void Settings() { Show(settings, setFirst); }
        public void Controls() { Show(controls, conFirst); }
        public void Back() { Show(main, first); }
        public void Quit() { Application.Quit(); }
        void Go(string s) { if (busy) return; busy = true; StartCoroutine(Run(s)); }
        IEnumerator Run(string s) { yield return ScreenFade.Out(.9f); SceneManager.LoadScene(s); }
    }
}
