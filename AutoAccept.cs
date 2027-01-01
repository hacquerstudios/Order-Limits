using System;
using System.Collections;
using System.Collections.Generic;
using HarmonyLib;
using Il2CppInterop.Runtime;
using Il2CppScheduleOne.Economy;
using Il2CppScheduleOne.Quests;
using MelonLoader;
using UnityEngine;

namespace Order_Limits
{
	[HarmonyPatch(typeof(Customer), nameof(Customer.NotifyPlayerOfContract))]
	internal static class AutoAccept
	{
		private readonly struct PendingOffer
		{
			public readonly Customer Customer;
			public readonly ContractInfo Contract;
			public readonly IntPtr OfferPtr;

			public PendingOffer(Customer customer, ContractInfo contract, IntPtr offerPtr)
			{
				Customer = customer;
				Contract = contract;
				OfferPtr = offerPtr;
			}
		}

		private static readonly Queue<PendingOffer> PendingQueue = new Queue<PendingOffer>();
		private static readonly HashSet<IntPtr> QueuedOrAcceptedPtrs = new HashSet<IntPtr>();
		private static readonly int[] AcceptedPerWindow = new int[4];
		private static int NextWindow;
		private static bool DrainScheduled;

		public static void ResetDailyState()
		{
			PendingQueue.Clear();
			QueuedOrAcceptedPtrs.Clear();
			Array.Clear(AcceptedPerWindow, 0, AcceptedPerWindow.Length);
			NextWindow = 0;
		}

		[HarmonyPostfix]
		private static void AfterOffer(Customer __instance, ContractInfo contract, bool canAccept)
		{
			if (!Settings.Enabled.Value ||
				Settings.AutoAccept.Value != AutoAcceptMode.Unconditional ||
				!canAccept || __instance == null || contract == null)
				return;

			IntPtr offerId = IL2CPP.Il2CppObjectBaseToPtr(contract);
			if (offerId == IntPtr.Zero || QueuedOrAcceptedPtrs.Contains(offerId))
				return;

			if (__instance.OfferedContractInfo == null ||
				IL2CPP.Il2CppObjectBaseToPtr(__instance.OfferedContractInfo) != offerId ||
				__instance.CurrentContract != null)
				return;

			QueuedOrAcceptedPtrs.Add(offerId);
			PendingQueue.Enqueue(new PendingOffer(__instance, contract, offerId));

			if (!DrainScheduled)
			{
				DrainScheduled = true;
				MelonCoroutines.Start(DrainQueueNextFrame());
			}
		}

		private static IEnumerator DrainQueueNextFrame()
		{
			yield return new WaitForEndOfFrame();
			DrainScheduled = false;

			while (PendingQueue.Count > 0)
			{
				PendingOffer item = PendingQueue.Dequeue();
				TryAcceptPending(item);
			}
		}

		private static void TryAcceptPending(PendingOffer item)
		{
			Customer customer = item.Customer;
			if (customer == null || item.Contract == null)
			{
				QueuedOrAcceptedPtrs.Remove(item.OfferPtr);
				return;
			}

			try
			{
				if (customer.CurrentContract != null ||
					customer.OfferedContractInfo == null ||
					IL2CPP.Il2CppObjectBaseToPtr(customer.OfferedContractInfo) != item.OfferPtr)
				{
					QueuedOrAcceptedPtrs.Remove(item.OfferPtr);
					return;
				}

				int selected = FindAvailableWindow();
				if (selected < 0)
				{
					if (Settings.DebugLogging.Value)
						MelonLogger.Msg("Auto Accept: all delivery windows are full.");
					QueuedOrAcceptedPtrs.Remove(item.OfferPtr);
					return;
				}

				EDealWindow window = (EDealWindow)selected;
				if (!Enum.IsDefined(typeof(EDealWindow), window))
				{
					MelonLogger.Warning($"Auto Accept: invalid EDealWindow value {selected}, skipping.");
					QueuedOrAcceptedPtrs.Remove(item.OfferPtr);
					return;
				}

				if (Settings.DebugLogging.Value)
					MelonLogger.Msg($"Auto Accept: accepting offer with window {(int)window} ({window}).");

				customer.PlayerAcceptedContract(window);

				if (customer.CurrentContract != null || customer.OfferedContractInfo == null)
				{
					AcceptedPerWindow[selected]++;
					NextWindow = (selected + 1) % 4;
				}
				else
				{
					QueuedOrAcceptedPtrs.Remove(item.OfferPtr);
				}
			}
			catch (Exception ex)
			{
				QueuedOrAcceptedPtrs.Remove(item.OfferPtr);
				MelonLogger.Error("Auto Accept failed: " + ex);
			}
		}

		private static int FindAvailableWindow()
		{
			for (int offset = 0; offset < 4; offset++)
			{
				int index = (NextWindow + offset) % 4;
				int limit = GetLimit(index);
				if (limit < 0 || AcceptedPerWindow[index] < limit)
					return index;
			}
			return -1;
		}

		private static int GetLimit(int index)
		{
			switch (index)
			{
				case 0: return Settings.MorningMaxDeals.Value;
				case 1: return Settings.AfternoonMaxDeals.Value;
				case 2: return Settings.EveningMaxDeals.Value;
				default: return Settings.NightMaxDeals.Value;
			}
		}
	}
}
