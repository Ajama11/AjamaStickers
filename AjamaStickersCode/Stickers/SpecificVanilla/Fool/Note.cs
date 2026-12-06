using AjamaStickers.AjamaStickersCode.Extensions;
using AjamaStickers.AjamaStickersCode.ModInterop;
using AjamaStickers.AjamaStickersCode.Utils;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Cards;

namespace AjamaStickers.AjamaStickersCode.Stickers.SpecificVanilla.Fool;

public class Note() : BaseSticker
{
    public override bool CanSpawn(Player player) =>
        player.Character is MegaCrit.Sts2.Core.Models.Characters.Fool;

    public override bool ExtraConditionalToApply(CardModel card) =>
        !(
            card.Tags.Contains(CardTag.Wah) &&
            card.Tags.Contains(CardTag.Cho) &&
            card.Tags.Contains(CardTag.Ki)
            // Just in case someone adds an expansion card with all 3 even though Wah Cho Ki already exists, or another card modification that adds a Melody
        );

    public enum Melody
    {
        None,
        Wah,
        Cho,
        Ki
    }

    public const string MelodyKey = "Melody";

    public override string IconNameReplacement
    {
        get
        {
            string melodyName = (Melody) DynamicVars[MelodyKey].BaseValue switch
            {
                Melody.Wah => "wah",
                Melody.Cho => "cho",
                Melody.Ki => "ki",
                _ => "none"
            };

            return $"note_{melodyName}";
        }
    }
    
    public override void StoreSaveData(ModifierSave save)
    {
        save.IntProperties.TryAdd(MainFile.ModId + MelodyKey, DynamicVars[MelodyKey].IntValue);
    }

    public override void LoadSaveData(ModifierSave save)
    {
        DynamicVars[MelodyKey].BaseValue = save.IntProperties[MainFile.ModId + MelodyKey];
    }

    protected override IEnumerable<DynamicVar> StickerCanonicalVars =>
    [
        new IntVar(MelodyKey, (decimal) Melody.None)
    ];

    public override void WhenStickerApplied()
    {
        if (DynamicVars[MelodyKey].BaseValue != (decimal) Melody.None) return;
        
        List<Melody> possibleMelodies = [];
            
        if (!Card.Tags.Contains(CardTag.Wah)) possibleMelodies.Add(Melody.Wah);
        if (!Card.Tags.Contains(CardTag.Cho)) possibleMelodies.Add(Melody.Cho);
        if (!Card.Tags.Contains(CardTag.Ki)) possibleMelodies.Add(Melody.Ki);

        Melody chosenMelody = Rng.CombatCardSelection.NextItem(possibleMelodies);

        DynamicVars[MelodyKey].BaseValue = (decimal) chosenMelody;
    }

    public override async Task BeforeCardPlayed(CardPlay cardPlay)
    {
        if (cardPlay.Card != Owner) return;

        CardTag? melody = (Melody) DynamicVars[MelodyKey].BaseValue switch
        {
            Melody.Wah => CardTag.Wah,
            Melody.Cho => CardTag.Cho,
            Melody.Ki => CardTag.Ki,
            _ => null
        };
        if (melody == null) return;

        await MelodyCmd.PlayMelodyVfx(Player.Creature, melody.Value);
    }
}