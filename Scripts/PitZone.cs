using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace Echoes
{
    // Lubang: pulangkan pemain ke tempat selamat
    public class PitZone : MonoBehaviour
    {
        public int damage = 20;
        void OnTriggerStay2D(Collider2D o) { if (o.gameObject.layer == Lay.Player) Player.I.FallBack(damage); else { var e = o.GetComponentInParent<Enemy>(); if (e) e.Hit(new HitInfo(999, transform.position, 0, true)); } }
    }
}
