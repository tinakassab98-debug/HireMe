namespace HireMe.Utils.ClaimsProviders;

public interface IClaimsProvider
{
    long GetUserID();
    string GetUserEmail();
}