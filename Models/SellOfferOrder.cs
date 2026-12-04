using System;

namespace EdgeTrade.Models
{
    /// <summary>Seller's ask: locks BaseCurrency quantity in escrow.</summary>
    public class SellOfferOrder : MarketOrder
    {
        public SellOfferOrder(int orderId, int creatorUserId, string creatorUsername,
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
            get { return SideSellOffer; }
        }

        public override string EscrowCurrency
        {
            get { return BaseCurrency; }
        }

        public override decimal CalculateEscrowAmount(decimal quantity)
        {
            return Math.Round(quantity, AmountDecimals, MidpointRounding.AwayFromZero);
        }
    }
}
