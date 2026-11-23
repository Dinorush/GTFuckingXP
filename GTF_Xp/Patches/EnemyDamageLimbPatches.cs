using Agents;
using GTFuckingXP.Enums;
using GTFuckingXP.Extensions;
using GTFuckingXP.Information.Level;
using HarmonyLib;
using UnityEngine;

namespace GTFuckingXp.Patches
{
    [HarmonyPatch(typeof(Dam_EnemyDamageLimb))]
    public static class EnemyDamageLimbPatches
    {
        [HarmonyPatch(nameof(Dam_EnemyDamageLimb.MeleeDamage))]
        [HarmonyPrefix]
        private static void MeleePrefix(Dam_EnemyDamageLimb __instance, ref float dam, Agent sourceAgent, Vector3 position, Vector3 direction)
        {
            if (!__instance.m_base.Owner.Alive)
            {
                return;
            }
            if (sourceAgent != null && sourceAgent.IsLocallyOwned)
            {
                Level activeLevel = CacheApiWrapper.GetActiveLevel();
                float num = dam;
                num *= CacheApiWrapper.GetActiveLevel().MeleeDamageMultiplier;
                dam = num;

                if (activeLevel.CustomScaling.TryGetValue(CustomScaling.MeleeBackstabMultiplier, out var value))
                {
                    ApplyBackStabMultiplier(ref dam, __instance.ApplyDamageFromBehindBonus(1f, position, direction, 1f), value);
                }
            } 
        }
        [HarmonyPatch(nameof(Dam_EnemyDamageLimb.BulletDamage))]
        [HarmonyPrefix]
        private static void BulletPostfix(Dam_EnemyDamageLimb __instance, ref float dam, Agent sourceAgent, Vector3 position, Vector3 direction)
        {
            if (!__instance.m_base.Owner.Alive)
            {
                return;
            }
            if (sourceAgent != null && sourceAgent.IsLocallyOwned && !SentryGunCheckPatches.SentryShot)
            {
                Level activeLevel = CacheApiWrapper.GetActiveLevel();
                float num = dam;
                num *= CacheApiWrapper.GetActiveLevel().WeaponDamageMultiplier;
                dam = num;
                if (activeLevel.CustomScaling.TryGetValue(CustomScaling.WeaponBackstabMultiplier, out var value))
                {
                    ApplyBackStabMultiplier(ref dam, __instance.ApplyDamageFromBehindBonus(1f, position, direction, 1f), value);
                }
            }
        }
        private static void ApplyBackStabMultiplier(ref float damage, float origBackstab, float buffValue)
        {
            if (buffValue == 1f)
            {
                return;
            }
            float num = (origBackstab - 1f) * (2f * buffValue - 1f) + 1f;
            if (num > 1f)
            {
                damage *= num / origBackstab;
                return;
            }
            damage /= origBackstab;
        }
    }
}
