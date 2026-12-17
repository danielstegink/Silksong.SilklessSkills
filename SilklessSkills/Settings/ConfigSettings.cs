using BepInEx.Configuration;
using TeamCherry.Localization;

namespace SilklessSkills.Settings
{
    public static class ConfigSettings
    {
#pragma warning disable CS8618 // Non-nullable field must contain a non-null value when exiting constructor. Consider adding the 'required' modifier or declaring as nullable.
        /// <summary>
        /// Integrates with UI to set whether or not Taunt costs Silk
        /// </summary>
        public static ConfigEntry<bool> tauntFlag;

        /// <summary>
        /// Integrates with UI to set whether or not Clawline costs Silk
        /// </summary>
        public static ConfigEntry<bool> harpoonFlag;

        /// <summary>
        /// Integrates with UI to set whether or not Silk Soar costs Silk
        /// </summary>
        public static ConfigEntry<bool> superJumpFlag;

        /// <summary>
        /// Integrates with UI to set whether or not Needolin costs Silk
        /// </summary>
        public static ConfigEntry<bool> needolinFlag;

        /// <summary>
        /// Integrates with UI to set whether or not Silkspeed Anklets costs Silk
        /// </summary>
        public static ConfigEntry<bool> speedFlag;

        /// <summary>
        /// Integrates with UI to set whether or not Silkshot costs Silk
        /// </summary>
        public static ConfigEntry<bool> gunFlag;

        /// <summary>
        /// Integrates with UI to set whether or not Snare Setter costs Silk
        /// </summary>
        public static ConfigEntry<bool> trapFlag;

        /// <summary>
        /// Integrates with UI to set whether or not Wispfire Lantern costs Silk
        /// </summary>
        public static ConfigEntry<bool> lanternFlag;

        /// <summary>
        /// Integrates with UI to set whether or not Linecaster costs Silk
        /// </summary>
        public static ConfigEntry<bool> fishingFlag;
#pragma warning restore CS8618 // Non-nullable field must contain a non-null value when exiting constructor. Consider adding the 'required' modifier or declaring as nullable.

        /// <summary>
        /// Initializes the settings
        /// </summary>
        /// <param name="config"></param>
        public static void Initialize(ConfigFile config)
        {
            // Bind set methods to Config
            bool defaultValue = true;

            // Taunt
            LocalisedString name = new LocalisedString($"Mods.{SilklessSkills.Id}", "TAUNT_NAME");
            LocalisedString description = new LocalisedString($"Mods.{SilklessSkills.Id}", "TAUNT_DESC");
            if (name.Exists &&
                description.Exists)
            {
                tauntFlag = config.Bind("Modifier", name, defaultValue, description);
            }
            else
            {
                tauntFlag = config.Bind("Modifier", "TAUNT_NAME", defaultValue, "TAUNT_DESC");
            }

            // Clawline
            name = new LocalisedString($"Mods.{SilklessSkills.Id}", "HARPOON_NAME");
            description = new LocalisedString($"Mods.{SilklessSkills.Id}", "HARPOON_DESC");
            if (name.Exists &&
                description.Exists)
            {
                harpoonFlag = config.Bind("Modifier", name, defaultValue, description);
            }
            else
            {
                harpoonFlag = config.Bind("Modifier", "HARPOON_NAME", defaultValue, "HARPOON_DESC");
            }

            // Silk Soar
            name = new LocalisedString($"Mods.{SilklessSkills.Id}", "SUPER_JUMP_NAME");
            description = new LocalisedString($"Mods.{SilklessSkills.Id}", "SUPER_JUMP_DESC");
            if (name.Exists &&
                description.Exists)
            {
                superJumpFlag = config.Bind("Modifier", name, defaultValue, description);
            }
            else
            {
                superJumpFlag = config.Bind("Modifier", "SUPER_JUMP_NAME", defaultValue, "SUPER_JUMP_DESC");
            }

            // Needolin
            name = new LocalisedString($"Mods.{SilklessSkills.Id}", "NEEDOLIN_NAME");
            description = new LocalisedString($"Mods.{SilklessSkills.Id}", "NEEDOLIN_DESC");
            if (name.Exists &&
                description.Exists)
            {
                needolinFlag = config.Bind("Modifier", name, defaultValue, description);
            }
            else
            {
                needolinFlag = config.Bind("Modifier", "NEEDOLIN_NAME", defaultValue, "NEEDOLIN_DESC");
            }

            // Silkspeed Anklets
            name = new LocalisedString($"Mods.{SilklessSkills.Id}", "SPEED_NAME");
            description = new LocalisedString($"Mods.{SilklessSkills.Id}", "SPEED_DESC");
            if (name.Exists &&
                description.Exists)
            {
                speedFlag = config.Bind("Modifier", name, defaultValue, description);
            }
            else
            {
                speedFlag = config.Bind("Modifier", "SPEED_NAME", defaultValue, "SPEED_DESC");
            }

            // Silkshot
            name = new LocalisedString($"Mods.{SilklessSkills.Id}", "GUN_NAME");
            description = new LocalisedString($"Mods.{SilklessSkills.Id}", "GUN_DESC");
            if (name.Exists &&
                description.Exists)
            {
                gunFlag = config.Bind("Modifier", name, defaultValue, description);
            }
            else
            {
                gunFlag = config.Bind("Modifier", "GUN_NAME", defaultValue, "GUN_DESC");
            }

            // Snare Setter
            name = new LocalisedString($"Mods.{SilklessSkills.Id}", "TRAP_NAME");
            description = new LocalisedString($"Mods.{SilklessSkills.Id}", "TRAP_DESC");
            if (name.Exists &&
                description.Exists)
            {
                trapFlag = config.Bind("Modifier", name, defaultValue, description);
            }
            else
            {
                trapFlag = config.Bind("Modifier", "TRAP_NAME", defaultValue, "TRAP_DESC");
            }

            // Wispfire Lantern
            name = new LocalisedString($"Mods.{SilklessSkills.Id}", "LANTERN_NAME");
            description = new LocalisedString($"Mods.{SilklessSkills.Id}", "LANTERN_DESC");
            if (name.Exists &&
                description.Exists)
            {
                lanternFlag = config.Bind("Modifier", name, defaultValue, description);
            }
            else
            {
                lanternFlag = config.Bind("Modifier", "LANTERN_NAME", defaultValue, "LANTERN_DESC");
            }

            // Linecaster
            name = new LocalisedString($"Mods.{SilklessSkills.Id}", "FISHING_NAME");
            description = new LocalisedString($"Mods.{SilklessSkills.Id}", "FISHING_DESC");
            if (name.Exists &&
                description.Exists)
            {
                fishingFlag = config.Bind("Modifier", name, defaultValue, description);
            }
            else
            {
                fishingFlag = config.Bind("Modifier", "FISHING_NAME", defaultValue, "FISHING_DESC");
            }
        }
    }
}