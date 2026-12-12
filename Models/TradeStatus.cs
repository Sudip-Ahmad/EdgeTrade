using System;

namespace EdgeTrade.Models
{
    /// <summary>
    /// Lifecycle of a P2P trade. Taking an ad does not move money: the buyer's payment and the
    /// seller's currency are held by EdgeTrade (in escrow) until the seller confirms the payment
    /// arrived and an admin approves the release.
    /// <para>AwaitingSeller → (seller confirms) → AwaitingAdmin → (admin approves) → Completed.</para>
    /// <para>An admin can reject a trade that is AwaitingSeller or AwaitingAdmin → Rejected (everything refunded).</para>
    /// </summary>
    public static class TradeStatus
    {
        public const string AwaitingSeller = "AwaitingSeller";
        public const string AwaitingAdmin = "AwaitingAdmin";
        public const string Completed = "Completed";
        public const string Rejected = "Rejected";

        /// <summary>True while the trade's funds are still held by EdgeTrade.</summary>
        public static bool IsPending(string status)
        {
            return status == AwaitingSeller || status == AwaitingAdmin;
        }

        /// <summary>Human-readable label for grids, cards and receipts.</summary>
        public static string Label(string status)
        {
            switch (status)
            {
                case AwaitingSeller:
                    return "Awaiting seller";
                case AwaitingAdmin:
                    return "Awaiting admin";
                case Completed:
                    return "Completed";
                case Rejected:
                    return "Rejected";
                default:
                    return status ?? string.Empty;
            }
        }
    }
}
