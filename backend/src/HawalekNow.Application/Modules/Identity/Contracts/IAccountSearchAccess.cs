namespace HawalekNow.Application.Modules.Identity.Contracts;

public interface IAccountSearchAccess
{
    IQueryable<Guid> ActiveMerchantUserIds { get; }
}
