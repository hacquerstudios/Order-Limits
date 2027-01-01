using MelonLoader;

namespace Order_Limits
{
	public enum OrderMode
	{
		Disabled,
		Minimum,
		Range,
		Multiple,
		Fixed
	}

	public enum AutoAcceptMode
	{
		Disabled,
		Unconditional
	}
	internal static class Settings
	{

		private static MelonPreferences_Category Category;
		private static MelonPreferences_Category AutoCategory;
		private static MelonPreferences_Category OrderCategory;

		public static MelonPreferences_Entry<bool> Enabled;
		public static MelonPreferences_Entry<bool> OrderModification;
		public static MelonPreferences_Entry<OrderMode> Mode;
		public static MelonPreferences_Entry<bool> UnlimitedMax;
		public static MelonPreferences_Entry<int> MinimumQuantity;
		public static MelonPreferences_Entry<int> MaximumQuantity;
		public static MelonPreferences_Entry<int> MultipleOf;
		public static MelonPreferences_Entry<int> FixedQuantity;
		public static MelonPreferences_Entry<bool> DebugLogging;
		public static MelonPreferences_Entry<AutoAcceptMode> AutoAccept;
		// -1 represents X (unlimited); 0 blocks the window.
		public static MelonPreferences_Entry<int> MorningMaxDeals;
		public static MelonPreferences_Entry<int> AfternoonMaxDeals;
		public static MelonPreferences_Entry<int> EveningMaxDeals;
		public static MelonPreferences_Entry<int> NightMaxDeals;

		public static void Initialize()
		{
			Category =
		MelonPreferences.CreateCategory(
			"Order Limits"
		);
			AutoCategory = MelonPreferences.CreateCategory("Order Limits - Auto Accept");
			OrderCategory = MelonPreferences.CreateCategory("Order Limits - Order Modification");
			Enabled =
	Category.CreateEntry(
		"Enabled",
		true,
		"Enabled",
		"Turn Order Limits on or off."
	);

			OrderModification = OrderCategory.CreateEntry(
				"OrderModification", true, "Order Modification",
				"Enable or disable quantity and payment changes to generated orders.");

			Mode =
				OrderCategory.CreateEntry(
					"Mode",
					OrderMode.Multiple,
					"Order Mode",
					"Disabled, Minimum, Range, Multiple, or Fixed."
				);

			UnlimitedMax =
				OrderCategory.CreateEntry(
					"UnlimitedMax",
					true,
					"Unlimited Maximum",
					"Ignore the maximum quantity limit."
				);

			MinimumQuantity =
				OrderCategory.CreateEntry(
					"MinimumQuantity",
					5,
					"Minimum Quantity",
					"Lowest allowed order quantity."
				);

			MaximumQuantity =
				OrderCategory.CreateEntry(
					"MaximumQuantity",
					40,
					"Maximum Quantity",
					"Highest allowed order quantity."
				);

			MultipleOf =
				OrderCategory.CreateEntry(
					"MultipleOf",
					5,
					"Multiple Of",
					"Round UP to the nearest multiple."
				);

			FixedQuantity =
				OrderCategory.CreateEntry(
					"FixedQuantity",
					5,
					"Fixed Quantity",
					"Force all orders to this amount."
				);

			AutoAccept =
				AutoCategory.CreateEntry(
					"AutoAccept",
					AutoAcceptMode.Disabled,
					"Auto Accept",
					"Disabled or Unconditional."
				);
			MorningMaxDeals = AutoCategory.CreateEntry("MorningMaxDeals", -1, "Morning", "Max deals in window; -1 = X (unlimited).");
			AfternoonMaxDeals = AutoCategory.CreateEntry("AfternoonMaxDeals", -1, "Afternoon", "Max deals in window; -1 = X (unlimited).");
			EveningMaxDeals = AutoCategory.CreateEntry("EveningMaxDeals", -1, "Evening", "Max deals in window; -1 = X (unlimited).");
			NightMaxDeals = AutoCategory.CreateEntry("NightMaxDeals", -1, "Night", "Max deals in window; -1 = X (unlimited).");
			DebugLogging =
				Category.CreateEntry(
					"DebugLogging",
					false,
					"Debug Logging",
					"Write contract details to console."
				);
		}
	}
}