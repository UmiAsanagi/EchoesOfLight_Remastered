using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace Echoes
{

    // Penutup: cahaya pulang kepada semua orang, kemudian statistik
    public class EndingCutscene : Cutscene
    {
        public Transform capsule; public Sprite skyLantern; public CanvasGroup panelG; public Text stats; public Button menu; float rate; readonly List<Transform> sky = new List<Transform>();
        protected override void Awake() { base.Awake(); panelG.alpha = 0; panelG.interactable = panelG.blocksRaycasts = false; }
        protected override void Start() { Set(2); SetLamps(0); SetGray(1); SetSky(1); lights.whiteOut = 1; blackG.alpha = 0; lights.saturation = lights.satTarget = 1; Cam(303, 3.05f, 5.2f); AudioHub.Music("ending"); AudioHub.Ambience(false); lior.t.position = new Vector3(300.6f, 0, 0); base.Start(); }
        protected override IEnumerator Play()
        {
            Run(ScreenFade.In(.1f)); Run(Unwhite()); yield return Beat("The tomb opened, and every stolen light flew free.", Fountain());
            yield return Fade(blackG, 1, .5f); Set(1); lights.saturation = lights.satTarget = .8f; Cam(206, 4.6f, 5.6f); Run(Fade(blackG, 0, .8f)); yield return Beat("They crossed the dark forest, looking for the hearts they had left behind.", Stream());
            yield return Fade(blackG, 1, .5f); Set(0); lights.saturation = lights.satTarget = .15f; Cam(24, 3.3f, 5.6f); Run(Fade(blackG, 0, 1)); yield return Beat("And one by one, they came home.", Home(), .6f);
            yield return Beat("People remembered their songs, their names, and each other.", Reunion());
            yield return Beat("For the first time in a hundred years, the sun came up.", Sunrise());
            yield return Beat("The dark was not beaten by a sword.\nIt ended because someone stopped to listen.", Gather());
            yield return Pan(cam.transform.position.x, 7.6f, 6, 4); Run(Fade(blackG, .74f, 1.5f)); yield return Card("The End", "and they lived, and felt, ever after", 2.6f); yield return Finish(false);
        }
        IEnumerator Unwhite() { for (float t = 1; t > 0; t -= Time.deltaTime / 1.8f) { lights.whiteOut = t * t; yield return null; } lights.whiteOut = 0; }
        IEnumerator Fountain()
        {
            Run(Pan(303, 4.1f, 6.6f, 6)); AudioHub.Play("power", .7f); Vector2 c = (Vector2)capsule.position + Vector2.up * 2.3f; Vfx.LightBurst(c, 12);
            for (int i = 0; i < 46; i++) { LightOrb.Fly(c, null, c + new Vector2(UnityEngine.Random.Range(-11f, 11f), UnityEngine.Random.Range(9f, 12f)), UnityEngine.Random.Range(1.8f, 3), UnityEngine.Random.Range(-3f, 3f), UnityEngine.Random.Range(.2f, .42f)); if (i % 6 == 0) { Vfx.Ring(c, Vfx.Gold, 6, .9f); AudioHub.Play("echo", .25f, .2f); } yield return Wait(.11f); }
        }
        IEnumerator Stream()
        {
            Run(Pan(220, 4.6f, 5.6f, 6.5f)); for (int i = 0; i < 60; i++) { float x = cam.transform.position.x - 12, y = UnityEngine.Random.Range(3.5f, 8.5f); LightOrb.Fly(new Vector2(x, y), null, new Vector2(x + 30, y + UnityEngine.Random.Range(-1.5f, 1.5f)), UnityEngine.Random.Range(2.2f, 3.2f), UnityEngine.Random.Range(-1.6f, 1.6f), UnityEngine.Random.Range(.18f, .4f)); if (i % 9 == 0) AudioHub.Play("echo", .16f, .2f); yield return Wait(.1f); }
        }
        IEnumerator Home()
        {
            var q = new List<KeyValuePair<float, Action>>(); lights.satTarget = 1.12f; Vector2 up = Vector2.up;
            foreach (var l in lamps) { var c = l; q.Add(new KeyValuePair<float, Action>(l.t.position.x, () => LightOrb.Fly((Vector2)c.t.position + new Vector2(-7, 9), c.t, up * c.height, 1.4f, 1.2f, .36f, () => { c.to = 1; Vfx.LightBurst((Vector2)c.t.position + up * c.height, 3.5f); AudioHub.Play("checkpoint", .22f, .12f); }))); }
            foreach (var p in people) { var c = p; q.Add(new KeyValuePair<float, Action>(p.t.position.x, () => LightOrb.Fly((Vector2)c.t.position + new Vector2(-6, 9), c.t, up * 1.1f, 1.5f, 1.5f, .36f, () => Wake(c)))); }
            q.Sort((a, b) => a.Key.CompareTo(b.Key)); Cam(10, 3.3f, 5.6f); Run(Pan(40, 3.3f, 5.6f, q.Count * .36f + 1)); foreach (var e in q) { e.Value(); yield return Wait(.36f); } yield return Wait(2);
        }
        void Wake(CutActor p) { p.grayTo = 0; p.fx.Flash(new Color(1, .85f, .5f)); Vfx.LightBurst((Vector2)p.t.position + Vector2.up, 4); AudioHub.Play("restore", .22f, .1f); Run(Jump(p)); }
        IEnumerator Jump(CutActor p) { p.hop = .35f; yield return Wait(1.2f); p.hop = 0; }
        IEnumerator Reunion()
        {
            // Suria berlari kepada ibunya
            var s = Who("suria"); var m = Who("mak"); float mx = m.t.position.x; Face(s, 1); Face(m, -1); s.t.position = new Vector3(mx - 6.5f, s.y0, 0); yield return Fade(blackG, 1, .4f); Cam(mx - 2, 2.2f, 3.7f); yield return Fade(blackG, 0, .5f); s.hop = .3f; Run(Pan(mx - .6f, 2, 3.2f, 3));
            while (s.t.position.x < mx - 1) { s.t.position += Vector3.right * 3.1f * Time.deltaTime; yield return null; }
            s.hop = 0; AudioHub.Play("heal", .5f); Vfx.LightBurst(new Vector2(mx - .5f, 1.3f), 5); for (int i = 0; i < 8; i++) { Vfx.Embers(new Vector2(mx - .5f, 1.6f), new Color(1, .55f, .6f), 3, .4f); yield return Wait(.25f); }
        }
        IEnumerator Sunrise() { skySpeed = .2f; skyTo = 2; yield return Pan(30, 3.5f, 5.9f, 4.5f); AudioHub.Play("checkpoint", .4f); yield return Wait(1); }
        IEnumerator Gather()
        {
            lior.t.gameObject.SetActive(true); lior.t.SetParent(null); lantern.SetParent(null); lior.t.position = new Vector3(21, 0, 0); lantern.position = lior.t.position + Vector3.up * 2; lior.anim.Play("run"); lior.anim.speed = .85f; Run(Pan(30.2f, 3.05f, 5.2f, 3)); foreach (var p in people) Face(p, p.t.position.x < 30.3f ? 1 : -1);
            while (lior.t.position.x < 30.3f) { lior.t.position += Vector3.right * 4 * Time.deltaTime; foreach (var p in people) if (Mathf.Abs(p.t.position.x - lior.t.position.x) < 1) Face(p, 1); yield return null; }
            lior.anim.Play("idle"); lior.anim.speed = 1; foreach (var p in people) { Face(p, p.t.position.x < lior.t.position.x ? 1 : -1); p.hop = UnityEngine.Random.Range(.2f, .4f); } AudioHub.Play("power", .4f); rate = 1; Vfx.LightBurst(lantern.position, 9); yield return Wait(3.5f);
        }
        float acc;
        protected override void Update()
        {
            base.Update(); if (lior.t.gameObject.activeInHierarchy) lantern.position = Vector3.Lerp(lantern.position, lior.t.position + new Vector3(1.05f, 1.75f + Mathf.Sin(Time.time * 2) * .12f), Mathf.Clamp01(Time.deltaTime * 6));
            // tanglung langit dilepaskan oleh penduduk
            acc += Time.deltaTime * rate * 3.2f; while (acc > 1 && sky.Count < 70) { acc--; var o = new GameObject("SkyLantern"); o.transform.position = new Vector3(UnityEngine.Random.Range(17f, 43f), UnityEngine.Random.Range(.8f, 2f), 0); float z = UnityEngine.Random.Range(.5f, 1.15f); o.transform.localScale = Vector3.one * z; var r = o.AddComponent<SpriteRenderer>(); r.sprite = skyLantern; r.sharedMaterial = Refs.I.spriteMat; r.sortingOrder = z < .8f ? -30 : 30; LightGlow.Spawn(o.transform, o.transform.position, new Color(1, .6f, .28f), 1.6f, .6f); sky.Add(o.transform); }
            for (int i = 0; i < sky.Count; i++) { float z = sky[i].localScale.x; sky[i].position += new Vector3(Mathf.Sin(Time.time * .8f + i) * .22f + .12f, .5f + z * .75f) * Time.deltaTime; if (sky[i].position.y > 16) sky[i].position = new Vector3(UnityEngine.Random.Range(17f, 43f), -1, 0); }
        }
        protected override IEnumerator Finish(bool skipped)
        {
            ending = true;
            if (skipped)
            {
                yield return ScreenFade.Out(.4f); lights.whiteOut = 0; Set(0); SetSky(2); SetLamps(1); SetGray(0); lights.saturation = lights.satTarget = 1.12f; Cam(29.5f, 7.6f, 6); narrG.alpha = cardG.alpha = 0; blackG.alpha = .74f; rate = 1; foreach (var p in people) p.hop = .3f; yield return ScreenFade.In(.8f);
            }
            stats.text = Hud.StatsText(); Cursor.visible = true; panelG.interactable = panelG.blocksRaycasts = true; if (EventSystem.current) EventSystem.current.SetSelectedGameObject(menu.gameObject); for (; panelG.alpha < 1; panelG.alpha += Time.unscaledDeltaTime) yield return null;
        }
        bool leaving;
        public void ToMenu() { if (leaving) return; leaving = true; StartCoroutine(Leave()); }
        IEnumerator Leave() { yield return ScreenFade.Out(.9f); SceneManager.LoadScene(Scenes.Menu); }
    }
}
