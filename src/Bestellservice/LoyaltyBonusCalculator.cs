namespace Bestellservice;

/// <summary>
/// Treuebonus für langjährige Kunden.
///
/// Regeln:
/// - ab 2 vollen Jahren als Kunde: 2 % auf den Warenwert nach Rabatt
/// - ab 5 vollen Jahren als Kunde: 4 %
/// - höchstens 25 € je Bestellung
/// - nicht mit dem Gutschein SOMMER15 kombinierbar
/// - Ergebnis kaufmännisch auf 2 Nachkommastellen gerundet
/// </summary>
public static class LoyaltyBonusCalculator
{
    private const decimal MaxBonus = 25m;

    public static decimal Calculate(Customer customer, decimal amountAfterDiscount, string? couponCode)
    {
        if (customer.CustomerSince == null) return 0;
        if (couponCode == "SOMMER15") return 0;

        var years = DateTime.Today.Year - customer.CustomerSince.Value.Year;

        decimal rate = 0;
        if (years >= 5) rate = 0.04m;
        else if (years >= 2) rate = 0.02m;

        var bonus = Math.Round(amountAfterDiscount * rate, 2, MidpointRounding.AwayFromZero);
        if (bonus > MaxBonus) bonus = MaxBonus;

        Console.WriteLine($"Treuebonus {bonus} € für {customer.Name} ({customer.Email}), Kunde seit {customer.CustomerSince:dd.MM.yyyy}");
        return bonus;
    }
}
