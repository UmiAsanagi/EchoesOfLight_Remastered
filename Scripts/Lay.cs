using System;
using System.Collections.Generic;
using UnityEngine;

namespace Echoes
{
    // Nombor layer yang digunakan oleh versi remaster
    public static class Lay
    {
        public const int Ground = 3, Player = 6, Light = 8, Enemy = 9;
        public const int GroundMask = 1 << Ground, PlayerMask = 1 << Player, EnemyMask = 1 << Enemy;
    }
}
