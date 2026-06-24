namespace ReviewSamples.Modules.Variants;

public class Variant12_DeliveryRequestFixed
{
    public decimal OrderAmount { get; set; }
    public decimal DistanceKm { get; set; }
}

public class Variant12_DeliveryFixed
{
    private const decimal FreeDeliveryThreshold = 2000m;
    private const decimal BaseFee = 100m;
    private const decimal FreeKilometers = 5m;
    private const decimal PerKmRate = 30m;
    private const decimal LowOrderSurcharge = 50m;
    private const decimal LowOrderThreshold = 500m;

    public decimal CalculateDeliveryFee(Variant12_DeliveryRequestFixed request)
    {
        ArgumentNullException.ThrowIfNull(request);
        if (request.OrderAmount < 0)
            throw new ArgumentException("Сумма заказа не может быть отрицательной.", nameof(request.OrderAmount));
        if (request.DistanceKm < 0)
            throw new ArgumentException("Расстояние не может быть отрицательным.", nameof(request.DistanceKm));

        if (request.OrderAmount > FreeDeliveryThreshold)
            return 0;

        decimal fee = BaseFee;

        if (request.DistanceKm > FreeKilometers)
        {
            fee += (request.DistanceKm - FreeKilometers) * PerKmRate;
        }

        if (request.OrderAmount < LowOrderThreshold)
        {
            fee += LowOrderSurcharge;
        }

        return Math.Max(0, fee);
    }
}