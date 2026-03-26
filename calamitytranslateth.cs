using Terraria.ModLoader;
using Terraria;

namespace calamitytranslateth
{
    public class CalamityTranslateTH : Mod
    {
        public override void PostSetupContent()
        {
            Logger.Info("=== Calamity Thai Translation Loaded ===");

            // Count translation files
            int translationFiles = 0;
            foreach (string file in GetFileNames())
            {
                if (file.Contains("Localization/en-US") && file.EndsWith(".hjson"))
                {
                    translationFiles++;
                }
            }

            Logger.Info($"Loaded {translationFiles} Thai translation files");
        }
    }
}