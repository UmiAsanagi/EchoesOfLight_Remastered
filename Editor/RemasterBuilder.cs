using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.Events;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.EventSystems;
using UnityEngine.Rendering;
using UnityEngine.SceneManagement;
using UnityEngine.Tilemaps;
using UnityEngine.UI;

namespace Echoes.EditorTools
{
    // Pembina: import seni, cipta aset, prefab dan ketiga-tiga scene remaster
    public static class RemasterBuilder
    {
        const string R = "Assets/EchoesRemastered/", ART = R + "Art/", GEN = R + "Generated/", PRE = R + "Prefabs/", SCN = R + "Scenes/";
        [Serializable] class PropD { public string name; public int frames; public float fps, px, py; public int w, h; }
        [Serializable] class AnimD { public string name; public int start, count; public float fps; public int loop; }
        [Serializable] class CharD { public string name; public int cw, ch, cols, rows; public float px, py; public AnimD[] anims; }
        [Serializable] class Man { public PropD[] props; public CharD[] chars; public int[] autotile; }
        [Serializable] class Ent { public string t, id, s, s2; public float x, y, w, h; public int n, z; public bool flip; }
        [Serializable] class RectD { public float x, y, w, h; }
        [Serializable] class LevelD { public string id, theme, title, sub, music; public int totalE, totalS; public int w, h; public string[] rows; public Ent[] ents; public float bx, by, bw, bh; public RectD[] under; }

        static Man man; static Refs refs; static Material mSprite, mSway, mLight, mAdd, mFog, mLava; static Font fHead, fBody, fBodyB; static PhysicsMaterial2D slick;
        static readonly Dictionary<string, GameObject> protos = new Dictionary<string, GameObject>();

        [MenuItem("Echoes/Rebuild Remaster (all)")]
        public static void BuildAll() { if (!EditorUtility.DisplayDialog("Rebuild Remaster", "This regenerates all seven scenes and prefabs from the level data. Manual edits in those scenes will be lost.", "Rebuild", "Cancel")) return; ImportArt(); BuildAssets(); BuildScenes(); BuildCutscenes(); }

        static void Dirs() { foreach (var d in new[] { "Generated", "Prefabs", "Scenes", "Resources" }) if (!AssetDatabase.IsValidFolder(R + d)) AssetDatabase.CreateFolder(R.TrimEnd('/'), d); }
        static void LoadMan() { man = JsonUtility.FromJson<Man>(File.ReadAllText(R + "Data/manifest.json")); }

        // ---------- import ----------
        static string[] only; // jika diisi, hanya import fail ini
        public static void ImportArt()
        {
            Dirs(); LoadMan();
            AssetDatabase.StartAssetEditing();
            try
            {
                foreach (var f in Directory.GetFiles(ART, "*.png"))
                {
                    string p = f.Replace('\\', '/'), n = Path.GetFileNameWithoutExtension(p); if (only != null && !only.Contains(n)) continue; var ti = (TextureImporter)AssetImporter.GetAtPath(p); if (ti == null) { Debug.LogWarning("tiada importer " + p); continue; }
                    ti.textureType = TextureImporterType.Sprite; ti.mipmapEnabled = false; ti.maxTextureSize = 4096; ti.textureCompression = TextureImporterCompression.Uncompressed; ti.alphaIsTransparency = true; ti.spritePixelsPerUnit = 32; ti.filterMode = FilterMode.Point; ti.wrapMode = TextureWrapMode.Clamp; ti.spriteImportMode = SpriteImportMode.Single; ti.npotScale = TextureImporterNPOTScale.None;
                    var s = new TextureImporterSettings(); ti.ReadTextureSettings(s); s.spriteMeshType = SpriteMeshType.FullRect; s.spriteExtrude = 0; s.spriteGenerateFallbackPhysicsShape = false; s.spriteAlignment = (int)SpriteAlignment.Center;
                    if (n.StartsWith("p_")) { var d = man.props.First(q => "p_" + q.name == n); if (d.frames > 1) { ti.spriteImportMode = SpriteImportMode.Multiple; Slice(ti, n, d.w, d.h, d.frames, 1, d.px, d.py, d.frames); } else { s.spriteAlignment = (int)SpriteAlignment.Custom; s.spritePivot = new Vector2(d.px, d.py); } if (n == "p_spikes") s.wrapMode = TextureWrapMode.Repeat; }
                    else if (n.StartsWith("c_")) { var d = man.chars.First(q => "c_" + q.name == n); ti.spriteImportMode = SpriteImportMode.Multiple; Slice(ti, n, d.cw, d.ch, d.cols, d.rows, d.px, d.py, d.cols * d.rows); }
                    else if (n.StartsWith("tiles_")) { ti.spriteImportMode = SpriteImportMode.Multiple; Slice(ti, n, 32, 32, 16, 12, .5f, .5f, 192); }
                    else if (n.StartsWith("ui_")) { ti.filterMode = FilterMode.Bilinear; ti.spritePixelsPerUnit = 100; if (n == "ui_panel") s.spriteBorder = Vector4.one * 30; if (n.StartsWith("ui_button")) s.spriteBorder = new Vector4(26, 24, 26, 24); if (n == "ui_bar") s.spriteBorder = new Vector4(16, 14, 16, 14); if (n == "ui_key") s.spriteBorder = Vector4.one * 16; }
                    else if (n.StartsWith("fx_")) { if (n != "fx_dot" && n != "fx_leaf" && n != "fx_star") ti.filterMode = FilterMode.Bilinear; if (n == "fx_noise") { s.wrapMode = TextureWrapMode.Repeat; s.sRGBTexture = false; } }
                    else if (n.Contains("_bg") || n.StartsWith("mist") || n.Contains("wires") || n.Contains("rays") || n == "under_wall") s.wrapMode = TextureWrapMode.Repeat;
                    s.filterMode = ti.filterMode; s.spriteMode = (int)ti.spriteImportMode; s.spritePixelsPerUnit = ti.spritePixelsPerUnit; ti.SetTextureSettings(s); EditorUtility.SetDirty(ti); ti.SaveAndReimport();
                }
            }
            finally { AssetDatabase.StopAssetEditing(); }
            foreach (var c in man.chars) if (only == null || only.Contains("c_" + c.name)) FixIds(ART + "c_" + c.name + ".png"); foreach (var q in man.props) if (q.frames > 1 && (only == null || only.Contains("p_" + q.name))) FixIds(ART + "p_" + q.name + ".png");
            if (only == null) foreach (var f in Directory.GetFiles(R + "Audio", "*.ogg"))
            {
                var ai = (AudioImporter)AssetImporter.GetAtPath(f.Replace('\\', '/')); bool m = f.Contains("mus_") || f.Contains("amb_"); var st = ai.defaultSampleSettings; st.loadType = m ? AudioClipLoadType.Streaming : AudioClipLoadType.DecompressOnLoad; st.compressionFormat = AudioCompressionFormat.Vorbis; st.quality = .75f; ai.defaultSampleSettings = st; ai.SaveAndReimport();
            }
            AssetDatabase.Refresh(); Debug.Log("ImportArt selesai");
        }
        // Bingkai baharu yang ditambah pada helaian lama mendapat ID 0; beri ID tetap supaya rujukan tidak hilang
        static void FixIds(string path)
        {
            var ti = AssetImporter.GetAtPath(path); if (!ti) return; var so = new SerializedObject(ti); int n = 0; Func<string, long> id = nm => { ulong h = 14695981039346656037UL; foreach (char ch in nm) h = (h ^ ch) * 1099511628211UL; return (long)h; };
            var sp = so.FindProperty("m_SpriteSheet.m_Sprites"); for (int i = 0; sp != null && i < sp.arraySize; i++) { var e = sp.GetArrayElementAtIndex(i); var q = e.FindPropertyRelative("m_InternalID"); if (q != null && q.longValue == 0) { q.longValue = id(e.FindPropertyRelative("m_Name").stringValue); n++; } }
            var tb = so.FindProperty("m_SpriteSheet.m_NameFileIdTable"); for (int i = 0; tb != null && i < tb.arraySize; i++) { var e = tb.GetArrayElementAtIndex(i); var q = e.FindPropertyRelative("second"); if (q != null && q.longValue == 0) q.longValue = id(e.FindPropertyRelative("first").stringValue); }
            if (n > 0) { so.ApplyModifiedPropertiesWithoutUndo(); EditorUtility.SetDirty(ti); ti.SaveAndReimport(); Debug.Log("ID sprite dibaiki: " + path + " " + n); }
        }
#pragma warning disable 618
        static void Slice(TextureImporter ti, string n, int w, int h, int cols, int rows, float px, float py, int count)
        {
            var l = new List<SpriteMetaData>(); for (int i = 0; i < count; i++) l.Add(new SpriteMetaData { name = n + "_" + i, rect = new Rect((i % cols) * w, (rows - 1 - i / cols) * h, w, h), alignment = (int)SpriteAlignment.Custom, pivot = new Vector2(px, py) }); ti.spritesheet = l.ToArray();
        }
#pragma warning restore 618
        static Sprite S(string n) { var s = AssetDatabase.LoadAssetAtPath<Sprite>(ART + n + ".png"); if (!s) Debug.LogError("sprite tiada: " + n); return s; }
        static Sprite[] SS(string n) { return AssetDatabase.LoadAllAssetsAtPath(ART + n + ".png").OfType<Sprite>().OrderBy(s => int.Parse(s.name.Substring(s.name.LastIndexOf('_') + 1))).ToArray(); }
        static T Asset<T>(string path) where T : ScriptableObject { var a = AssetDatabase.LoadAssetAtPath<T>(path); if (!a) { a = ScriptableObject.CreateInstance<T>(); AssetDatabase.CreateAsset(a, path); } return a; }
        static Material Mat(string n, string sh) { string p = GEN + n + ".mat"; var m = AssetDatabase.LoadAssetAtPath<Material>(p); if (!m) { m = new Material(Shader.Find(sh)); AssetDatabase.CreateAsset(m, p); } else m.shader = Shader.Find(sh); return m; }
        static AnimSet Set(string n) { return AssetDatabase.LoadAssetAtPath<AnimSet>(GEN + n + ".asset"); }

