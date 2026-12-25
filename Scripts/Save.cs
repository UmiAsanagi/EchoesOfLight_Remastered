using System;
using System.Collections.Generic;
using UnityEngine;

namespace Echoes
{

    // Simpanan permainan menggunakan PlayerPrefs dengan awalan ER_
    public static class Save
    {
        const string P = "ER_";
        public static bool HasGame { get { return PlayerPrefs.GetInt(P + "has", 0) == 1; } }
        public static string Scene
        {
            get
            {
                string s = PlayerPrefs.GetString(P + "scene", Scenes.Level1);
                // simpanan lama sebelum level dipecahkan kepada beberapa scene
                if (s == "ER_Level1_ForestOfMemories") return Has("L1_boss") || PlayerPrefs.GetFloat(P + "cx", 0) > 183 ? Scenes.Level1Boss : Scenes.Level1;
                if (s == "ER_Level2_VillageOfSilence") return Has("L2_boss") || PlayerPrefs.GetFloat(P + "cx", 0) > 235 ? Scenes.Level2Boss : Scenes.Level2;
                return s;
            }
        }
        public static bool DoubleJump { get { return PlayerPrefs.GetInt(P + "dj", 0) == 1; } set { PlayerPrefs.SetInt(P + "dj", value ? 1 : 0); } }
        public static bool Dash { get { return PlayerPrefs.GetInt(P + "dash", 0) == 1; } set { PlayerPrefs.SetInt(P + "dash", value ? 1 : 0); } }
        public static int Deaths { get { return PlayerPrefs.GetInt(P + "deaths", 0); } set { PlayerPrefs.SetInt(P + "deaths", value); } }
        public static float PlayTime { get { return PlayerPrefs.GetFloat(P + "time", 0); } set { PlayerPrefs.SetFloat(P + "time", value); } }
        public static bool Level2Open { get { return PlayerPrefs.GetInt(P + "l2", 0) == 1; } set { PlayerPrefs.SetInt(P + "l2", value ? 1 : 0); } }

        static HashSet<string> flags;
        static HashSet<string> Flags
        {
            get
            {
                if (flags == null) flags = new HashSet<string>(PlayerPrefs.GetString(P + "flags", "").Split(new[] { ';' }, StringSplitOptions.RemoveEmptyEntries));
                return flags;
            }
        }
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void ResetStatic() { flags = null; }

        public static bool Has(string f) { return Flags.Contains(f); }
        public static void Set(string f) { if (Flags.Add(f)) PlayerPrefs.SetString(P + "flags", string.Join(";", Flags)); }
        public static int Count(string prefix) { int n = 0; foreach (var f in Flags) if (f.StartsWith(prefix) && !f.EndsWith("_gift")) n++; return n; }

        public static void NewGame(string scene)
        {
            bool l2 = Level2Open;
            foreach (var k in new[] { "has", "scene", "dj", "dash", "deaths", "time", "flags", "cx", "cy", "cs" }) PlayerPrefs.DeleteKey(P + k);
            flags = null;
            Level2Open = l2;
            SetScene(scene);
        }
        public static void SetScene(string scene)
        {
            PlayerPrefs.SetInt(P + "has", 1); PlayerPrefs.SetString(P + "scene", scene);
            PlayerPrefs.DeleteKey(P + "cs"); PlayerPrefs.Save();
        }
        public static void SetCheckpoint(string scene, Vector2 p)
        {
            PlayerPrefs.SetInt(P + "has", 1); PlayerPrefs.SetString(P + "scene", scene); PlayerPrefs.SetString(P + "cs", scene);
            PlayerPrefs.SetFloat(P + "cx", p.x); PlayerPrefs.SetFloat(P + "cy", p.y); PlayerPrefs.Save();
        }
        public static bool TryCheckpoint(string scene, out Vector2 p)
        {
            p = new Vector2(PlayerPrefs.GetFloat(P + "cx", 0), PlayerPrefs.GetFloat(P + "cy", 0));
            return PlayerPrefs.GetString(P + "cs", "") == scene;
        }
    }
}
