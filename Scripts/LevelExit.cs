using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace Echoes
{

    public class LevelExit : MonoBehaviour
    {
        bool used;
        void OnTriggerEnter2D(Collider2D o)
        {
            if (used || o.gameObject.layer != Lay.Player) return; used = true; string n = LevelManager.I.nextScene; if (n == Scenes.Level2) Save.Level2Open = true; Save.SetScene(n); AudioHub.Play("power", .7f); LevelManager.Load(n);
        }
    }
}
