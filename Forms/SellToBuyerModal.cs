using EdgeTrade.Data;
using EdgeTrade.Models;

namespace EdgeTrade.Forms
{
    /// <summary>Instant P2P trade: sell into a buyer's ad (you deliver the base currency, receive the quote currency minus the fee).</summary>
    public partial class SellToBuyerModal : TakeOrderModalBase
    {
        /// <summary>Designer-only constructor.</summary>
        public SellToBuyerModal()
        {
            InitializeComponent();
        }

        public SellToBuyerModal(MarketOrder order, MarketOrderRepository.AdvertiserStats maker)
            : base(order, maker, false)
        {
            InitializeComponent();
        }
    }
}
