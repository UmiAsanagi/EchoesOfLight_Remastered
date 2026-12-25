using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace Echoes
{

    // Pembukaan: bagaimana cahaya hilang daripada semua orang
    public class OpeningCutscene : Cutscene
    {
        public Transform shade; public SpriteFx shadeFx; public SpriteAnim shadeAnim; public LightGlow shadeGlow; public float shadeScale = 4f; float shadeK;
        protected override void Awake() { base.Awake(); shadeFx.dissolve = 1; shade.gameObject.SetActive(false); }
        protected override void Start() { Set(0); SetSky(0); lights.saturation = lights.satTarget = 1.1f; Cam(9, 3.3f, 5.6f); AudioHub.Music("menu"); AudioHub.Ambience(false); base.Start(); }
        protected override IEnumerator Play()
        {
            blackG.alpha = 1; Run(ScreenFade.In(.4f)); yield return Card("Once upon a time...", "", 1.6f);
            Who("suria").hop = .22f; Who("child").hop = .28f;
            Run(Fade(blackG, 0, 2)); yield return Beat("...there was a village where the lamps never went out.", Pan(23, 3.3f, 5.6f, 8));
            yield return Beat("They did not burn oil.\nThey burned with what people felt: laughter, love, and even tears.", Feelings());
            yield return Beat("But one sorrow was never listened to.\nIt grew cold, and it became The Shade.", ShadeRises());
            yield return Beat("\"No more tears,\" it promised. And it began to take the lights away.", Steal());
            yield return Beat("When their tears were gone, so was their laughter.\nThey forgot their songs, their names, and each other.", Silence());
            yield return Fade(blackG, 1, 1.2f); Set(1); lior.t.position = new Vector3(203, 0, 0); lights.saturation = lights.satTarget = .95f; Cam(204.2f, 2.1f, 3.4f); lanternGlow.intensity = 0; AudioHub.Music("forest"); yield return Wait(.6f);
            Run(Fade(blackG, 0, 2.5f)); yield return Beat("Only one lantern still remembered.", LanternWakes());
            yield return Beat("The one who carried it was called Lior.", Walk());
            yield return Finish(false);
        }
        IEnumerator Feelings()
        {
            yield return Pan(29.5f, 2.5f, 4.2f, 3);
            for (int i = 0; i < 12; i++) { var p = people[UnityEngine.Random.Range(0, people.Length)]; if (Mathf.Abs(p.t.position.x - 29.5f) > 8.5f) { i--; yield return null; continue; } var l = Nearest(p.t.position.x); LightOrb.Fly((Vector2)p.t.position + Vector2.up * 1.1f, l.t, Vector2.up * l.height, 1.5f, .8f, .22f, () => { Vfx.Embers((Vector2)l.t.position + Vector2.up * l.height, Vfx.Gold, 5, .2f); AudioHub.Play("echo", .22f, .15f); }); yield return Wait(.38f); }
        }
        CutLamp Nearest(float x) { CutLamp r = lamps[0]; foreach (var l in lamps) if (l.on && Mathf.Abs(l.t.position.x - x) < Mathf.Abs(r.t.position.x - x)) r = l; return r; }
        IEnumerator ShadeRises()
        {
            Who("suria").hop = Who("child").hop = 0; AudioHub.Music(""); AudioHub.Ambience(true); skySpeed = .3f; skyTo = 1; yield return Pan(30.2f, 3.8f, 6.3f, 3); shade.gameObject.SetActive(true); AudioHub.Play("roar", .7f);
            for (float t = 0; t < 1; t += Time.deltaTime / 2.6f) { shadeFx.dissolve = 1 - t; shadeK = t; if (UnityEngine.Random.value < Time.deltaTime * 14) Vfx.Shade((Vector2)shade.position + new Vector2(UnityEngine.Random.Range(-2f, 2f), UnityEngine.Random.Range(0, 6f)), 2, .8f); yield return null; }
            shadeFx.dissolve = 0; foreach (var p in people) Face(p, p.t.position.x < shade.position.x ? 1 : -1); yield return Wait(.6f);
        }
        IEnumerator Steal()
        {
            // padam satu demi satu, dari tepi menuju ke The Shade
            var q = new List<KeyValuePair<float, Action>>(); Vector2 chest = Vector2.up * 5.4f; float sx = shade.position.x; AudioHub.Music("boss"); Run(Tremble());
            foreach (var l in lamps) { var c = l; q.Add(new KeyValuePair<float, Action>(Mathf.Abs(l.t.position.x - sx), () => { c.to = 0; LightOrb.Fly((Vector2)c.t.position + Vector2.up * c.height, shade, chest, 1.5f, 1.4f, .34f, Swallow); AudioHub.Play("lighthit", .3f, .2f); })); }
            foreach (var p in people) { var c = p; q.Add(new KeyValuePair<float, Action>(Mathf.Abs(p.t.position.x - sx) - .1f, () => { c.grayTo = 1; LightOrb.Fly((Vector2)c.t.position + Vector2.up * 1.1f, shade, chest, 1.6f, 1.8f, .3f, Swallow); AudioHub.Play("hurt", .14f, .2f); })); }
            q.Sort((a, b) => b.Key.CompareTo(a.Key)); yield return Wait(1.4f); foreach (var e in q) { e.Value(); yield return Wait(.3f); } yield return Wait(1.8f);
        }
        void Swallow() { if (!shade) return; shadeK = Mathf.Min(1.35f, shadeK + .014f); shadeFx.Flash(new Color(1, .35f, .3f), .5f); }
        IEnumerator Tremble() { Vector3 b = cam.transform.position; for (float t = 0; t < 7; t += Time.deltaTime) { float k = CameraRig.ShakeOn ? .035f : 0; cam.transform.position = b + (Vector3)UnityEngine.Random.insideUnitCircle * k; yield return null; } cam.transform.position = b; }
        IEnumerator Silence()
        {
            AudioHub.Music(""); lights.satTarget = .12f; for (float t = 0; t < 1; t += Time.deltaTime / 1.8f) { shadeFx.dissolve = t; shadeGlow.intensity = 1 - t; yield return null; } shade.gameObject.SetActive(false);
            var a = Who("suria"); var b = Who("mak"); Face(a, 1); Face(b, -1); yield return Pan((a.t.position.x + b.t.position.x) * .5f, 2.1f, 3.6f, 5); yield return Wait(1);
        }
        IEnumerator LanternWakes() { yield return Wait(1); AudioHub.Play("restore", .6f); for (float t = 0; t < 1; t += Time.deltaTime / 1.6f) { lanternGlow.intensity = t * 1.1f; yield return null; } Vfx.LightBurst(lantern.position, 4); }
        IEnumerator Walk()
        {
            Run(Pan(210, 3.2f, 5.2f, 6)); yield return Wait(1.6f); lior.anim.Play("run"); lior.anim.speed = .85f; for (float t = 0; t < 4.4f; t += Time.deltaTime) { lior.t.position += Vector3.right * 4.3f * Time.deltaTime; yield return null; }
        }
        protected override void Update()
        {
            base.Update(); if (shade.gameObject.activeSelf) { shade.localScale = Vector3.one * shadeScale * (.9f + shadeK * .12f); if (shadeFx.dissolve <= 0 || shadeK < 1) shadeGlow.intensity = shadeK; }
            lantern.position = Vector3.Lerp(lantern.position, lior.t.position + new Vector3(1.05f, 1.75f + Mathf.Sin(Time.time * 2) * .12f), Mathf.Clamp01(Time.deltaTime * 6));
        }
        protected override IEnumerator Finish(bool skipped) { ending = true; yield return ScreenFade.Out(skipped ? .5f : 1.2f); Time.timeScale = 1; SceneManager.LoadScene(Scenes.Level1); }
    }
}