        // ---------- aset ----------
        static void Load()
        {
            LoadMan(); mSprite = Mat("ER_Sprite", "Echoes/Sprite"); mSway = Mat("ER_Sway", "Echoes/Sprite"); mSway.SetFloat("_Sway", .09f); mLight = Mat("ER_Light", "Echoes/Additive"); mAdd = Mat("ER_Glow", "Echoes/Additive"); mAdd.SetFloat("_Boost", 1.6f); mFog = Mat("ER_Fog", "Echoes/Fog"); mLava = Mat("ER_Lava", "Echoes/Lava");
            var nz = AssetDatabase.LoadAssetAtPath<Texture2D>(ART + "fx_noise.png"); mFog.SetTexture("_Noise", nz); mLava.SetTexture("_Noise", nz);
            fHead = AssetDatabase.LoadAssetAtPath<Font>(R + "Fonts/Cinzel-SemiBold.ttf"); fBody = AssetDatabase.LoadAssetAtPath<Font>(R + "Fonts/AlegreyaSans-Medium.ttf"); fBodyB = AssetDatabase.LoadAssetAtPath<Font>(R + "Fonts/AlegreyaSans-Bold.ttf");
            string sp = GEN + "Slick.physicsMaterial2D"; slick = AssetDatabase.LoadAssetAtPath<PhysicsMaterial2D>(sp); if (!slick) { slick = new PhysicsMaterial2D { friction = 0, bounciness = 0 }; AssetDatabase.CreateAsset(slick, sp); }
            refs = AssetDatabase.LoadAssetAtPath<Refs>(R + "Resources/EchoRefs.asset");
        }
        public static void BuildAssets()
        {
            Dirs(); Load(); Layers();
            foreach (var c in man.chars) { var a = Asset<AnimSet>(GEN + "Anim_" + c.name + ".asset"); var sp = SS("c_" + c.name); a.clips = c.anims.Select(d => new AnimClipData { name = d.name, fps = d.fps, loop = d.loop == 1, frames = sp.Skip(d.start).Take(d.count).ToArray() }).ToArray(); EditorUtility.SetDirty(a); }
            foreach (var p in man.props) if (p.frames > 1) { var a = Asset<AnimSet>(GEN + "Anim_" + p.name + ".asset"); a.clips = new[] { new AnimClipData { name = "idle", fps = p.fps, loop = true, frames = SS("p_" + p.name) } }; EditorUtility.SetDirty(a); }
            foreach (var t in new[] { "forest", "city" }) { var a = Asset<AutoTile>(GEN + "AutoTile_" + t + ".asset"); a.sprites = SS("tiles_" + t); a.index = man.autotile; EditorUtility.SetDirty(a); }
            refs = Asset<Refs>(R + "Resources/EchoRefs.asset"); refs.spriteMat = mSprite; refs.lightMat = mLight; refs.addMat = mAdd; refs.fogMat = mFog; refs.composite = Shader.Find("Hidden/Echoes/Composite"); refs.light = S("fx_light"); refs.soft = S("fx_soft"); refs.ring = S("fx_ring"); refs.smoke = S("fx_smoke"); refs.dot = S("fx_dot"); refs.leaf = S("fx_leaf"); refs.spark = S("fx_spark"); refs.slash = S("fx_slash"); refs.star = S("fx_star");
            refs.lightshot = SS("p_lightshot"); refs.bolt = SS("p_bolt"); refs.shock = SS("p_shock"); refs.arrow = new[] { S("p_arrow") }; refs.clips = Directory.GetFiles(R + "Audio", "*.ogg").Select(f => AssetDatabase.LoadAssetAtPath<AudioClip>(f.Replace('\\', '/'))).ToArray();
            EditorUtility.SetDirty(refs); AssetDatabase.SaveAssets(); refs.dimling = Proto("dimling"); refs.health = Proto("health"); EditorUtility.SetDirty(refs); AssetDatabase.SaveAssets(); Debug.Log("BuildAssets selesai");
        }
        static void Layers() { var o = new SerializedObject(AssetDatabase.LoadAllAssetsAtPath("ProjectSettings/TagManager.asset")[0]); var l = o.FindProperty("layers"); l.GetArrayElementAtIndex(8).stringValue = "Lighting"; l.GetArrayElementAtIndex(9).stringValue = "EnemyR"; o.ApplyModifiedProperties(); }

        // ---------- pembantu ----------
        static GameObject Go(string n, Transform p = null, Vector3 pos = default(Vector3)) { var g = new GameObject(n); if (p) g.transform.SetParent(p, false); g.transform.localPosition = pos; return g; }
        static SpriteRenderer Spr(GameObject g, Sprite s, int order, Material m = null) { var r = g.AddComponent<SpriteRenderer>(); r.sprite = s; r.sharedMaterial = m ? m : mSprite; r.sortingOrder = order; return r; }
        static LightGlow Glow(Transform p, Vector3 at, Color c, float rad, float inten = 1, float flick = .06f) { var g = Go("Light", p, at); g.layer = Lay.Light; var r = Spr(g, S("fx_light"), 0, mLight); r.color = c; g.transform.localScale = Vector3.one * (rad / 4f); var l = g.AddComponent<LightGlow>(); l.intensity = inten; l.flicker = flick; return l; }
        static Transform Gfx(GameObject o, string set, int order, out SpriteAnim an, out SpriteFx fx, string clip = "idle") { var g = Go("Gfx", o.transform); var st = Set("Anim_" + set); Spr(g, st.clips[0].frames[0], order); an = g.AddComponent<SpriteAnim>(); an.set = st; an.startClip = clip; fx = g.AddComponent<SpriteFx>(); return g.transform; }
        static BoxCollider2D Trig(GameObject g, float w, float h, float oy = 0) { var b = g.AddComponent<BoxCollider2D>(); b.isTrigger = true; b.size = new Vector2(w, h); b.offset = new Vector2(0, oy); return b; }
        static Rigidbody2D Body(GameObject g, RigidbodyType2D t) { var r = g.AddComponent<Rigidbody2D>(); r.bodyType = t; return r; }
        static readonly Color Gold = new Color(1f, .74f, .38f), Cyan = new Color(.35f, .85f, 1f), Warm = new Color(1f, .6f, .28f), Red = new Color(1f, .28f, .3f);
        static Line[] Lines(string s) { return string.IsNullOrEmpty(s) ? new Line[0] : s.Split('\n').Select(l => l.Split('|')).Select(a => new Line(a[0], a[1], a[2])).ToArray(); }

        // Cipta prefab sekali sahaja bagi setiap jenis
        static GameObject Proto(string t) { GameObject p; if (protos.TryGetValue(t, out p) && p) return p; var g = Make(t); if (!g) return null; string path = PRE + t + ".prefab"; p = PrefabUtility.SaveAsPrefabAsset(g, path); UnityEngine.Object.DestroyImmediate(g); protos[t] = p; return p; }
        static void EnemyBase(GameObject g, string set, EnemyKind k, int hp, float w, float h, int dmg) { g.layer = Lay.Enemy; Body(g, RigidbodyType2D.Dynamic).collisionDetectionMode = CollisionDetectionMode2D.Continuous; var c = g.AddComponent<CapsuleCollider2D>(); c.size = new Vector2(w, h); c.offset = new Vector2(0, k == EnemyKind.Gagak ? 0 : h / 2); c.sharedMaterial = slick; var e = g.AddComponent<Enemy>(); e.kind = k; e.hp = hp; e.attackDamage = dmg; e.gfx = Gfx(g, set, 10, out e.anim, out e.fx); }
        static GameObject Make(string t)
        {
            var g = new GameObject(t); Enemy e; string th = t.EndsWith("_city") ? "city" : "forest";
            switch (t)
            {
                case "player":
                    {
                        g.layer = Lay.Player; g.tag = "Player"; Body(g, RigidbodyType2D.Dynamic); var c = g.AddComponent<CapsuleCollider2D>(); c.size = new Vector2(.62f, 1.5f); c.offset = new Vector2(0, .76f); c.sharedMaterial = slick; var p = g.AddComponent<Player>(); p.gfx = Gfx(g, "lior", 20, out p.anim, out p.fx); Glow(g.transform, new Vector3(0, .9f, 0), new Color(.95f, .72f, .5f), 2.6f, .32f, .02f); return g;
                    }
                case "lantern": { Spr(g, SS("p_lantern")[0], 21); var a = g.AddComponent<SpriteAnim>(); a.set = Set("Anim_lantern"); var f = g.AddComponent<LanternFollow>(); f.glow = Glow(g.transform, Vector3.zero, Gold, 8f, .8f, .05f); return g; }
                case "moti": EnemyBase(g, "moti", EnemyKind.Moti, 75, .7f, 1.7f, 15); e = g.GetComponent<Enemy>(); e.range = 2.3f; e.chase = 3.2f; Glow(g.transform, new Vector3(0, 1.5f), new Color(.7f, .7f, 1f), 1.6f, .3f); return g;
                case "perisai": EnemyBase(g, "perisai", EnemyKind.Perisai, 100, .75f, 1.7f, 18); e = g.GetComponent<Enemy>(); e.range = 2f; e.chase = 2.2f; e.cooldown = 1.6f; Glow(g.transform, new Vector3(0, 1.5f), new Color(.5f, 1f, .7f), 1.6f, .3f); return g;
                case "pemanah": EnemyBase(g, "pemanah", EnemyKind.Pemanah, 50, .65f, 1.65f, 12); e = g.GetComponent<Enemy>(); e.range = 9; e.sight = 11; e.chase = 3.4f; e.cooldown = 1.9f; Glow(g.transform, new Vector3(0, 1.4f), new Color(.6f, .6f, 1f), 1.6f, .3f); return g;
                case "dimling": EnemyBase(g, "dimling", EnemyKind.Dimling, 50, .9f, .7f, 12); e = g.GetComponent<Enemy>(); e.walk = 1.1f; e.chase = 2.4f; e.range = 2.4f; e.sight = 6.5f; e.light2x = true; Glow(g.transform, new Vector3(0, .5f), new Color(.7f, .35f, 1f), 1.8f, .55f); return g;
                case "gagak": EnemyBase(g, "gagak", EnemyKind.Gagak, 40, .7f, .7f, 10); e = g.GetComponent<Enemy>(); e.chase = 4.2f; e.sight = 9; e.touch = 12; Glow(g.transform, Vector3.zero, new Color(.8f, .4f, 1f), 1.6f, .5f); return g;
                case "echo": case "health": case "wing": case "dash":
                    {
                        Trig(g, 1, 1.2f); var p = g.AddComponent<Pickup>(); p.kind = t == "echo" ? PickupKind.Echo : t == "health" ? PickupKind.Health : t == "wing" ? PickupKind.DoubleJump : PickupKind.Dash; Spr(g, SS("p_" + t)[0], 15); g.AddComponent<SpriteAnim>().set = Set("Anim_" + t); g.GetComponent<SpriteAnim>().randomStart = true;
                        Color c = t == "echo" ? Cyan : t == "health" ? new Color(.3f, 1f, .5f) : t == "wing" ? new Color(.6f, .5f, 1f) : Gold; Glow(g.transform, Vector3.zero, c, t == "echo" ? 2.4f : 3.2f, .85f, .1f); var h = Go("Halo", g.transform); var hr = Spr(h, S("fx_soft"), 14, mAdd); hr.color = c * .35f; return g;
                    }
                case "checkpoint": { Trig(g, 1.6f, 2.6f, 1.3f); var c = g.AddComponent<Checkpoint>(); var sp = SS("p_lamp"); c.off = sp[0]; c.on = sp[1]; c.sr = Spr(g, sp[0], -2); c.glow = Glow(g.transform, new Vector3(0, 2.65f), Gold, 7, 1, .05f); return g; }
                case "brazier": { g.layer = Lay.Enemy; Trig(g, 1.1f, 1.5f, .75f); var b = g.AddComponent<Brazier>(); Spr(g, S("p_brazier"), 2); var f = Go("Flame", g.transform, new Vector3(0, .85f)); Spr(f, SS("p_flame")[0], 3); f.AddComponent<SpriteAnim>().set = Set("Anim_flame"); b.flame = f; b.glow = Glow(g.transform, new Vector3(0, 1.4f), Warm, 5.5f, 1, .14f); return g; }
                case "door": { g.layer = Lay.Ground; var b = g.AddComponent<BoxCollider2D>(); b.size = new Vector2(1, 4.06f); b.offset = new Vector2(0, 2.03f); g.AddComponent<Door>(); Spr(g, S("p_door"), -5); return g; }
                case "plat_forest": case "plat_city": case "mover_forest": case "mover_city":
                    {
                        g.layer = Lay.Ground; Spr(g, S("p_plat_" + th), 1); var b = g.AddComponent<BoxCollider2D>(); b.size = new Vector2(3f, .3f); b.offset = new Vector2(0, -.15f); b.usedByEffector = true; var f = g.AddComponent<PlatformEffector2D>(); f.surfaceArc = 150; f.useSideFriction = false; if (t.StartsWith("mover")) { Body(g, RigidbodyType2D.Kinematic).interpolation = RigidbodyInterpolation2D.Interpolate; g.AddComponent<MovingPlatform>(); }
                        return g;
                    }
                case "crumble_forest": case "crumble_city": { g.layer = Lay.Ground; var v = Go("Gfx", g.transform); Spr(v, S("p_crumble_" + th), 1); var b = g.AddComponent<BoxCollider2D>(); b.size = new Vector2(2f, .35f); b.offset = new Vector2(0, -.18f); b.usedByEffector = true; var f = g.AddComponent<PlatformEffector2D>(); f.surfaceArc = 150; f.useSideFriction = false; g.AddComponent<Crumble>(); return g; }
                case "stalactite": { var f = g.AddComponent<FallingSpike>(); f.damage = 20; Spr(g, S("p_stalactite"), -1); return g; }
                case "bunny": { var c = g.AddComponent<Critter>(); c.gfx = Gfx(g, "arnab", 4, out c.anim, out c.fx); return g; }
                case "boss_guardian": case "boss_shade":
                    {
                        g.layer = Lay.Enemy; Body(g, RigidbodyType2D.Dynamic).collisionDetectionMode = CollisionDetectionMode2D.Continuous; var c = g.AddComponent<CapsuleCollider2D>(); c.size = new Vector2(1.3f, 3.3f); c.offset = new Vector2(0, 1.66f); c.sharedMaterial = slick; Boss b; if (t == "boss_guardian") { b = g.AddComponent<BossGuardian>(); b.bossName = "Shadow Guardian"; b.maxHp = 750; } else { var s = g.AddComponent<BossShade>(); b = s; b.bossName = "The Shade"; b.maxHp = 950; s.stalactite = Proto("stalactite"); }
                        b.gfx = Gfx(g, t == "boss_guardian" ? "guardian" : "shade", 12, out b.anim, out b.fx); b.gfx.localScale = Vector3.one * 2; Glow(g.transform, new Vector3(0, 2), t == "boss_guardian" ? new Color(.65f, .4f, 1f) : Red, 5, .7f, .1f); return g;
                    }
            }
            UnityEngine.Object.DestroyImmediate(g); return null;
        }
        static GameObject Put(string t, float x, float y, Transform p) { var g = (GameObject)PrefabUtility.InstantiatePrefab(Proto(t)); g.transform.SetParent(p, false); g.transform.position = new Vector3(x, y, 0); return g; }

