using Agents;
using GTFuckingXp.Patches;
using GTFuckingXP.Enums;
using GTFuckingXP.Extensions;
using HarmonyLib;
using Player;

namespace GTFuckingXP.Patches
{
    [HarmonyPatch(typeof(Dam_EnemyDamageBase))]
    internal static class EnemyDamageBasePatches
    {
        [HarmonyPatch(nameof(Dam_EnemyDamageBase.MeleeDamage))]
        [HarmonyPrefix]
        private static void MeleePrefix(Dam_EnemyDamageBase __instance, float dam, Agent sourceAgent)
        {
            if (!__instance.Owner.Alive)
            {
                return;
            }
            if (sourceAgent != null && sourceAgent.IsLocallyOwned)
            {
                if (CacheApiWrapper.GetActiveLevel().CustomScaling.TryGetValue(CustomScaling.MeleeLifesteal, out var value))
                {
                    PlayerAgent playerAgent = sourceAgent.Cast<PlayerAgent>();
                    playerAgent.Damage.AddHealth(dam * value * playerAgent.Damage.HealthMax / 100f, playerAgent);
                }
            }
        }

        [HarmonyPatch(nameof(Dam_EnemyDamageBase.BulletDamage))]
        [HarmonyPrefix]
        private static void BulletPrefix(Dam_EnemyDamageBase __instance, float dam, Agent sourceAgent)
        {
            if (!__instance.Owner.Alive)
            {
                return;
            }
            if (sourceAgent != null && sourceAgent.IsLocallyOwned)
            {
                if (CacheApiWrapper.GetActiveLevel().CustomScaling.TryGetValue(CustomScaling.WeaponLifesteal, out var value))
                {
                    PlayerAgent playerAgent = sourceAgent.Cast<PlayerAgent>();
                    playerAgent.Damage.AddHealth(dam * value * playerAgent.Damage.HealthMax / 100f, playerAgent);
                }
            }
        }
    
        [HarmonyPatch(nameof(Dam_EnemyDamageBase.ProcessReceivedDamage))]
        [HarmonyPrefix]
        private static void ReceiveDamagePrefix(Agent damageSource, float staggerDamageMulti)
        {
            if (_targetBuff == CustomScaling.Invalid)
            {
                return;
            }
            PlayerAgent? playerAgent = damageSource?.TryCast<PlayerAgent>();
            if (playerAgent == null)
            {
                return;
            }

            if (CacheApiWrapper.TryGetActiveLevel(playerAgent, out var level) && level.CustomScaling.TryGetValue(_targetBuff, out var mod))
            {
                staggerDamageMulti *= mod;
            }
        }

        [HarmonyPatch(nameof(Dam_EnemyDamageBase.ReceiveMeleeDamage))]
        [HarmonyPrefix]
        private static void ReceiveMeleeDamagePrefix()
        {
            _targetBuff = CustomScaling.MeleeStaggerMultiplier;
        }

        [HarmonyPatch(nameof(Dam_EnemyDamageBase.ReceiveMeleeDamage))]
        [HarmonyPostfix]
        private static void ReceiveMeleeDamagePostfix()
        {
            _targetBuff = CustomScaling.Invalid;
        }

        [HarmonyPatch(nameof(Dam_EnemyDamageBase.ReceiveBulletDamage))]
        [HarmonyPrefix]
        private static void ReceiveBulletDamagePrefix()
        {
            if (!SentryGunCheckPatches.SentryShot)
            {
                _targetBuff = CustomScaling.WeaponStaggerMultiplier;
            }
        }

        [HarmonyPatch(nameof(Dam_EnemyDamageBase.ReceiveBulletDamage))]
        [HarmonyPostfix]
        private static void ReceiveBulletDamagePostfix()
        {
            _targetBuff = CustomScaling.Invalid;
        }

        private static CustomScaling _targetBuff = CustomScaling.Invalid;
    }
}
