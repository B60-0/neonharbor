using System.Text;

namespace NeonHarbor.Gameplay.Products;

public static class ProductVariantIds
{
    public static string FromName(string productId, string variantName)
    {
        if (string.IsNullOrWhiteSpace(productId))
        {
            throw new ArgumentException("Product ID is required.", nameof(productId));
        }

        string suffix = ToStableSegment(variantName);
        return $"{productId}/variant/{suffix}";
    }

    private static string ToStableSegment(string value)
    {
        if (string.IsNullOrWhiteSpace(value))
        {
            return "default";
        }

        StringBuilder builder = new(value.Length);
        bool previousWasSeparator = false;

        foreach (char character in value.Trim().ToLowerInvariant())
        {
            bool allowed = character is >= 'a' and <= 'z' or >= '0' and <= '9' or '.' or '-' or ':' or '/';
            if (allowed)
            {
                builder.Append(character);
                previousWasSeparator = false;
                continue;
            }

            if (!previousWasSeparator)
            {
                builder.Append('_');
                previousWasSeparator = true;
            }
        }

        string result = builder.ToString().Trim('_');
        return result.Length == 0 ? "default" : result;
    }
}