        // ---------- scene ----------
        public static void BuildScenes()
        {
            Load(); protos.Clear(); if (EditorSceneManager.GetActiveScene().isDirty) EditorSceneManager.SaveOpenScenes();
            Rename("ER_MainMenu", Scenes.Menu); Rename("ER_Level1_ForestOfMemories", Scenes.Level1); Rename("ER_Level2_VillageOfSilence", Scenes.Level2);
            BuildLevel("level1", Scenes.Level1, Scenes.Level1Boss); BuildLevel("level1_boss", Scenes.Level1Boss, Scenes.Level2); BuildLevel("level2", Scenes.Level2, Scenes.Level2Boss); BuildLevel("level2_boss", Scenes.Level2Boss, Scenes.Menu); BuildMenu(); BuildList();
        }
        static void BuildList()
        {
            var l = new List<EditorBuildSettingsScene>(); foreach (var n in new[] { Scenes.Menu, Scenes.Opening, Scenes.Level1, Scenes.Level1Boss, Scenes.Level2, Scenes.Level2Boss, Scenes.Ending }) if (File.Exists(SCN + n + ".unity")) l.Add(new EditorBuildSettingsScene(SCN + n + ".unity", true)); foreach (var s in EditorBuildSettings.scenes) if (!s.path.StartsWith(SCN) && File.Exists(s.path)) l.Add(new EditorBuildSettingsScene(s.path, false)); EditorBuildSettings.scenes = l.ToArray(); AssetDatabase.SaveAssets(); Debug.Log("BuildScenes selesai");
        }
        static void Rename(string a, string b) { if (File.Exists(SCN + a + ".unity") && !File.Exists(SCN + b + ".unity")) { string e = AssetDatabase.MoveAsset(SCN + a + ".unity", SCN + b + ".unity"); if (e != "") Debug.LogError(e); } }
        static Camera Cam(Color bg, Color ambient, float sat) { var g = Go("Main Camera", null, new Vector3(0, 0, -10)); g.tag = "MainCamera"; var c = g.AddComponent<Camera>(); c.orthographic = true; c.orthographicSize = 5.625f; c.clearFlags = CameraClearFlags.SolidColor; c.backgroundColor = bg; c.nearClipPlane = .1f; c.farClipPlane = 60; c.allowHDR = true; c.allowMSAA = false; g.AddComponent<AudioListener>(); var l = g.AddComponent<EchoLighting>(); l.shader = Shader.Find("Hidden/Echoes/Composite"); l.ambient = ambient; l.saturation = sat; return c; }
        static void Layer(Transform p, string sp, int order, float fx, float fy, float by, float refY, float scroll = 0, float alpha = 1) { var g = Go("BG_" + sp, p); var r = Spr(g, S(sp), order); r.drawMode = SpriteDrawMode.Tiled; r.tileMode = SpriteTileMode.Continuous; r.size = new Vector2(120, 12.5f); r.color = new Color(1, 1, 1, alpha); var q = g.AddComponent<Parallax>(); q.factorX = fx; q.factorY = fy; q.baseY = by; q.refY = refY; q.scroll = scroll; }
        static void Backdrop(string th, float refY)
        {
            var p = Go("Background").transform;
            if (th == "forest") { Layer(p, "forest_bg0", -100, .99f, 1, 0, refY); Layer(p, "forest_bg1", -95, .92f, .96f, -.3f, refY); Layer(p, "forest_bg2", -90, .78f, .9f, .2f, refY); Layer(p, "mist", -88, .7f, .88f, -.5f, refY, .35f, .75f); Layer(p, "forest_rays", -86, .7f, .95f, .6f, refY, .08f, .9f); Layer(p, "forest_bg3", -80, .55f, .82f, .4f, refY); }
            else { Layer(p, "city_bg0", -100, .99f, 1, 0, refY); Layer(p, "city_bg1", -95, .92f, .97f, 0, refY); Layer(p, "city_bg2", -90, .8f, .92f, -.6f, refY); Layer(p, "city_wires", -85, .7f, .88f, .2f, refY); Layer(p, "city_bg3", -80, .6f, .84f, -1.3f, refY); }
        }
        static ParticleSystem Amb(Transform p, string n, Sprite s, Material m, Color a, Color b, float size, float rate, Vector2 vel, float noise, float life, int order)
        {
            var g = Go(n, p); var ps = g.AddComponent<ParticleSystem>(); var mn = ps.main; mn.startLifetime = life; mn.startSpeed = 0; mn.startSize = new ParticleSystem.MinMaxCurve(size * .6f, size * 1.4f); mn.startColor = new ParticleSystem.MinMaxGradient(a, b); mn.simulationSpace = ParticleSystemSimulationSpace.World; mn.maxParticles = 400; mn.prewarm = true; mn.startRotation = new ParticleSystem.MinMaxCurve(0, 6.28f); var e = ps.emission; e.rateOverTime = rate; var sh = ps.shape; sh.shapeType = ParticleSystemShapeType.Box; sh.scale = new Vector3(28, 14, 1); var v = ps.velocityOverLifetime; v.enabled = true; v.space = ParticleSystemSimulationSpace.World; v.x = new ParticleSystem.MinMaxCurve(vel.x * .6f, vel.x * 1.4f); v.y = new ParticleSystem.MinMaxCurve(vel.y * .6f, vel.y * 1.4f); v.z = new ParticleSystem.MinMaxCurve(0, 0); var no = ps.noise; no.enabled = noise > 0; no.strength = noise; no.frequency = .4f; var c = ps.colorOverLifetime; c.enabled = true; var gr = new Gradient(); gr.SetKeys(new[] { new GradientColorKey(Color.white, 0), new GradientColorKey(Color.white, 1) }, new[] { new GradientAlphaKey(0, 0), new GradientAlphaKey(1, .25f), new GradientAlphaKey(1, .7f), new GradientAlphaKey(0, 1) }); c.color = gr; if (n == "Leaves") { var ro = ps.rotationOverLifetime; ro.enabled = true; ro.z = new ParticleSystem.MinMaxCurve(-2, 2); }
            var r = g.GetComponent<ParticleSystemRenderer>(); string mp = GEN + "ER_P_" + n + ".mat"; var mt = AssetDatabase.LoadAssetAtPath<Material>(mp); if (!mt) { mt = new Material(m); AssetDatabase.CreateAsset(mt, mp); } mt.mainTexture = s.texture; r.sharedMaterial = mt; r.sortingOrder = order; return ps;
        }
        static void AmbientFx(string th)
        {
            var a = Go("Ambience"); a.AddComponent<Ambience>(); var t = a.transform;
            if (th == "forest") { Amb(t, "Leaves", S("fx_leaf"), mSprite, new Color(.35f, .7f, .55f, .8f), new Color(.6f, .8f, .5f, .8f), .2f, 5, new Vector2(-1.1f, -.8f), .6f, 9, 30); Amb(t, "Fireflies", S("fx_dot"), mAdd, new Color(.7f, 1f, .5f, .9f), new Color(1f, .9f, .4f, .9f), .11f, 6, new Vector2(.1f, .15f), .9f, 6, 31); }
            else { Amb(t, "Ash", S("fx_dot"), mSprite, new Color(.65f, .5f, .6f, .6f), new Color(.3f, .22f, .35f, .7f), .1f, 14, new Vector2(-.9f, -.7f), .5f, 10, 30); Amb(t, "Cinders", S("fx_dot"), mAdd, new Color(1f, .45f, .15f, .9f), new Color(1f, .7f, .3f, .9f), .09f, 9, new Vector2(-.6f, .8f), .9f, 7, 31); }
        }

