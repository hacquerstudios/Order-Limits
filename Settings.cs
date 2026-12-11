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
		public static bool Enabled = true;

		public static OrderMode Mode = OrderMode.Multiple;
		public static bool UnlimitedMax = true;
		public static int MinimumQuantity = 5;
		public static int MaximumQuantity = 40;

		public static int MultipleOf = 5;

		public static int FixedQuantity = 5;
	}
}