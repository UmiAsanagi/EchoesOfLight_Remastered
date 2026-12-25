using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace Echoes
{

    // Bahaya sentuhan: duri, api
    public class Hazard : MonoBehaviour
    {
        public int damage = 20; public bool kill;
        void OnTriggerStay2D(Collider2D o) { if (o.gameObject.layer != Lay.Player || !Player.I) return; if (kill) Player.I.Kill(transform.position); else Player.I.Hit(new HitInfo(damage, new Vector2(o.bounds.center.x - Player.I.Facing * -.2f, transform.position.y), 5, false)); }
    }
}
