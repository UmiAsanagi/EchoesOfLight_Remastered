using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace Echoes
{

    // Asas babak cerita: narasi, kamera, langit, lampu dan butang langkau
    public abstract class Cutscene : MonoBehaviour
    {
        public static Cutscene I;
        public Camera cam; public EchoLighting lights; public SpriteRenderer dusk, night, dawn, farWindows; public SpriteRenderer[] hills; public GameObject villageSky, forestSky, citySky, villageSet, forestSet, citySet, fireflies, ash;
        public CutLamp[] lamps; public CutActor[] people; public CutActor lior; public Transform lantern; public LightGlow lanternGlow;
        public Text narration, card, cardSub; public CanvasGroup narrG, cardG, blackG, barsG, hintG;
        protected float skyT, skyTo, skySpeed = .3f; protected Color ambTo; protected bool ending; bool rush;
        // 0 = senja, 1 = malam, 2 = subuh
        static readonly Color[] Amb = { new Color(1.02f, .88f, .92f), new Color(.36f, .4f, .58f), new Color(.96f, .88f, .82f) }, Hill = { Color.white, new Color(.62f, .66f, .85f), new Color(1.12f, 1.12f, 1.05f) };
        protected virtual void Awake() { I = this; narrG.alpha = cardG.alpha = hintG.alpha = 0; blackG.alpha = 1; narration.text = ""; foreach (var p in people) { p.y0 = p.t.position.y; p.seed = UnityEngine.Random.value * 6; } }
        void OnDestroy() { Time.timeScale = 1; if (I == this) I = null; }
        protected virtual void Start() { Cursor.visible = false; AudioListener.pause = false; ApplySky(); StartCoroutine(Play()); }
        protected abstract IEnumerator Play();
        protected abstract IEnumerator Finish(bool skipped);

        protected virtual void Update()
        {
            if (!ending)
            {
                if (GameInput.PauseDown) { Skip(); return; }
                if (GameInput.SubmitDown || !GameInput.bot && (Input.GetMouseButtonDown(0) || Input.GetKeyDown(KeyCode.Space))) rush = true;
            }
            Time.timeScale = (rush && !ending ? 6 : 1) * TimeFx.speed; float dt = Time.deltaTime;
            hintG.alpha = Mathf.MoveTowards(hintG.alpha, !ending && Time.timeSinceLevelLoad > 2 ? .75f : 0, Time.unscaledDeltaTime);
            if (skyT != skyTo) { skyT = Mathf.MoveTowards(skyT, skyTo, dt * skySpeed); ApplySky(); }
            foreach (var l in lamps) { l.k = Mathf.MoveTowards(l.k, l.to, dt * 3); ApplyLamp(l); }
            float lit = 0; foreach (var l in lamps) lit += l.k; farWindows.color = new Color(1, 1, 1, lamps.Length > 0 ? lit / lamps.Length : 0);
            foreach (var p in people)
            {
                p.fx.gray = Mathf.MoveTowards(p.fx.gray, p.grayTo, dt * 1.6f); p.anim.speed = 1 - p.fx.gray; if (p.glow) p.glow.intensity = (1 - p.fx.gray) * .5f * p.bright;
                var q = p.t.position; q.y = p.y0 + Mathf.Abs(Mathf.Sin(Time.time * 5.2f + p.seed)) * p.hop; p.t.position = q;
            }
        }
        void ApplySky()
        {
            int i = Mathf.Min((int)skyT, 1); float f = skyT - i; f = f * f * (3 - 2 * f);
            dusk.color = Color.white; night.color = new Color(1, 1, 1, i == 0 ? f : 1); dawn.color = new Color(.86f, .84f, .84f, i == 1 ? f : 0); lights.bloom = Mathf.Lerp(.7f, .4f, i == 1 ? f : 0);
            foreach (var h in hills) h.color = Color.Lerp(Hill[i], Hill[i + 1], f); if (villageSet.activeSelf) lights.ambient = Color.Lerp(Amb[i], Amb[i + 1], f);
        }
        protected void SetSky(float v) { skyT = skyTo = v; ApplySky(); }
        static void ApplyLamp(CutLamp l) { if (l.sr && l.on) l.sr.sprite = l.k > .4f ? l.on : l.off; if (l.overlay) l.overlay.color = new Color(1, 1, 1, l.k); if (l.glow) l.glow.intensity = l.k * l.power; }
        protected void SetLamps(float v) { foreach (var l in lamps) { l.k = l.to = v; ApplyLamp(l); } }
        protected void SetGray(float v) { foreach (var p in people) { p.grayTo = v; p.fx.gray = v; } }
        protected CutActor Who(string n) { foreach (var p in people) if (p.name == n) return p; return null; }
        protected void Face(CutActor p, float dir) { p.t.localScale = new Vector3(dir, 1, 1); }

        // Tukar set: 0 kampung, 1 hutan, 2 makam
        protected void Set(int n)
        {
            villageSky.SetActive(n == 0); villageSet.SetActive(n == 0); forestSky.SetActive(n == 1); forestSet.SetActive(n == 1); if (citySky) citySky.SetActive(n == 2); if (citySet) citySet.SetActive(n == 2); fireflies.SetActive(n != 2); if (ash) ash.SetActive(n == 2);
            if (n == 1) lights.ambient = new Color(.55f, .62f, .88f); else if (n == 2) lights.ambient = new Color(.72f, .56f, .68f); else ApplySky();
        }
        protected void Cam(float x, float y, float size) { cam.transform.position = new Vector3(x, y, -10); cam.orthographicSize = size; }
        protected IEnumerator Pan(float x, float y, float size, float d)
        {
            Vector3 a = cam.transform.position, b = new Vector3(x, y, -10); float s = cam.orthographicSize;
            for (float t = 0; t < 1; t += Time.deltaTime / d) { float k = t * t * (3 - 2 * t); cam.transform.position = Vector3.Lerp(a, b, k); cam.orthographicSize = Mathf.Lerp(s, size, k); yield return null; }
            Cam(x, y, size);
        }
        protected IEnumerator Fade(CanvasGroup g, float a, float d) { float s = g.alpha; for (float t = 0; t < 1; t += Time.deltaTime / d) { g.alpha = Mathf.Lerp(s, a, t); yield return null; } g.alpha = a; }
        protected IEnumerator Wait(float s) { for (; s > 0; s -= Time.deltaTime) yield return null; }

        // Satu ayat narasi bersama satu aksi; babak tamat apabila kedua-duanya selesai
        protected IEnumerator Beat(string text, IEnumerator action = null, float hold = 1.6f)
        {
            rush = false; bool busy = action != null; if (busy) StartCoroutine(Act(action, () => busy = false));
            narration.text = "<color=#00000000>" + text + "</color>"; float t = 0; int n = 0;
            while (n < text.Length)
            {
                narrG.alpha = Mathf.MoveTowards(narrG.alpha, 1, Time.deltaTime * 3); t += Time.deltaTime * 30; int m = Mathf.Min(text.Length, (int)t);
                if (m > n) { if (!rush && m / 3 != n / 3) AudioHub.Play("type", .22f, .1f); n = m; narration.text = text.Substring(0, n) + "<color=#00000000>" + text.Substring(n) + "</color>"; } yield return null;
            }
            narrG.alpha = 1; yield return Wait(hold + text.Length * .022f); while (busy) yield return null;
            yield return Fade(narrG, 0, .35f); rush = false;
        }
        static IEnumerator Act(IEnumerator a, Action done) { yield return a; done(); }
        protected IEnumerator Card(string a, string b, float hold) { rush = false; card.text = a; cardSub.text = b; yield return Fade(cardG, 1, 1.2f); yield return Wait(hold); yield return Fade(cardG, 0, .8f); rush = false; }
        protected void Run(IEnumerator e) { StartCoroutine(e); }

        public void Next() { rush = true; }
        public void Skip() { if (ending) return; ending = true; StopAllCoroutines(); foreach (var o in FindObjectsOfType<LightOrb>()) Destroy(o.gameObject); AudioHub.Play("ui_ok", .6f, 0); StartCoroutine(Finish(true)); }
    }
}
