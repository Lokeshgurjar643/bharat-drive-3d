using System.Collections.Generic;
using System.IO;
using UnityEngine;

namespace BharatDrive.Core
{
    /// <summary>
    /// Minimal runtime localization loader reading StreamingAssets/Locales/*.json
    /// (en, hi, ar) with English fallback and player-safe missing-key behavior.
    /// </summary>
    public class LocalizationManager : MonoBehaviour
    {
        public static LocalizationManager Instance { get; private set; }
        public string ActiveLocale { get; private set; } = "en";

        private readonly Dictionary<string, string> _strings = new();
        private readonly Dictionary<string, string> _fallback = new();

        private void Awake()
        {
            if (Instance != null && Instance != this) { Destroy(gameObject); return; }
            Instance = this;
            LoadBundle("en", _fallback);
            string preferred = GameManager.Instance != null ? GameManager.Instance.SaveData.locale : "en";
            SetLocale(preferred);
        }

        public void SetLocale(string locale)
        {
            ActiveLocale = string.IsNullOrEmpty(locale) ? "en" : locale;
            _strings.Clear();
            LoadBundle(ActiveLocale, _strings);
            if (GameManager.Instance != null)
            {
                GameManager.Instance.SaveData.locale = ActiveLocale;
                GameManager.Instance.SaveCurrentProgress();
            }
        }

        public string T(string key, string fallbackText = null)
        {
            if (_strings.TryGetValue(key, out var val) && !string.IsNullOrEmpty(val)) return val;
            if (_fallback.TryGetValue(key, out var fb) && !string.IsNullOrEmpty(fb)) return fb;
            return fallbackText ?? "Unavailable";
        }

        private static void LoadBundle(string locale, Dictionary<string, string> target)
        {
            string path = Path.Combine(Application.streamingAssetsPath, "Locales", $"{locale}.json");
            if (!File.Exists(path)) return;
            try
            {
                // Simple flat JSON key-value parser suitable for our locale resource files
                string[] lines = File.ReadAllLines(path);
                foreach (var raw in lines)
                {
                    string line = raw.Trim().TrimEnd(',');
                    if (!line.StartsWith("\"") || !line.Contains("\":")) continue;
                    int split = line.IndexOf("\":");
                    if (split <= 1) continue;
                    string k = line.Substring(1, split - 1);
                    if (k == "_meta" || k == "locale" || k == "displayName" || k == "dir" || k == "owner" || k == "translatorNotes") continue;
                    string vPart = line.Substring(split + 2).Trim();
                    if (vPart.StartsWith("\"") && vPart.EndsWith("\"") && vPart.Length >= 2)
                        target[k] = vPart.Substring(1, vPart.Length - 2).Replace("\\\"", "\"");
                }
            }
            catch (System.Exception ex)
            {
                Debug.LogWarning($"[Localization] Could not load {locale}: {ex.Message}");
            }
        }
    }
}