        static void BuildLevel(string file, string scene, string next)
        {
            var d = JsonUtility.FromJson<LevelD>(File.ReadAllText(R + "Data/" + file + ".json")); bool F = d.theme == "forest"; var sc = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single); var spawn = d.ents.First(e => e.t == "spawn");
            var cam = Cam(F ? new Color(.05f, .07f, .16f) : new Color(.1f, .04f, .12f), F ? new Color(.68f, .74f, .98f) : new Color(.86f, .68f, .8f), 1); var rig = cam.gameObject.AddComponent<CameraRig>(); rig.bounds = new Rect(d.bx, d.by, d.bw, d.bh);
            var lm = Go("LevelManager").AddComponent<LevelManager>(); lm.levelId = d.id; lm.title = d.title; lm.subtitle = d.sub; lm.music = d.music; lm.nextScene = next; lm.windAmbience = true; lm.totalEchoes = d.totalE; lm.totalSouls = d.totalS; lm.minSat = F ? .45f : .5f;
            Backdrop(d.theme, spawn.y + 3); AmbientFx(d.theme);
            // peta jubin
            var grid = Go("Grid").AddComponent<Grid>(); var tg = Go("Ground", grid.transform); tg.layer = Lay.Ground; tg.tag = "Ground"; var tm = tg.AddComponent<Tilemap>(); var tr = tg.AddComponent<TilemapRenderer>(); tr.sharedMaterial = mSprite; tr.sortingOrder = 0; var tile = AssetDatabase.LoadAssetAtPath<AutoTile>(GEN + "AutoTile_" + d.theme + ".asset");
            const int M = 12; int W = d.w + M * 2, H = d.h + M; var arr = new TileBase[W * H]; for (int y = 0; y < H; y++) for (int x = 0; x < W; x++) { int sx = Mathf.Clamp(x - M, 0, d.w - 1), sy = Mathf.Clamp(y - M, 0, d.h - 1); if (d.rows[sy][sx] == '#') arr[y * W + x] = tile; }
            tm.SetTilesBlock(new BoundsInt(-M, -M, 0, W, H, 1), arr); var rb = Body(tg, RigidbodyType2D.Static); var tc = tg.AddComponent<TilemapCollider2D>(); tc.usedByComposite = true; var cc = tg.AddComponent<CompositeCollider2D>(); cc.geometryType = CompositeCollider2D.GeometryType.Polygons; cc.sharedMaterial = slick;
            foreach (var u in d.under ?? new RectD[0]) { var g = Go("BackWall", null, new Vector3(u.x + u.w / 2, u.y + u.h / 2)); var r = Spr(g, S("under_wall"), -60); r.drawMode = SpriteDrawMode.Tiled; r.size = new Vector2(u.w, u.h); }
            Transform world = Go("World").transform, deco = Go("Decor", world).transform, foes = Go("Enemies", world).transform, items = Go("Items", world).transform, npcs = Go("NPCs", world).transform, haz = Go("Hazards", world).transform, zones = Go("Zones", world).transform;
            var gates = new Dictionary<string, PuzzleGate>(); var br = new Dictionary<string, List<Brazier>>(); var doors = new Dictionary<string, List<Door>>(); var gateEnt = new List<Ent>(); Ent arenaE = null, areaE = null; Boss boss = null; EmotionCapsule cap = null; var rewards = new List<GameObject>(); GameObject go;
            foreach (var e in d.ents)
            {
                switch (e.t)
                {
                    case "spawn": Put("player", e.x, e.y + .02f, null); Put("lantern", e.x - 1, e.y + 2, null); break;
                    case "moti": case "perisai": case "pemanah": case "dimling": case "gagak": Put(e.t, e.x, e.y + .05f, foes); break;
                    case "echo": case "health": go = Put(e.t, e.x, e.y, items); go.GetComponent<Pickup>().id = e.id; break;
                    case "wing": case "dash": go = Put(e.t, e.x, e.y, items); if (e.id.Contains("_boss")) { go.GetComponent<Pickup>().id = e.id.Replace("_boss", "_dash"); rewards.Add(go); } else go.GetComponent<Pickup>().id = e.id; break;
                    case "checkpoint": Put(e.t, e.x, e.y, items); break;
                    case "bunny": Put(e.t, e.x, e.y, deco); break;
                    case "plat": Put("plat_" + d.theme, e.x, e.y, world); break;
                    case "crumble": Put("crumble_" + d.theme, e.x, e.y, world); break;
                    case "mover": go = Put("mover_" + d.theme, e.x, e.y, world); go.GetComponent<MovingPlatform>().travel = new Vector2(e.w, e.h); break;
                    case "stalactite": Put(e.t, e.x, e.y + .05f, haz); break;
                    case "brazier": { go = Put(e.t, e.x, e.y, world); var b = go.GetComponent<Brazier>(); b.order = e.n; if (!br.ContainsKey(e.id)) br[e.id] = new List<Brazier>(); br[e.id].Add(b); bool ord = d.ents.Any(q => q.t == "gate" && q.id == e.id && q.n == 1); if (ord) for (int i = 0; i < e.n; i++) { var dt = Go("Count", go.transform, new Vector3((i - (e.n - 1) * .5f) * .42f, 2.35f)); var r = Spr(dt, S("fx_dot"), 50, mAdd); r.color = Gold; dt.transform.localScale = Vector3.one * 1.1f; } break; }
                    case "gate": { go = Put("door", e.x, e.y, world); var q = go.AddComponent<PuzzleGate>(); q.door = go.GetComponent<Door>(); q.id = d.id + "_" + e.id; q.ordered = e.n == 1; gates[e.id] = q; break; }
                    case "door": { go = Put("door", e.x, e.y, world); var q = go.GetComponent<Door>(); q.startOpen = e.x < d.ents.First(a => a.t == "arena").x; if (!doors.ContainsKey(e.id)) doors[e.id] = new List<Door>(); doors[e.id].Add(q); break; }
                    case "arena": arenaE = e; break;
                    case "area": areaE = e; break;
                    case "boss_guardian": case "boss_shade": go = Put(e.t, e.x, e.y + .05f, foes); boss = go.GetComponent<Boss>(); boss.id = e.id; boss.outro = Lines(e.s2); break;
                    case "capsule": { go = Go("EmotionCapsule", world, new Vector3(e.x, e.y)); Trig(go, 2.4f, 3, 1.5f); cap = go.AddComponent<EmotionCapsule>(); var sp = SS("p_capsule"); cap.on = sp[1]; cap.sr = Spr(go, sp[0], 1); cap.glow = Glow(go.transform, new Vector3(0, 2.5f), Gold, 9); break; }
                    case "story": go = Go("Story", zones, new Vector3(e.x, e.y)); Trig(go, e.w, e.h); { var z = go.AddComponent<StoryZone>(); z.id = e.id; z.lines = Lines(e.s); } break;
                    case "hint": go = Go("Hint", zones, new Vector3(e.x, e.y)); Trig(go, e.w, e.h); go.AddComponent<StoryZone>().hint = e.s; break;
                    case "exit": go = Go("Exit", zones, new Vector3(e.x, e.y)); Trig(go, e.w, e.h); go.AddComponent<LevelExit>(); Glow(go.transform, Vector3.zero, Gold, 6); break;
                    case "pit": go = Go("Pit", haz, new Vector3(e.x, e.y)); Trig(go, e.w, e.h); go.AddComponent<PitZone>(); break;
                    case "kill": go = Go("KillZone", haz, new Vector3(e.x, e.y)); Trig(go, e.w, e.h); go.AddComponent<Hazard>().kill = true; break;
                    case "spikes": { go = Go("Spikes", haz, new Vector3(e.x, e.y)); var r = Spr(go, S("p_spikes"), 1); r.drawMode = SpriteDrawMode.Tiled; r.size = new Vector2(e.w, r.sprite.bounds.size.y); break; }
                    case "fire": { int n = Mathf.RoundToInt(e.w / 2f + .3f); for (int i = 0; i < n; i++) { go = Go("Fire", haz, new Vector3(e.x + (i - (n - 1) * .5f) * (e.w / n), e.y)); Spr(go, SS("p_fire")[0], 2); var a = go.AddComponent<SpriteAnim>(); a.set = Set("Anim_fire"); a.randomStart = true; Glow(go.transform, new Vector3(0, .8f), Warm, 5, .9f, .16f); } break; }
                    case "lava": { go = Go("Lava", haz, new Vector3(e.x, e.y)); var r = Spr(go, S("fx_noise"), -3, mLava); go.transform.localScale = new Vector3(e.w / 8f, e.h / 8f, 1); for (float x = -e.w / 2 + 1.5f; x < e.w / 2; x += 3.5f) { var gl = Glow(haz, new Vector3(e.x + x, e.y + e.h / 2 - .3f), new Color(1, .4f, .12f), 6, .85f, .1f); } break; }
                    case "wind": { go = Go("WindArea", zones, new Vector3(e.x, e.y)); Trig(go, e.w, e.h); var z = go.AddComponent<WindArea>(); z.fx = Amb(go.transform, "WindStreaks", S("fx_spark"), mAdd, new Color(.8f, .75f, .9f, .22f), new Color(1, .9f, .85f, .34f),   .07f, 90, new Vector2(-15, -2.5f), .4f, .85f, -6); var sh = z.fx.shape; sh.scale = new Vector3(e.w + 8, e.h, 1); sh.position = new Vector3(6, 0, 0); var rr = z.fx.GetComponent<ParticleSystemRenderer>(); rr.renderMode = ParticleSystemRenderMode.Stretch; rr.velocityScale = .09f; rr.lengthScale = 2; break; }
                    default:
                        if (e.t.StartsWith("npc_"))
                        {
                            go = Go(e.t, npcs, new Vector3(e.x, e.y)); var n = go.AddComponent<Npc>(); n.gfx = Gfx(go, e.t == "npc_survivor" ? "survivor" : e.t, 6, out n.anim, out n.fx); n.id = e.id.Contains("_soul") ? e.id : ""; n.needsLight = e.id.Contains("_soul"); n.before = Lines(e.s); n.after = Lines(e.s2); n.glow = Glow(go.transform, new Vector3(0, 1), e.t == "npc_guide" ? Cyan : Gold, 3.4f, .7f);
                            if (e.n == 1) { var h = Put("health", e.x + 1.9f, e.y + 1.4f, items); h.GetComponent<Pickup>().id = e.id + "_gift"; n.reward = h; }
                            if (e.id.Contains("_boss")) rewards.Add(go); break;
                        }
                        var pd = man.props.FirstOrDefault(q => q.name == e.t); if (pd == null) { Debug.LogWarning("entiti tidak dikenali " + e.t); break; }
                        go = Go(e.t, deco, new Vector3(e.x, e.y)); bool sway = e.t.StartsWith("grass") || e.t.StartsWith("fern"); var sr = Spr(go, pd.frames > 1 ? SS("p_" + e.t)[0] : S("p_" + e.t), e.z < 0 ? -20 + e.z * 5 : 25, sway ? mSway : null); sr.flipX = e.flip; if (e.z <= -4) sr.color = new Color(.62f, .68f, .86f);
                        if (e.t == "shroom") Glow(go.transform, new Vector3(0, .6f), Cyan, 2.8f, .75f, .1f); if (e.t == "lantern_red") Glow(go.transform, new Vector3(0, -.6f), Red + new Color(0, .25f, .1f), 3.4f, .8f, .1f); if (e.t == "lantern_string") for (int i = -1; i <= 1; i++) Glow(go.transform, new Vector3(i * 1.12f, -.5f), new Color(1, .5f, .3f), 2.8f, .7f, .12f); if (e.t == "rumah") Glow(go.transform, new Vector3(.4f, 1.8f), Warm, 3.2f, .8f, .1f); if (e.t == "gate_arch") Glow(go.transform, new Vector3(0, 3), Gold, 3.4f, .6f, .05f); break;
                }
            }
            foreach (var k in gates) k.Value.braziers = br[k.Key].OrderBy(b => b.order).ToArray(); foreach (var k in br) foreach (var b in k.Value) b.gate = gates[k.Key];
            if (arenaE != null) { var g = Go("BossArena", zones, new Vector3(arenaE.x, arenaE.y)); Trig(g, arenaE.w, arenaE.h); var a = g.AddComponent<Arena>(); a.area = new Rect(areaE.x, areaE.y, areaE.w, areaE.h); a.boss = boss; boss.arena = a; boss.intro = Lines(arenaE.s2); a.doors = doors[arenaE.id].ToArray(); a.rewards = rewards.ToArray(); a.capsule = cap; a.musicAfter = d.music; }
            // kabus rendah
            for (float x = 10; x < d.w; x += 26) { var ys = 0; int cx = Mathf.Clamp((int)x, 0, d.w - 1); for (int y = d.h - 2; y > 0; y--) if (d.rows[y - 1][cx] == '#' && d.rows[y][cx] != '#') { ys = y; break; } var g = Go("Fog", deco, new Vector3(x, ys + 1.6f)); var r = Spr(g, S("fx_noise"), -4, mFog); r.color = F ? new Color(.6f, .72f, .95f, .3f) : new Color(.85f, .42f, .4f, .26f); g.transform.localScale = new Vector3(32 / 8f, 5.5f / 8f, 1); }
            GameUI(d); Organise();
            // rekod semua perubahan pada instance prefab supaya tidak hilang semasa simpan
            foreach (var c in UnityEngine.Object.FindObjectsOfType<Transform>(true)) if (PrefabUtility.IsAnyPrefabInstanceRoot(c.gameObject)) { PrefabUtility.RecordPrefabInstancePropertyModifications(c.gameObject); PrefabUtility.RecordPrefabInstancePropertyModifications(c); }
            foreach (var c in UnityEngine.Object.FindObjectsOfType<MonoBehaviour>(true)) if (PrefabUtility.IsPartOfPrefabInstance(c)) { PrefabUtility.RecordPrefabInstancePropertyModifications(c); EditorUtility.SetDirty(c); }
            EditorSceneManager.MarkSceneDirty(sc); EditorSceneManager.SaveScene(sc, SCN + scene + ".unity"); Debug.Log("Level siap: " + scene + " entiti=" + d.ents.Length);
        }

