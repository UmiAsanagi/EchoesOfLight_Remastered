using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace Echoes
{

    [Serializable] public class Line { public string who, face; [TextArea] public string text; public Line() { } public Line(string w, string f, string t) { who = w; face = f; text = t; } }
}
