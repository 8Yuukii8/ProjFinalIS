using ProjIS.Models;
using Xunit;

namespace ProjIS.Tests;

public class TestZahariaAlexia
{
    private Flight CreateFlight()
    {
        return new Flight
        {
            Id = 1,
            RouteCode = "TM-BUC-01",
            PlaneModel = "Airbus A320",
            DepartureCity = "Timisoara",
            DestinationCity = "Bucuresti",
            EconomyPrice = 300,
            BusinessPrice = 600,
            FirstClassPrice = 1000,
            DepartureTime = new TimeOnly(10, 0),
            FlightType = FlightType.Regular,
            DaysOfWeek = new[] { 1, 2, 3, 4, 5, 6, 7 }
        };
    }

    [Fact]
    public void Calculate_OneAdultEconomy_ReturnsEconomyPrice()
    {
        var calculator = new ReservationPriceCalculator();
        var flight = CreateFlight();

        var total = calculator.Calculate(
            flight,
            FlightClass.Economy,
            null,
            null,
            1,
            0,
            0,
            false,
            false,
            new DateOnly(2030, 6, 10),
            null);

        Assert.Equal(300, total);
    }

    [Fact]
    public void Calculate_TwoPassengersEconomy_ReturnsDoublePrice()
    {
        var calculator = new ReservationPriceCalculator();
        var flight = CreateFlight();

        var total = calculator.Calculate(
            flight,
            FlightClass.Economy,
            null,
            null,
            2,
            0,
            0,
            false,
            false,
            new DateOnly(2030, 6, 10),
            null);

        Assert.Equal(600, total);
    }

    [Fact]
    public void Calculate_WithMeal_AddsMealPrice()
    {
        var calculator = new ReservationPriceCalculator();
        var flight = CreateFlight();

        var total = calculator.Calculate(
            flight,
            FlightClass.Economy,
            null,
            null,
            1,
            0,
            0,
            true,
            false,
            new DateOnly(2030, 6, 10),
            null);

        Assert.Equal(330, total);
    }

    [Fact]
    public void Calculate_WithExtraLuggage_AddsLuggagePrice()
    {
        var calculator = new ReservationPriceCalculator();
        var flight = CreateFlight();

        var total = calculator.Calculate(
            flight,
            FlightClass.Economy,
            null,
            null,
            1,
            0,
            0,
            false,
            true,
            new DateOnly(2030, 6, 10),
            null);

        Assert.Equal(380, total);
    }

    [Fact]
    public void Calculate_RoundTrip_AppliesFivePercentDiscount()
    {
        var calculator = new ReservationPriceCalculator();
        var outboundFlight = CreateFlight();

        var returnFlight = CreateFlight();
        returnFlight.Id = 2;
        returnFlight.DepartureCity = "Bucuresti";
        returnFlight.DestinationCity = "Timisoara";

        var total = calculator.Calculate(
            outboundFlight,
            FlightClass.Economy,
            returnFlight,
            FlightClass.Economy,
            1,
            0,
            0,
            false,
            false,
            new DateOnly(2030, 6, 10),
            new DateOnly(2030, 6, 17));

        Assert.Equal(570, total);
    }
}