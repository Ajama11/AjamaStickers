using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Enchantments;

namespace AjamaStickers.AjamaStickersCode.Stickers;

public class Frontload() : BaseSticker
{
    public override bool ExtraConditionalToApply(CardModel card) =>
        !(
            card.Keywords.Contains(CardKeyword.Innate) && 
            card.EnergyCost.GetWithModifiers(CostModifiers.All) == 0
        ) &&
        !(
            card.Type == CardType.Power &&
            card.EnergyCost.GetWithModifiers(CostModifiers.All) <= 1
        ) &&
        !card.EnergyCost.CostsX;

    private const string WasExhaustAlreadyOnCard = "WasExhaustAlreadyOnCard";

    protected override IEnumerable<DynamicVar> StickerCanonicalVars =>
    [
        new EnergyVar(1),
        new IntVar(WasExhaustAlreadyOnCard, -1)
    ];
    
    public override void StoreSaveData(ModifierSave save)
    {
        save.IntProperties.TryAdd(MainFile.ModId + WasExhaustAlreadyOnCard, DynamicVars[WasExhaustAlreadyOnCard].IntValue);
    }

    public override void LoadSaveData(ModifierSave save)
    {
        DynamicVars[WasExhaustAlreadyOnCard].BaseValue = save.IntProperties[MainFile.ModId + WasExhaustAlreadyOnCard];
    }

    public override void WhenStickerApplied()
    {
        Owner!.AddKeyword(CardKeyword.Innate);

        if (DynamicVars[WasExhaustAlreadyOnCard].BaseValue == -1)
        {
            DynamicVars[WasExhaustAlreadyOnCard].BaseValue = Owner.Keywords.Contains(CardKeyword.Exhaust) ? 1 : 0;
        }
        
        if (Owner.Type != CardType.Power &&
            Owner.Enchantment is not SoulsPower &&
            DynamicVars[WasExhaustAlreadyOnCard].BaseValue != 1)
        {
            Owner.AddKeyword(CardKeyword.Exhaust);
        }
        
        Owner.EnergyCost.UpgradeBy(-DynamicVars.Energy.IntValue);
        Owner.EnergyCost.FinalizeUpgrade();
    }
}