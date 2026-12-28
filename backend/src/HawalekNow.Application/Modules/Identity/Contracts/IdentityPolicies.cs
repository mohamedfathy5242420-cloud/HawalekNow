namespace HawalekNow.Application.Modules.Identity.Contracts;

public static class IdentityPolicies
{
    public const string AdminOnly = "AdminOnly";
    public const string ActiveCustomer = "ActiveCustomer";
    public const string VerifiedCustomer = "VerifiedCustomer";
    public const string ApprovedMerchant = "ApprovedMerchant";
    public const string VerifiedMerchantSetup = "VerifiedMerchantSetup";
}
