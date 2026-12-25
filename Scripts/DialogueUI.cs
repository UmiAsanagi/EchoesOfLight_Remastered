using System.Collections;
using System.Collections.Generic;
using System.Text;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace Echoes
{

    // Kotak dialog dengan kesan menaip; tidak menghentikan permainan
    public class DialogueUI : MonoBehaviour
    {
        static DialogueUI I; public CanvasGroup g; public Text who, text; public Image face; public RectTransform box; public Sprite[] faces; public GameObject next;
        Queue<Line> q = new Queue<Line>(); Coroutine run; bool hurry; public static bool Busy { get { return I && I.run != null; } }
        void Awake() { I = this; g.alpha = 0; }
        public static void Say(Line[] l) { if (!I || l == null) return; I.q.Clear(); I.hurry = I.run != null; foreach (var x in l) I.q.Enqueue(x); if (I.run == null) I.run = I.StartCoroutine(I.Run()); }
        IEnumerator Run()
        {
            while (q.Count > 0)
            {
                hurry = false; var l = q.Dequeue(); who.text = l.who; text.text = ""; face.sprite = null; foreach (var f in faces) if (f && f.name == "face_" + l.face) face.sprite = f; face.enabled = face.sprite; next.SetActive(false);
                while (g.alpha < 1) { g.alpha += Time.deltaTime * 6; box.anchoredPosition = new Vector2(0, Mathf.Lerp(-90, -146, g.alpha)); yield return null; }
                float t = 0; int n = 0; bool skip = false; yield return null;
                while (n < l.text.Length && !hurry) { if (GameInput.SubmitDown) skip = true; t += Time.deltaTime * 46; int m = skip ? l.text.Length : Mathf.Min(l.text.Length, (int)t); if (m > n) { if (!skip && m % 3 == 0) AudioHub.Play("type", .5f, .12f); n = m; text.text = l.text.Substring(0, n) + "<color=#00000000>" + l.text.Substring(n) + "</color>"; } yield return null; }
                next.SetActive(true); float hold = 1.5f + l.text.Length * .032f; yield return null; while (hold > 0 && !GameInput.SubmitDown && !hurry) { hold -= Time.deltaTime; yield return null; } AudioHub.Play("ui_move", .5f);
            }
            while (g.alpha > 0) { g.alpha -= Time.deltaTime * 5; yield return null; } run = null; if (q.Count > 0) run = StartCoroutine(Run());
        }
        void OnDestroy() { if (I == this) I = null; }
    }
}
