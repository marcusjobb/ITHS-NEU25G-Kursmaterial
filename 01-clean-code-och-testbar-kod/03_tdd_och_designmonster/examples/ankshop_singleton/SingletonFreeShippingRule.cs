namespace AnkSingleton;

// Dolt beroende: konstruktorn avslöjar inte att regeln behöver inställningar.
public sealed class SingletonFreeShippingRule
{
    public bool IsFree(decimal subtotal) => subtotal >= GlobalSettings.Instance.FreeShippingFrom;
}
