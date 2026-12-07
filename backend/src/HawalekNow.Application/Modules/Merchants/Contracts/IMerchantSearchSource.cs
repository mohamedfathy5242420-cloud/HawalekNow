namespace HawalekNow.Application.Modules.Merchants.Contracts;

public interface IMerchantSearchSource
{
    IQueryable<MerchantSearchPlace> Places(double? latitude, double? longitude);
}
