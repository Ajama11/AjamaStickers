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

namespace AjamaStickers.AjamaStickersCode.Stickers.SpecificVanilla.Fool;

public class Arrow() : BaseSticker
{
    public override bool CanSpawn(Player player) =>
        player.Character is MegaCrit.Sts2.Core.Models.Characters.Fool ||
        player.Deck.Cards.Any(card => card.Tags.Contains(CardTag.Shoot));

    public override bool ExtraConditionalToApply(CardModel card) =>
        IsNotSelfDupingCard(card);
    
    protected override IEnumerable<DynamicVar> StickerCanonicalVars =>
    [
        new RepeatVar(1)
    ];

    public override List<IHoverTip> ExtraHoverTips =>
    [
        Card.ArrowHoverTip
    ];

    public override Task AfterCardPlayed(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        if (cardPlay.Card != Owner) return Task.CompletedTask;
        if (!Active) return Task.CompletedTask;

        for (int i = 0; i < DynamicVars.Repeat.IntValue; i++)
        {
            ArrowCmd.GainArrowSlot(Player);
        }
        
        Active = false;
        
        return Task.CompletedTask;
    }
}