        // ---------- susun Hierarchy ----------
        static readonly Dictionary<string, string> Titles = new Dictionary<string, string> { { "echo", "Echo" }, { "health", "Health Fragment" }, { "wing", "Double Jump Fragment" }, { "dash", "Dash Fragment" }, { "checkpoint", "Lamp" }, { "moti", "Moti Guardian" }, { "perisai", "Shield Guardian" }, { "pemanah", "Archer" }, { "dimling", "Dimling" }, { "gagak", "Gloom Crow" }, { "stalactite", "Falling Spike" }, { "bunny", "Rabbit" }, { "brazier", "Brazier" }, { "door", "Door" }, { "npc_tok", "Tok Wan" }, { "npc_gong", "Ah Gong Wei" }, { "npc_suria", "Suria" }, { "npc_guide", "Penunggu" }, { "npc_survivor", "Survivor" }, { "player", "Lior" }, { "lantern", "Lantern" }, { "boss_guardian", "Shadow Guardian" }, { "boss_shade", "The Shade" }, { "lantern_red", "Red Lantern" }, { "lantern_string", "Lantern String" }, { "gate_arch", "Paifang Gate" }, { "rumah", "Rumah Kampung" }, { "wakaf", "Wakaf" } };
        static string GroupOf(GameObject g)
        {
            string n = g.name; if (n == "Main Camera" || n == "LevelManager" || n == "EventSystem") return "SYSTEM";
            if (n.StartsWith("UI_")) return "UI"; if (n == "Background" || n == "Ambience") return "ENVIRONMENT"; if (n == "Grid") return "ENVIRONMENT/Terrain"; if (n == "BackWall") return "ENVIRONMENT/Terrain"; if (n == "Fog") return "ENVIRONMENT/Fog";
            if (n == "player" || n == "lantern") return "CHARACTERS/Player"; if (g.GetComponent<Boss>()) return "CHARACTERS/Boss"; if (g.GetComponent<Npc>()) return "CHARACTERS/NPCs"; if (g.GetComponent<Enemy>()) return "CHARACTERS/Enemies";
            var p = g.GetComponent<Pickup>(); if (p) return p.kind == PickupKind.Echo ? "GAMEPLAY/Collectibles/Echoes" : p.kind == PickupKind.Health ? "GAMEPLAY/Collectibles/Health" : "GAMEPLAY/Collectibles/Abilities"; if (g.GetComponent<Checkpoint>()) return "GAMEPLAY/Checkpoints";
            if (g.GetComponent<PuzzleGate>() || g.GetComponent<Brazier>()) return "GAMEPLAY/Puzzles"; if (g.GetComponent<Door>() || g.GetComponent<Arena>()) return "GAMEPLAY/Boss Arena"; if (g.GetComponent<EmotionCapsule>()) return "GAMEPLAY/Boss Arena";
            if (g.GetComponent<MovingPlatform>()) return "GAMEPLAY/Platforms/Moving"; if (g.GetComponent<Crumble>()) return "GAMEPLAY/Platforms/Crumbling"; if (n.StartsWith("plat_")) return "GAMEPLAY/Platforms/Static";
            if (n == "Lava" || n == "Light") return "GAMEPLAY/Hazards/Lava"; if (n == "Fire") return "GAMEPLAY/Hazards/Fire"; if (n == "Spikes") return "GAMEPLAY/Hazards/Spikes"; if (n == "stalactite") return "GAMEPLAY/Hazards/Falling Spikes"; if (n == "Pit" || n == "KillZone") return "GAMEPLAY/Hazards/Pit Triggers"; if (n == "WindArea") return "GAMEPLAY/Hazards/Wind";
            if (n == "Story") return "GAMEPLAY/Triggers/Story"; if (n == "Hint") return "GAMEPLAY/Triggers/Hints"; if (n == "Exit") return "GAMEPLAY/Triggers"; if (g.GetComponent<Critter>()) return "ENVIRONMENT/Decor/Wildlife";
            if (n.StartsWith("grass") || n.StartsWith("fern") || n.StartsWith("bush") || n == "shroom") return "ENVIRONMENT/Decor/Plants"; if (n.StartsWith("tree")) return "ENVIRONMENT/Decor/Trees"; if (n.StartsWith("vine")) return "ENVIRONMENT/Decor/Vines"; if (n.StartsWith("rock") || n.StartsWith("rubble")) return "ENVIRONMENT/Decor/Rocks";
            if (n == "wakaf" || n == "rumah" || n == "shop" || n == "ruin" || n == "gate_arch") return "ENVIRONMENT/Decor/Buildings"; return "ENVIRONMENT/Decor/Props";
        }
        // Kumpulkan semua objek ke dalam folder yang jelas dan beri nama bernombor dari kiri ke kanan
        static void Organise()
        {
            var sc = EditorSceneManager.GetActiveScene(); var all = new List<Transform>(); var old = new List<GameObject>();
            foreach (var r in sc.GetRootGameObjects()) { if (r.name == "World") { old.Add(r); foreach (Transform c in r.transform) { if (new[] { "Decor", "Enemies", "Items", "NPCs", "Hazards", "Zones" }.Contains(c.name)) foreach (Transform x in c) all.Add(x); else all.Add(c); } } else all.Add(r.transform); }
            var made = new Dictionary<string, Transform>(); Func<string, Transform> get = null;
            get = path => { Transform t; if (made.TryGetValue(path, out t)) return t; int i = path.LastIndexOf('/'); t = new GameObject(i < 0 ? path : path.Substring(i + 1)).transform; if (i >= 0) t.SetParent(get(path.Substring(0, i)), false); made[path] = t; return t; };
            foreach (var s in new[] { "SYSTEM", "ENVIRONMENT", "ENVIRONMENT/Terrain", "CHARACTERS", "CHARACTERS/Player", "GAMEPLAY", "UI" }) get(s);
            var pairs = all.Select(t => new { t, g = GroupOf(t.gameObject), key = Key(t.gameObject) }).ToList(); var count = pairs.GroupBy(q => q.g + q.key).ToDictionary(q => q.Key, q => q.Count()); var seen = new Dictionary<string, int>();
            foreach (var q in pairs.OrderBy(q => q.g).ThenBy(q => q.key).ThenBy(q => q.t.position.x)) { q.t.SetParent(get(q.g), true); string k = q.g + q.key; int n; seen.TryGetValue(k, out n); seen[k] = ++n; if (!q.t.name.StartsWith("UI_") && q.g != "SYSTEM") q.t.name = count[k] > 1 ? q.key + " " + n.ToString("00") : q.key; }
            foreach (var o in old) UnityEngine.Object.DestroyImmediate(o); int si = 0; foreach (var s in new[] { "SYSTEM", "ENVIRONMENT", "CHARACTERS", "GAMEPLAY", "UI" }) made[s].SetSiblingIndex(si++);
            foreach (var s in made.Keys.OrderByDescending(k => k.Length).ToArray()) if (made[s].childCount == 0) UnityEngine.Object.DestroyImmediate(made[s].gameObject);
        }
        static string Key(GameObject g)
        {
            string n = g.name, v; if (n == "npc_mak") return g.GetComponent<Npc>().after[0].who; if (Titles.TryGetValue(n, out v)) return v; if (n == "Light") return "Lava Light"; if (n == "KillZone") return "Kill Zone"; if (n == "WindArea") return "Wind Zone"; if (n == "BossArena") return "Arena Trigger"; if (n == "EmotionCapsule") return "Emotion Capsule"; if (n == "Exit") return "Level Exit"; if (n == "BackWall") return "Back Wall"; if (g.GetComponent<MovingPlatform>()) return "Moving Platform"; if (g.GetComponent<Crumble>()) return "Crumbling Platform"; if (n.StartsWith("plat_")) return "Platform"; if (n == "Background" || n == "Ambience" || n == "Grid" || n == "Fog") return n;
            n = n.TrimEnd('0', '1', '2', '3', '4', '5', '6', '7', '8', '9'); return char.ToUpper(n[0]) + n.Substring(1);
        }

