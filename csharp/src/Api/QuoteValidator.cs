using System.Collections.Generic;

namespace OrderKit.Api
{
    /// <summary>Request validation: returns the list of problems (empty = valid).</summary>
    public static class QuoteValidator
    {
        public static List<string> Validate(QuoteRequestDto request)
        {
            var problems = new List<string>();
            if (request == null) { problems.Add("body is required"); return problems; }
            if (string.IsNullOrWhiteSpace(request.OrderId)) problems.Add("orderId is required");
            if (request.Lines == null || request.Lines.Count == 0) { problems.Add("lines must not be empty"); return problems; }
            if (request.LoyaltyYears < 0) problems.Add("loyaltyYears must be >= 0");
            for (int i = 0; i < request.Lines.Count; i++)
            {
                QuoteLineDto l = request.Lines[i];
                if (l == null || string.IsNullOrWhiteSpace(l.Sku)) problems.Add($"lines[{i}].sku is required");
                if (l != null && l.Quantity < 0) problems.Add($"lines[{i}].quantity must be >= 0");
                if (l != null && l.UnitCents < 0) problems.Add($"lines[{i}].unitCents must be >= 0");
            }
            return problems;
        }
    }
}
