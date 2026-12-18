using System;
using System.Collections.Generic;

namespace OrderKit.Api
{
    /// <summary>Maps the wire contract onto the existing OrderKit pricing domain.</summary>
    public static class QuoteHandlers
    {
        private static readonly PricingService Pricing = new PricingService();

        public static QuoteResponseDto Quote(QuoteRequestDto request)
        {
            var order = new Order(request.OrderId, request.CustomerTier);
            foreach (QuoteLineDto l in request.Lines)
            {
                order.AddLine(new OrderLine(l.Sku, l.Quantity, l.UnitCents, l.Category));
            }
            long total = Pricing.PriceCents(order, request.Region, request.Expedited, request.LoyaltyYears);
            return new QuoteResponseDto
            {
                OrderId = request.OrderId,
                SubtotalCents = order.SubtotalCents(),
                TotalCents = total,
                LineCount = order.LineCount(),
                Band = OrderStatusExtensions.Band(total)
            };
        }

        public static List<QuoteResponseDto> Batch(IEnumerable<QuoteRequestDto> requests)
        {
            var results = new List<QuoteResponseDto>();
            foreach (QuoteRequestDto r in requests) results.Add(Quote(r));
            return results;
        }
    }
}
