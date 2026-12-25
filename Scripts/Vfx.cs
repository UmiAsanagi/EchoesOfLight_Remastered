using UnityEngine;

namespace Echoes
{
    // Sistem zarah dikongsi, dicipta sekali bagi setiap scene
    public class Vfx : MonoBehaviour
    {
        static Vfx inst;
        static Vfx I { get { if (!inst) { inst = new GameObject("Vfx").AddComponent<Vfx>(); inst.Build(); } return inst; } }
        ParticleSystem spark, dust, ember, shade, chip;

        void Build()
        {
            var r = Refs.I;
            spark = Make("spark", r.spark.texture, r.addMat, .35f, 2.5f, 0, true);
            dust = Make("dust", r.smoke.texture, r.spriteMat, .7f, 2.2f, -.02f, false);
            ember = Make("ember", r.dot.texture, r.addMat, 1.5f, 1.2f, -.12f, false);
            shade = Make("shade", r.smoke.texture, r.spriteMat, 1.0f, 1.5f, -.15f, false);
            chip = Make("chip", r.dot.texture, r.spriteMat, .9f, .3f, 2.6f, false);
        }
        ParticleSystem Make(string n, Texture tex, Material mat, float life, float drag, float grav, bool stretch)
        {
            var g = new GameObject(n); g.transform.SetParent(transform); var p = g.AddComponent<ParticleSystem>(); p.Stop();
            var m = p.main; m.loop = false; m.playOnAwake = false; m.startLifetime = life; m.startSpeed = 0; m.gravityModifier = grav; m.simulationSpace = ParticleSystemSimulationSpace.World; m.maxParticles = 600;
            var e = p.emission; e.enabled = false; var s = p.shape; s.enabled = false;
            var l = p.limitVelocityOverLifetime; l.enabled = true; l.drag = drag; l.limit = 100;
            var c = p.colorOverLifetime; c.enabled = true; var gr = new Gradient();
            gr.SetKeys(new[] { new GradientColorKey(Color.white, 0), new GradientColorKey(Color.white, 1) }, new[] { new GradientAlphaKey(1, 0), new GradientAlphaKey(.9f, .5f), new GradientAlphaKey(0, 1) }); c.color = gr;
            var z = p.sizeOverLifetime; z.enabled = true; z.size = new ParticleSystem.MinMaxCurve(1, n == "dust" || n == "shade" ? AnimationCurve.Linear(0, .5f, 1, 1.4f) : AnimationCurve.Linear(0, 1, 1, .2f));
            var rd = g.GetComponent<ParticleSystemRenderer>(); rd.material = new Material(mat) { mainTexture = tex }; rd.sortingOrder = 55;
            if (stretch) { rd.renderMode = ParticleSystemRenderMode.Stretch; rd.velocityScale = .06f; rd.lengthScale = 1.2f; }
            p.Play(); return p;
        }
        static void Emit(ParticleSystem p, Vector2 pos, int n, Color c, float size, float sp0, float sp1, float ang, float spread, float jitter)
        {
            var e = new ParticleSystem.EmitParams();
            for (int i = 0; i < n; i++)
            {
                float a = (ang + Random.Range(-spread, spread)) * Mathf.Deg2Rad;
                e.position = pos + Random.insideUnitCircle * jitter; e.velocity = new Vector2(Mathf.Cos(a), Mathf.Sin(a)) * Random.Range(sp0, sp1);
                e.startColor = c; e.startSize = size * Random.Range(.6f, 1.35f); p.Emit(e, 1);
            }
        }
        public static readonly Color Gold = new Color(1f, .72f, .32f), Cyan = new Color(.35f, .85f, 1f), Red = new Color(1f, .25f, .35f), Dark = new Color(.16f, .08f, .3f, .85f);

        public static void Sparks(Vector2 p, Color c, int n, float ang = 90, float spread = 180) { Emit(I.spark, p, n, c, .16f, 5, 15, ang, spread, .1f); }
        public static void Dust(Vector2 p, int n, float ang = 90, float spread = 80) { Emit(I.dust, p, n, new Color(.55f, .52f, .72f, .35f), .5f, .6f, 2.4f, ang, spread, .18f); }
        public static void Embers(Vector2 p, Color c, int n, float jitter = .5f) { Emit(I.ember, p, n, c, .13f, .6f, 3.2f, 90, 140, jitter); }
        public static void Shade(Vector2 p, int n, float jitter = .5f) { Emit(I.shade, p, n, Dark, .8f, .4f, 2, 90, 120, jitter); }
        public static void Chips(Vector2 p, Color c, int n) { Emit(I.chip, p, n, c, .16f, 2, 7, 90, 75, .3f); }

        public static void Ring(Vector2 p, Color c, float size, float life = .45f) { FxSprite.Spawn(Refs.I.ring, p, c, life, .2f, size / 4f); }
        public static void Flash(Vector2 p, Color c, float radius, float life = .3f) { FxSprite.Spawn(Refs.I.light, p, c, life, radius / 4f, radius / 5f, true); }
        public static void Impact(Vector2 p, Color c, float dir)
        {
            Sparks(p, c, 12, dir >= 0 ? 0 : 180, 55); Ring(p, c * .8f, 1.8f, .25f); Flash(p, c * 1.4f, 3f, .18f);
        }
        public static void LightBurst(Vector2 p, float size)
        {
            Ring(p, Gold, size, .8f); Ring(p, Gold * .6f, size * .6f, 1.1f); Flash(p, Gold * 2f, size * 1.2f, 1.2f); Embers(p, Gold, (int)(size * 6), size * .15f);
        }
    }
}
