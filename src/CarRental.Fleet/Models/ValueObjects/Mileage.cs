namespace CarRental.Fleet.Models.ValueObjects;

public readonly record struct Mileage
{
    public int Kilometers { get; }

    public Mileage(int kilometers)
    {
        if (kilometers < 0)
            throw new ArgumentOutOfRangeException(
                nameof(kilometers));

        Kilometers = kilometers;
    }

    public override string ToString()
    {
        return $"{Kilometers} km";
    }
}
