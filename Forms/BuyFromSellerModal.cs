using EdgeTrade.Data;
using EdgeTrade.Utils;
using EdgeTrade.Models;

namespace EdgeTrade.Forms
{
    /// <summary>Instant P2P trade: buy from a seller's ad (you pay the quote currency, receive the base currency).</summary>
    public partial class BuyFromSellerModal : TakeOrderModalBase
    {
        /// <summary>Designer-only constructor.</summary>
        public BuyFromSellerModal()
        {
            InitializeComponent();
            if (DesignerPreview.Begin(this))
            {
                return;
            }
        }

        public BuyFromSellerModal(MarketOrder order, MarketOrderRepository.AdvertiserStats maker)
            : base(order, maker, true)
        {
            InitializeComponent();
            if (DesignerPreview.Begin(this))
            {
                return;
            }
        }
    }
}
