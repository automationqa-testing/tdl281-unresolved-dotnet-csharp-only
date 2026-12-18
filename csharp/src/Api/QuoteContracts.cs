using System.Collections.Generic;

namespace OrderKit.Api
{
    /// <summary>Wire contract for POST /quote (versioned: contracts/pricing-quote.schema.json).</summary>
    public sealed class QuoteLineDto
    {
        public string Sku { get; set; }
        public int Quantity { get; set; }
        public long UnitCents { get; set; }
        public string Category { get; set; }
    }

    public sealed class QuoteRequestDto
    {
        public string OrderId { get; set; }
        public string CustomerTier { get; set; }
        public string Region { get; set; }
        public bool Expedited { get; set; }
        public int LoyaltyYears { get; set; }
        public List<QuoteLineDto> Lines { get; set; }
    }

    public sealed class QuoteResponseDto
    {
        public string OrderId { get; set; }
        public long SubtotalCents { get; set; }
        public long TotalCents { get; set; }
        public int LineCount { get; set; }
        public string Band { get; set; }
    }

    public sealed class BatchRequestDto
    {
        public List<QuoteRequestDto> Quotes { get; set; }
    }
}
