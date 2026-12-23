namespace EdgeTrade.Models
{
    /// <summary>
    /// "I want to BUY a currency."
    /// The buyer locks the money they will pay (e.g. 12,500 BDT for 100 USD).
    /// Whoever takes the ad is the seller and locks the currency (e.g. 100 USD).
    /// </summary>
    /// message for sudip
    public class BuyOrder : Order
    {
        public BuyOrder(int orderId, int userId, string currency, string priceCurrency,
                        decimal quantity, decimal remainingQuantity, decimal price)
            : base(orderId, userId, currency, priceCurrency, quantity, remainingQuantity, price)
        {
        }

        public override string Side
        {
            get { return "Buy"; }
        }

        public override string EscrowCurrency
        {
            get { return PriceCurrency; }
        }

        public override decimal EscrowFor(decimal quantity)
        {
            return TotalFor(quantity);
        }

        public override string TakerCurrency
        {
            get { return Currency; }
        }

        public override decimal TakerPays(decimal quantity)
        {
            return quantity;
        }
    }
}
