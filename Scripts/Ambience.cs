using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace Echoes
{

    // Daun, kunang-kunang, abu mengikut kamera
    public class Ambience : MonoBehaviour
    {
        ParticleSystem[] ps;
        void Start() { ps = GetComponentsInChildren<ParticleSystem>(); }
        void LateUpdate() { if (Camera.main) { Vector3 c = Camera.main.transform.position; transform.position = new Vector3(c.x, c.y, 0); } }
    }
}
