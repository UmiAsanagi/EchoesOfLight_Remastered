using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace Echoes
{
    // Pelakon dalam babak cerita (penduduk kampung, Lior)
    [Serializable] public class CutActor { public string name; public Transform t; public SpriteAnim anim; public SpriteFx fx; public LightGlow glow; [NonSerialized] public float hop, grayTo, y0, seed, bright = 1; }
}
