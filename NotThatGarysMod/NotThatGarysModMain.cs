using Base.Levels;
using PhoenixPoint.Common.Game;
using PhoenixPoint.Modding;
using System.Linq;
using UnityEngine;
using Base.Core;
using Base.Defs;
using PhoenixPoint.Tactical.Entities.Weapons;
using PhoenixPoint.Tactical.Entities.Abilities;
using System.Collections.Generic;
using PhoenixPoint.Tactical.Entities.DamageKeywords;

namespace NotThatGarysMod
{
	/// <summary>
	/// This is the main mod class. Only one can exist per assembly.
	/// If no ModMain is detected in assembly, then no other classes/callbacks will be called.
	/// </summary>
	public class NotThatGarysModMain : ModMain
	{
		/// Config is accessible at any time, if any is declared.
		public new NotThatGarysModConfig Config => (NotThatGarysModConfig)base.Config;

		/// This property indicates if mod can be Safely Disabled from the game.
		/// Safely sisabled mods can be reenabled again. Unsafely disabled mods will need game restart ot take effect.
		/// Unsafely disabled mods usually cannot revert thier changes in OnModDisabled
		public override bool CanSafelyDisable => true;

		/// <summary>
		/// Callback for when mod is enabled. Called even on game starup.
		/// </summary>
		public override void OnModEnabled() {

			/// All mod dependencies are accessible and always loaded.
			int c = Dependencies.Count();
			/// Mods have their own logger. Message through this logger will appear in game console and Unity log file.
			Logger.LogInfo($"Mod Running.");
			/// Metadata is whatever is written in meta.json
			string v = MetaData.Version.ToString();
			/// Game creates Harmony object for each mod. Accessible if needed.
			HarmonyLib.Harmony harmony = (HarmonyLib.Harmony)HarmonyInstance;
			/// Mod instance is mod's runtime representation in game.
			string id = Instance.ID;
			/// Game creates Game Object for each mod. 
			GameObject go = ModGO;
			/// PhoenixGame is accessible at any time.
			PhoenixGame game = GetGame();

			/// Apply any general game modifications.
			DefRepository Repo = GameUtl.GameComponent<DefRepository>();
			string abilityName = "TechnicianBashStrike_AbilityDef";
			BashAbilityDef technicianStrike = Repo.GetAllDefs<BashAbilityDef>().FirstOrDefault(a=>a.name.Equals(abilityName));
			if(technicianStrike==null)
			{
				Logger.LogInfo($"Technician Strike Ability Not Found");
			}else
			{
				technicianStrike.ActionPointCost = 0.5f;
			}

			string weaponName = "NJ_Technician_MechArms_WeaponDef";
			WeaponDef MechArms = Repo.GetAllDefs<WeaponDef>().FirstOrDefault(a=>a.name.Equals(weaponName));
			if (MechArms == null)
			{
				Logger.LogInfo($"Could Not Find WeaponDef named {weaponName}");
			}else
			{
				Logger.LogInfo($"{MechArms}");
				LogDamagePayload(MechArms);
				MechArms.DamagePayload.DamageKeywords.Clear();				
				DamageKeywordDef ParalysisDamageDef = Repo.GetAllDefs<DamageKeywordDef>().FirstOrDefault(k=>k.name.Equals("Paralysing_DamageKeywordDataDef"));
				DamageKeywordPair ParalysisDamagePair = new DamageKeywordPair
				{
					DamageKeywordDef = ParalysisDamageDef,
					Value = 180
				};
				MechArms.DamagePayload.DamageKeywords.Add(ParalysisDamagePair);
				DamageKeywordDef PierceDamageDef = Repo.GetAllDefs<DamageKeywordDef>().FirstOrDefault(k=>k.name.Equals("Piercing_DamageKeywordDataDef"));
				DamageKeywordPair PierceDamagePair = new DamageKeywordPair
				{
					DamageKeywordDef = PierceDamageDef,
					Value = 60
				};
				MechArms.DamagePayload.DamageKeywords.Add(PierceDamagePair);
				DamageKeywordDef DamageDamageDef = Repo.GetAllDefs<DamageKeywordDef>().FirstOrDefault(k=>k.name.Equals("Damage_DamageKeywordDataDef"));
				DamageKeywordPair DamageDamagePair = new DamageKeywordPair
				{
					DamageKeywordDef = DamageDamageDef,
					Value = 1
				};
				MechArms.DamagePayload.DamageKeywords.Add(DamageDamagePair);
				LogDamagePayload(MechArms);
			}
		}

