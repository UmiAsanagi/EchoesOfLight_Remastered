using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace Echoes
{
    // Kamera mengikut pemain dengan pandangan hadapan, had level, kunci arena dan gegaran
    public class CameraRig : MonoBehaviour
    {
        public static CameraRig I;
        public Rect bounds = new Rect(-100, -100, 400, 200);
        public float size = 5.625f, lookAhead = 2.2f;
        Camera cam; Vector2 pos, vel; float look, trauma, zoom = 1, zoomT = 1, lookV; bool locked; Rect lockRect; Transform focus; float focusT;
        void Awake() { I = this; cam = GetComponent<Camera>(); pos = transform.position; }
        public static bool ShakeOn { get { return PlayerPrefs.GetInt("ER_shake", 1) == 1; } set { PlayerPrefs.SetInt("ER_shake", value ? 1 : 0); } }
        public static void Shake(float t) { if (I && ShakeOn) I.trauma = Mathf.Clamp01(I.trauma + t); }
        public void Lock(Rect r) { locked = true; lockRect = r; }
        public void Unlock() { locked = false; }
        public void Focus(Transform t, float seconds) { focus = t; focusT = seconds; }
        public void Zoom(float z) { zoomT = z; }
        public void Snap(Vector2 p) { pos = Clamp(p + Vector2.up * 2.6f); vel = Vector2.zero; look = 0; }
        Vector2 Clamp(Vector2 p)
        {
            Rect r = locked ? lockRect : bounds; float h = cam.orthographicSize, w = h * cam.aspect;
            p.x = r.width <= w * 2 ? r.center.x : Mathf.Clamp(p.x, r.xMin + w, r.xMax - w);
            p.y = r.height <= h * 2 ? r.center.y : Mathf.Clamp(p.y, r.yMin + h, r.yMax - h); return p;
        }
        void LateUpdate()
        {
            float dt = Time.deltaTime; var p = Player.I;
            zoom = Mathf.MoveTowards(zoom, zoomT, dt * .4f); cam.orthographicSize = size * Mathf.SmoothStep(0, 1, 1) * zoom;
            Vector2 t = pos;
            if (focus && focusT > 0) { focusT -= dt; t = (Vector2)focus.position + Vector2.up; }
            else if (p)
            {
                look = Mathf.SmoothDamp(look, p.Facing * lookAhead, ref lookV, .45f);
                t = (Vector2)p.transform.position + new Vector2(look, 2.6f);
                if (p.Velocity.y < -14) t.y -= 3f;
            }
            t = Clamp(t);
            if (dt > 0) { pos.x = Mathf.SmoothDamp(pos.x, t.x, ref vel.x, .13f); pos.y = Mathf.SmoothDamp(pos.y, t.y, ref vel.y, .2f); }
            trauma = Mathf.Max(0, trauma - Time.unscaledDeltaTime * 1.7f); float k = trauma * trauma * .55f, q = Time.unscaledTime * 26;
            Vector2 s = new Vector2(Mathf.PerlinNoise(q, 1) - .5f, Mathf.PerlinNoise(1, q) - .5f) * 2 * k;
            float px = cam.orthographicSize * 2 / Mathf.Max(1, Screen.height); Vector2 o = pos + s;
            transform.position = new Vector3(Mathf.Round(o.x / px) * px, Mathf.Round(o.y / px) * px, -10);
        }
    }
}
