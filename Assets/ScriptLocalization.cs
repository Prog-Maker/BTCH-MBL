using UnityEngine;

namespace I2.Loc
{
	public static class ScriptLocalization
	{

		public static class Bonuses
		{
			public static string Auto 		{ get{ return LocalizationManager.GetTranslation ("Bonuses/Auto"); } }
		}

		public static class Buttons
		{
			public static string Continue 		{ get{ return LocalizationManager.GetTranslation ("Buttons/Continue"); } }
			public static string Skip 		{ get{ return LocalizationManager.GetTranslation ("Buttons/Skip"); } }
			public static string ResetAccount 		{ get{ return LocalizationManager.GetTranslation ("Buttons/ResetAccount"); } }
			public static string Cancel 		{ get{ return LocalizationManager.GetTranslation ("Buttons/Cancel"); } }
			public static string FreeUpgrade 		{ get{ return LocalizationManager.GetTranslation ("Buttons/FreeUpgrade"); } }
			public static string Take 		{ get{ return LocalizationManager.GetTranslation ("Buttons/Take"); } }
			public static string Buy 		{ get{ return LocalizationManager.GetTranslation ("Buttons/Buy"); } }
			public static string Claim 		{ get{ return LocalizationManager.GetTranslation ("Buttons/Claim"); } }
			public static string PlayNow 		{ get{ return LocalizationManager.GetTranslation ("Buttons/PlayNow"); } }
		}

		public static class Cards
		{
			public static string Rare 		{ get{ return LocalizationManager.GetTranslation ("Cards/Rare"); } }
			public static string Epic 		{ get{ return LocalizationManager.GetTranslation ("Cards/Epic"); } }
		}

		public static class Dialogs
		{
			public static string ResetProgressTitle 		{ get{ return LocalizationManager.GetTranslation ("Dialogs/ResetProgressTitle"); } }
			public static string ResetProgressText 		{ get{ return LocalizationManager.GetTranslation ("Dialogs/ResetProgressText"); } }
		}

		public static class Labels
		{
			public static string Open 		{ get{ return LocalizationManager.GetTranslation ("Labels/Open"); } }
			public static string Collect 		{ get{ return LocalizationManager.GetTranslation ("Labels/Collect"); } }
			public static string SecondsShort 		{ get{ return LocalizationManager.GetTranslation ("Labels/SecondsShort"); } }
			public static string Buy 		{ get{ return LocalizationManager.GetTranslation ("Labels/Buy"); } }
			public static string Level 		{ get{ return LocalizationManager.GetTranslation ("Labels/Level"); } }
			public static string Upgrade 		{ get{ return LocalizationManager.GetTranslation ("Labels/Upgrade"); } }
			public static string Produces 		{ get{ return LocalizationManager.GetTranslation ("Labels/Produces"); } }
			public static string Unlock 		{ get{ return LocalizationManager.GetTranslation ("Labels/Unlock"); } }
			public static string Save 		{ get{ return LocalizationManager.GetTranslation ("Labels/Save"); } }
			public static string LockedByRank 		{ get{ return LocalizationManager.GetTranslation ("Labels/LockedByRank"); } }
			public static string PossibleRewards 		{ get{ return LocalizationManager.GetTranslation ("Labels/PossibleRewards"); } }
			public static string Total 		{ get{ return LocalizationManager.GetTranslation ("Labels/Total"); } }
			public static string AtLast 		{ get{ return LocalizationManager.GetTranslation ("Labels/AtLast"); } }
			public static string Active 		{ get{ return LocalizationManager.GetTranslation ("Labels/Active"); } }
			public static string DayShort 		{ get{ return LocalizationManager.GetTranslation ("Labels/DayShort"); } }
			public static string HourShort 		{ get{ return LocalizationManager.GetTranslation ("Labels/HourShort"); } }
			public static string Rank 		{ get{ return LocalizationManager.GetTranslation ("Labels/Rank"); } }
			public static string AccumulatedTime 		{ get{ return LocalizationManager.GetTranslation ("Labels/AccumulatedTime"); } }
			public static string UnlimitedTime 		{ get{ return LocalizationManager.GetTranslation ("Labels/UnlimitedTime"); } }
			public static string AccumulatedTimeSoon 		{ get{ return LocalizationManager.GetTranslation ("Labels/AccumulatedTimeSoon"); } }
			public static string ReachRank 		{ get{ return LocalizationManager.GetTranslation ("Labels/ReachRank"); } }
			public static string RankUp 		{ get{ return LocalizationManager.GetTranslation ("Labels/RankUp"); } }
			public static string RankReached 		{ get{ return LocalizationManager.GetTranslation ("Labels/RankReached"); } }
			public static string Loading 		{ get{ return LocalizationManager.GetTranslation ("Labels/Loading"); } }
			public static string PerWeek 		{ get{ return LocalizationManager.GetTranslation ("Labels/PerWeek"); } }
			public static string Hours 		{ get{ return LocalizationManager.GetTranslation ("Labels/Hours"); } }
			public static string Locked 		{ get{ return LocalizationManager.GetTranslation ("Labels/Locked"); } }
		}

