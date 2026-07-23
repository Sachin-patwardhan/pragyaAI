namespace PragyaAI.Domain.DataSources;

public enum AuthenticationType
{
    Unknown = 0,
    None = 1,
    UsernamePassword = 2,
    ConnectionString = 3,
    ApiKey = 4,
    BearerToken = 5,
    OAuth2 = 6,
    WindowsIntegrated = 7,
    ManagedIdentity = 8,
    Certificate = 9
}
