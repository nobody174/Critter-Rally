//
// Critter Rally
// Author:  nobody174 (nobodylearn174@gmail.com)
// Repo:    https://github.com/nobody174/Critter-Rally
// Patreon: https://www.patreon.com/c/Nobody174
// License: All Rights Reserved
// "It's never too late to give up!"
//

using UnityEngine;
using CritterRally.Race;

namespace CritterRally.Equipment
{
    /// <summary>
    /// Definition data for an equippable gadget ("Nature Tool"). Flat stat
    /// bonuses, some with tradeoffs, each favors a terrain type.
    /// </summary>
    [CreateAssetMenu(fileName = "NewEquipment", menuName = "CritterRally/Equipment")]
    public class Equipment : ScriptableObject
    {
        public string equipmentName;

        public int bonusSprint;
        public int bonusJump;
        public int bonusDig;
        public int bonusSwim;
        public int bonusBalance;

        public TerrainType primaryTerrainType;
    }
}

// Built with assistance from Claude Code by Anthropic.
