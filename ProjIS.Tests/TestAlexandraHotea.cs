using ProjIS.Models;
using Xunit;

namespace ProjIS.Tests;

public class TestAlexandraHotea
{
    [Fact]
    public void GetStatus_CardPayment_ReturnsPaid()
    {
        var resolver = new ReservationPaymentStatusResolver();

        var status = resolver.GetStatus(PaymentMethod.Card);

        Assert.Equal(PaymentStatus.Paid, status);
    }

    [Fact]
    public void GetStatus_CashPayment_ReturnsPending()
    {
        var resolver = new ReservationPaymentStatusResolver();

        var status = resolver.GetStatus(PaymentMethod.Cash);

        Assert.Equal(PaymentStatus.Pending, status);
    }

    [Fact]
    public void GetStatus_CardPayment_DoesNotReturnPending()
    {
        var resolver = new ReservationPaymentStatusResolver();

        var status = resolver.GetStatus(PaymentMethod.Card);

        Assert.NotEqual(PaymentStatus.Pending, status);
    }

    [Fact]
    public void GetStatus_CashPayment_DoesNotReturnPaid()
    {
        var resolver = new ReservationPaymentStatusResolver();

        var status = resolver.GetStatus(PaymentMethod.Cash);

        Assert.NotEqual(PaymentStatus.Paid, status);
    }

    [Fact]
    public void GetStatus_MultipleCalls_ReturnsCorrectStatuses()
    {
        var resolver = new ReservationPaymentStatusResolver();

        var cardStatus = resolver.GetStatus(PaymentMethod.Card);
        var cashStatus = resolver.GetStatus(PaymentMethod.Cash);

        Assert.Equal(PaymentStatus.Paid, cardStatus);
        Assert.Equal(PaymentStatus.Pending, cashStatus);
    }
}