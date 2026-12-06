using AjamaStickers.AjamaStickersCode.Extensions;
using AjamaStickers.AjamaStickersCode.Stickers;
using AjamaStickers.AjamaStickersCode.Stickers.SpecificVanilla.Fool;
using AjamaStickers.AjamaStickersCode.Stickers.SpecificVanilla.Ironclad;
using HarmonyLib;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Models;

namespace AjamaStickers.AjamaStickersCode.Patches;

[HarmonyPatch(typeof(CardModel), nameof(CardModel.Tags), MethodType.Getter)]
public static class TagPatch
{
    [HarmonyPostfix]
    public static IEnumerable<CardTag> Postfix(IEnumerable<CardTag> __result, CardModel __instance)
    {
        if (!__instance.TryGetSticker(out BaseSticker? sticker))
            return __result;
        
        List<CardTag> resultToReturn = [..__result];
        
        switch (sticker)
        {
            case StrikeDummy:
                resultToReturn.Add(CardTag.Strike);
                break;
            case Note note:
                switch ((Note.Melody) note.DynamicVars[Note.MelodyKey].BaseValue)
                {
                    case Note.Melody.Wah:
                        resultToReturn.Add(CardTag.Wah);
                        break;
                    case Note.Melody.Cho:
                        resultToReturn.Add(CardTag.Cho);
                        break;
                    case Note.Melody.Ki:
                        resultToReturn.Add(CardTag.Ki);
                        break;
                }
                break;
        }

        return resultToReturn;
    }
}