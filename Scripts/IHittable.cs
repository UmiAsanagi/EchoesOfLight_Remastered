using System;
using System.Collections.Generic;
using UnityEngine;

namespace Echoes
{

    public interface IHittable { bool Hit(HitInfo h); }
}
