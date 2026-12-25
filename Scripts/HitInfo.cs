using System;
using System.Collections.Generic;
using UnityEngine;

namespace Echoes
{

    public struct HitInfo
    {
        public int damage;
        public Vector2 from;
        public float knock;
        public bool light;      // true jika serangan daripada cahaya lantern
        public bool blockable;  // serangan musuh boleh ditangkis; duri, api dan lubang tidak
        public bool body;       // sentuhan badan sahaja: boleh ditahan tetapi tidak boleh di-parry
        public IStunnable attacker; public Projectile shot;
        public HitInfo(int d, Vector2 f, float k, bool l) { damage = d; from = f; knock = k; light = l; blockable = body = false; attacker = null; shot = null; }
        public static HitInfo Foe(int d, Vector2 f, float k, IStunnable who, bool body = false, Projectile shot = null) { var h = new HitInfo(d, f, k, false); h.blockable = true; h.body = body; h.attacker = who; h.shot = shot; return h; }
    }
}
