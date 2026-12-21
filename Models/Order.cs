using System.Data;

namespace EdgeTrade.Models
{
    /// <summary>
    /// ABSTRACT base class for an ad on the marketplace.
    /// Example: "Sell 100 USD at 125.00 BDT each" has Currency = USD, PriceCurrency = BDT.
    ///
    /// SellOrder and BuyOrder lock different money, so they override the methods below
    /// (POLYMORPHISM). The repository just calls order.EscrowFor(...) and gets the right answer.
    /// </summary>
    public abstract class Order
    {
        public int OrderId { get; private set; }
        public int UserId { get; private set; }
        public string Currency { get; private set; }
        public string PriceCurrency { get; private set; }
        public decimal Quantity { get; private set; }
        public decimal RemainingQuantity { get; private set; }
        public decimal Price { get; private set; }

        protected Order(int orderId, int userId, string currency, string priceCurrency,
                        decimal quantity, decimal remainingQuantity, decimal price)
        {
            OrderId = orderId;
            UserId = userId;
            Currency = currency;
            PriceCurrency = priceCurrency;
            Quantity = quantity;
            RemainingQuantity = remainingQuantity;
            Price = price;
        }

        /// <summary>"Sell" or "Buy".</summary>
        public abstract string Side { get; }

        /// <summary>Which currency the ad owner must lock while the ad is open.</summary>
        public abstract string EscrowCurrency { get; }

        /// <summary>How much the ad owner must lock for a given quantity.</summary>
        public abstract decimal EscrowFor(decimal quantity);

        /// <summary>Which currency the person TAKING the ad must lock.</summary>
        public abstract string TakerCurrency { get; }

        /// <summary>How much the person taking the ad must lock.</summary>
        public abstract decimal TakerPays(decimal quantity);

        /// <summary>Total price of a quantity, e.g. 100 USD x 125.00 = 12,500.00 BDT.</summary>
        public decimal TotalFor(decimal quantity)
        {
            return quantity * Price;
        }

        public static Order FromRow(DataRow row)
        {
            int orderId = (int)row["OrderId"];
            int userId = (int)row["UserId"];
            string currency = (string)row["Currency"];
            string priceCurrency = (string)row["PriceCurrency"];
            decimal quantity = (decimal)row["Quantity"];
            decimal remaining = (decimal)row["RemainingQuantity"];
            decimal price = (decimal)row["Price"];

            if ((string)row["Side"] == "Sell")
            {
                return new SellOrder(orderId, userId, currency, priceCurrency, quantity, remaining, price);
            }
            return new BuyOrder(orderId, userId, currency, priceCurrency, quantity, remaining, price);
        }
    }
}
