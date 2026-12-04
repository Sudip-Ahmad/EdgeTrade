using EdgeTrade.Data;
using EdgeTrade.Models;

namespace EdgeTrade.Forms
{
    /// <summary>
    /// Posts a Sell offer priced in the user's BaseCurrency. Locks the BaseCurrency quantity in escrow.
    /// Rejected with PriceBandViolationException if the rate is outside ±MaxPriceBandPct of the live API benchmark.
    /// </summary>
    public partial class CreateSellModal : OrderEntryModalBase
    {
        public CreateSellModal()
            : this(null)
        {
        }

        public CreateSellModal(string preselectedCurrency)
            : base(preselectedCurrency)
        {
            InitializeComponent();
        }

        protected override string OrderSide
        {
            get { return MarketOrder.SideSellOffer; }
        }

        protected override int SubmitOrder(MarketOrderRepository orders, int userId, string baseCurrency, string quoteCurrency,
                                           decimal quantity, decimal minLimit, decimal maxLimit, decimal rate)
        {
            return orders.CreateSellOffer(userId, baseCurrency, quoteCurrency, quantity, minLimit, maxLimit, rate);
        }
    }
}
