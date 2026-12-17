namespace DiDemo;

// Scoped: ny instans per scope (i en webbapp: per HTTP-request), delas inom scopet.
public class RequestInfo : IRequestInfo
{
    public string Id { get; } = Guid.NewGuid().ToString()[..8];
}
