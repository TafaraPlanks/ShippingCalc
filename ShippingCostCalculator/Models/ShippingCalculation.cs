namespace ShippingCostCalculator.Models
{
    public class ShippingCalculation
    {
        public double Distance { get; set; }
        public TruckType TruckType { get; set; }
        public double CargoWeight { get; set; }
        public double DieselPrice { get; set; } = 1.55;

        public double CalculateFuelCost()
        {
            var consumption = TruckType == TruckType.Standard ? 0.25 : 0.30;
            return Distance * consumption * DieselPrice;
        }

        public double CalculateBaseCost()
        {
            return (Distance * 0.10) + (CargoWeight * 0.05);
        }

        public double CalculateSurcharge()
        {
            return TruckType == TruckType.Refrigerated ? CalculateBaseCost() * 0.15 : 0;
        }

        public double CalculateTotalCost()
        {
            return CalculateFuelCost() + CalculateBaseCost() + CalculateSurcharge();
        }
    }

    public enum TruckType
    {
        Standard,
        Refrigerated
    }
}