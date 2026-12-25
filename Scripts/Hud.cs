using System.Collections;
using System.Collections.Generic;
using System.Text;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace Echoes
{
    // Paparan dalam permainan: darah, tenaga, serpihan, bos, petunjuk dan pengumuman
    public class Hud : MonoBehaviour
    {
        public static Hud I;
        public Image hpFill, hpLag, enFill, hurt, dashIcon, wingIcon; public Text hpText, echoText, toast, bossName, titleA, titleB, unlockA, unlockB; public CanvasGroup toastG, bossG, titleG, unlockG, hintG, endG, hudG; public Image bossFill, bossLag, unlockIcon; public RectTransform echoIcon, hintRow, hpRoot; public Sprite key, mouseL, mouseR; public Font body, head; public Text endStats;
        float hpV = 1, toastT, titleT, unlockT, echoPunch, bossV = 1, hurtA, shake; Object hintOwner; float hintT; bool bossOn, ended;
        void Awake() { I = this; foreach (var g in new[] { toastG, bossG, titleG, unlockG, hintG, endG }) { g.alpha = 0; g.blocksRaycasts = false; g.interactable = false; } }
        void Update()
        {
            float dt = Time.unscaledDeltaTime; var p = Player.I;
            if (p)
            {
                float k = (float)p.Hp / p.maxHp; hpV = Mathf.MoveTowards(hpV, k, dt * 1.6f); Fill(hpFill, Mathf.Min(k, hpV)); Fill(hpLag, Mathf.MoveTowards(hpLag.fillAmount, k, dt * .45f)); hpText.text = p.Hp + " / " + p.maxHp;
                hpFill.color = k > .6f ? new Color(.36f, .86f, .52f) : k > .3f ? new Color(1f, .78f, .32f) : Color.Lerp(new Color(.95f, .25f, .3f), new Color(1, .6f, .5f), Mathf.PingPong(Time.unscaledTime * 3, 1)); Fill(enFill, Mathf.MoveTowards(enFill.fillAmount, p.Energy / 100f, dt * 2)); dashIcon.color = Save.Dash ? Color.white : new Color(1, 1, 1, .12f); wingIcon.color = Save.DoubleJump ? Color.white : new Color(1, 1, 1, .12f);
            }
            shake = Mathf.MoveTowards(shake, 0, dt * 30); hpRoot.anchoredPosition = new Vector2(30, -26) + Random.insideUnitCircle * shake; hurtA = Mathf.MoveTowards(hurtA, 0, dt * 1.4f); hurt.color = new Color(.8f, .05f, .12f, hurtA * .17f); echoPunch = Mathf.MoveTowards(echoPunch, 0, dt * 3); echoIcon.localScale = Vector3.one * (1 + echoPunch * .5f);
            toastT -= dt; titleT -= dt; unlockT -= dt; Fade(toastG, toastT > 0, 4); Fade(titleG, titleT > 0, 1.1f); Fade(unlockG, unlockT > 0, 2.5f); Fade(hintG, hintOwner, 5); hintRow.anchoredPosition = new Vector2(0, Mathf.MoveTowards(hintRow.anchoredPosition.y, bossOn ? 150 : 64, dt * 900)); Fade(bossG, bossOn, 2); Fade(hudG, !ended && !cinematic && titleT < 2.6f, 1.5f); if (bossOn) { bossV = Mathf.MoveTowards(bossV, bossFill.fillAmount, dt * .3f); Fill(bossLag, bossV); }
            Fade(endG, ended, .7f); titleA.rectTransform.localScale = Vector3.one * (1 + (4 - titleT) * .012f);
        }
        static void Fill(Image i, float v) { i.fillAmount = v; }
        static void Fade(CanvasGroup g, bool on, float s) { g.alpha = Mathf.MoveTowards(g.alpha, on ? 1 : 0, Time.unscaledDeltaTime * s); }
        public void DamageFlash() { hurtA = 1; shake = 12; }
        public void SetEchoes(int n, int t, bool punch) { echoText.text = n + "<size=24><color=#8FA6C8> / " + t + "</color></size>"; if (punch) echoPunch = 1; }
        public void Toast(string s) { toast.text = s; toastT = 2.8f; }
        public void Title(string a, string b) { titleA.text = a; titleB.text = b; titleT = 4; }
        public void Unlock(string a, string b, Sprite s) { unlockA.text = a; unlockB.text = b.Replace("[", "<color=#FFD27A>").Replace("]", "</color>"); unlockIcon.sprite = s; unlockT = 4.5f; }
        public void BossShow(string n) { bossName.text = n.ToUpper(); bossOn = true; bossV = 1; Fill(bossFill, 1); }
        public void BossHp(float v) { Fill(bossFill, Mathf.Clamp01(v)); }
        public void BossHide() { bossOn = false; }
        public void Hint(string s, Object owner) { hintOwner = owner; BuildHint(s); }
        // Tulisan ringkas yang timbul di atas dunia (PARRY!)
        public void Pop(string s, Vector2 world, Color c, int size) { StartCoroutine(PopRun(s, world, c, size)); }
        IEnumerator PopRun(string s, Vector2 world, Color c, int size)
        {
            var t = Txt(transform, s, size, c); t.font = head; t.raycastTarget = false; var o = t.gameObject.AddComponent<Outline>(); o.effectColor = new Color(.08f, .03f, .1f, .9f); o.effectDistance = new Vector2(3, -3);
            for (float k = 0; k < 1; k += Time.unscaledDeltaTime / .9f) { var cam = Camera.main; if (!cam || !t) yield break; t.transform.position = cam.WorldToScreenPoint(world + Vector2.up * (1 - (1 - k) * (1 - k)) * .8f); t.transform.localScale = Vector3.one * (k < .12f ? Mathf.Lerp(1.7f, 1, k / .12f) : 1); c.a = Mathf.Clamp01((1 - k) * 3); t.color = c; yield return null; }
            Destroy(t.gameObject);
        }
        public void HideHint(Object o) { if (hintOwner == o) hintOwner = null; }
        // Token [A] menjadi gambar kekunci; [LMB]/[RMB] menjadi tetikus
        void BuildHint(string s)
        {
            foreach (Transform c in hintRow) Destroy(c.gameObject); int i = 0; var sb = new StringBuilder();
            while (i <= s.Length)
            {
                if (i == s.Length || s[i] == '[')
                {
                    if (sb.Length > 0) { Txt(hintRow, sb.ToString(), 30, new Color(.95f, .92f, 1)); sb.Length = 0; } if (i == s.Length) break; int j = s.IndexOf(']', i); string k = s.Substring(i + 1, j - i - 1); i = j + 1;
                    var g = new GameObject(k).AddComponent<Image>(); g.transform.SetParent(hintRow, false); var le = g.gameObject.AddComponent<LayoutElement>(); if (k == "LMB" || k == "RMB") { g.sprite = k == "LMB" ? mouseL : mouseR; g.preserveAspect = true; le.preferredWidth = 44; le.preferredHeight = 56; }
                    else { g.sprite = key; g.type = Image.Type.Sliced; le.preferredHeight = 54; le.preferredWidth = Mathf.Max(54, 26 + k.Length * 17); var t = Txt(g.transform, k, 25, new Color(1, .87f, .55f)); var r = t.rectTransform; r.anchorMin = Vector2.zero; r.anchorMax = Vector2.one; r.offsetMin = new Vector2(0, 4); r.offsetMax = Vector2.zero; t.alignment = TextAnchor.MiddleCenter; }
                    continue;
                }
                sb.Append(s[i++]);
            }
        }
        Text Txt(Transform p, string s, int size, Color c) { var t = new GameObject("t").AddComponent<Text>(); t.transform.SetParent(p, false); t.font = body; t.fontSize = size; t.text = s; t.color = c; t.alignment = TextAnchor.MiddleCenter; t.horizontalOverflow = HorizontalWrapMode.Overflow; t.verticalOverflow = VerticalWrapMode.Overflow; return t; }
        public static string StatsText()
        {
            int m = (int)(Save.PlayTime / 60), s = (int)(Save.PlayTime % 60), e = Save.Count("L1_echo") + Save.Count("L2_echo"), h = Save.Count("L1_soul") + Save.Count("L2_soul");
            return "Echoes gathered   <color=#7FE6F5>" + e + "</color>\nHearts restored   <color=#FFD27A>" + h + "</color>\nTimes fallen   <color=#FF8A90>" + Save.Deaths + "</color>\nTime   " + m + "m " + s.ToString("00") + "s";
        }
        [HideInInspector] public bool cinematic;   // sembunyikan HUD semasa babak akhir
        // Hanya digunakan jika scene Cutscene_2_Ending tiada dalam Build Settings
        public void Ending()
        {
            ended = true; endG.interactable = endG.blocksRaycasts = true;
            endStats.text = StatsText(); Cursor.visible = true; var b = endG.GetComponentInChildren<Button>(); if (b && EventSystem.current) EventSystem.current.SetSelectedGameObject(b.gameObject);
        }
        public void BackToMenu() { LevelManager.Load(Scenes.Menu); }
        void OnDestroy() { if (I == this) I = null; }
    }
}
