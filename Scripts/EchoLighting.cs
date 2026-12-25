using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace Echoes
{

    // Pencahayaan 2D + bloom + gred warna. Kamera kedua merender sprite cahaya ke tekstur.
    [RequireComponent(typeof(Camera))]
    public class EchoLighting : MonoBehaviour
    {
        public static EchoLighting I;
        public Shader shader;
        public Color ambient = new Color(.42f, .45f, .62f);
        [Range(0, 2)] public float saturation = 1, bloom = .7f, vignette = .34f, exposure = 1;
        public Color tint = Color.white;
        [HideInInspector] public float ambientMul = 1, satTarget = 1, whiteOut;
        Material mat; Camera cam, lc; RenderTexture lt;
        void OnEnable()
        {
            I = this; cam = GetComponent<Camera>(); cam.allowHDR = true; cam.allowMSAA = false; cam.cullingMask &= ~(1 << Lay.Light); mat = new Material(shader ? shader : Refs.I.composite); satTarget = saturation;
            var g = new GameObject("LightCamera"); g.hideFlags = HideFlags.DontSave; g.transform.SetParent(transform, false); lc = g.AddComponent<Camera>(); lc.enabled = false; lc.allowMSAA = false;
        }
        void OnDisable() { if (lc) Destroy(lc.gameObject); if (lt) lt.Release(); if (mat) Destroy(mat); }
        void Update() { saturation = Mathf.MoveTowards(saturation, satTarget, Time.deltaTime * .25f); }
        void OnPreRender()
        {
            int w = Mathf.Max(1, cam.pixelWidth / 2), h = Mathf.Max(1, cam.pixelHeight / 2);
            if (!lt || lt.width != w || lt.height != h) { if (lt) lt.Release(); lt = new RenderTexture(w, h, 0, RenderTextureFormat.ARGBHalf); lt.filterMode = FilterMode.Bilinear; }
            lc.CopyFrom(cam); lc.enabled = false; lc.cullingMask = 1 << Lay.Light; lc.clearFlags = CameraClearFlags.SolidColor; lc.backgroundColor = Color.black; lc.targetTexture = lt; lc.rect = new Rect(0, 0, 1, 1); lc.allowHDR = true; lc.Render();
        }
        void OnRenderImage(RenderTexture src, RenderTexture dst)
        {
            mat.SetTexture("_LightTex", lt); mat.SetColor("_Ambient", ambient * ambientMul); mat.SetVector("_Params", new Vector4(saturation, bloom, vignette, exposure)); mat.SetColor("_Tint", tint); mat.SetFloat("_White", whiteOut);
            var f = RenderTextureFormat.ARGBHalf; int w = src.width / 2, h = src.height / 2; const int N = 5; var d = new RenderTexture[N];
            var lit = RenderTexture.GetTemporary(src.width, src.height, 0, f); lit.filterMode = FilterMode.Bilinear; Graphics.Blit(src, lit, mat, 0);
            RenderTexture last = lit;
            for (int i = 0; i < N; i++) { d[i] = RenderTexture.GetTemporary(Mathf.Max(1, w), Mathf.Max(1, h), 0, f); d[i].filterMode = FilterMode.Bilinear; Graphics.Blit(last, d[i], mat, i == 0 ? 1 : 2); last = d[i]; w /= 2; h /= 2; }
            for (int i = N - 2; i >= 0; i--) Graphics.Blit(d[i + 1], d[i], mat, 3);
            mat.SetTexture("_BloomTex", d[0]); Graphics.Blit(lit, dst, mat, 4);
            for (int i = 0; i < N; i++) RenderTexture.ReleaseTemporary(d[i]); RenderTexture.ReleaseTemporary(lit);
        }
    }
}
