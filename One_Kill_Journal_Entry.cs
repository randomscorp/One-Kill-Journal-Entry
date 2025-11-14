using Modding;
using System;
using System.Collections.Generic;

namespace One_Kill_Journal_Entry
{
    public class One_Kill_Journal_EntryMod : Mod, IMenuMod
    {
        private static One_Kill_Journal_EntryMod? _instance;
        public bool enabled = true;
        internal static One_Kill_Journal_EntryMod Instance
        {
            get
            {
                if (_instance == null)
                {
                    throw new InvalidOperationException($"An instance of {nameof(One_Kill_Journal_EntryMod)} was never constructed");
                }
                return _instance;
            }
        }

        public bool ToggleButtonInsideMenu => throw new NotImplementedException();

        public override string GetVersion() => GetType().Assembly.GetName().Version.ToString();

        public One_Kill_Journal_EntryMod() : base("One_Kill_Journal_Entry")
        {
            _instance = this;
        }

        public override void Initialize()
        {
            ModHooks.RecordKillForJournalHook += JournalEntryPatcher;
        }

        private void JournalEntryPatcher(EnemyDeathEffects enemyDeathEffects, string playerDataName, string killedBoolPlayerDataLookupKey, string killCountIntPlayerDataLookupKey, string newDataBoolPlayerDataLookupKey)
        {
            if(enabled)
            {
                PlayerData.instance.SetBool(killedBoolPlayerDataLookupKey, true);
                PlayerData.instance.SetInt(killCountIntPlayerDataLookupKey,0);
            }
        }

        public List<IMenuMod.MenuEntry> GetMenuData(IMenuMod.MenuEntry? toggleButtonEntry)
        {
            return new List<IMenuMod.MenuEntry>()
            {
                new IMenuMod.MenuEntry
                {
                    Name = "Enabled",
                    Values = new string[]{ "On", "Off"},
                    Saver = opt => this.enabled = opt ==0,
                    Loader = () => this.enabled ? 0: 1

                }
            };
        }
    }
}