		public void LogDamagePayload(WeaponDef weapon)
		{
			
			Logger.LogInfo($"{weapon.DamagePayload}");
			Logger.LogInfo($"{weapon.DamagePayload.DamageKeywords}");
			foreach(DamageKeywordPair pair in weapon.DamagePayload.DamageKeywords)
			{
				Logger.LogInfo($"{pair}");
				Logger.LogInfo($"{pair.GetType()}");
			}
		}

		/// <summary>
		/// Callback for when mod is disabled. This will be called even if mod cannot be safely disabled.
		/// Guaranteed to have OnModEnabled before.
		/// </summary>
		public override void OnModDisabled() {
			/// Undo any game modifications if possible. Else "CanSafelyDisable" must be set to false.
			DefRepository Repo = GameUtl.GameComponent<DefRepository>();
			string name = "NJ_Technician_MechArms_WeaponDef";
			WeaponDef MechArms = Repo.GetAllDefs<WeaponDef>().FirstOrDefault(a=>a.name.Equals(name));
			MechArms.APToUsePerc = 0;
			DamageKeywordDef ShockDamageDef = Repo.GetAllDefs<DamageKeywordDef>().FirstOrDefault(k=>k.name.Equals("Shock_DamageKeywordDataDef"));
            DamageKeywordPair ShockDamagePair = new DamageKeywordPair
            {
                DamageKeywordDef = ShockDamageDef,
                Value = 180
            };
			MechArms.DamagePayload.DamageKeywords = new List<DamageKeywordPair>
            {
                ShockDamagePair
            };
			string abilityName = "TechnicianBashStrike_AbilityDef";
			BashAbilityDef technicianStrike = Repo.GetAllDefs<BashAbilityDef>().FirstOrDefault(a=>a.name.Equals(abilityName));
			if(technicianStrike==null)
			{
				Logger.LogInfo($"Technician Strike Ability Not Found");
			}else
			{
				technicianStrike.ActionPointCost = -1.0f;
			}
			/// ModGO will be destroyed after OnModDisabled.
		}

		/// <summary>
		/// Callback for when any property from mod's config is changed.
		/// </summary>
		public override void OnConfigChanged() {
			/// Config is accessible at any time.
		}

		/// <summary>
		/// In Phoenix Point there can be only one active level at a time. 
		/// Levels go through different states (loading, unloaded, start, etc.).
		/// General puprose level state change callback.
		/// </summary>
		/// <param name="level">Level being changed.</param>
		/// <param name="prevState">Old state of the level.</param>
		/// <param name="state">New state of the level.</param>
		public override void OnLevelStateChanged(Level level, Level.State prevState, Level.State state) {
			/// Alternative way to access current level at any time.
			Level l = GetLevel();
		}

		/// <summary>
		/// Useful callback for when level is loaded, ready, and starts.
		/// Usually game setup is executed.
		/// </summary>
		/// <param name="level">Level that starts.</param>
		public override void OnLevelStart(Level level) {
		}

		/// <summary>
		/// Useful callback for when level is ending, before unloading.
		/// Usually game cleanup is executed.
		/// </summary>
		/// <param name="level">Level that ends.</param>
		public override void OnLevelEnd(Level level) {
		}
	}
}
