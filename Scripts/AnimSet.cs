using System;
using System.Collections.Generic;
using UnityEngine;

namespace Echoes
{
    public class AnimSet : ScriptableObject
    {
        public AnimClipData[] clips;
        public AnimClipData Get(string n) { foreach (var c in clips) if (c.name == n) return c; return null; }
    }
}
