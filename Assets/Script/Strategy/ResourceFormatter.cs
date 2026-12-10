using UnityEngine;

public static class ResourceFormatter
{
    public static string FormatResource(ResourceType type, float amount, bool includeSign = false)
    {
        string sign = includeSign ? (amount >= 0 ? "+" : "") : "";
        string formattedAmount = $"{Mathf.Abs(amount):F0}";

        var loc = GetLocalizedUnitNames();

        switch (type)
        {
            case ResourceType.Money:
                return $"{sign}${formattedAmount}";
            case ResourceType.Electricity:
                return $"{sign}{formattedAmount} MW";
            case ResourceType.Water:
                return $"{sign}{formattedAmount} ~";
            case ResourceType.Goods:
                return $"{sign}{formattedAmount} {loc.goodsUnit}";
            case ResourceType.Satisfaction:
                return $"{sign}{formattedAmount}%";
            case ResourceType.Wood:
                return $"{sign}{formattedAmount} {loc.woodUnit}";
            case ResourceType.Fuel:
                return $"{sign}{formattedAmount} {loc.fuelUnit}";
            default:
                return $"{sign}{formattedAmount}";
        }
    }

    public static string FormatResourceShort(ResourceType type, float amount)
    {
        string formattedAmount = FormatNumber(amount);

        var loc = GetLocalizedUnitNames();

        switch (type)
        {
            case ResourceType.Money: return $"${formattedAmount}";
            case ResourceType.Electricity: return $"{formattedAmount} MW";
            case ResourceType.Water: return $"{formattedAmount} ~";
            case ResourceType.Goods: return $"{formattedAmount} {loc.goodsShort}";
            case ResourceType.Satisfaction: return $"{formattedAmount}%";
            case ResourceType.Wood: return $"{formattedAmount} {loc.woodShort}";
            case ResourceType.Fuel: return $"{formattedAmount} {loc.fuelShort}";
            default: return formattedAmount;
        }
    }

    private static LocalizedResourceStrings GetLocalizedUnitNames()
    {
        if (ResourceManagerStrat.Instance != null)
            return ResourceManagerStrat.Instance.GetLocalizedStrings();

        return new LocalizedResourceStrings();
    }

    private static string FormatNumber(float number)
    {
        if (Mathf.Abs(number) >= 1000000)
            return $"{(number / 1000000f):F1}M";
        if (Mathf.Abs(number) >= 1000)
            return $"{(number / 1000f):F1}K";
        return $"{number:F0}";
    }
}