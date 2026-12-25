using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace Echoes
{

    // Dialog atau petunjuk apabila pemain melalui kawasan
    public class StoryZone : MonoBehaviour
    {
        public string id; public Line[] lines; public string hint = ""; bool done;
        void Start() { done = id != "" && Save.Has(id); }
        void OnTriggerEnter2D(Collider2D o)
        {
            if (o.gameObject.layer != Lay.Player) return; if (hint != "" && Hud.I) Hud.I.Hint(hint, this);
            if (done || lines == null || lines.Length == 0) return; done = true; if (id != "") Save.Set(id); DialogueUI.Say(lines);
        }
        void OnTriggerExit2D(Collider2D o) { if (o.gameObject.layer == Lay.Player && hint != "" && Hud.I) Hud.I.HideHint(this); }
    }
}
