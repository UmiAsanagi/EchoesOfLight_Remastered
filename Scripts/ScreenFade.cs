using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace Echoes
{

    // Tirai hitam untuk peralihan
    public class ScreenFade : MonoBehaviour
    {
        static ScreenFade inst; CanvasGroup g;
        static ScreenFade I
        {
            get
            {
                if (inst) return inst; var o = new GameObject("ScreenFade"); DontDestroyOnLoad(o); inst = o.AddComponent<ScreenFade>(); var c = o.AddComponent<Canvas>(); c.renderMode = RenderMode.ScreenSpaceOverlay; c.sortingOrder = 500;
                inst.g = o.AddComponent<CanvasGroup>(); inst.g.blocksRaycasts = false; inst.g.interactable = false; inst.g.alpha = 1; var im = new GameObject("Black").AddComponent<UnityEngine.UI.Image>(); im.transform.SetParent(o.transform, false); im.color = new Color(.02f, .015f, .05f); var r = im.rectTransform; r.anchorMin = Vector2.zero; r.anchorMax = Vector2.one; r.offsetMin = r.offsetMax = Vector2.zero; return inst;
            }
        }
        static IEnumerator To(float a, float d) { var g = I.g; float s = g.alpha; for (float t = 0; t < 1; t += Time.unscaledDeltaTime / d) { g.alpha = Mathf.Lerp(s, a, t); yield return null; } g.alpha = a; }
        public static IEnumerator Out(float d) { return To(1, d); }
        public static IEnumerator In(float d) { return To(0, d); }
    }
}
