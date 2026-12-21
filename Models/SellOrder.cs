namespace EdgeTrade.Models
{
    /// <summary>
    /// "I want to SELL my currency."
    /// The seller locks the currency itself (e.g. 100 USD).
    /// Whoever takes the ad is the buyer and locks the price (e.g. 12,500 BDT).
    /// </summary>
    public class SellOrder : Order
    {
        public SellOrder(int orderId, int userId, string currency, string priceCurrency,
                         decimal quantity, decimal remainingQuantity, decimal price)
            : base(orderId, userId, currency, priceCurrency, quantity, remainingQuantity, price)
        {
        }

        public override string Side
        {
            get { return "Sell"; }
        }

        public override string EscrowCurrency
        {
            get { return Currency; }
        }

        public override decimal EscrowFor(decimal quantity)
        {
            return quantity;
        }

        public override string TakerCurrency
        {
            get { return PriceCurrency; }
        }

        public override decimal TakerPays(decimal quantity)
        {
            return TotalFor(quantity);
        }
    }
}
