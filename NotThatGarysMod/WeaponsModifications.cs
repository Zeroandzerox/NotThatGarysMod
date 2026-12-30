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
using System.ComponentModel;


namespace WeaponsModifications
{
	/// <summary>
	/// This is the main mod class. Only one can exist per assembly.
	/// If no ModMain is detected in assembly, then no other classes/callbacks will be called.
	/// </summary>
	public class WeaponMod
	{
		public void FixTechnicianArms(DefRepository Repo)
		{
			/// Apply any general game modifications.
			string abilityName = "TechnicianBashStrike_AbilityDef";
			Repo ??= GameUtl.GameComponent<DefRepository>(); 
			technicianStrike = GetDef(abilityName, Repo);
			technicianStrike.ActionPointCost = 0.5f;
			
			string weaponName = "NJ_Technician_MechArms_WeaponDef";
			WeaponDef MechArms = GetDef(weaponName, Repo);
			Logger.LogInfo($"{MechArms}");
			LogDamagePayload(MechArms);
			MechArms.DamagePayload.DamageKeywords = new List<DamageKeywordPair>
			{
				new DamageKeywordPair
				{
					DamageKeywordDef = GetDef("Paralysing_DamageKeywordDataDef", Repo),
					Value = 180
				},
				new DamageKeywordPair
				{
					DamageKeywordDef = GetDef("Piercing_DamageKeywordDataDef", Repo),
					Value = 60
				},
				new DamageKeywordPair
				{
					DamageKeywordDef = GetDef("Damage_DamageKeywordDataDef", Repo),
					Value = 10
				}
			};
			
			LogDamagePayload(MechArms);
			
		}
		public void ResetTechincianArms(DefRepository Repo)
		{
			string abilityName = "TechnicianBashStrike_AbilityDef";
			Repo ??= GameUtl.GameComponent<DefRepository>(); 
			technicianStrike = GetDef(abilityName, Repo);
			technicianStrike.ActionPointCost = -1.0f;
			
			string weaponName = "NJ_Technician_MechArms_WeaponDef";
			WeaponDef MechArms = GetDef(weaponName, Repo);
			MechArms.DamagePayload.DamageKeywords = new List<DamageKeywordPair>
			{
				DamageKeyword =	GetDef("Shock_DamageKeywordDataDef"),
				Value = 180
			};
		}
		private object GetDef(string name, DefRepository Repo)
		{
			BaseDef Definition = Repo.GetAllDefs<BaseDef>().FirstOrDefault(k=>k.name.Equals(name));
			if (Definition == null)
			{
				Logger.LogInfo($"Could Not Find {Definition.GetType()} named {name}");
				throw new NullReferenceException($"Could Not Find {Definition.GetType()} named {name}");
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
	}
}
	
	
