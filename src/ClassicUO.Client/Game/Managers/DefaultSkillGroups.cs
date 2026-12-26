#nullable enable

using System.Collections.Generic;
using SkillId = ClassicUO.Assets.SkillEntry.HardCodedName;

namespace ClassicUO.Game.Managers
{
    /// <summary>
    /// The groups a character's skills start in, by the kind of character that uses them.
    /// </summary>
    internal static class DefaultSkillGroups
    {
        /// <summary>
        /// Each group's language key and skills, in the order they're shown. Every skill on the shard is in exactly one.
        /// <see cref="SkillId.Enticement"/> is Discordance, and <see cref="SkillId.Disarm"/> is Remove Trap.
        /// </summary>
        public static IReadOnlyList<(string NameKey, SkillId[] Skills)> All { get; } =
        [
            ("skill_group_fighting",
            [
                SkillId.Anatomy, SkillId.ArmsLore, SkillId.Fencing, SkillId.MaceFighting,
                SkillId.Swordsmanship, SkillId.Tactics, SkillId.Wrestling
            ]),
            ("skill_group_survival",
            [
                SkillId.Camping, SkillId.Healing, SkillId.Parrying, SkillId.ResistingSpells
            ]),
            ("skill_group_hunting",
            [
                SkillId.Archery, SkillId.ForensicEvaluation, SkillId.TasteIdentification, SkillId.Tracking
            ]),
            ("skill_group_magic",
            [
                SkillId.EvaluateIntelligence, SkillId.ItemID, SkillId.Magery, SkillId.Meditation,
                SkillId.SpiritSpeak
            ]),
            ("skill_group_taming",
            [
                SkillId.AnimalLore, SkillId.AnimalTaming, SkillId.Herding, SkillId.Veterinary
            ]),
            ("skill_group_barding",
            [
                SkillId.Enticement, SkillId.Musicanship, SkillId.Peacemaking, SkillId.Provocation
            ]),
            ("skill_group_thievery",
            [
                SkillId.Begging, SkillId.DetectHidden, SkillId.Disarm, SkillId.Hiding,
                SkillId.Lockpicking, SkillId.Poisoning, SkillId.Snooping, SkillId.Stealing,
                SkillId.Stealth
            ]),
            ("skill_group_crafting",
            [
                SkillId.Alchemy, SkillId.Blacksmith, SkillId.Bowcraft, SkillId.Carpentry,
                SkillId.Cartography, SkillId.Cooking, SkillId.Inscription, SkillId.Tailoring,
                SkillId.Tinkering
            ]),
            ("skill_group_gathering",
            [
                SkillId.Fishing, SkillId.Lumberjacking, SkillId.Mining
            ])
        ];
    }
}
