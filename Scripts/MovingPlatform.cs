using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace Echoes
{

    public class MovingPlatform : MonoBehaviour
    {
        public Vector2 travel = new Vector2(4, 0); public float period = 5, phase; Vector2 home; Rigidbody2D rb; float t;
        public Vector2 Velocity { get; private set; }
        void Start() { home = transform.position; rb = GetComponent<Rigidbody2D>(); }
        void FixedUpdate()
        {
            t += Time.fixedDeltaTime; Vector2 p = home + travel * (.5f - .5f * Mathf.Cos((t / period + phase) * Mathf.PI * 2)); Velocity = (p - rb.position) / Time.fixedDeltaTime; if (Velocity.magnitude > 20) Velocity = Vector2.zero; rb.MovePosition(p);
        }
    }
}
