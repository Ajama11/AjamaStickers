using BaseLib.Hooks;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Entities.Powers;

namespace AjamaStickers.AjamaStickersCode.Powers;

public class SmileStickerPower : AjamaStickerPower, IMaxHandSizeModifier
{
    public override PowerType Type => PowerType.Buff;
    public override PowerStackType StackType => PowerStackType.Counter;

    public int ModifyMaxHandSize(Player player, int currentMaxHandSize)
    {
        if (player.Creature != Owner) return currentMaxHandSize;

        return currentMaxHandSize + Amount;
    }
}