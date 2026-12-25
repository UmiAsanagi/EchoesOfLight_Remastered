using System;
using System.Collections.Generic;
using UnityEngine;

namespace Echoes
{
    // Sesiapa yang boleh dibuat pening oleh parry
    public interface IStunnable { void Stun(float seconds, Vector2 from); }
}
