using Microsoft.Xna.Framework;
using Terraria.ModLoader;
using static calamitytranslateth.TranslationConfig;

namespace calamitytranslateth
{
    /// <summary>
    /// Chat command to switch translation mode without opening the config menu.
    /// Usage:
    ///   /thaimode full      -> Full Thai Translation
    ///   /thaimode english   -> English Name + Thai Description
    ///   /thaimode           -> Toggle between the two
    /// </summary>
    public class ThaiModeCommand : ModCommand
    {
        public override CommandType Type => CommandType.Chat;

        public override string Command => "thaimode";

        public override string Description => "Switch between Full Thai and English Name + Thai Description";

        public override void Action(CommandCaller caller, string input, string[] args)
        {
            var cfg = TranslationConfig.Instance;
            if (cfg == null)
            {
                caller.Reply("Translation config not available.", Color.Red);
                return;
            }

            TranslationMode target;
            if (args.Length == 0)
            {
                target = cfg.CurrentTranslationMode == TranslationMode.FullThai
                    ? TranslationMode.EnglishName
                    : TranslationMode.FullThai;
            }
            else
            {
                string mode = args[0].ToLowerInvariant();
                switch (mode)
                {
                    case "full":
                    case "thai":
                    case "fullthai":
                        target = TranslationMode.FullThai;
                        break;
                    case "english":
                    case "en":
                        target = TranslationMode.EnglishName;
                        break;
                    default:
                        caller.Reply($"Unknown mode: '{args[0]}'. Use: full, thai, english, en", Color.Red);
                        return;
                }
            }

            cfg.CurrentTranslationMode = target;

            string modeName = target == TranslationMode.FullThai
                ? "Full Thai Translation"
                : "English Name + Thai Description";

            caller.Reply($"Translation mode set to: {modeName}", Color.LightGreen);
        }
    }
}

