using UnityEngine;

namespace Echoes
{

    // Hentian masa pendek apabila serangan mengena
    public class TimeFx : MonoBehaviour
    {
        static TimeFx inst; float stop, slow, slowScale = 1;
        static TimeFx I { get { if (!inst) inst = new GameObject("TimeFx").AddComponent<TimeFx>(); return inst; } }
        public static bool paused; public static float speed = 1;
        public static void Stop(float s) { I.stop = Mathf.Max(I.stop, s); }
        public static void Slow(float s, float scale) { I.slow = s; I.slowScale = scale; }
        void Update()
        {
            if (paused) { Time.timeScale = 0; return; }
            stop -= Time.unscaledDeltaTime; slow -= Time.unscaledDeltaTime;
            Time.timeScale = stop > 0 ? .02f : slow > 0 ? slowScale * speed : speed;
        }
        void OnDestroy() { Time.timeScale = 1; paused = false; }
        public static void Ensure() { var x = I; }
    }
}
