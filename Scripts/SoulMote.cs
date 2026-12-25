using System.Collections;
using UnityEngine;

namespace Echoes
{

    // Serpihan jiwa yang dibebaskan, terbang ke lantern
    public class SoulMote : MonoBehaviour
    {
        Vector2 v; float t; LightGlow g;
        public static void Spawn(Vector2 p) { var o = new GameObject("Soul"); o.transform.position = p; var s = o.AddComponent<SpriteRenderer>(); s.sprite = Refs.I.soft; s.sharedMaterial = Refs.I.addMat; s.color = Vfx.Gold; s.sortingOrder = 58; o.transform.localScale = Vector3.one * .18f; var m = o.AddComponent<SoulMote>(); m.v = Random.insideUnitCircle * 5 + Vector2.up * 4; LightGlow.Spawn(o.transform, p, Vfx.Gold, 1.2f, .7f).transform.localScale = Vector3.one * 1.6f; }
        void Update()
        {
            t += Time.deltaTime; if (!Player.I || t > 5) { Destroy(gameObject); return; } Vector2 d = Player.I.Center + Vector2.up - (Vector2)transform.position; v = Vector2.Lerp(v, d.normalized * 14, Time.deltaTime * (t * 5)); transform.position += (Vector3)v * Time.deltaTime;
            if (d.magnitude < .6f && t > .3f) { Player.I.AddEnergy(6); if (Player.I.Hp < Player.I.maxHp) Player.I.Heal(2); Vfx.Embers(transform.position, Vfx.Gold, 3, .1f); Destroy(gameObject); }
        }
    }
}
