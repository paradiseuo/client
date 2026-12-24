#nullable enable

using System.Collections.Generic;
using SkillId = ClassicUO.Assets.SkillEntry.HardCodedName;

namespace ClassicUO.Game.UI.Gumps.CharCreation
{
    /// <summary>
    /// A ready-made start for a new character, which the player can still adjust.
    /// </summary>
    /// <param name="NameKey">Language key of its name.</param>
    /// <param name="Icon">Item art shown beside the name.</param>
    /// <param name="Dexterity">Starting Dexterity.</param>
    /// <param name="Intelligence">Starting Intelligence. Strength gets the rest of the stat points.</param>
    /// <param name="Skills">Starting skills and their points, or empty for the player to choose.</param>
    internal sealed record StartingPoint(string NameKey, ushort Icon, int Dexterity, int Intelligence, IReadOnlyList<(SkillId Skill, int Points)> Skills)
    {
        /// <summary>
        /// The server changes stats that don't total exactly this.
        /// </summary>
        public const int STAT_POINTS = 90;

        public const int MIN_STAT = 10;
        public const int MAX_STAT = 60;
        public const int SKILL_COUNT = 3;
        public const int MAX_SKILL = 50;

        /// <summary>
        /// The server gives no skills at all unless they total exactly this.
        /// </summary>
        public const int SKILL_POINTS = 120;

        /// <summary>
        /// Skills left out of the picker: ones a new character can't use, and ones that do little on their own.
        /// <see cref="SkillId.Disarm"/> is Remove Trap.
        /// </summary>
        private static readonly HashSet<SkillId> _hiddenSkills =
        [
            SkillId.Begging, SkillId.DetectHidden, SkillId.ForensicEvaluation, SkillId.Snooping,
            SkillId.TasteIdentification, SkillId.Stealth, SkillId.Disarm
        ];

        /// <summary>
        /// Starting Strength.
        /// </summary>
        public int Strength => STAT_POINTS - Dexterity - Intelligence;

        public static StartingPoint Custom { get; } = new("charcreate_start_custom", 0x13E3, 20, 10, []);

        /// <summary>
        /// The ready-made starting points, in the order they're shown.
        /// </summary>
        public static IReadOnlyList<StartingPoint> ReadyMade { get; } =
        [
            new("charcreate_start_fighter", 0x13B9, 20, 10, [(SkillId.Swordsmanship, 50), (SkillId.Tactics, 40), (SkillId.Healing, 30)]),
            new("charcreate_start_mage", 0x0EFA, 10, 20, [(SkillId.Magery, 50), (SkillId.EvaluateIntelligence, 40), (SkillId.Meditation, 30)]),
            new("charcreate_start_tamer", 0x25D1, 10, 20, [(SkillId.AnimalTaming, 50), (SkillId.AnimalLore, 40), (SkillId.Veterinary, 30)]),
            new("charcreate_start_bard", 0x0EB3, 20, 10, [(SkillId.Musicanship, 50), (SkillId.Provocation, 40), (SkillId.Peacemaking, 30)])
        ];

        /// <summary>
        /// Whether a new character can start with a skill. Everything from Necromancy on isn't on the shard.
        /// </summary>
        /// <param name="skillIndex">Index of the skill in the game's files.</param>
        public static bool IsOffered(int skillIndex) => skillIndex < (int)SkillId.Necromancy && !_hiddenSkills.Contains((SkillId)skillIndex);
    }
}