        // ---------- UI ----------
        static RectTransform UI(string n, Transform p, float ax, float ay, float bx, float by, float px, float py, Vector2 pos, Vector2 size) { var g = new GameObject(n, typeof(RectTransform)); g.layer = 5; g.transform.SetParent(p, false); var r = (RectTransform)g.transform; r.anchorMin = new Vector2(ax, ay); r.anchorMax = new Vector2(bx, by); r.pivot = new Vector2(px, py); r.anchoredPosition = pos; r.sizeDelta = size; return r; }
        static RectTransform Full(string n, Transform p) { return UI(n, p, 0, 0, 1, 1, .5f, .5f, Vector2.zero, Vector2.zero); }
        static RectTransform At(string n, Transform p, float ax, float ay, Vector2 pos, Vector2 size) { return UI(n, p, ax, ay, ax, ay, ax, ay, pos, size); }
        static Image Img(RectTransform r, string s, bool sliced = false, Color? c = null) { var i = r.gameObject.AddComponent<Image>(); if (s != null) i.sprite = S(s); if (sliced) i.type = Image.Type.Sliced; i.color = c ?? Color.white; i.raycastTarget = false; return i; }
        static Text Txt(RectTransform r, string s, Font f, int size, Color c, TextAnchor a = TextAnchor.MiddleCenter, bool wrap = false) { var t = r.gameObject.AddComponent<Text>(); t.font = f; t.fontSize = size; t.text = s; t.color = c; t.alignment = a; t.supportRichText = true; t.horizontalOverflow = wrap ? HorizontalWrapMode.Wrap : HorizontalWrapMode.Overflow; t.verticalOverflow = VerticalWrapMode.Overflow; t.raycastTarget = false; return t; }
        static Text Shadow(Text t) { var s = t.gameObject.AddComponent<Shadow>(); s.effectColor = new Color(.02f, .01f, .06f, .85f); s.effectDistance = new Vector2(2, -2); return t; }
        static readonly Color Cream = new Color(.97f, .93f, .84f), GoldT = new Color(1f, .82f, .5f), Dim = new Color(.74f, .72f, .86f);
        static Canvas Canv(string n, int order) { var g = new GameObject(n, typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster)); g.layer = 5; var c = g.GetComponent<Canvas>(); c.renderMode = RenderMode.ScreenSpaceOverlay; c.sortingOrder = order; var s = g.GetComponent<CanvasScaler>(); s.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize; s.referenceResolution = new Vector2(1920, 1080); s.matchWidthOrHeight = .5f; return c; }
        static void Events() { new GameObject("EventSystem", typeof(EventSystem), typeof(StandaloneInputModule)); }
        static Image Bar(RectTransform root, Vector2 pos, Vector2 size, out Image lag, Color c) { var b = At("Bar", root, 0, 1, pos, size); Img(b, "ui_bar", true); Image f = null; lag = null; for (int i = 0; i < 2; i++) { var r = Full(i == 0 ? "Lag" : "Fill", b); r.offsetMin = new Vector2(6, 6); r.offsetMax = new Vector2(-6, -6); var im = Img(r, "ui_fill"); im.type = Image.Type.Filled; im.fillMethod = Image.FillMethod.Horizontal; im.color = i == 0 ? new Color(1, .93f, .8f, .75f) : c; if (i == 0) lag = im; else f = im; } return f; }
        static Button Btn(Transform p, string label, Vector2 pos, UnityAction act, float w = 420) { var r = UI(label, p, .5f, .5f, .5f, .5f, .5f, .5f, pos, new Vector2(w, 74)); var im = Img(r, "ui_button", true); im.raycastTarget = true; var b = r.gameObject.AddComponent<Button>(); b.transition = Selectable.Transition.None; var nav = b.navigation; nav.mode = Navigation.Mode.Automatic; b.navigation = nav; if (act != null) UnityEventTools.AddPersistentListener(b.onClick, act); var t = Shadow(Txt(Full("Label", r), label, fHead, 30, Cream)); var f = r.gameObject.AddComponent<FancyButton>(); f.bg = im; f.label = t; f.normal = S("ui_button"); f.hot = S("ui_button_hot"); return b; }
        static CanvasGroup Grp(RectTransform r) { return r.gameObject.AddComponent<CanvasGroup>(); }
        static RectTransform Panel(Transform p, string title, Vector2 size) { var r = UI(title, p, .5f, .5f, .5f, .5f, .5f, .5f, Vector2.zero, size); Img(r, "ui_panel", true); Shadow(Txt(At("Title", r, .5f, 1, new Vector2(0, -44), new Vector2(600, 60)), title, fHead, 46, GoldT)); Img(At("Div", r, .5f, 1, new Vector2(0, -112), new Vector2(size.x * .72f, 24)), "ui_divider"); return r; }
        static Slider Sld(Transform p, string label, Vector2 pos, out Text val) { Txt(UI(label, p, .5f, .5f, .5f, .5f, 0, .5f, pos + new Vector2(-330, 0), new Vector2(200, 50)), label, fBodyB, 32, Cream, TextAnchor.MiddleLeft); var r = UI("Slider", p, .5f, .5f, .5f, .5f, 0, .5f, pos + new Vector2(-110, 0), new Vector2(340, 40)); var bg = Full("Bg", r); bg.offsetMin = new Vector2(0, 11); bg.offsetMax = new Vector2(0, -11); Img(bg, "ui_bar", true).raycastTarget = true; var fa = Full("FillArea", r); fa.offsetMin = new Vector2(5, 14); fa.offsetMax = new Vector2(-5, -14); var fl = Full("Fill", fa); Img(fl, "ui_fill", false, new Color(1, .74f, .38f)); var ha = Full("HandleArea", r); ha.offsetMin = new Vector2(16, 0); ha.offsetMax = new Vector2(-16, 0); var h = UI("Handle", ha, 0, 0, 0, 1, .5f, .5f, Vector2.zero, new Vector2(42, 2)); var hi = Img(h, "ui_knob"); hi.raycastTarget = true; var s = r.gameObject.AddComponent<Slider>(); s.fillRect = fl; s.handleRect = h; s.targetGraphic = hi; s.minValue = 0; s.maxValue = 1; val = Txt(UI("Val", p, .5f, .5f, .5f, .5f, 1, .5f, pos + new Vector2(340, 0), new Vector2(90, 50)), "", fBodyB, 30, GoldT, TextAnchor.MiddleRight); return s; }
        static SettingsPanel SettingsP(Transform p, UnityAction back, out Button first) { var r = Panel(p, "SETTINGS", new Vector2(900, 660)); var s = r.gameObject.AddComponent<SettingsPanel>(); s.music = Sld(r, "Music", new Vector2(0, 110), out s.musicT); s.sfx = Sld(r, "Sounds", new Vector2(0, 30), out s.sfxT); var a = Btn(r, "Screen Shake", new Vector2(-190, -70), s.ToggleShake, 360); var b = Btn(r, "Fullscreen", new Vector2(190, -70), s.ToggleFull, 360); s.shakeT = a.GetComponent<FancyButton>().label; s.fullT = b.GetComponent<FancyButton>().label; s.shakeT.fontSize = s.fullT.fontSize = 24; first = Btn(r, "Back", new Vector2(0, -215), back, 300); return s; }
        static GameObject ControlsP(Transform p, UnityAction back, out Button first)
        {
            var r = Panel(p, "CONTROLS", new Vector2(1000, 760)); string[,] c = { { "A  D", "Move" }, { "SPACE", "Jump, and jump again in the air once unlocked" }, { "SHIFT", "Lantern Dash, once unlocked" }, { "LMB", "Sword, press twice for a combo" }, { "RMB", "Lantern light, uses energy" }, { "Q", "Hold to block, tap just before a hit to parry" }, { "S", "Drop through thin platforms" }, { "E", "Skip dialogue" }, { "ESC", "Pause" } };
            for (int i = 0; i < 9; i++) { float y = 205 - i * 52; string k = c[i, 0]; bool m = k == "LMB" || k == "RMB"; var kr = UI("Key", r, .5f, .5f, .5f, .5f, .5f, .5f, new Vector2(-330, y), m ? new Vector2(37, 48) : new Vector2(k.Length > 2 ? 130 : 52, 46)); Img(kr, m ? (k == "LMB" ? "ui_mouse_l" : "ui_mouse_r") : "ui_key", !m); if (!m) Txt(Full("T", kr), k, fBodyB, 24, GoldT); Txt(UI("D", r, .5f, .5f, .5f, .5f, 0, .5f, new Vector2(-225, y), new Vector2(640, 50)), c[i, 1], fBody, 30, Cream, TextAnchor.MiddleLeft); }
            first = Btn(r, "Back", new Vector2(0, -312), back, 300); return r.gameObject;
        }

        static void GameUI(LevelD d)
        {
            Events(); var cv = Canv("UI_Game", 10); var root = cv.transform; var h = cv.gameObject.AddComponent<Hud>(); h.body = fBodyB; h.head = fHead; h.key = S("ui_key"); h.mouseL = S("ui_mouse_l"); h.mouseR = S("ui_mouse_r"); h.hurt = Img(Full("Hurt", root), null, false, new Color(0, 0, 0, 0));
            var hud = Full("HUD", root); h.hudG = Grp(hud); var hp = At("HpRoot", hud, 0, 1, new Vector2(30, -26), new Vector2(560, 140)); h.hpRoot = hp; Img(At("Round", hp, 0, 1, Vector2.zero, new Vector2(132, 132)), "ui_round"); var fc = At("Face", hp, 0, 1, new Vector2(30, -26), new Vector2(74, 74)); Img(fc, "face_lior").preserveAspect = true;
            h.hpFill = Bar(hp, new Vector2(124, -20), new Vector2(400, 40), out h.hpLag, new Color(.36f, .86f, .52f)); h.hpText = Shadow(Txt(At("HpText", hp, 0, 1, new Vector2(124, -20), new Vector2(400, 40)), "", fBodyB, 24, Color.white)); Image tmp; h.enFill = Bar(hp, new Vector2(124, -66), new Vector2(300, 26), out tmp, new Color(1f, .74f, .36f)); UnityEngine.Object.DestroyImmediate(tmp.gameObject);
            var di = At("DashI", hp, 0, 1, new Vector2(436, -64), new Vector2(34, 44)); h.dashIcon = Img(di, null); h.dashIcon.sprite = SS("p_dash")[0]; h.dashIcon.preserveAspect = true; var wi = At("WingI", hp, 0, 1, new Vector2(478, -64), new Vector2(34, 44)); h.wingIcon = Img(wi, null); h.wingIcon.sprite = SS("p_wing")[0]; h.wingIcon.preserveAspect = true;
            var ec = At("Echoes", hud, 1, 1, new Vector2(-40, -34), new Vector2(230, 72)); Img(ec, "ui_bar", true); var ei = UI("Icon", ec, 0, .5f, 0, .5f, .5f, .5f, new Vector2(42, 0), new Vector2(46, 58)); var eii = Img(ei, null); eii.sprite = SS("p_echo")[0]; eii.preserveAspect = true; h.echoIcon = ei; h.echoText = Shadow(Txt(UI("T", ec, 0, 0, 1, 1, .5f, .5f, new Vector2(28, 0), Vector2.zero), "0", fBodyB, 38, Cream));
            var bs = At("Boss", root, .5f, 0, new Vector2(0, 40), new Vector2(1000, 90)); h.bossG = Grp(bs); h.bossName = Shadow(Txt(At("Name", bs, .5f, 1, Vector2.zero, new Vector2(900, 40)), "", fHead, 34, new Color(1, .75f, .72f))); h.bossFill = Bar(bs, new Vector2(0, -48), new Vector2(1000, 34), out h.bossLag, new Color(.88f, .22f, .32f));
            var ts = At("Toast", root, .5f, 1, new Vector2(0, -72), new Vector2(900, 60)); h.toastG = Grp(ts); h.toast = Shadow(Txt(ts, "", fBodyB, 34, GoldT));
            var ti = UI("Title", root, .5f, .5f, .5f, .5f, .5f, .5f, new Vector2(0, 50), new Vector2(1500, 260)); h.titleG = Grp(ti); h.titleB = Shadow(Txt(At("Sub", ti, .5f, 1, Vector2.zero, new Vector2(800, 50)), "", fBody, 38, Dim)); h.titleA = Shadow(Txt(At("Main", ti, .5f, 1, new Vector2(0, -56), new Vector2(1500, 110)), "", fHead, 88, GoldT)); Img(At("Div", ti, .5f, 1, new Vector2(0, -178), new Vector2(760, 34)), "ui_divider");
            var un = UI("Unlock", root, .5f, .5f, .5f, .5f, .5f, .5f, new Vector2(0, 60), new Vector2(860, 210)); Img(un, "ui_panel", true); h.unlockG = Grp(un); var ui = UI("Icon", un, 0, .5f, 0, .5f, .5f, .5f, new Vector2(110, 0), new Vector2(110, 140)); h.unlockIcon = Img(ui, null); h.unlockIcon.preserveAspect = true; h.unlockA = Shadow(Txt(UI("A", un, 0, .5f, 1, .5f, 0, .5f, new Vector2(200, 36), new Vector2(-230, 60)), "", fHead, 44, GoldT, TextAnchor.MiddleLeft)); h.unlockB = Txt(UI("B", un, 0, .5f, 1, .5f, 0, .5f, new Vector2(200, -34), new Vector2(-230, 80)), "", fBody, 30, Cream, TextAnchor.MiddleLeft, true);
            var hi = At("Hint", root, .5f, 0, new Vector2(0, 300), new Vector2(0, 84)); h.hintG = Grp(hi); Img(hi, "ui_bar", true); var hl = hi.gameObject.AddComponent<HorizontalLayoutGroup>(); hl.padding = new RectOffset(34, 34, 12, 12); hl.spacing = 12; hl.childAlignment = TextAnchor.MiddleCenter; hl.childForceExpandWidth = hl.childForceExpandHeight = false; hl.childControlWidth = hl.childControlHeight = true; hi.gameObject.AddComponent<ContentSizeFitter>().horizontalFit = ContentSizeFitter.FitMode.PreferredSize; h.hintRow = hi;
            // dialog
            var dg = Full("Dialogue", root); var du = dg.gameObject.AddComponent<DialogueUI>(); du.g = Grp(dg); du.g.blocksRaycasts = false; var bx = At("Box", dg, .5f, 1, new Vector2(0, -146), new Vector2(1080, 200)); du.box = bx; Img(bx, "ui_panel", true); var fr = UI("FaceFrame", bx, 0, .5f, 0, .5f, .5f, .5f, new Vector2(126, 0), new Vector2(170, 170)); Img(fr, "ui_round"); var fi = UI("Face", fr, .5f, .5f, .5f, .5f, .5f, .5f, Vector2.zero, new Vector2(100, 100)); du.face = Img(fi, null); du.face.preserveAspect = true; du.who = Shadow(Txt(UI("Who", bx, 0, 1, 1, 1, 0, 1, new Vector2(236, -26), new Vector2(-280, 44)), "", fHead, 32, GoldT, TextAnchor.MiddleLeft)); du.text = Txt(UI("Text", bx, 0, 0, 1, 1, .5f, .5f, Vector2.zero, Vector2.zero), "", fBody, 34, Cream, TextAnchor.UpperLeft, true); var tr = du.text.rectTransform; tr.offsetMin = new Vector2(236, 26); tr.offsetMax = new Vector2(-60, -78); du.text.lineSpacing = 1.05f; var nx = At("Next", bx, 1, 0, new Vector2(-34, 24), new Vector2(24, 24)); Img(nx, "ui_knob"); du.next = nx.gameObject; du.faces = Directory.GetFiles(ART, "face_*.png").Select(f => S(Path.GetFileNameWithoutExtension(f))).ToArray();
            // jeda
            var pc = Canv("UI_Pause", 40); var pu = pc.gameObject.AddComponent<PauseUI>(); var pr = Full("Root", pc.transform); pu.g = Grp(pr); var sh = Img(Full("Shade", pr), null, false, new Color(.02f, .015f, .06f, .78f)); sh.raycastTarget = true; var mp = Panel(pr, "PAUSED", new Vector2(640, 690)); pu.main = mp.gameObject; pu.first = Btn(mp, "Resume", new Vector2(0, 160), pu.Toggle); Btn(mp, "From Last Lamp", new Vector2(0, 72), pu.Restart); Btn(mp, "Settings", new Vector2(0, -16), pu.Settings); Btn(mp, "Controls", new Vector2(0, -104), pu.Controls); Btn(mp, "Main Menu", new Vector2(0, -192), pu.Menu); pu.settings = SettingsP(pr, pu.Back, out pu.setFirst).gameObject; pu.controls = ControlsP(pr, pu.Back, out pu.conFirst); pu.settings.SetActive(false); pu.controls.SetActive(false);
            // penamat
            var en = Full("Ending", root); h.endG = Grp(en); var eb = Img(Full("Bg", en), null, false, new Color(1f, .9f, .68f, .3f)); eb.raycastTarget = true; var ep = UI("Panel", en, .5f, .5f, .5f, .5f, .5f, .5f, Vector2.zero, new Vector2(1100, 860)); Img(ep, "ui_panel", true); Shadow(Txt(At("T", ep, .5f, 1, new Vector2(0, -50), new Vector2(1000, 80)), "THE LIGHT REMEMBERS", fHead, 60, GoldT)); Img(At("Div", ep, .5f, 1, new Vector2(0, -140), new Vector2(760, 34)), "ui_divider"); Txt(At("Story", ep, .5f, 1, new Vector2(0, -190), new Vector2(900, 210)), "The tomb opened like a held breath. Across the village, windows lit one by one, and people wept, and laughed, and asked each other's names. The Dimming had never been defeated by a sword. It ended because someone stopped to listen.", fBody, 33, Cream, TextAnchor.UpperCenter, true); h.endStats = Txt(At("Stats", ep, .5f, 1, new Vector2(0, -430), new Vector2(800, 220)), "", fBodyB, 34, Cream); Txt(At("Cr", ep, .5f, 0, new Vector2(0, 134), new Vector2(900, 40)), "Echoes of Light   by Hasif Fikri (Module 2) and Wafiy Sidik (Module 1)", fBody, 26, Dim); Btn(ep, "Main Menu", new Vector2(0, -355), h.BackToMenu, 360);
        }

        // ---------- babak cerita ----------
        static readonly string[] CutArt = { "dusk_bg0", "night_bg0", "dawn_bg0", "village_bg1", "village_bg2", "village_bg3", "p_home1", "p_home1_lit", "p_home2", "p_home2_lit", "p_skylantern", "p_npc_v1", "p_npc_v2", "p_npc_v3" };
        [MenuItem("Echoes/Rebuild Cutscenes only")]
        public static void BuildCutscenes()
        {
            only = CutArt; try { ImportArt(); } finally { only = null; } Load(); protos.Clear();
            foreach (var n in new[] { "npc_v1", "npc_v2", "npc_v3" }) { var a = Asset<AnimSet>(GEN + "Anim_" + n + ".asset"); a.clips = new[] { new AnimClipData { name = "idle", fps = 7, loop = true, frames = SS("p_" + n) } }; EditorUtility.SetDirty(a); } AssetDatabase.SaveAssets();
            if (EditorSceneManager.GetActiveScene().isDirty) EditorSceneManager.SaveOpenScenes(); BuildCut(false); BuildCut(true); BuildList(); AssetDatabase.SaveAssets(); Debug.Log("BuildCutscenes selesai");
        }
        static SpriteRenderer Deco(Transform p, string n, float x, int order, bool flip = false, Color? c = null, float y = 0) { var g = Go(n, p, new Vector3(x, y)); var r = Spr(g, S("p_" + n), order); r.flipX = flip; r.color = c ?? Color.white; return r; }
        static void Floor(Transform p, string theme, int x0, int x1)
        {
            var g = Go("Terrain", p).AddComponent<Grid>(); var tg = Go("Ground", g.transform); var tm = tg.AddComponent<Tilemap>(); var tr = tg.AddComponent<TilemapRenderer>(); tr.sharedMaterial = mSprite; tr.sortingOrder = 0; var tile = AssetDatabase.LoadAssetAtPath<AutoTile>(GEN + "AutoTile_" + theme + ".asset"); int w = x1 - x0; var arr = new TileBase[w * 8]; for (int i = 0; i < arr.Length; i++) arr[i] = tile; tm.SetTilesBlock(new BoundsInt(x0, -8, 0, w, 8, 1), arr);
        }
        static CutActor Actor(Transform p, string who, string set, float x, float dir = 1) { var g = Go(who, p, new Vector3(x, 0)); var a = new CutActor { name = who, t = g.transform }; Gfx(g, set, 8, out a.anim, out a.fx); a.glow = Glow(g.transform, new Vector3(0, 1), Gold, 3, .5f); g.transform.localScale = new Vector3(dir, 1, 1); return a; }
        static void BuildCut(bool end)
        {
            var sc = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single); Transform sys = Go("SYSTEM").transform, env = Go("ENVIRONMENT").transform, chr = Go("CHARACTERS").transform, ui = Go("UI").transform; var cam = Cam(new Color(.03f, .03f, .08f), Color.white, 1); cam.transform.SetParent(sys, true);
            var root = Go("Cutscene", sys); Cutscene c; if (end) c = root.AddComponent<EndingCutscene>(); else c = root.AddComponent<OpeningCutscene>(); c.cam = cam; c.lights = cam.GetComponent<EchoLighting>(); var rnd = new System.Random(7); Func<float, float, float> R_ = (a, b) => a + (float)rnd.NextDouble() * (b - a);
            // latar belakang bagi setiap set
            var vs = Go("Village Sky", env).transform; Layer(vs, "dusk_bg0", -102, .99f, 1, 0, 3.4f); Layer(vs, "night_bg0", -101, .99f, 1, 0, 3.4f, .1f); Layer(vs, "dawn_bg0", -100, .99f, 1, 0, 3.4f); Layer(vs, "village_bg1", -95, .92f, .95f, .4f, 3.4f); Layer(vs, "village_bg2", -90, .78f, .86f, .6f, 3.4f); Layer(vs, "village_bg3", -89, .78f, .86f, .6f, 3.4f);
            Func<string, SpriteRenderer> bg = n => vs.Find("BG_" + n).GetComponent<SpriteRenderer>(); c.villageSky = vs.gameObject; c.dusk = bg("dusk_bg0"); c.night = bg("night_bg0"); c.dawn = bg("dawn_bg0"); c.hills = new[] { bg("village_bg1"), bg("village_bg2") }; c.farWindows = bg("village_bg3");
            Backdrop("forest", 3.4f); var fs = GameObject.Find("Background"); fs.name = "Forest Sky"; fs.transform.SetParent(env, true); c.forestSky = fs;
            AmbientFx("forest"); var am = GameObject.Find("Ambience"); am.transform.SetParent(env, true); c.fireflies = am;
            if (end) { am.name = "Ambience Forest"; Backdrop("city", 3.4f); var cs = GameObject.Find("Background"); cs.name = "City Sky"; cs.transform.SetParent(env, true); c.citySky = cs; AmbientFx("city"); var ac = GameObject.Find("Ambience"); ac.name = "Ambience City"; ac.transform.SetParent(env, true); c.ash = ac; }
            // kampung
            var v = Go("Village", env).transform; c.villageSet = v.gameObject; Floor(v, "forest", -16, 72); var lamps = new List<CutLamp>(); Transform vh = Go("Houses", v).transform, vl = Go("Lamps", v).transform, vn = Go("Nature", v).transform;
            foreach (var h in new[] { new { x = -4f, k = 2 }, new { x = 6.5f, k = 1 }, new { x = 18f, k = 2 }, new { x = 41.5f, k = 1 }, new { x = 53f, k = 2 } })
            {
                var r = Deco(vh, "home" + h.k, h.x, -8); var lit = Spr(Go("Windows", r.transform), S("p_home" + h.k + "_lit"), -7); var gl = Glow(r.transform, new Vector3(-.65f, 1.7f), Warm, 4.2f, 1, .06f); lamps.Add(new CutLamp { t = r.transform, overlay = lit, glow = gl, height = 1.7f, power = .75f });
            }
            Deco(vh, "wakaf", 30.2f, -9).color = new Color(1.15f, 1.05f, 1.1f);
            var ls = SS("p_lamp"); foreach (var x in new[] { 1.2f, 12f, 23.6f, 35.8f, 47.3f }) { var g = Go("Lamp", vl, new Vector3(x, 0)); lamps.Add(new CutLamp { t = g.transform, sr = Spr(g, ls[1], -2), off = ls[0], on = ls[1], glow = Glow(g.transform, new Vector3(0, 2.65f), Gold, 7, 1, .05f), height = 2.65f }); }
            foreach (var x in new[] { 26.6f, 33.1f }) { var g = Go("Lantern String", vl, new Vector3(x, 4.9f)); Spr(g, S("p_lantern_string"), -3); lamps.Add(new CutLamp { t = g.transform, glow = Glow(g.transform, new Vector3(0, -.5f), new Color(1, .5f, .3f), 4.6f, .9f, .1f), height = -.5f, power = .9f }); }
            foreach (var x in new[] { -9.5f, 12.8f, 25f, 36.6f, 47.5f, 59f }) Deco(vn, rnd.Next(2) == 0 ? "tree1" : "tree2", x, -20, rnd.Next(2) == 0, new Color(.72f, .72f, .86f)); for (float x = -12; x < 66; x += R_(1.1f, 2.6f)) Deco(vn, "grass" + rnd.Next(1, 5), x, 12, rnd.Next(2) == 0, null, -.05f); for (float x = -11; x < 64; x += R_(6, 10)) Deco(vn, rnd.Next(3) == 0 ? "fence" : "bush" + rnd.Next(1, 4), x, -4, rnd.Next(2) == 0); c.lamps = lamps.ToArray();
            // hutan
            var f = Go("Forest", env).transform; c.forestSet = f.gameObject; Floor(f, "forest", 185, 246); for (float x = 188; x < 244; x += R_(4.5f, 7)) Deco(f, rnd.Next(2) == 0 ? "tree1" : "tree2", x, -20, rnd.Next(2) == 0, new Color(.6f, .66f, .86f)); for (float x = 188; x < 244; x += R_(.9f, 2)) Deco(f, rnd.Next(4) == 0 ? "fern" : "grass" + rnd.Next(1, 5), x, 12, rnd.Next(2) == 0, null, -.05f); foreach (var x in new[] { 198.5f, 208.2f, 213.4f, 219f }) { var m = Deco(f, "shroom", x, 3); Glow(m.transform, new Vector3(0, .6f), Cyan, 2.8f, .75f, .1f); } Deco(f, "statue", 211, -5); Deco(f, "rock3", 200.6f, -5); f.gameObject.SetActive(false); fs.SetActive(false);
            // penduduk
            var pp = Go("Villagers", v).transform; c.people = new[] { Actor(pp, "aunt", "npc_v1", 3.2f), Actor(pp, "child", "npc_v3", 10.2f), Actor(pp, "uncle", "npc_v2", 14f, -1), Actor(pp, "suria", "npc_suria", 21.8f), Actor(pp, "tok", "npc_tok", 25.2f), Actor(pp, "mak", "npc_mak", 28f, -1), Actor(pp, "gong", "npc_gong", 32.4f, -1), Actor(pp, "teacher", "npc_mak", 37.6f, -1), Actor(pp, "child2", "npc_v3", 39.1f, -1), Actor(pp, "uncle2", "npc_v2", 45f, -1), Actor(pp, "aunt2", "npc_v1", 49.4f, -1) };
            var lp = end ? Go("Lior Group", chr).transform : f; var lg = Go("Lior", lp, new Vector3(203, 0)); c.lior = new CutActor { name = "lior", t = lg.transform }; var lgx = Gfx(lg, "lior", 20, out c.lior.anim, out c.lior.fx); Glow(lg.transform, new Vector3(0, .9f), new Color(.95f, .72f, .5f), 2.6f, .32f, .02f); var ln = Go("Lantern", lp, new Vector3(204, 1.8f)); Spr(ln, SS("p_lantern")[0], 21); ln.AddComponent<SpriteAnim>().set = Set("Anim_lantern"); c.lantern = ln.transform; c.lanternGlow = Glow(ln.transform, Vector3.zero, Gold, 8, .9f, .05f);
            if (!end)
            {
                var o = (OpeningCutscene)c; var sh = Go("The Shade", v, new Vector3(30.2f, .5f)); SpriteAnim sa; SpriteFx sf; Gfx(sh, "shade", -12, out sa, out sf); o.shade = sh.transform; o.shadeFx = sf; o.shadeAnim = sa; sh.GetComponentInChildren<SpriteRenderer>().color = new Color(.75f, .6f, .75f); o.shadeGlow = Glow(sh.transform, new Vector3(0, 1.3f), Red, 3.4f, 1, .1f);
            }
            else
            {
                var o = (EndingCutscene)c; o.skyLantern = S("p_skylantern"); var t = Go("Tomb", env).transform; c.citySet = t.gameObject; Floor(t, "city", 284, 324); foreach (var x in new[] { 294.5f, 297.5f, 309f, 312f }) Deco(t, "pillar", x, -6); foreach (var x in new[] { 291f, 315f }) Deco(t, "ruin", x, -25, x > 300, new Color(.62f, .6f, .8f)); foreach (var x in new[] { 299f, 307.4f }) Deco(t, "banner", x, -7, false, null, 3.2f); Deco(t, "rubble1", 296, 3); Deco(t, "rubble2", 310.5f, 3); var cp = Go("Emotion Capsule", t, new Vector3(303, 0)); Spr(cp, SS("p_capsule")[1], -1); Glow(cp.transform, new Vector3(0, 2.3f), Gold, 11, 1.3f, .08f); o.capsule = cp.transform; v.gameObject.SetActive(false); vs.gameObject.SetActive(false);
            }
            // paparan
            Events(); GameObject.Find("EventSystem").transform.SetParent(sys); var cv = Canv("UI_Cutscene", 20); cv.transform.SetParent(ui, false); var rt = cv.transform; c.blackG = Grp(Full("Black", rt)); Img((RectTransform)c.blackG.transform, null, false, new Color(.02f, .015f, .05f));
            var bars = Full("Bars", rt); c.barsG = Grp(bars); Img(UI("Top", bars, 0, 1, 1, 1, .5f, 1, Vector2.zero, new Vector2(0, 84)), null, false, new Color(.02f, .015f, .05f)); Img(UI("Bottom", bars, 0, 0, 1, 0, .5f, 0, Vector2.zero, new Vector2(0, 186)), null, false, new Color(.02f, .015f, .05f)); Img(UI("Line", bars, .5f, 0, .5f, 0, .5f, .5f, new Vector2(0, 186), new Vector2(900, 24)), "ui_divider");
            var nr = UI("Narration", rt, .5f, 0, .5f, 0, .5f, .5f, new Vector2(0, 98), new Vector2(1320, 130)); c.narrG = Grp(nr); c.narration = Shadow(Txt(nr, "", fBody, 42, Cream, TextAnchor.MiddleCenter, true)); var cd = Full("Card", rt); c.cardG = Grp(cd); c.card = Shadow(Txt(UI("Title", cd, .5f, .5f, .5f, .5f, .5f, .5f, new Vector2(0, 30), new Vector2(1700, 140)), "", fHead, 84, GoldT)); c.cardSub = Shadow(Txt(UI("Sub", cd, .5f, .5f, .5f, .5f, .5f, .5f, new Vector2(0, -70), new Vector2(1500, 60)), "", fBody, 40, Cream));
            var hn = At("Skip Hint", rt, 1, 1, new Vector2(-34, -20), new Vector2(330, 44)); c.hintG = Grp(hn); string[] ks = { "E", "Next", "ESC", "Skip" }; float[] kx = { 40, 100, 194, 270 }; for (int i = 0; i < 4; i++) { bool k = i % 2 == 0; var r = UI(ks[i], hn, 0, .5f, 0, .5f, .5f, .5f, new Vector2(kx[i], 0), new Vector2(k ? (i == 0 ? 42 : 70) : 70, 42)); if (k) { Img(r, "ui_key", true); Txt(Full("T", r), ks[i], fBodyB, 22, GoldT); } else Txt(r, ks[i], fBody, 26, Dim); }
            if (end)
            {
                var o = (EndingCutscene)c; var ep = UI("Panel", rt, .5f, .5f, .5f, .5f, .5f, .5f, new Vector2(0, 20), new Vector2(1000, 640)); Img(ep, "ui_panel", true).raycastTarget = true; o.panelG = Grp(ep); Shadow(Txt(At("T", ep, .5f, 1, new Vector2(0, -50), new Vector2(900, 80)), "THE LIGHT REMEMBERS", fHead, 56, GoldT)); Img(At("Div", ep, .5f, 1, new Vector2(0, -136), new Vector2(720, 32)), "ui_divider"); o.stats = Txt(At("Stats", ep, .5f, 1, new Vector2(0, -190), new Vector2(800, 220)), "", fBodyB, 34, Cream); Txt(At("Credits", ep, .5f, 0, new Vector2(0, 138), new Vector2(900, 40)), "Echoes of Light   by Hasif Fikri (Module 2) and Wafiy Sidik (Module 1)", fBody, 26, Dim); o.menu = Btn(ep, "Main Menu", new Vector2(0, -245), o.ToMenu, 360);
            }
            EditorSceneManager.MarkSceneDirty(sc); EditorSceneManager.SaveScene(sc, SCN + (end ? Scenes.Ending : Scenes.Opening) + ".unity"); Debug.Log("Babak siap: " + (end ? "penutup" : "pembukaan"));
        }

        static void BuildMenu()
        {
            var sc = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single); var cam = Cam(new Color(.05f, .07f, .16f), new Color(.62f, .66f, .85f), 1.05f); cam.transform.position = new Vector3(20, 6, -10); Backdrop("forest", 6); AmbientFx("forest"); var f = Go("Silhouette", cam.transform, new Vector3(-5.6f, -5.7f, 10)); Spr(f, S("p_rock3"), 5).color = new Color(.5f, .55f, .8f); f.transform.localScale = new Vector3(3.2f, 1.6f, 1); SpriteAnim an; SpriteFx fx; var hero = Go("Lior", cam.transform, new Vector3(-5.6f, -3.72f, 10)); var gx = Gfx(hero, "lior", 6, out an, out fx); gx.localScale = Vector3.one * 2; var ln = Go("Lantern", cam.transform, new Vector3(-3.9f, -.6f, 10)); Spr(ln, SS("p_lantern")[0], 7); ln.AddComponent<SpriteAnim>().set = Set("Anim_lantern"); ln.transform.localScale = Vector3.one * 2; Glow(ln.transform, Vector3.zero, Gold, 5f, 1.1f, .06f); Glow(hero.transform, new Vector3(0, 1.6f), new Color(1, .75f, .5f), 4, .5f);
            var fg = Go("Fog", cam.transform, new Vector3(0, -3.6f, 10)); var fr = Spr(fg, S("fx_noise"), 8, mFog); fr.color = new Color(.6f, .72f, .95f, .4f); fg.transform.localScale = new Vector3(4, .8f, 1);
            Events(); var cv = Canv("UI_Menu", 10); var all = Full("All", cv.transform); var m = cv.gameObject.AddComponent<MainMenuUI>(); m.all = Grp(all); m.cam = cam.transform; m.logo = At("Logo", all, .5f, 1, new Vector2(0, -40), new Vector2(1150, 360)); Img(m.logo, "ui_logo").preserveAspect = true;
            var mn = Full("Main", all); m.main = mn.gameObject; m.cont = Btn(mn, "Continue", new Vector2(0, 60), m.Continue); m.first = Btn(mn, "New Game", new Vector2(0, -28), m.NewGame); Btn(mn, "Chapters", new Vector2(0, -116), m.Chapters); Btn(mn, "Settings", new Vector2(0, -204), m.Settings); Btn(mn, "Controls", new Vector2(0, -292), m.Controls); Btn(mn, "Quit", new Vector2(0, -380), m.Quit); Txt(At("Ver", mn, 1, 0, new Vector2(-30, 20), new Vector2(500, 40)), "Remastered Edition", fBody, 24, Dim, TextAnchor.LowerRight);
            var ch = Panel(all, "CHAPTERS", new Vector2(1000, 620)); m.chapters = ch.gameObject; ch.anchoredPosition = new Vector2(0, -110); m.chFirst = Btn(ch, "I   Forest of Memories", new Vector2(0, 80), m.PlayLevel1, 700); m.level2 = Btn(ch, "II   Village of Silence", new Vector2(0, -20), m.PlayLevel2, 700); Txt(UI("N", ch, .5f, .5f, .5f, .5f, .5f, .5f, new Vector2(0, -95), new Vector2(800, 40)), "Starting a chapter begins a new save.", fBody, 26, Dim); Btn(ch, "Back", new Vector2(0, -205), m.Back, 300);
            m.settings = SettingsP(all, m.Back, out m.setFirst).gameObject; ((RectTransform)m.settings.transform).anchoredPosition = new Vector2(0, -90); m.controls = ControlsP(all, m.Back, out m.conFirst); foreach (var g in new[] { m.chapters, m.settings, m.controls }) g.SetActive(false); Organise(); EditorSceneManager.SaveScene(sc, SCN + Scenes.Menu + ".unity");
        }
    }
}
