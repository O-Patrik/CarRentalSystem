using CarRental.Rentals.Models;
using CarRental.Rentals.Repositories;
using CarRental.Rentals.Services;
using CarRental.Shared.Contracts;
using CarRental.Shared.Enums;
using CarRental.Shared.ValueObjects;
using Xunit;

namespace CarRental.Core.Tests;

public sealed class RentalHistoryTests
{
    private readonly RentalRepository _repo = new();
    private readonly Session _session = new();
    private readonly DateTimeOffset _now = new(2027, 1, 1, 10, 0, 0, TimeSpan.Zero);
    private RentalHistoryReader Reader => new(_repo, _session);

    private Rental Add(Guid owner, int offset)
    {
        var start = _now.AddDays(offset);
        var rental = new Rental(Guid.NewGuid(), owner, Guid.NewGuid(),
            "TM88BMW", "Premium", new RentalPeriod(start, start.AddDays(3)),
            400m, 1350m, _now);
        _repo.Add(rental);
        return rental;
    }

    [Fact]
    public void EmptyHistory() => Assert.Empty(Reader.GetMyHistory());

    [Fact]
    public void OnlyOwnRentals()
    {
        var own = Add(_session.UserId!.Value, 5);
        Add(Guid.NewGuid(), 6);
        Assert.Equal(own.Id, Assert.Single(Reader.GetMyHistory()).RentalId);
    }

    [Fact]
    public void NewestStartFirst()
    {
        var older = Add(_session.UserId!.Value, 5);
        var newer = Add(_session.UserId.Value, 10);
        Assert.Equal(new[] { newer.Id, older.Id }, Reader.GetMyHistory().Select(x => x.RentalId));
    }

    [Fact]
    public void ReservedCostIsPending()
    {
        Add(_session.UserId!.Value, 5);
        var entry = Assert.Single(Reader.GetMyHistory());
        Assert.Equal(RentalStatus.Reserved, entry.Status);
        Assert.Null(entry.FinalCost);
    }

    [Theory]
    [InlineData(5, 0)]
    [InlineData(1, 400)]
    public void CancelledCostIsPreserved(int offset, int fee)
    {
        var rental = Add(_session.UserId!.Value, offset);
        rental.Cancel(_now, 48);
        _repo.Update(rental);
        var entry = Assert.Single(Reader.GetMyHistory());
        Assert.Equal(RentalStatus.Cancelled, entry.Status);
        Assert.Equal((decimal?)fee, entry.FinalCost);
    }

    [Fact]
    public void AnonymousDenied()
    {
        _session.UserId = null;
        Assert.Throws<UnauthorizedAccessException>(() => Reader.GetMyHistory());
    }

    [Fact]
    public void AdministratorDenied()
    {
        _session.Role = UserRole.Administrator;
        Assert.Throws<UnauthorizedAccessException>(() => Reader.GetMyHistory());
    }

    [Fact]
    public void EmptyIdentityDenied()
    {
        _session.UserId = Guid.Empty;
        Assert.Throws<UnauthorizedAccessException>(() => Reader.GetMyHistory());
    }

    private sealed class Session : ICurrentUser
    {
        public Guid? UserId { get; set; } = Guid.NewGuid();
        public UserRole? Role { get; set; } = UserRole.Client;
        public bool IsAuthenticated => UserId.HasValue;
    }
}
