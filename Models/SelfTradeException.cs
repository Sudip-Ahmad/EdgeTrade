using System;

namespace EdgeTrade.Models
{
    /// <summary>Thrown when a user tries to trade against their own order (BuyerUserId == SellerUserId).</summary>
    public class SelfTradeException : Exception
    {
        public SelfTradeException(int orderId, int userId)
            : base("You cannot trade against your own order (#" + orderId + ").")
        {
            OrderId = orderId;
            UserId = userId;
        }

        public int OrderId { get; private set; }

        public int UserId { get; private set; }
    }
}
