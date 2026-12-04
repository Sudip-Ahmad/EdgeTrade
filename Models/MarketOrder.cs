using System;

namespace EdgeTrade.Models
{
    /// <summary>
    /// A resting P2P order. BaseCurrency is what is bought/sold, QuoteCurrency
    /// is the pricing currency (OfferedRate = QuoteCurrency per 1 BaseCurrency).
    /// Min/Max limits and quantities are expressed in BaseCurrency.
    /// </summary>
    public abstract class MarketOrder
    {
        public const string SideSellOffer = "SellOffer";
        public const string SideBuyBid = "BuyBid";

        public const string StatusOpen = "Open";
        public const string StatusPartiallyFilled = "PartiallyFilled";
        public const string StatusFilled = "Filled";
        public const string StatusCancelled = "Cancelled";

        public const int AmountDecimals = 4;

        private readonly int _orderId;
        private readonly int _creatorUserId;
        private readonly string _creatorUsername;
        private readonly string _baseCurrency;
        private readonly string _quoteCurrency;
        private readonly decimal _totalQuantity;
        private readonly decimal _minOrderLimit;
        private readonly decimal _maxOrderLimit;
        private readonly decimal _offeredRate;
        private readonly DateTime _createdAt;

        protected MarketOrder(int orderId, int creatorUserId, string creatorUsername,
                              string baseCurrency, string quoteCurrency,
                              decimal totalQuantity, decimal remainingQuantity,
                              decimal minOrderLimit, decimal maxOrderLimit,
                              decimal offeredRate, decimal escrowLockedAmount,
                              string status, DateTime createdAt)
        {
            if (string.IsNullOrWhiteSpace(baseCurrency))
            {
                throw new ArgumentException("Base currency is required.", "baseCurrency");
            }
            if (string.IsNullOrWhiteSpace(quoteCurrency))
            {
                throw new ArgumentException("Quote currency is required.", "quoteCurrency");
            }

            _orderId = orderId;
            _creatorUserId = creatorUserId;
            _creatorUsername = creatorUsername ?? string.Empty;
            _baseCurrency = baseCurrency.Trim().ToUpperInvariant();
            _quoteCurrency = quoteCurrency.Trim().ToUpperInvariant();
            _totalQuantity = totalQuantity;
            _minOrderLimit = minOrderLimit;
            _maxOrderLimit = maxOrderLimit;
            _offeredRate = offeredRate;
            _createdAt = createdAt;

            RemainingQuantity = remainingQuantity;
            EscrowLockedAmount = escrowLockedAmount;
            Status = string.IsNullOrWhiteSpace(status) ? StatusOpen : status;
        }

        public int OrderId { get { return _orderId; } }
        public int CreatorUserId { get { return _creatorUserId; } }
        public string CreatorUsername { get { return _creatorUsername; } }
        public string BaseCurrency { get { return _baseCurrency; } }
        public string QuoteCurrency { get { return _quoteCurrency; } }
        public decimal TotalQuantity { get { return _totalQuantity; } }
        public decimal MinOrderLimit { get { return _minOrderLimit; } }
        public decimal MaxOrderLimit { get { return _maxOrderLimit; } }
        public decimal OfferedRate { get { return _offeredRate; } }
        public DateTime CreatedAt { get { return _createdAt; } }

        public decimal RemainingQuantity { get; private set; }

        public decimal EscrowLockedAmount { get; private set; }

        public string Status { get; private set; }

        public abstract string OrderSide { get; }

        /// <summary>Currency whose balance is locked in escrow while this order rests.</summary>
        public abstract string EscrowCurrency { get; }

        /// <summary>Escrow required to back <paramref name="quantity"/> units of BaseCurrency.</summary>
        public abstract decimal CalculateEscrowAmount(decimal quantity);

        public string PairSymbol
        {
            get { return _baseCurrency + "/" + _quoteCurrency; }
        }

        public decimal FilledQuantity
        {
            get { return _totalQuantity - RemainingQuantity; }
        }

        public bool IsActive
        {
            get { return Status == StatusOpen || Status == StatusPartiallyFilled; }
        }

        /// <summary>Smallest fill allowed now (a remainder below the minimum may be taken in full).</summary>
        public decimal EffectiveMinFill
        {
            get { return Math.Min(_minOrderLimit, RemainingQuantity); }
        }

        public decimal EffectiveMaxFill
        {
            get { return Math.Min(_maxOrderLimit, RemainingQuantity); }
        }

        public decimal CalculateQuoteTotal(decimal quantity)
        {
            return Math.Round(quantity * _offeredRate, AmountDecimals, MidpointRounding.AwayFromZero);
        }

        public void ValidateFillQuantity(decimal quantity)
        {
            if (!IsActive)
            {
                throw new InvalidOperationException("Order #" + _orderId + " is " + Status + " and can no longer be traded.");
            }
            if (quantity <= 0m)
            {
                throw new ArgumentOutOfRangeException("quantity", "Quantity must be greater than zero.");
            }
            if (quantity > RemainingQuantity)
            {
                throw new ArgumentOutOfRangeException("quantity",
                    "Only " + RemainingQuantity + " " + _baseCurrency + " remain on this order.");
            }
            if (quantity < EffectiveMinFill || quantity > EffectiveMaxFill)
            {
                throw new ArgumentOutOfRangeException("quantity",
                    "Quantity must be between " + EffectiveMinFill + " and " + EffectiveMaxFill + " " + _baseCurrency + ".");
            }
        }

        /// <summary>Builds the right subclass for a database OrderSide value.</summary>
        public static MarketOrder Create(string orderSide, int orderId, int creatorUserId, string creatorUsername,
                                         string baseCurrency, string quoteCurrency,
                                         decimal totalQuantity, decimal remainingQuantity,
                                         decimal minOrderLimit, decimal maxOrderLimit,
                                         decimal offeredRate, decimal escrowLockedAmount,
                                         string status, DateTime createdAt)
        {
            if (orderSide == SideSellOffer)
            {
                return new SellOfferOrder(orderId, creatorUserId, creatorUsername, baseCurrency, quoteCurrency,
                    totalQuantity, remainingQuantity, minOrderLimit, maxOrderLimit, offeredRate,
                    escrowLockedAmount, status, createdAt);
            }
            if (orderSide == SideBuyBid)
            {
                return new BuyBidOrder(orderId, creatorUserId, creatorUsername, baseCurrency, quoteCurrency,
                    totalQuantity, remainingQuantity, minOrderLimit, maxOrderLimit, offeredRate,
                    escrowLockedAmount, status, createdAt);
            }
            throw new ArgumentException("Unknown order side: " + orderSide, "orderSide");
        }

        public override string ToString()
        {
            return "#" + _orderId + " " + OrderSide + " " + RemainingQuantity + " " + PairSymbol + " @ " + _offeredRate;
        }
    }
}
