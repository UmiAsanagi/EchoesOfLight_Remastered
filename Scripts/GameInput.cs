using System;
using System.Collections.Generic;
using UnityEngine;

namespace Echoes
{

    // Semua input melalui kelas ini supaya bot ujian boleh ambil alih
    public static class GameInput
    {
        public static bool bot;
        public static float botX;
        public static bool botJump, botJumpHeld, botAttack, botShoot, botDash, botSubmit, botDown, botBlock, botBlockDown;

        public static float X
        {
            get
            {
                if (bot) return botX;
                float x = 0;
                if (Input.GetKey(KeyCode.A) || Input.GetKey(KeyCode.LeftArrow)) x -= 1;
                if (Input.GetKey(KeyCode.D) || Input.GetKey(KeyCode.RightArrow)) x += 1;
                if (x == 0) { float g = Input.GetAxisRaw("Horizontal"); if (Mathf.Abs(g) > .3f) x = Mathf.Sign(g); }
                return x;
            }
        }
        public static bool Down { get { return bot ? botDown : (Input.GetKey(KeyCode.S) || Input.GetKey(KeyCode.DownArrow)); } }
        public static bool JumpDown { get { return bot ? Take(ref botJump) : Input.GetKeyDown(KeyCode.Space) || Input.GetKeyDown(KeyCode.W) || Input.GetKeyDown(KeyCode.UpArrow) || Input.GetKeyDown(KeyCode.JoystickButton0); } }
        public static bool JumpHeld { get { return bot ? botJumpHeld : Input.GetKey(KeyCode.Space) || Input.GetKey(KeyCode.W) || Input.GetKey(KeyCode.UpArrow) || Input.GetKey(KeyCode.JoystickButton0); } }
        public static bool AttackDown { get { return bot ? Take(ref botAttack) : Input.GetMouseButtonDown(0) || Input.GetKeyDown(KeyCode.J) || Input.GetKeyDown(KeyCode.JoystickButton2); } }
        public static bool ShootDown { get { return bot ? Take(ref botShoot) : Input.GetMouseButtonDown(1) || Input.GetKeyDown(KeyCode.K) || Input.GetKeyDown(KeyCode.JoystickButton3); } }
        public static bool DashDown { get { return bot ? Take(ref botDash) : Input.GetKeyDown(KeyCode.LeftShift) || Input.GetKeyDown(KeyCode.L) || Input.GetKeyDown(KeyCode.JoystickButton1); } }
        public static bool BlockDown { get { return bot ? Take(ref botBlockDown) : Input.GetKeyDown(KeyCode.Q) || Input.GetKeyDown(KeyCode.JoystickButton4); } }
        public static bool BlockHeld { get { return bot ? botBlock : Input.GetKey(KeyCode.Q) || Input.GetKey(KeyCode.JoystickButton4); } }
        public static bool SubmitDown { get { return bot ? Take(ref botSubmit) : Input.GetKeyDown(KeyCode.E) || Input.GetKeyDown(KeyCode.Return); } }
        public static bool PauseDown { get { return !bot && (Input.GetKeyDown(KeyCode.Escape) || Input.GetKeyDown(KeyCode.JoystickButton7)); } }
        static bool Take(ref bool b) { bool v = b; b = false; return v; }
    }
}
