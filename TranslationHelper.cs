using System;
using System.Text.RegularExpressions;
using Terraria.Localization;

namespace calamitytranslateth
{
    public class TranslationHelper
    {
        // Sorted longest-first to prevent cascading replacement issues
        // e.g. "damage reduction" must be matched before "damage"
        private static readonly string[] CommonTranslations = new string[]
        {
            // Multi-word phrases first (longest first)
            "life regeneration", "การฟื้นฟูชีวิต",
            "mana regeneration", "การฟื้นฟูมานา",
            "damage reduction", "การลดความเสียหาย",
            "critical strike", "คริติคอล",
            "movement speed", "ความเร็วในการเคลื่อนที่",
            "max life", "แมกซ์ชีวิต",
            "max mana", "แมกซ์มานา",
            "on fire", "ติดไฟ",
            // Single words (alphabetical for maintainability)
            "abyss", "ห้วงลึก",
            "accessory", "อุปกรณ์เสริม",
            "ancient", "โบราณ",
            "armor", "เกราะ",
            "astral", "อัสทรัล",
            "bleeding", "เลือดออก",
            "boss", "บอส",
            "buff", "บัฟ",
            "cavern", "ถ้ำ",
            "chance", "โอกาส",
            "common", "ธรรมดา",
            "confused", "สับสน",
            "cooldown", "คูลดาวน์",
            "corruption", "คอร์รัปชั่น",
            "crimson", "คริมสัน",
            "damage", "ความเสียหาย",
            "death", "ความตาย",
            "debuff", "ดีบัฟ",
            "decreased", "ลด",
            "defense", "การป้องกัน",
            "desert", "ทะเลทราย",
            "effect", "เอฟเฟกต์",
            "enemy", "ศัตรู",
            "epic", "มหากาพย์",
            "expert", "ผู้เชี่ยวชาญ",
            "explosion", "การระเบิด",
            "fast", "เร็ว",
            "fire", "ไฟ",
            "frostburn", "ฟรอสต์เบิร์น",
            "grants", "ให้",
            "hallow", "ฮัลโลว์",
            "hell", "นรก",
            "ice", "น้ำแข็ง",
            "immunity", "ภูมิคุ้มกัน",
            "increased", "เพิ่ม",
            "jungle", "ป่า",
            "legendary", "ตำนาน",
            "lightning", "ฟ้าผ่า",
            "lunar", "จันทรา",
            "magic", "เวทมนตร์",
            "master", "มาสเตอร์",
            "melee", "การต่อสู้ระยะใกล้",
            "minion", "มินเนียน",
            "mythical", "เทพนิยาย",
            "nebula", "เนบิวลา",
            "ocean", "มหาสมุทร",
            "poison", "พิษ",
            "powerful", "ทรงพลัง",
            "press", "กด",
            "projectile", "โปรเจคไทล์",
            "provides", "ให้",
            "ranged", "การต่อสู้ระยะไกล",
            "rare", "หายาก",
            "reduced", "ลด",
            "revengeance", "รีเวนจ์",
            "rogue", "โรก",
            "sky", "ท้องฟ้า",
            "slow", "ช้า",
            "snow", "หิมะ",
            "solar", "โซลาร์",
            "space", "อวกาศ",
            "stardust", "สตาร์ดัสต์",
            "sulphur", "ซัลเฟอร์",
            "summon", "การเรียก",
            "tooltip", "ทูลทิป",
            "trigger", "ทริกเกอร์",
            "uncommon", "ไม่ธรรมดา",
            "underground", "ใต้ดิน",
            "venom", "พิษร้าย",
            "void", "ความว่างเปล่า",
            "vortex", "วอร์เท็กซ์",
            "weapon", "อาวุธ",
            "when", "เมื่อ",
            "while", "ขณะที่"
        };

        private static readonly Regex[] cachedRegexes;

        static TranslationHelper()
        {
            int count = CommonTranslations.Length / 2;
            cachedRegexes = new Regex[count];

            for (int i = 0; i < count; i++)
            {
                string english = CommonTranslations[i * 2];
                // Use word boundary anchors to prevent mid-word replacements
                // e.g. "if" won't match inside "life", "ice" won't match inside "notice"
                cachedRegexes[i] = new Regex(
                    @"\b" + Regex.Escape(english) + @"\b",
                    RegexOptions.IgnoreCase | RegexOptions.Compiled);
            }
        }

        public static string TranslateCommonTerms(string text)
        {
            if (string.IsNullOrEmpty(text))
                return text;

            string result = text;

            for (int i = 0; i < cachedRegexes.Length; i++)
            {
                string thai = CommonTranslations[i * 2 + 1];
                result = cachedRegexes[i].Replace(result, thai);
            }

            return result;
        }

        private static readonly Regex NestedKeyRegex = new Regex(
            @"\{\$([A-Za-z0-9_.]+)\}",
            RegexOptions.Compiled);

        public static string ResolveNestedKeys(string input, Func<string, string> keyResolver, int maxDepth = 10)
        {
            if (string.IsNullOrEmpty(input) || keyResolver == null || maxDepth <= 0)
                return input;

            return NestedKeyRegex.Replace(input, match =>
            {
                string key = match.Groups[1].Value;
                string resolved = keyResolver(key);

                if (!string.IsNullOrEmpty(resolved) && resolved.Contains("{$"))
                {
                    resolved = ResolveNestedKeys(resolved, keyResolver, maxDepth - 1);
                }

                return resolved ?? match.Value;
            });
        }

        public static string LocalizeWithNested(string key, params object[] args)
        {
            string raw = Language.GetTextValue(key);
            string resolved = ResolveNestedKeys(raw, k => Language.GetTextValue(k));

            try
            {
                return string.Format(resolved, args);
            }
            catch (FormatException)
            {
                return resolved;
            }
        }
    }
}
