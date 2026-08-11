//
// Critter Rally
// Author:  nobody174 (nobodylearn174@gmail.com)
// Repo:    https://github.com/nobody174/Critter-Rally
// Patreon: https://www.patreon.com/c/Nobody174
// License: All Rights Reserved
// "It's never too late to give up!"
//

using System;

namespace CritterRally.Save
{
    /// <summary>
    /// List-of-structs replacement for Dictionary&lt;int,int&gt; — JsonUtility
    /// cannot serialize Dictionary (silently produces empty data). See
    /// CLAUDE.md "JsonUtility constraint" and ROADMAP.md 2026-07-29 decision.
    /// </summary>
    [Serializable]
    public class BiomeProgressEntry
    {
        public int biomeId;
        public int highestDifficultyCleared;
    }
}

// Built with assistance from Claude Code by Anthropic.
