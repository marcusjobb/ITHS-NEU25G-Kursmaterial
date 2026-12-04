namespace Fjallstugan;

public interface IPriceRule
{
    decimal CalculateNightPrice(decimal baseNightPrice, DateTime date);
}
