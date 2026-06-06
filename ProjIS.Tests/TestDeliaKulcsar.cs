using ProjIS.Models;
using Xunit;

namespace ProjIS.Tests;

public class TestDeliaKulcsar
{
    [Fact]
    public void CanValidate_CashPending_ReturnsTrue()
    {
        var validator = new CashPaymentValidator();

        var reservation = new Reservation
        {
            PaymentMethod = PaymentMethod.Cash,
            PaymentStatus = PaymentStatus.Pending
        };

        var result = validator.CanValidate(reservation);

        Assert.True(result);
    }

    [Fact]
    public void CanValidate_CardPending_ReturnsFalse()
    {
        var validator = new CashPaymentValidator();

        var reservation = new Reservation
        {
            PaymentMethod = PaymentMethod.Card,
            PaymentStatus = PaymentStatus.Pending
        };

        var result = validator.CanValidate(reservation);

        Assert.False(result);
    }

    [Fact]
    public void CanValidate_CashPaid_ReturnsFalse()
    {
        var validator = new CashPaymentValidator();

        var reservation = new Reservation
        {
            PaymentMethod = PaymentMethod.Cash,
            PaymentStatus = PaymentStatus.Paid
        };

        var result = validator.CanValidate(reservation);

        Assert.False(result);
    }

    [Fact]
    public void Validate_CashPending_ChangesStatusToPaid()
    {
        var validator = new CashPaymentValidator();

        var reservation = new Reservation
        {
            PaymentMethod = PaymentMethod.Cash,
            PaymentStatus = PaymentStatus.Pending
        };

        validator.Validate(reservation, 1);

        Assert.Equal(PaymentStatus.Paid, reservation.PaymentStatus);
    }

    [Fact]
    public void Validate_CashPending_SetsStaffIdAndValidationDate()
    {
        var validator = new CashPaymentValidator();

        var reservation = new Reservation
        {
            PaymentMethod = PaymentMethod.Cash,
            PaymentStatus = PaymentStatus.Pending
        };

        validator.Validate(reservation, 5);

        Assert.Equal(5, reservation.ValidatedByStaff);
        Assert.NotNull(reservation.ValidatedAt);
    }
}