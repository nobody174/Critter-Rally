//
// Critter Rally
// Author:  nobody174 (nobodylearn174@gmail.com)
// Repo:    https://github.com/nobody174/Critter-Rally
// Patreon: https://www.patreon.com/c/Nobody174
// License: All Rights Reserved
// "It's never too late to give up!"
//

using System;
using System.Collections.Generic;
using CritterRally.Equipment;

namespace CritterRally.Critters
{
    /// <summary>
    /// Runtime state for one owned critter instance. Stats are derived from
    /// its CritterSpecies definition + level + equipped gadgets, never
    /// hand-authored per instance (see CLAUDE.md Rule 2).
    /// </summary>
    [Serializable]
    public class Critter
    {
        public const int MaxEquippedGadgets = 2;

        public int id;
        public string speciesId; // matches CritterSpecies.speciesName, used for save lookup
        public int level = 1;
        public int experience;

        [NonSerialized] public CritterSpecies species;
        [NonSerialized] public List<Equipment.Equipment> equippedGadgets = new();

        public int Sprint { get; private set; }
        public int Jump { get; private set; }
        public int Dig { get; private set; }
        public int Swim { get; private set; }
        public int Balance { get; private set; }

        /// <summary>XP needed to reach the next level from the current one. Linear per ROADMAP.md (locked 2026-07-29).</summary>
        public int ExperienceToNextLevel => 100 + (level - 1) * 50;

        /// <returns>True if equipped (false if already at MaxEquippedGadgets).</returns>
        public bool EquipGadget(Equipment.Equipment gadget)
        {
            if (equippedGadgets.Count >= MaxEquippedGadgets)
                return false;

            equippedGadgets.Add(gadget);
            CalculateStats();
            return true;
        }

        public void UnequipGadget(Equipment.Equipment gadget)
        {
            equippedGadgets.Remove(gadget);
            CalculateStats();
        }

        /// <summary>
        /// Adds XP and applies any level-ups the amount crosses (handles
        /// multi-level jumps in one call), recalculating stats afterward.
        /// </summary>
        public void AddExperience(int amount)
        {
            experience += amount;

            while (experience >= ExperienceToNextLevel)
            {
                experience -= ExperienceToNextLevel;
                level++;
            }

            CalculateStats();
        }

        public void CalculateStats()
        {
            if (species == null)
                throw new InvalidOperationException(
                    $"Critter {id} has no species assigned; cannot calculate stats.");

            Sprint = (int)(species.baseSprint + species.growthSprint * level);
            Jump = (int)(species.baseJump + species.growthJump * level);
            Dig = (int)(species.baseDig + species.growthDig * level);
            Swim = (int)(species.baseSwim + species.growthSwim * level);
            Balance = (int)(species.baseBalance + species.growthBalance * level);

            foreach (var gadget in equippedGadgets)
            {
                Sprint += gadget.bonusSprint;
                Jump += gadget.bonusJump;
                Dig += gadget.bonusDig;
                Swim += gadget.bonusSwim;
                Balance += gadget.bonusBalance;
            }
        }
    }
}

// Built with assistance from Claude Code by Anthropic.
