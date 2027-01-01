using HarmonyLib;
using Il2CppScheduleOne.Economy;
using Il2CppScheduleOne.Messaging;
using Il2CppScheduleOne.NPCs;
using Il2CppScheduleOne.Quests;
using Il2CppScheduleOne.UI.Phone.Messages;
using MelonLoader;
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
			HarmonyInstance.PatchAll();

			MelonLogger.Warning(
				"ORDER LIMITS LOADED");
		}
	}

	[HarmonyPatch(typeof(Customer))]
	[HarmonyPatch("TryGenerateContract")]
	public static class ContractPatch
	{
		private static readonly HashSet<string> SentWarnings =
	new HashSet<string>();

		//public static int GetDealerProductQuantity(Dealer dealer, string productID)
		//{
		//	if (dealer?.Inventory?.ItemSlots == null)
		//		return 0;

		//	int total = 0;

		//	foreach (var slot in dealer.Inventory.ItemSlots)
		//	{
		//		if (slot == null)
		//			continue;

		//		var item = slot.ItemInstance;

		//		if (item == null)
		//			continue;

		//		if (item.ID != productID)
		//			continue;

		//		total += slot.Quantity;
		//	}

		//	return total;
		//}
		[HarmonyPostfix]
		public static void Postfix(ref ContractInfo __result)
		{
			//Dealer dealer = __0;

			if (!Settings.Enabled.Value || !Settings.OrderModification.Value)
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
				MelonLogger.Warning("=== CONTRACT GENERATED ===");
			}

			foreach (var entry in __result.Products.entries)
			{

				int originalQty = entry.Quantity;
				float originalPayment = __result.Payment;

				string productID = entry.ProductID;
				//string warningKey =
				//	$"{dealer.FirstName}:{productID}";

				// New: this is the dealer responsible for this contract.
				// TODO: Check this product's inventory using dealer.Inventory.

				if (Settings.DebugLogging.Value)
				{
					MelonLogger.Msg(
						$"Dealer stock check: Product={productID}, Requested={originalQty}");
				}
				//bool lowStock =
				//IsDealerLowOnProduct(dealer, productID);

				//if (!lowStock)
				//{
				//	SentWarnings.Remove(warningKey);
				//}

				//if (lowStock && !SentWarnings.Contains(warningKey))
				//{
				//	SentWarnings.Add(warningKey);

				//	MelonLogger.Warning(
				//		$"LOW STOCK: Dealer={dealer.FirstName} Product={productID}");
				//	MSGConversation conversation =
				//	GetDealerConversation(dealer);
				//	if (conversation != null)
				//	{
				//		MelonLogger.Msg(
				//			$"Found conversation: {conversation.ContactName}");
				//	}
				//	else
				//	{
				//		MelonLogger.Error(
				//			$"No conversation found for {dealer.FirstName}");
				//	}
				//	SendLowStockMessage(dealer,productID);
				//	// future text message goes here
				//}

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
						newQty = Settings.FixedQuantity.Value;
						break;
				}

				if (newQty == originalQty)
					continue;

				float pricePerUnit =
					originalPayment / originalQty;

				float newPayment =
					(float)Math.Round(pricePerUnit * newQty);

				if (Settings.DebugLogging.Value)
				{
					MelonLogger.Warning($"Mode={Settings.Mode.Value}");
					MelonLogger.Warning($"Product={entry.ProductID}");
					MelonLogger.Warning($"Old Qty={originalQty}");
					MelonLogger.Warning($"New Qty={newQty}");
					MelonLogger.Warning($"Price Per Unit={pricePerUnit}");
					MelonLogger.Warning($"Old Payment={originalPayment}");
					MelonLogger.Warning($"New Payment={newPayment}");
				}

				entry.Quantity = newQty;
				__result.Payment = newPayment;
			}

			if (Settings.DebugLogging.Value)
			{
				MelonLogger.Warning("========================");
			}
		}
		private static void SendLowStockMessage(Dealer dealer, string productID)
		{
			MSGConversation conversation =
				GetDealerConversation(dealer);

			if (conversation == null)
			{
				MelonLogger.Error(
					$"No conversation found for {dealer.FirstName}");
				return;
			}

			conversation.SendMessage(
				new Message(
					$"Hey Boss I'm running low on {productID}. My customers are asking for too much, could you grab me some more?",
					Message.ESenderType.Other
				),
				0f,
				true,
				true
			);

			MelonLogger.Msg(
				$"Sent text from {dealer.FirstName}");
		}
		private static MSGConversation GetDealerConversation(Dealer dealer)
		{
			foreach (var convo in MessagesApp.Conversations)
			{
				NPC npc;

				if (!convo._sender.TryGetNPC(out npc))
					continue;

				if (npc == dealer)
					return convo;
			}

			return null;
		}

		/// <summary>
		/// Check the Dealer inventory for required product count
		/// </summary>
		/// <param name="dealer">the dealer preforming the deal</param>
		/// <param name="minProductCount">the mimimum product the dealer needs need</param>
		/// <returns>True Dealer needs to send a message False Dealer is fine</returns>


		/// <summary>
		/// Gets the low-stock threshold for the currently selected order mode.
		/// </summary>
		private static int GetInventoryThreshold()
		{
			switch (Settings.Mode.Value)
			{
				case OrderMode.Disabled:
					return -1;

				case OrderMode.Minimum:
				case OrderMode.Range:
					return Math.Max(1, Settings.MinimumQuantity.Value);

				case OrderMode.Multiple:
					return Math.Max(1, Settings.MultipleOf.Value);

				case OrderMode.Fixed:
					return Math.Max(1, Settings.FixedQuantity.Value);

				default:
					return -1;
			}
		}

		/// <summary>
		/// Checks whether a dealer is below the selected mode's threshold
		/// for a specific product.
		/// </summary>
		//public static bool IsDealerLowOnProduct(Dealer dealer, string productID)
		//{
		//	if (!Settings.Enabled.Value)
		//		return false;

		//	int threshold = GetInventoryThreshold();

		//	if (threshold < 0)
		//		return false;

		//	int currentQuantity =
		//		GetDealerProductQuantity(dealer, productID);

		//	if (Settings.DebugLogging.Value)
		//	{
		//		MelonLogger.Msg(
		//			$"Dealer Stock Check: Product={productID}, " +
		//			$"Stock={currentQuantity}, Threshold={threshold}");
		//	}

		//	return currentQuantity < threshold;
		//}
	}
}
