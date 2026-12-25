using System;
using System.Collections.Generic;
using UnityEngine;

namespace Echoes
{

    // Rujukan aset yang dikongsi (dimuat daripada Resources)
    public class Refs : ScriptableObject
    {
        public Material spriteMat, lightMat, addMat, fogMat;
        public Shader composite;
        public Sprite light, soft, ring, smoke, dot, leaf, spark, slash, star;
        public Sprite[] lightshot, bolt, shock, arrow;
        public GameObject dimling, health;
        public AudioClip[] clips;
        static Refs inst;
        public static Refs I { get { if (!inst) inst = Resources.Load<Refs>("EchoRefs"); return inst; } }
        Dictionary<string, AudioClip> map;
        public AudioClip Clip(string n)
        {
            if (map == null) { map = new Dictionary<string, AudioClip>(); foreach (var c in clips) if (c) map[c.name] = c; }
            AudioClip r; return map.TryGetValue(n, out r) ? r : null;
        }
    }
}