		public static class Store
		{
			public static string ChestTimerInfo 		{ get{ return LocalizationManager.GetTranslation ("Store/ChestTimerInfo"); } }
			public static string ChestTimerInfo2 		{ get{ return LocalizationManager.GetTranslation ("Store/ChestTimerInfo2"); } }
		}
	}

    public static class ScriptTerms
	{

		public static class Bonuses
		{
		    public const string Auto = "Bonuses/Auto";
		}

		public static class Buttons
		{
		    public const string Continue = "Buttons/Continue";
		    public const string Skip = "Buttons/Skip";
		    public const string ResetAccount = "Buttons/ResetAccount";
		    public const string Cancel = "Buttons/Cancel";
		    public const string FreeUpgrade = "Buttons/FreeUpgrade";
		    public const string Take = "Buttons/Take";
		    public const string Buy = "Buttons/Buy";
		    public const string Claim = "Buttons/Claim";
		    public const string PlayNow = "Buttons/PlayNow";
		}

		public static class Cards
		{
		    public const string Rare = "Cards/Rare";
		    public const string Epic = "Cards/Epic";
		}

		public static class Dialogs
		{
		    public const string ResetProgressTitle = "Dialogs/ResetProgressTitle";
		    public const string ResetProgressText = "Dialogs/ResetProgressText";
		}

		public static class Labels
		{
		    public const string Open = "Labels/Open";
		    public const string Collect = "Labels/Collect";
		    public const string SecondsShort = "Labels/SecondsShort";
		    public const string Buy = "Labels/Buy";
		    public const string Level = "Labels/Level";
		    public const string Upgrade = "Labels/Upgrade";
		    public const string Produces = "Labels/Produces";
		    public const string Unlock = "Labels/Unlock";
		    public const string Save = "Labels/Save";
		    public const string LockedByRank = "Labels/LockedByRank";
		    public const string PossibleRewards = "Labels/PossibleRewards";
		    public const string Total = "Labels/Total";
		    public const string AtLast = "Labels/AtLast";
		    public const string Active = "Labels/Active";
		    public const string DayShort = "Labels/DayShort";
		    public const string HourShort = "Labels/HourShort";
		    public const string Rank = "Labels/Rank";
		    public const string AccumulatedTime = "Labels/AccumulatedTime";
		    public const string UnlimitedTime = "Labels/UnlimitedTime";
		    public const string AccumulatedTimeSoon = "Labels/AccumulatedTimeSoon";
		    public const string ReachRank = "Labels/ReachRank";
		    public const string RankUp = "Labels/RankUp";
		    public const string RankReached = "Labels/RankReached";
		    public const string Loading = "Labels/Loading";
		    public const string PerWeek = "Labels/PerWeek";
		    public const string Hours = "Labels/Hours";
		    public const string Locked = "Labels/Locked";
		}

		public static class Store
		{
		    public const string ChestTimerInfo = "Store/ChestTimerInfo";
		    public const string ChestTimerInfo2 = "Store/ChestTimerInfo2";
		}
	}
}