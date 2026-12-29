using BaseLib.Abstracts;
using BaseLib.Extensions;
using Godot;
using MegaCrit.Sts2.Core.Assets;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Cards;
using MegaCrit.Sts2.Core.Runs;

namespace AjamaStickers.AjamaStickersCode.Stickers;

public abstract class BaseSticker : CardModifier, ICustomModel
{
    public virtual bool RequiresCardToBePlayable => true;
    public virtual bool HideNewLineOverride => false;
    public virtual List<IHoverTip> ExtraHoverTips => [];
    protected virtual IEnumerable<DynamicVar> StickerCanonicalVars => [];
    
    public virtual bool ExtraConditionalToApply(CardModel card) => true;
    public virtual bool CanSpawn(Player player) => true;
    public virtual void WhenStickerApplied() { }
    public virtual void AddExtraArgsToLoc(LocString loc) { }
    public virtual string? IconNameReplacement => null;

    public Texture2D BigIcon
    {
        get
        {
            string name = IconNameReplacement ?? Id.Entry.RemovePrefix().ToLowerInvariant();
            
            string path = $"res://AjamaStickers/images/stickers/{name}.png";
            const string placeholderPath = "res://AjamaStickers/images/stickers/base_sticker.png";
            
            return ResourceLoader.Exists(path) ?
                PreloadManager.Cache.GetTexture2D(path) :
                PreloadManager.Cache.GetTexture2D(placeholderPath);
        }
    }
    
    public Texture2D SmallIcon
    {
        get
        {
            string name = IconNameReplacement ?? Id.Entry.RemovePrefix().ToLowerInvariant();
            
            string path = $"res://AjamaStickers/images/stickers/{name}_small.png";
            const string placeholderPath = "res://AjamaStickers/images/stickers/base_sticker_small.png";
            
            return ResourceLoader.Exists(path) ?
                PreloadManager.Cache.GetTexture2D(path) :
                PreloadManager.Cache.GetTexture2D(placeholderPath);
        }
    }
    
    public bool ValuesSetForThisSave { get; set; }

    public const string ActiveKey = "Active";
    protected sealed override IEnumerable<DynamicVar> CanonicalVars =>
    [
        new BoolVar(ActiveKey, true),
        ..StickerCanonicalVars
    ];

    public bool Active
    {
        get => ((BoolVar) DynamicVars[ActiveKey]).BoolVal;
        set => ((BoolVar) DynamicVars[ActiveKey]).BoolVal = value;
    }

    public int PlayerCount => RunManager.Instance.State?.Players.Count ?? 0;
    public bool IsMultiplayer => PlayerCount > 1;
    public bool InCombat => Owner?.IsInCombat ?? false;
    
    public CardModel Card => Owner!;
    public Player Player => Owner?.Owner!;
    public List<Player> OtherPlayers =>
        Owner?.Owner.RunState.Players.Where(p => p != Owner.Owner).ToList()!;
    public List<Creature> Allies =>
        Owner?.CombatState?.PlayerCreatures.Where(c => c.IsAlive && c != Owner.Owner.Creature).ToList()!;
    public ICombatState? CombatState => Owner?.CombatState;
    public RunRngSet Rng => Player.RunState.Rng;

    public LocString TitleLocString => GetLoc("title");
    public string Title => TitleLocString.GetFormattedText();

    public LocString SelectionScreenPrompt => GetLoc("selectionScreenPrompt");

    public static bool IsNotSelfDupingCard(CardModel card) =>
        card is not (Anger or Undeath or AdaptiveStrike or Outrage or Growth) &&
        card.Id.Entry != "THEWITCH-SPROUTS" &&
        card.Id.Entry != "STS2ARIS-CONFIDENCE" &&
        card.Id.Entry != "STS2HOSHINO-FIRST_SHOT" &&
        card.Id.Entry != "THEHEROEXPANSION-FROM_THE_GRAVE" &&
        card.Id.Entry != "DIVAMOD-SYMPHONIC_BREAK" &&
        card.Id.Entry != "INTOTHESPIREVERSE-PURE_SUFFERING";
    
    public static bool HasAnySticker(CardModel card) =>
        Modifiers(card).Any(m => m is BaseSticker);

    public bool CanApplySticker(CardModel card)
    {
        return !HasAnySticker(card) && CanApplyStickerInternal(card);
    }

    /// <summary>
    /// Doesn't care if the card already has a Sticker, for debug purposes.
    /// </summary>
    public bool CanApplyStickerInternal(CardModel card)
    {
        bool possiblyPlayable = true;
        if (RequiresCardToBePlayable)
            possiblyPlayable = !card.Keywords.Contains(CardKeyword.Unplayable);
        
        return card.Rarity != CardRarity.Quest && possiblyPlayable && ExtraConditionalToApply(card);
    }

    private static readonly Dictionary<Type, List<CharacterModel>> _draftRequirements = [];
    public bool DraftRequirement(Player player, Func<CardModel, bool> shouldCharacterCount, int minimum = 1)
    {
        Type callingSticker = GetType();
        
        if (!_draftRequirements.ContainsKey(callingSticker))
        {
            _draftRequirements[callingSticker] = [];
            
            foreach (var character in ModelDb.AllCharacters)
            {
                if (minimum == 1)
                {
                    if (character.CardPool.AllCards.Any(shouldCharacterCount))
                        _draftRequirements[callingSticker].Add(character);
                }
                else
                {
                    if (character.CardPool.AllCards.Count(shouldCharacterCount) >= minimum)
                        _draftRequirements[callingSticker].Add(character);
                }
            }
            
            MainFile.Logger.Warn($"{Title} can spawn for only {_draftRequirements[callingSticker].AsReadable(", ")}");
        }

        return _draftRequirements[callingSticker].Contains(player.Character);
    }

    public override void OnInitialApplication()
    {
        if (ValuesSetForThisSave) return;
        
        WhenStickerApplied();

        ValuesSetForThisSave = true;
    }

    public override void AddTips(List<IHoverTip> tips)
    {
        LocString description = GetLoc();
        AddExtraArgsToLoc(description);
        
        tips.Add(new HoverTip(TitleLocString, description, SmallIcon));
        tips.AddRange(ExtraHoverTips);
    }

    public override void ModifyDescription(Creature? target, ref string description)
    {
        LocString? beforeCard = null;
        LocString? afterCard = null;

        if (LocString.Exists("card_modifiers", $"{Id.Entry}.beforeCard"))
            beforeCard = GetLoc("beforeCard");
        
        if (LocString.Exists("card_modifiers", $"{Id.Entry}.afterCard"))
            afterCard = GetLoc("afterCard");

        if (beforeCard != null)
        {
            string beforeCardText = beforeCard.GetFormattedText();
            
            if (!HideNewLineOverride && !beforeCard.GetRawText().StartsWith("{Active:") && description.Length != 0)
            {
                beforeCardText = beforeCardText + "\n";
            }
            
            description = beforeCardText + description;
        }
        
        if (afterCard != null)
        {
            string afterCardText = afterCard.GetFormattedText();
            
            if (!HideNewLineOverride && !afterCard.GetRawText().StartsWith("{Active:") && description.Length != 0)
            {
                afterCardText = "\n" + afterCardText;
            }
            
            description = description + afterCardText;
        }
    }
    
    public override LocString GetLoc(string subKey = "description")
    {
        LocString loc = base.GetLoc(subKey);
        
        if (Owner == null) return loc;
        
        loc.Add("InCombat", InCombat);
        loc.Add("IsMultiplayer", IsMultiplayer);
        
        AddExtraArgsToLoc(loc);

        return loc;
    }
}