namespace DiDemo;

// Transient: ny instans varje gång någon ber om en.
public class ReceiptPrinter : IReceiptPrinter
{
    private readonly string _id = Guid.NewGuid().ToString()[..8];

    public string Print(string text) => $"[kvitto {_id}] {text}";
}
