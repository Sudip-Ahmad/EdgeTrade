using System;

namespace EdgeTrade.Models
{
    /// <summary>Buyer's bid: locks QuoteCurrency (Quantity * OfferedRate) in escrow.</summary>
    public class BuyBidOrder : MarketOrder
    {
        public BuyBidOrder(int orderId, int creatorUserId, string creatorUsername,
                           string baseCurrency, string quoteCurrency,
                           decimal totalQuantity, decimal remainingQuantity,
                           decimal minOrderLimit, decimal maxOrderLimit,
                           decimal offeredRate, decimal escrowLockedAmount,
                           string status, DateTime createdAt)
            : base(orderId, creatorUserId, creatorUsername, baseCurrency, quoteCurrency,
                   totalQuantity, remainingQuantity, minOrderLimit, maxOrderLimit,
                   offeredRate, escrowLockedAmount, status, createdAt)
        {
        }

        public override string OrderSide
        {
            get { return SideBuyBid; }
        }

        public override string EscrowCurrency
        {
            get { return QuoteCurrency; }
        }

        public override decimal CalculateEscrowAmount(decimal quantity)
        {
            return CalculateQuoteTotal(quantity);
        }
    }
}
