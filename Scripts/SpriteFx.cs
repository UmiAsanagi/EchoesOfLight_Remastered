using UnityEngine;

namespace Echoes
{

    // Kesan shader pada sprite: kilat, kelabu (hilang emosi), hancur
    public class SpriteFx : MonoBehaviour
    {
        static readonly int F = Shader.PropertyToID("_Flash"), FC = Shader.PropertyToID("_FlashColor"), G = Shader.PropertyToID("_Gray"), D = Shader.PropertyToID("_Dissolve"), DC = Shader.PropertyToID("_EdgeColor");
        public float gray, dissolve;
        public Color edge = new Color(3f, 1.6f, .6f, 1);
        float flash; Color flashCol = Color.white; Renderer r; MaterialPropertyBlock b;
        void Awake() { r = GetComponent<Renderer>(); b = new MaterialPropertyBlock(); }
        public void Flash(Color c, float amount = 1) { flashCol = c; flash = amount; }
        void LateUpdate()
        {
            flash = Mathf.MoveTowards(flash, 0, Time.unscaledDeltaTime * 7);
            r.GetPropertyBlock(b);
            b.SetFloat(F, flash); b.SetColor(FC, flashCol); b.SetFloat(G, gray); b.SetFloat(D, dissolve); b.SetColor(DC, edge);
            r.SetPropertyBlock(b);
        }
    }
}
