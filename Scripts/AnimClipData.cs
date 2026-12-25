using System;
using System.Collections.Generic;
using UnityEngine;

namespace Echoes
{

    // Set animasi berasaskan bingkai sprite
    [Serializable] public class AnimClipData { public string name; public Sprite[] frames; public float fps = 10; public bool loop = true; }
}
