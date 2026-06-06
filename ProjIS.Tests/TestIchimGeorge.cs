using ProjIS.Models;
using Xunit;

namespace ProjIS.Tests;

public class TestIchimGeorge
{
    private Flight CreateRegularFlight()
    {
        return new Flight
        {
            RouteCode = "TM-BUC-01",
            PlaneModel = "Airbus A320",
            DepartureCity = "Timisoara",
            DestinationCity = "Bucuresti",
            FlightType = FlightType.Regular,
            DaysOfWeek = new[] { 1, 2, 3, 4, 5, 6, 7 },
            DepartureTime = new TimeOnly(10, 0)
        };
    }

    private Flight CreateSeasonalFlight()
    {
        return new Flight
        {
            RouteCode = "TM-CONST-01",
            PlaneModel = "Boeing 737",
            DepartureCity = "Timisoara",
            DestinationCity = "Constanta",
            FlightType = FlightType.Seasonal,
            SeasonStart = new DateOnly(2030, 6, 1),
            SeasonEnd = new DateOnly(2030, 8, 31),
            DaysOfWeek = new[] { 1, 2, 3, 4, 5, 6, 7 },
            DepartureTime = new TimeOnly(12, 0)
        };
    }

    [Fact]
    public void IsAvailableOnDate_RegularFlight_ReturnsTrue()
    {
        var checker = new FlightAvailabilityChecker();
        var flight = CreateRegularFlight();

        var result = checker.IsAvailableOnDate(flight, new DateOnly(2030, 6, 10));

        Assert.True(result);
    }

    [Fact]
    public void IsAvailableOnDate_SeasonalFlightInsideSeason_ReturnsTrue()
    {
        var checker = new FlightAvailabilityChecker();
        var flight = CreateSeasonalFlight();

        var result = checker.IsAvailableOnDate(flight, new DateOnly(2030, 7, 10));

        Assert.True(result);
    }

    [Fact]
    public void IsAvailableOnDate_SeasonalFlightOutsideSeason_ReturnsFalse()
    {
        var checker = new FlightAvailabilityChecker();
        var flight = CreateSeasonalFlight();

        var result = checker.IsAvailableOnDate(flight, new DateOnly(2030, 12, 10));

        Assert.False(result);
    }

    [Fact]
    public void IsAvailableOnDate_WrongDayOfWeek_ReturnsFalse()
    {
        var checker = new FlightAvailabilityChecker();

        var flight = new Flight
        {
            RouteCode = "TM-BUC-02",
            PlaneModel = "Airbus A320",
            DepartureCity = "Timisoara",
            DestinationCity = "Bucuresti",
            FlightType = FlightType.Regular,
            DaysOfWeek = new[] { 1 },
            DepartureTime = new TimeOnly(10, 0)
        };

        var result = checker.IsAvailableOnDate(flight, new DateOnly(2030, 6, 11));

        Assert.False(result);
    }

    [Fact]
    public void IsAvailableOnDate_SeasonalFlightWithoutSeasonDates_ReturnsFalse()
    {
        var checker = new FlightAvailabilityChecker();

        var flight = new Flight
        {
            RouteCode = "TM-CONST-02",
            PlaneModel = "Boeing 737",
            DepartureCity = "Timisoara",
            DestinationCity = "Constanta",
            FlightType = FlightType.Seasonal,
            SeasonStart = null,
            SeasonEnd = null,
            DaysOfWeek = new[] { 1, 2, 3, 4, 5, 6, 7 },
            DepartureTime = new TimeOnly(12, 0)
        };

        var result = checker.IsAvailableOnDate(flight, new DateOnly(2030, 7, 10));

        Assert.False(result);
    }
}