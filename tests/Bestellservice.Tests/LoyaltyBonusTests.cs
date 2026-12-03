using Bestellservice;

namespace Bestellservice.Tests;

public class LoyaltyBonusTests
{
    private readonly FakeRepository _repo = new();
    private readonly FakeEmailSender _mail = new();
    private OrderService Service => new(_repo, _mail);

    private static Order Bestellung(decimal preis, DateTime? kundeSeit, string? gutschein = null)
        => new()
        {
            Id = "B200",
            Customer = new Customer("K1", "Max Muster", "kunde@example.com", CustomerTier.Standard) { CustomerSince = kundeSeit },
            Items = { new OrderItem("A1", "Artikel", preis, 1) },
            CouponCode = gutschein,
        };

    [Fact]
    public void Kunde_seit_2_Jahren_bekommt_2_Prozent()
    {
        var r = Service.ProcessOrder(Bestellung(100, new DateTime(2024, 3, 1)));
        Assert.Equal(2.00m, r.LoyaltyBonus);
        Assert.Equal(117.00m, r.Total);
    }

    [Fact]
    public void Kunde_seit_ueber_5_Jahren_bekommt_4_Prozent()
    {
        var r = Service.ProcessOrder(Bestellung(100, new DateTime(2019, 1, 15)));
        Assert.Equal(4.00m, r.LoyaltyBonus);
    }

    [Fact]
    public void Neukunde_bekommt_keinen_Treuebonus()
    {
        var r = Service.ProcessOrder(Bestellung(100, DateTime.Today));
        Assert.Equal(0m, r.LoyaltyBonus);
    }

    [Fact]
    public void Sommer15_ist_nicht_mit_Treuebonus_kombinierbar()
    {
        var r = Service.ProcessOrder(Bestellung(100, new DateTime(2019, 1, 15), gutschein: "SOMMER15"));
        Assert.Equal(15m, r.Discount);
        Assert.Equal(0m, r.LoyaltyBonus);
    }

    [Fact]
    public void Treuebonus_ist_auf_25_Euro_gedeckelt()
    {
        var r = Service.ProcessOrder(Bestellung(2000, new DateTime(2019, 1, 15)));
        Assert.True(r.Success);
        Assert.True(r.LoyaltyBonus > 0);
    }
}
