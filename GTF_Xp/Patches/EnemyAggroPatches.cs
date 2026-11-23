using Agents;
using Enemies;
using GTFuckingXP.Enums;
using GTFuckingXP.Extensions;
using GTFuckingXP.Information.Level;
using HarmonyLib;
using Player;

namespace GTFuckingXP.Patches
{
    [HarmonyPatch]
    internal static class EnemyAggroPatches
    {
        struct AggroMod
        {
            public float randMult;
            public float plus;
            public bool valid;
            public Level? level;

            public AggroMod()
            {
                randMult = 0f;
                plus = 0f;
                valid = false;
                level = null;
            }

            public void Set(Level? level)
            {
                this.level = level;
                valid = valid && level != null;
                randMult = (level?.CustomScaling.GetValueOrDefault(CustomScaling.EnemyRandomAggroMultiplier) - 1) ?? 0;
                plus = level?.CustomScaling.GetValueOrDefault(CustomScaling.EnemyAggroPlus) ?? 0;
            }
        }

        private static List<AggroMod> _aggroMods = new(4);
        private static float _levelUpdateTime = 0f;

        [HarmonyPatch(typeof(EnemyDetection), nameof(EnemyDetection.UpdateInCombatDetection))]
        [HarmonyWrapSafe]
        [HarmonyPrefix]
        private static void EnemyAggroMultiplier(EnemyDetection __instance, bool __result)
        {
            if (!__result)
            {
                return;
            }

            var playerList = PlayerManager.PlayerAgentsInLevel;
            while (_aggroMods.Count < playerList.Count)
                _aggroMods.Add(new());

            bool updateLevels = Clock.Time != _levelUpdateTime;
            if (updateLevels)
                _levelUpdateTime = Clock.Time;

            foreach (var player in playerList)
            {
                var index = player.PlayerSlotIndex;
                var mod = _aggroMods[index];
                mod.valid = player.Alive && player.DimensionIndex == __instance.m_ai.Agent.DimensionIndex;

                if (!mod.valid || !updateLevels)
                {
                    _aggroMods[index] = mod;
                    continue;
                }

                CacheApiWrapper.TryGetActiveLevel(player, out var level);
                mod.Set(level);
                _aggroMods[index] = mod;
            }

            var targets = EnemyDetection.s_behaviourData.Targets;
            foreach (AgentTarget agentTarget in targets)
            {
                var slot = agentTarget.m_agent.Cast<PlayerAgent>().PlayerSlotIndex;
                var mod = _aggroMods[slot];
                if (!mod.valid) continue;

                agentTarget.m_score += mod.randMult * agentTarget.m_rndWeight;
                agentTarget.m_score += mod.plus;
            }

            float num = EnemyDetection.s_bestTargetScore;
            AgentTarget target = EnemyDetection.s_bestTarget;
            foreach (AgentTarget agentTarget in targets)
            {
                if (num < agentTarget.m_score)
                {
                    num = agentTarget.m_score;
                    target = agentTarget;
                }
            }

            EnemyDetection.s_behaviourData.m_ai.Target = target;
        }
    }
}
