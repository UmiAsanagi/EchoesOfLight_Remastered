using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace Echoes
{

    // Lantai rapuh
    public class Crumble : MonoBehaviour
    {
        public float delay = .8f, back = 2.6f; bool on; Vector3 home; SpriteRenderer sr; Collider2D col;
        void Start() { home = transform.position; sr = GetComponentInChildren<SpriteRenderer>(); col = GetComponent<Collider2D>(); }
        public void Step() { if (!on) StartCoroutine(Run()); }
        IEnumerator Run()
        {
            on = true; AudioHub.Play("crumble", .5f);
            for (float t = 0; t < delay; t += Time.deltaTime) { sr.transform.localPosition = UnityEngine.Random.insideUnitCircle * .05f; if (UnityEngine.Random.value < .3f) Vfx.Chips(home + Vector3.right * UnityEngine.Random.Range(-.9f, .9f), new Color(.5f, .4f, .7f), 1); yield return null; }
            col.enabled = false; float v = 0; Color c = sr.color;
            for (float t = 0; t < .7f; t += Time.deltaTime) { v += 30 * Time.deltaTime; sr.transform.localPosition += Vector3.down * v * Time.deltaTime; sr.color = new Color(c.r, c.g, c.b, 1 - t / .7f); yield return null; }
            yield return new WaitForSeconds(back); sr.transform.localPosition = Vector3.zero;
            for (float t = 0; t < .4f; t += Time.deltaTime) { sr.color = new Color(c.r, c.g, c.b, t / .4f); yield return null; }
            sr.color = c; col.enabled = true; on = false;
        }
    }
}
