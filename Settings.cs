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

	internal static class Settings
	{
		
		private static MelonPreferences_Category Category;

		public static MelonPreferences_Entry<bool> Enabled;
		public static MelonPreferences_Entry<OrderMode> Mode;
		public static MelonPreferences_Entry<bool> UnlimitedMax;
		public static MelonPreferences_Entry<int> MinimumQuantity;
		public static MelonPreferences_Entry<int> MaximumQuantity;
		public static MelonPreferences_Entry<int> MultipleOf;
		public static MelonPreferences_Entry<int> FixedQuantity;
		public static MelonPreferences_Entry<bool> DebugLogging;

		public static void Initialize()
		{
			Category =
		MelonPreferences.CreateCategory(
			"Order Limits"
		);
			Enabled =
	Category.CreateEntry(
		"Enabled",
		true,
		"Enabled",
		"Turn Order Limits on or off."
	);

			Mode =
				Category.CreateEntry(
					"Mode",
					OrderMode.Multiple,
					"Order Mode",
					"Disabled, Minimum, Range, Multiple, or Fixed."
				);

			UnlimitedMax =
				Category.CreateEntry(
					"UnlimitedMax",
					true,
					"Unlimited Maximum",
					"Ignore the maximum quantity limit."
				);

			MinimumQuantity =
				Category.CreateEntry(
					"MinimumQuantity",
					5,
					"Minimum Quantity",
					"Lowest allowed order quantity."
				);

			MaximumQuantity =
				Category.CreateEntry(
					"MaximumQuantity",
					40,
					"Maximum Quantity",
					"Highest allowed order quantity."
				);

			MultipleOf =
				Category.CreateEntry(
					"MultipleOf",
					5,
					"Multiple Of",
					"Round UP to the nearest multiple."
				);

			FixedQuantity =
				Category.CreateEntry(
					"FixedQuantity",
					5,
					"Fixed Quantity",
					"Force all orders to this amount."
				);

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