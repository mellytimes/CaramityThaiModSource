using System.ComponentModel;
using Terraria;
using Terraria.ModLoader;
using Terraria.ModLoader.Config;

namespace calamitytranslateth
{
    public class TranslationConfig : ModConfig
    {
        public override ConfigScope Mode => ConfigScope.ClientSide;

        public static TranslationConfig Instance;

        public override void OnLoaded()
        {
            Instance = this;
        }

        public override void OnChanged()
        {
            Instance = this;
        }

        [Label("Translation Mode")]
        [Tooltip("Select how you want the items to appear.\nFull: Everything in Thai\nEnglish Name: Thai Description but keeps English Item Names")]
        [DefaultValue(TranslationMode.FullThai)]
        [DrawTicks]
        public TranslationMode CurrentTranslationMode { get; set; } = TranslationMode.FullThai;

        public enum TranslationMode
        {
            [Label("Full Thai Translation")]
            FullThai,

            [Label("English Name + Thai Description")]
            EnglishName
        }
    }
}

