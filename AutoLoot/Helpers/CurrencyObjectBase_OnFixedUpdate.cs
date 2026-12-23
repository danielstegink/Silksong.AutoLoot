using HarmonyLib;
using UnityEngine;

namespace AutoLoot.Helpers
{
    [HarmonyPatch(typeof(CurrencyObjectBase), "OnFixedUpdate")]
    public static class CurrencyObjectBase_OnFixedUpdate
    {
        [HarmonyPostfix]
        public static void Postfix(CurrencyObjectBase __instance)
        {
            if (__instance.MagnetToolIsEquipped())
            {
                //AutoLoot.instance.Log($"{__instance.name}: Magnet tool equipped");
                DoCollect(__instance);
            }
        }

        /// <summary>
        /// The checks in the regular code don't allow instant looting, so I've duplicated the code here and
        /// removed the unwanted parts
        /// </summary>
        /// <param name="__instance"></param>
        private static void DoCollect(CurrencyObjectBase __instance)
        {
            if (!__instance.activated && 
                !CurrencyObjectBase.IsHeroDead)
            {
                //AutoLoot.instance.Log($"{__instance.name}: Collecting");
                if ((bool)__instance.pickupEffect)
                {
                    Vector3 position = __instance.transform.position;
                    position.z = 0.001f;
                    __instance.pickupEffect.Spawn(position);
                }

                VibrationManager.PlayVibrationClipOneShot(__instance.pickupVibration);
                float recycleTime = __instance.PlaySound(__instance.pickupSounds);
                if (__instance.Collect())
                {
                    //AutoLoot.instance.Log($"{__instance.name}: Collected");
                    __instance.Disable(recycleTime);
                }
            }
        }
    }
}
