using UnityEngine;

namespace Echoes
{

    // Bayang-bayang selepas dash
    public class AfterImage : MonoBehaviour
    {
        float t; SpriteRenderer sr; Color c;
        public static void Spawn(SpriteRenderer src, Color col)
        {
            var g = new GameObject("AfterImage"); g.transform.position = src.transform.position; g.transform.localScale = src.transform.lossyScale;
            var r = g.AddComponent<SpriteRenderer>(); r.sprite = src.sprite; r.sharedMaterial = Refs.I.addMat; r.color = col; r.sortingOrder = src.sortingOrder - 1;
            var a = g.AddComponent<AfterImage>(); a.sr = r; a.c = col;
        }
        void Update() { t += Time.deltaTime * 3.2f; if (t >= 1) Destroy(gameObject); else sr.color = c * (1 - t); }
    }
}
