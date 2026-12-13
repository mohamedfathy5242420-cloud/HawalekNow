using HawalekNow.Application.Modules.Reports.Models;

namespace HawalekNow.IntegrationTests.Fixtures.Notifications;

public sealed record NotificationScenario(ProductPublicationSetup Setup, MerchantTestAccount Customer, ReportReceipt Report, string Version);
