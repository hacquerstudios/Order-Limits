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
	"0.0.0 EDAlpha",
	"Hacquer Studios"
)]

[assembly: MelonGame(null, "Schedule I")]

namespace Order_Limits
{
	public class OrderLimitsMod : MelonMod
	{
		public override void OnInitializeMelon()
		{
			MelonLogger.Warning("ORDER LIMITS LOADED");
		}
	}

	[HarmonyPatch(typeof(Customer))]
	[HarmonyPatch("TryGenerateContract")]
	public static class ContractPatch
	{
		[HarmonyPostfix]
		public static void Postfix(ref ContractInfo __result)
		{
			if (Settings.Mode == OrderMode.Disabled)
				return;

			Settings.MinimumQuantity =
				Math.Max(1, Settings.MinimumQuantity);

			Settings.MaximumQuantity =
				Math.Max(
					Settings.MinimumQuantity,
					Settings.MaximumQuantity);

			Settings.MultipleOf =
				Math.Max(1, Settings.MultipleOf);
				
			Settings.FixedQuantity =
				Math.Max(1, Settings.FixedQuantity);

			MelonLogger.Warning("=== CONTRACT GENERATED ===");

			foreach (var entry in __result.Products.entries)
			{
				int originalQty = entry.Quantity;
				float originalPayment = __result.Payment;

				int newQty = originalQty;

				switch (Settings.Mode)
				{
					case OrderMode.Minimum:
						{
							newQty = Math.Max(
								originalQty,
								Settings.MinimumQuantity);
							break;
						}

					case OrderMode.Range:
						{
							if (Settings.UnlimitedMax)
							{
								newQty = Math.Max(
									originalQty,
									Settings.MinimumQuantity);
							}
							else
							{
								newQty = Math.Clamp(
									originalQty,
									Settings.MinimumQuantity,
									Settings.MaximumQuantity);
							}
							break;
						}

					case OrderMode.Multiple:
						{
							newQty =
								(int)Math.Ceiling(
									originalQty /
									(float)Settings.MultipleOf)
								* Settings.MultipleOf;
							break;
						}

					case OrderMode.Fixed:
						{
							newQty =
								Settings.FixedQuantity;
							break;
						}
				}

				float pricePerUnit =
					originalPayment / originalQty;

				float newPayment =
					pricePerUnit * newQty;

				MelonLogger.Warning(
					$"Mode={Settings.Mode}");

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

				entry.Quantity = newQty;
				__result.Payment = newPayment;
			}

			MelonLogger.Warning("========================");
		}
	}
}