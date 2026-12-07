using AjamaStickers.AjamaStickersCode.Extensions;
using AjamaStickers.AjamaStickersCode.ModInterop;
using AjamaStickers.AjamaStickersCode.Powers;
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

public class Smile() : BaseSticker
{
    public override bool CanSpawn(Player player) =>
        player.Character is MegaCrit.Sts2.Core.Models.Characters.Fool;

    public override bool ExtraConditionalToApply(CardModel card) =>
        card.Type == CardType.Power ||
        card.EnergyCost.GetWithModifiers(CostModifiers.All) >= 2;

    protected override IEnumerable<DynamicVar> StickerCanonicalVars =>
    [
        new PowerVar<SmileStickerPower>(1),
        new CardsVar(2)
    ];

    public override List<IHoverTip> ExtraHoverTips =>
    [
        HoverTipFactory.FromCard<Sadness>()
    ];

    public override async Task AfterCardPlayed(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        if (cardPlay.Card != Owner) return;

        await MyActions.ApplySelf<SmileStickerPower>(choiceContext, this);
        
        await MyActions.CreateCards(ModelDb.Card<Sadness>(), DynamicVars.Cards.IntValue, this);
    }
}