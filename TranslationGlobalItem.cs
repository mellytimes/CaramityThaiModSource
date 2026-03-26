using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using static calamitytranslateth.TranslationConfig;

namespace calamitytranslateth
{
    public class TranslationGlobalItem : GlobalItem
    {
        // Proper CamelCase regex that handles consecutive capitals (acronyms) correctly
        // e.g. "NPCSpawner" -> "NPC Spawner", "AureusCell" -> "Aureus Cell"
        private static readonly Regex CamelCaseRegex = new Regex(
            @"(?<=[a-z])(?=[A-Z])|(?<=[A-Z])(?=[A-Z][a-z])",
            RegexOptions.Compiled);

        public override void ModifyTooltips(Item item, List<TooltipLine> tooltips)
        {
            var cfg = TranslationConfig.Instance;
            if (cfg == null || cfg.CurrentTranslationMode != TranslationMode.EnglishName)
                return;

            TooltipLine nameLine = tooltips.FirstOrDefault(x => x.Name == "ItemName" && x.Mod == "Terraria");
            if (nameLine == null)
                return;

            string internalName = null;

            if (item.ModItem != null)
            {
                internalName = item.ModItem.Name;
            }
            else
            {
                try
                {
                    internalName = ItemID.Search.GetName(item.type);
                }
                catch
                {
                    return;
                }
            }

            if (!string.IsNullOrEmpty(internalName))
            {
                string englishName = CamelCaseRegex.Replace(internalName, " ");
                nameLine.Text = englishName;
            }
        }
    }
}