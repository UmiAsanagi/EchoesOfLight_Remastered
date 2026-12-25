using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace Echoes
{

    // Lampu, tingkap rumah atau tanglung yang boleh menyala dan padam
    [Serializable] public class CutLamp { public Transform t; public SpriteRenderer sr, overlay; public Sprite off, on; public LightGlow glow; public float height = 2.6f, power = 1; [NonSerialized] public float k = 1, to = 1; }
}
