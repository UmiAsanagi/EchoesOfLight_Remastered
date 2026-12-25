using UnityEngine;

namespace Echoes
{

    // Latar parallax yang berulang secara mendatar
    public class Parallax : MonoBehaviour
    {
        public float factorX = .5f, factorY = .8f, tile = 40, baseY, refY, scroll;
        public float height = 12.5f;
        float off; Transform cam;
        void LateUpdate()
        {
            if (!cam) { if (!Camera.main) return; cam = Camera.main.transform; }
            off += scroll * Time.deltaTime;
            float half = Camera.main.orthographicSize;
            float x = Mathf.Repeat(cam.position.x * (1 - factorX) - off, tile);   // kedudukan relatif dalam jubin
            float dy = (cam.position.y - refY) * factorY;
            float y = refY + dy + baseY;
            y = Mathf.Min(y, cam.position.y - half + height * .5f);          // jangan dedahkan bahagian bawah
            transform.position = new Vector3(cam.position.x - x, y, transform.position.z);
        }
    }
}
