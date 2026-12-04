using EdgeTrade.Data;
using EdgeTrade.Models;

namespace EdgeTrade.Forms
{
    /// <summary>
    /// Posts a Buy bid priced in the user's BaseCurrency. Locks Quantity x OfferedRate of your BaseCurrency in escrow.
    /// Rejected with PriceBandViolationException if the rate is outside ±MaxPriceBandPct of the live API benchmark.
    /// </summary>
    public partial class CreateBuyBidModal : OrderEntryModalBase
    {
        public CreateBuyBidModal()
            : this(null)
        {
        }

        public CreateBuyBidModal(string preselectedCurrency)
            : base(preselectedCurrency)
        {
            InitializeComponent();
        }

        protected override string OrderSide
        {
            get { return MarketOrder.SideBuyBid; }
        }

        protected override int SubmitOrder(MarketOrderRepository orders, int userId, string baseCurrency, string quoteCurrency,
                                           decimal quantity, decimal minLimit, decimal maxLimit, decimal rate)
        {
            return orders.CreateBuyBid(userId, baseCurrency, quoteCurrency, quantity, minLimit, maxLimit, rate);
        }
    }
}
