using System.Text.RegularExpressions;
using Terraria;
using Terraria.ModLoader;
using static calamitytranslateth.TranslationConfig;

namespace calamitytranslateth
{
    public class TranslationGlobalNPC : GlobalNPC
    {
        private static readonly Regex CamelCaseRegex = new Regex(
            @"(?<=[a-z])(?=[A-Z])|(?<=[A-Z])(?=[A-Z][a-z])",
            RegexOptions.Compiled);

        public override void ModifyTypeName(NPC npc, ref string typeName)
        {
            var cfg = TranslationConfig.Instance;

            if (cfg == null || cfg.CurrentTranslationMode != TranslationMode.EnglishName)
                return;

            if (npc.ModNPC != null)
            {
                string internalName = npc.ModNPC.Name;

                if (!string.IsNullOrEmpty(internalName))
                {
                    string englishName = CamelCaseRegex.Replace(internalName, " ");
                    typeName = englishName;
                }
            }
            // For vanilla NPCs: don't modify typeName, let it keep the Thai translation
        }
    }
}