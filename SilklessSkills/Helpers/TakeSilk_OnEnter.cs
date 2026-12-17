using HarmonyLib;
using HutongGames.PlayMaker.Actions;
using SilklessSkills.Settings;

namespace SilklessSkills.Helpers
{
    [HarmonyPatch(typeof(TakeSilk), "OnEnter")]
    public static class TakeSilk_OnEnter
    {
        [HarmonyPrefix]
        public static void Prefix(TakeSilk __instance, out int __state)
        {
            __state = __instance.amount.Value;
            if (NegateCost(__instance))
            {
                __instance.amount.Value = 0;
            }
        }

        [HarmonyPostfix]
        public static void Postfix(TakeSilk __instance, int __state)
        {
            __instance.amount.Value = __state;
        }

        /// <summary>
        /// Determines if a skill's cost needs to be negated
        /// </summary>
        /// <param name="__instance"></param>
        /// <param name="skill">Name of the skill to negate</param>
        /// <returns></returns>
        private static bool NegateCost(TakeSilk __instance)
        {
            SilkSkills skill = GetCurrentSkill(__instance);
            switch (skill)
            {
                case SilkSkills.Taunt:
                    return ConfigSettings.tauntFlag.Value;
                case SilkSkills.Clawline:
                    return ConfigSettings.harpoonFlag.Value;
                case SilkSkills.Needolin:
                    return ConfigSettings.needolinFlag.Value;
                case SilkSkills.Linecaster:
                    return ConfigSettings.fishingFlag.Value;
                default:
                    return false;
            }
        }

        /// <summary>
        /// Gets the name of the skill currently being checked
        /// </summary>
        /// <param name="__instance"></param>
        /// <returns></returns>
        private static SilkSkills GetCurrentSkill(TakeSilk __instance)
        {
            if (__instance.Fsm.Name.Equals("Silk Specials") &&
                __instance.State.Name.Equals("Silk Taunt"))
            {
                return SilkSkills.Taunt;
            }

            if (__instance.Fsm.Name.Equals("Harpoon Dash") &&
                __instance.State.Name.Equals("Take Control"))
            {
                return SilkSkills.Clawline;
            }

            if (__instance.State.Name.Equals("Take Silk End"))
            {
                return SilkSkills.Needolin;
            }

            if (__instance.State.name.Equals("Caster Charge Ground"))
            {
                return SilkSkills.Linecaster;
            }

            return SilkSkills.None;
        }
    }
}