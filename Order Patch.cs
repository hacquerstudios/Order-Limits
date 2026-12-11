using HarmonyLib;
using MelonLoader;
using Il2CppScheduleOne.Quests;
using Il2CppScheduleOne.Product;
using Il2CppScheduleOne.NPCs;
using Il2CppScheduleOne.UI;
using Il2CppScheduleOne.Economy;
using Il2Cpp;
using Il2CppSystem.Collections.Generic;
[assembly: MelonInfo(
	typeof(Order_Limits.OrderLimitsMod),
	"Order Limits",
	"0.1.0",
	"Hacquer Studios"
)]

[assembly: MelonGame(null, "Schedule I")]

namespace Order_Limits
{
	public class OrderLimitsMod : MelonMod
	{
		public override void OnInitializeMelon()
		{
			Settings.Initialize();

			MelonLogger.Warning(
				"ORDER LIMITS LOADED");
		}
	}

	[HarmonyPatch(typeof(Customer))]
	[HarmonyPatch("TryGenerateContract")]
	public static class ContractPatch
	{
		[HarmonyPostfix]
		public static void Postfix(ref ContractInfo __result)
		{
			if (!Settings.Enabled.Value)
				return;

			if (__result == null)
				return;

			if (__result.Products == null)
				return;

			if (__result.Products.entries == null)
				return;

			Settings.MinimumQuantity.Value =
				Math.Max(1, Settings.MinimumQuantity.Value);

			Settings.MaximumQuantity.Value =
				Math.Max(
					Settings.MinimumQuantity.Value,
					Settings.MaximumQuantity.Value);

			Settings.MultipleOf.Value =
				Math.Max(1, Settings.MultipleOf.Value);

			Settings.FixedQuantity.Value =
				Math.Max(1, Settings.FixedQuantity.Value);

			if (Settings.DebugLogging.Value)
			{
				MelonLogger.Warning(
					"=== CONTRACT GENERATED ===");
			}

			foreach (var entry in __result.Products.entries)
			{
				int originalQty = entry.Quantity;
				float originalPayment = __result.Payment;

				int newQty = originalQty;

				switch (Settings.Mode.Value)
				{
					case OrderMode.Disabled:
						return;

					case OrderMode.Minimum:
						newQty = Math.Max(
							originalQty,
							Settings.MinimumQuantity.Value);
						break;

					case OrderMode.Range:

						if (Settings.UnlimitedMax.Value)
						{
							newQty = Math.Max(
								originalQty,
								Settings.MinimumQuantity.Value);
						}
						else
						{
							newQty = Math.Clamp(
								originalQty,
								Settings.MinimumQuantity.Value,
								Settings.MaximumQuantity.Value);
						}

						break;

					case OrderMode.Multiple:

						newQty =
							(int)Math.Ceiling(
								originalQty /
								(float)Settings.MultipleOf.Value)
							* Settings.MultipleOf.Value;

						break;

					case OrderMode.Fixed:

						newQty =
							Settings.FixedQuantity.Value;

						break;
				}

				if (newQty == originalQty)
					continue;

				float pricePerUnit =
					originalPayment / originalQty;

				float newPayment =
					(float)Math.Round(
						pricePerUnit * newQty);

				if (Settings.DebugLogging.Value)
				{
					MelonLogger.Warning(
						$"Mode={Settings.Mode.Value}");

					MelonLogger.Warning(
						$"Product={entry.ProductID}");

					MelonLogger.Warning(
						$"Old Qty={originalQty}");

					MelonLogger.Warning(
						$"New Qty={newQty}");

					MelonLogger.Warning(
						$"Price Per Unit={pricePerUnit}");

					MelonLogger.Warning(
						$"Old Payment={originalPayment}");

					MelonLogger.Warning(
						$"New Payment={newPayment}");
				}

				entry.Quantity = newQty;
				__result.Payment = newPayment;
			}

			if (Settings.DebugLogging.Value)
			{
				MelonLogger.Warning(
					"========================");
			}
		}

	}
}