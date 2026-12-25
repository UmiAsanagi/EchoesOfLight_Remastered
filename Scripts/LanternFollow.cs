using UnityEngine;

namespace Echoes
{

    // Lantern Lior: terapung mengikut pemain
    public class LanternFollow : MonoBehaviour
    {
        public Vector2 offset = new Vector2(-.75f, 2.05f);
        public LightGlow glow;
        Player p; Vector3 vel;
        void Start() { p = Player.I; if (p) transform.position = p.transform.position + (Vector3)offset; }
        void LateUpdate()
        {
            if (!p) return;
            Vector3 t = p.transform.position + new Vector3(offset.x * p.Facing, offset.y + Mathf.Sin(Time.time * 2.2f) * .12f, 0);
            transform.position = Vector3.SmoothDamp(transform.position, t, ref vel, .16f);
            transform.rotation = Quaternion.Euler(0, 0, Mathf.Clamp(-vel.x * 2.2f, -28, 28));
            if (glow) glow.intensity = Mathf.MoveTowards(glow.intensity, p.Dead ? .15f : .55f + .45f * p.Energy / 100f + p.LightBoost, Time.deltaTime * 2);
        }
    }
}
