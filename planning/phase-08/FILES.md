# فهرس ملفات P08

DeliverySourceHead: 26c7fca5291c48185774a0d0cb732b42e673ee13
Status: InReview

الفهرس يغطي كل تغييرات P08 من main3ee2bae، ويشمل الإضافات النهائية للتوثيق والبوابات. الدليل التقني لرأس الكود في [verification](verification.json)، وCI آخر Commit للتسليم في [PR16 Checks](https://github.com/mohamedfathy5242420-cloud/HawalekNow/pull/16/checks). [التقرير](DELIVERY_REPORT.md) و[التشغيل](../../backend/P08_OPERATIONS.md).

الحزم وlockfiles وSDK وWord وSeed والتراخيص دون تغيير. TARGET_SCHEDULE.md خارج الفهرس والتجهيز؛ ملف المستخدم untracked ولم يعدله العمل. Migrations المولدة معروضة بوضوح وخارج قاعدة تنظيم ملفات source المؤلفة.

| الملف | الغرض |
|---|---|
| [.github/workflows/p08-step-verification.yml](../../.github/workflows/p08-step-verification.yml) | CI متأثرة معحفظbaseline الأصلية |
| [backend/MODULES.md](../../backend/MODULES.md) | توثيق أوحالة مرحلة أوبوابة تحقق |
| [backend/P08_OPERATIONS.md](../../backend/P08_OPERATIONS.md) | توثيق أوحالة مرحلة أوبوابة تحقق |
| [backend/postman/HawalekNow.P08.Local.postman_environment.json](../../backend/postman/HawalekNow.P08.Local.postman_environment.json) | أمثلة API وحراسة السكربتات |
| [backend/postman/HawalekNow.P08.postman_collection.json](../../backend/postman/HawalekNow.P08.postman_collection.json) | أمثلة API وحراسة السكربتات |
| [backend/postman/verify-p08.cjs](../../backend/postman/verify-p08.cjs) | أمثلة API وحراسة السكربتات |
| [backend/README.md](../../backend/README.md) | توثيق أوحالة مرحلة أوبوابة تحقق |
| [backend/src/HawalekNow.Api/Modules/Analytics/AnalyticsController.cs](../../backend/src/HawalekNow.Api/Modules/Analytics/AnalyticsController.cs) | HTTP أوsecurity/diagnostics/OpenAPI |
| [backend/src/HawalekNow.Api/Modules/Analytics/MerchantAnalyticsController.cs](../../backend/src/HawalekNow.Api/Modules/Analytics/MerchantAnalyticsController.cs) | HTTP أوsecurity/diagnostics/OpenAPI |
| [backend/src/HawalekNow.Api/Modules/Analytics/README.md](../../backend/src/HawalekNow.Api/Modules/Analytics/README.md) | HTTP أوsecurity/diagnostics/OpenAPI |
| [backend/src/HawalekNow.Api/Modules/Analytics/VisitorIdentity.cs](../../backend/src/HawalekNow.Api/Modules/Analytics/VisitorIdentity.cs) | HTTP أوsecurity/diagnostics/OpenAPI |
| [backend/src/HawalekNow.Api/Modules/Identity/AdminOperationsController.cs](../../backend/src/HawalekNow.Api/Modules/Identity/AdminOperationsController.cs) | HTTP أوsecurity/diagnostics/OpenAPI |
| [backend/src/HawalekNow.Api/Modules/Identity/IdentityAuthentication.cs](../../backend/src/HawalekNow.Api/Modules/Identity/IdentityAuthentication.cs) | HTTP أوsecurity/diagnostics/OpenAPI |
| [backend/src/HawalekNow.Api/Program.cs](../../backend/src/HawalekNow.Api/Program.cs) | HTTP أوsecurity/diagnostics/OpenAPI |
| [backend/src/HawalekNow.Api/Shared/Diagnostics/SafePipelineLogFilter.cs](../../backend/src/HawalekNow.Api/Shared/Diagnostics/SafePipelineLogFilter.cs) | HTTP أوsecurity/diagnostics/OpenAPI |
| [backend/src/HawalekNow.Api/Shared/OpenApi/ApiDocumentTransformer.cs](../../backend/src/HawalekNow.Api/Shared/OpenApi/ApiDocumentTransformer.cs) | HTTP أوsecurity/diagnostics/OpenAPI |
| [backend/src/HawalekNow.Api/Shared/Security/BrowserSecurity.cs](../../backend/src/HawalekNow.Api/Shared/Security/BrowserSecurity.cs) | HTTP أوsecurity/diagnostics/OpenAPI |
| [backend/src/HawalekNow.Application/Modules/Analytics/Abstractions/IAnalyticsCapture.cs](../../backend/src/HawalekNow.Application/Modules/Analytics/Abstractions/IAnalyticsCapture.cs) | واجهة خدمة الوحدة |
| [backend/src/HawalekNow.Application/Modules/Analytics/Abstractions/IMerchantAnalytics.cs](../../backend/src/HawalekNow.Application/Modules/Analytics/Abstractions/IMerchantAnalytics.cs) | واجهة خدمة الوحدة |
| [backend/src/HawalekNow.Application/Modules/Analytics/Contracts/IAnalyticsFavoriteCapture.cs](../../backend/src/HawalekNow.Application/Modules/Analytics/Contracts/IAnalyticsFavoriteCapture.cs) | عقد صريح بين الوحدات |
| [backend/src/HawalekNow.Application/Modules/Analytics/Features/Interactions/CaptureInteraction/CaptureInteractionCommand.cs](../../backend/src/HawalekNow.Application/Modules/Analytics/Features/Interactions/CaptureInteraction/CaptureInteractionCommand.cs) | Use case: طلب/معالج/validator منفصل |
| [backend/src/HawalekNow.Application/Modules/Analytics/Features/Interactions/CaptureInteraction/CaptureInteractionHandler.cs](../../backend/src/HawalekNow.Application/Modules/Analytics/Features/Interactions/CaptureInteraction/CaptureInteractionHandler.cs) | Use case: طلب/معالج/validator منفصل |
| [backend/src/HawalekNow.Application/Modules/Analytics/Features/Interactions/CaptureInteraction/CaptureInteractionValidator.cs](../../backend/src/HawalekNow.Application/Modules/Analytics/Features/Interactions/CaptureInteraction/CaptureInteractionValidator.cs) | Use case: طلب/معالج/validator منفصل |
| [backend/src/HawalekNow.Application/Modules/Analytics/Features/Merchant/GetProductAnalytics/GetProductAnalyticsHandler.cs](../../backend/src/HawalekNow.Application/Modules/Analytics/Features/Merchant/GetProductAnalytics/GetProductAnalyticsHandler.cs) | Use case: طلب/معالج/validator منفصل |
| [backend/src/HawalekNow.Application/Modules/Analytics/Features/Merchant/GetProductAnalytics/GetProductAnalyticsQuery.cs](../../backend/src/HawalekNow.Application/Modules/Analytics/Features/Merchant/GetProductAnalytics/GetProductAnalyticsQuery.cs) | Use case: طلب/معالج/validator منفصل |
| [backend/src/HawalekNow.Application/Modules/Analytics/Features/Merchant/GetProductAnalytics/GetProductAnalyticsValidator.cs](../../backend/src/HawalekNow.Application/Modules/Analytics/Features/Merchant/GetProductAnalytics/GetProductAnalyticsValidator.cs) | Use case: طلب/معالج/validator منفصل |
| [backend/src/HawalekNow.Application/Modules/Analytics/Features/Merchant/GetStoreAnalytics/GetStoreAnalyticsHandler.cs](../../backend/src/HawalekNow.Application/Modules/Analytics/Features/Merchant/GetStoreAnalytics/GetStoreAnalyticsHandler.cs) | Use case: طلب/معالج/validator منفصل |
| [backend/src/HawalekNow.Application/Modules/Analytics/Features/Merchant/GetStoreAnalytics/GetStoreAnalyticsQuery.cs](../../backend/src/HawalekNow.Application/Modules/Analytics/Features/Merchant/GetStoreAnalytics/GetStoreAnalyticsQuery.cs) | Use case: طلب/معالج/validator منفصل |
| [backend/src/HawalekNow.Application/Modules/Analytics/Features/Merchant/GetStoreAnalytics/GetStoreAnalyticsValidator.cs](../../backend/src/HawalekNow.Application/Modules/Analytics/Features/Merchant/GetStoreAnalytics/GetStoreAnalyticsValidator.cs) | Use case: طلب/معالج/validator منفصل |
| [backend/src/HawalekNow.Application/Modules/Analytics/Models/AnalyticsActor.cs](../../backend/src/HawalekNow.Application/Modules/Analytics/Models/AnalyticsActor.cs) | DTO أومدخل مستقل |
| [backend/src/HawalekNow.Application/Modules/Analytics/Models/AnalyticsCounts.cs](../../backend/src/HawalekNow.Application/Modules/Analytics/Models/AnalyticsCounts.cs) | DTO أومدخل مستقل |
| [backend/src/HawalekNow.Application/Modules/Analytics/Models/AnalyticsWrite.cs](../../backend/src/HawalekNow.Application/Modules/Analytics/Models/AnalyticsWrite.cs) | DTO أومدخل مستقل |
| [backend/src/HawalekNow.Application/Modules/Analytics/Models/ProductAnalyticsDto.cs](../../backend/src/HawalekNow.Application/Modules/Analytics/Models/ProductAnalyticsDto.cs) | DTO أومدخل مستقل |
| [backend/src/HawalekNow.Application/Modules/Analytics/Models/ProductAnalyticsPage.cs](../../backend/src/HawalekNow.Application/Modules/Analytics/Models/ProductAnalyticsPage.cs) | DTO أومدخل مستقل |
| [backend/src/HawalekNow.Application/Modules/Analytics/Models/StoreAnalyticsDto.cs](../../backend/src/HawalekNow.Application/Modules/Analytics/Models/StoreAnalyticsDto.cs) | DTO أومدخل مستقل |
| [backend/src/HawalekNow.Application/Modules/Analytics/README.md](../../backend/src/HawalekNow.Application/Modules/Analytics/README.md) | توثيق أوحالة مرحلة أوبوابة تحقق |
| [backend/src/HawalekNow.Application/Modules/Analytics/Validation/AnalyticsInput.cs](../../backend/src/HawalekNow.Application/Modules/Analytics/Validation/AnalyticsInput.cs) | قواعد إدخال قابلة لإعادة الاستخدام |
| [backend/src/HawalekNow.Application/Modules/Catalog/Contracts/CatalogAnalyticsProduct.cs](../../backend/src/HawalekNow.Application/Modules/Catalog/Contracts/CatalogAnalyticsProduct.cs) | عقد صريح بين الوحدات |
| [backend/src/HawalekNow.Application/Modules/Catalog/Contracts/ICatalogAnalyticsSource.cs](../../backend/src/HawalekNow.Application/Modules/Catalog/Contracts/ICatalogAnalyticsSource.cs) | عقد صريح بين الوحدات |
| [backend/src/HawalekNow.Application/Modules/Catalog/Models/ProductAuditDto.cs](../../backend/src/HawalekNow.Application/Modules/Catalog/Models/ProductAuditDto.cs) | DTO أومدخل مستقل |
| [backend/src/HawalekNow.Application/Modules/Favorites/Contracts/FavoriteTargetCount.cs](../../backend/src/HawalekNow.Application/Modules/Favorites/Contracts/FavoriteTargetCount.cs) | عقد صريح بين الوحدات |
| [backend/src/HawalekNow.Application/Modules/Favorites/Contracts/IFavoriteCounts.cs](../../backend/src/HawalekNow.Application/Modules/Favorites/Contracts/IFavoriteCounts.cs) | عقد صريح بين الوحدات |
| [backend/src/HawalekNow.Application/Modules/Identity/Abstractions/IAdminOperations.cs](../../backend/src/HawalekNow.Application/Modules/Identity/Abstractions/IAdminOperations.cs) | واجهة خدمة الوحدة |
| [backend/src/HawalekNow.Application/Modules/Identity/Features/Operations/GetAdminOperations/GetAdminOperationsHandler.cs](../../backend/src/HawalekNow.Application/Modules/Identity/Features/Operations/GetAdminOperations/GetAdminOperationsHandler.cs) | Use case: طلب/معالج/validator منفصل |
| [backend/src/HawalekNow.Application/Modules/Identity/Features/Operations/GetAdminOperations/GetAdminOperationsQuery.cs](../../backend/src/HawalekNow.Application/Modules/Identity/Features/Operations/GetAdminOperations/GetAdminOperationsQuery.cs) | Use case: طلب/معالج/validator منفصل |
| [backend/src/HawalekNow.Application/Modules/Identity/Features/Operations/GetAdminOperations/GetAdminOperationsValidator.cs](../../backend/src/HawalekNow.Application/Modules/Identity/Features/Operations/GetAdminOperations/GetAdminOperationsValidator.cs) | Use case: طلب/معالج/validator منفصل |
| [backend/src/HawalekNow.Application/Modules/Identity/Features/Operations/GetOutboxOperations/GetOutboxOperationsHandler.cs](../../backend/src/HawalekNow.Application/Modules/Identity/Features/Operations/GetOutboxOperations/GetOutboxOperationsHandler.cs) | Use case: طلب/معالج/validator منفصل |
| [backend/src/HawalekNow.Application/Modules/Identity/Features/Operations/GetOutboxOperations/GetOutboxOperationsQuery.cs](../../backend/src/HawalekNow.Application/Modules/Identity/Features/Operations/GetOutboxOperations/GetOutboxOperationsQuery.cs) | Use case: طلب/معالج/validator منفصل |
| [backend/src/HawalekNow.Application/Modules/Identity/Features/Operations/GetOutboxOperations/GetOutboxOperationsValidator.cs](../../backend/src/HawalekNow.Application/Modules/Identity/Features/Operations/GetOutboxOperations/GetOutboxOperationsValidator.cs) | Use case: طلب/معالج/validator منفصل |
| [backend/src/HawalekNow.Application/Modules/Identity/Features/Operations/RetryOutbox/RetryOutboxCommand.cs](../../backend/src/HawalekNow.Application/Modules/Identity/Features/Operations/RetryOutbox/RetryOutboxCommand.cs) | Use case: طلب/معالج/validator منفصل |
| [backend/src/HawalekNow.Application/Modules/Identity/Features/Operations/RetryOutbox/RetryOutboxHandler.cs](../../backend/src/HawalekNow.Application/Modules/Identity/Features/Operations/RetryOutbox/RetryOutboxHandler.cs) | Use case: طلب/معالج/validator منفصل |
| [backend/src/HawalekNow.Application/Modules/Identity/Features/Operations/RetryOutbox/RetryOutboxValidator.cs](../../backend/src/HawalekNow.Application/Modules/Identity/Features/Operations/RetryOutbox/RetryOutboxValidator.cs) | Use case: طلب/معالج/validator منفصل |
| [backend/src/HawalekNow.Application/Modules/Identity/Models/AccountOperationalCount.cs](../../backend/src/HawalekNow.Application/Modules/Identity/Models/AccountOperationalCount.cs) | DTO أومدخل مستقل |
| [backend/src/HawalekNow.Application/Modules/Identity/Models/AdminOperationsDto.cs](../../backend/src/HawalekNow.Application/Modules/Identity/Models/AdminOperationsDto.cs) | DTO أومدخل مستقل |
| [backend/src/HawalekNow.Application/Modules/Identity/Models/OutboxRetryWrite.cs](../../backend/src/HawalekNow.Application/Modules/Identity/Models/OutboxRetryWrite.cs) | DTO أومدخل مستقل |
| [backend/src/HawalekNow.Application/Modules/Merchants/Models/MerchantAuditDto.cs](../../backend/src/HawalekNow.Application/Modules/Merchants/Models/MerchantAuditDto.cs) | DTO أومدخل مستقل |
| [backend/src/HawalekNow.Application/Modules/Reports/Contracts/IReportOperations.cs](../../backend/src/HawalekNow.Application/Modules/Reports/Contracts/IReportOperations.cs) | عقد صريح بين الوحدات |
| [backend/src/HawalekNow.Application/Modules/Reports/Features/Review/ReportValidated/ReportValidatedHandler.cs](../../backend/src/HawalekNow.Application/Modules/Reports/Features/Review/ReportValidated/ReportValidatedHandler.cs) | Use case: طلب/معالج/validator منفصل |
| [backend/src/HawalekNow.Application/Shared/Auditing/AuditContext.cs](../../backend/src/HawalekNow.Application/Shared/Auditing/AuditContext.cs) | توثيق أوحالة مرحلة أوبوابة تحقق |
| [backend/src/HawalekNow.Application/Shared/Diagnostics/OutboxLog.cs](../../backend/src/HawalekNow.Application/Shared/Diagnostics/OutboxLog.cs) | توثيق أوحالة مرحلة أوبوابة تحقق |
| [backend/src/HawalekNow.Application/Shared/Messaging/IOutboxHandler.cs](../../backend/src/HawalekNow.Application/Shared/Messaging/IOutboxHandler.cs) | توثيق أوحالة مرحلة أوبوابة تحقق |
| [backend/src/HawalekNow.Application/Shared/Messaging/IOutboxRecovery.cs](../../backend/src/HawalekNow.Application/Shared/Messaging/IOutboxRecovery.cs) | توثيق أوحالة مرحلة أوبوابة تحقق |
| [backend/src/HawalekNow.Application/Shared/Operations/IJobOperations.cs](../../backend/src/HawalekNow.Application/Shared/Operations/IJobOperations.cs) | توثيق أوحالة مرحلة أوبوابة تحقق |
| [backend/src/HawalekNow.Application/Shared/Operations/IOutboxOperations.cs](../../backend/src/HawalekNow.Application/Shared/Operations/IOutboxOperations.cs) | توثيق أوحالة مرحلة أوبوابة تحقق |
| [backend/src/HawalekNow.Application/Shared/Operations/Models/JobOperationalCounts.cs](../../backend/src/HawalekNow.Application/Shared/Operations/Models/JobOperationalCounts.cs) | DTO أومدخل مستقل |
| [backend/src/HawalekNow.Application/Shared/Operations/Models/OutboxOperationalDto.cs](../../backend/src/HawalekNow.Application/Shared/Operations/Models/OutboxOperationalDto.cs) | DTO أومدخل مستقل |
| [backend/src/HawalekNow.Application/Shared/Operations/Models/OutboxOperationalPage.cs](../../backend/src/HawalekNow.Application/Shared/Operations/Models/OutboxOperationalPage.cs) | DTO أومدخل مستقل |
| [backend/src/HawalekNow.Application/Shared/Operations/Validation/OperationalInput.cs](../../backend/src/HawalekNow.Application/Shared/Operations/Validation/OperationalInput.cs) | قواعد إدخال قابلة لإعادة الاستخدام |
| [backend/src/HawalekNow.Domain/Modules/Analytics/AnalyticsDeduplication.cs](../../backend/src/HawalekNow.Domain/Modules/Analytics/AnalyticsDeduplication.cs) | توثيق أوحالة مرحلة أوبوابة تحقق |
| [backend/src/HawalekNow.Domain/Modules/Analytics/AnalyticsEvent.cs](../../backend/src/HawalekNow.Domain/Modules/Analytics/AnalyticsEvent.cs) | توثيق أوحالة مرحلة أوبوابة تحقق |
| [backend/src/HawalekNow.Domain/Modules/Analytics/AnalyticsEventKind.cs](../../backend/src/HawalekNow.Domain/Modules/Analytics/AnalyticsEventKind.cs) | توثيق أوحالة مرحلة أوبوابة تحقق |
| [backend/src/HawalekNow.Domain/Modules/Analytics/AnalyticsTargetKind.cs](../../backend/src/HawalekNow.Domain/Modules/Analytics/AnalyticsTargetKind.cs) | توثيق أوحالة مرحلة أوبوابة تحقق |
| [backend/src/HawalekNow.Domain/Modules/Analytics/README.md](../../backend/src/HawalekNow.Domain/Modules/Analytics/README.md) | توثيق أوحالة مرحلة أوبوابة تحقق |
| [backend/src/HawalekNow.Domain/Modules/Reports/Report.cs](../../backend/src/HawalekNow.Domain/Modules/Reports/Report.cs) | توثيق أوحالة مرحلة أوبوابة تحقق |
| [backend/src/HawalekNow.Domain/Modules/Reports/ReportValidated.cs](../../backend/src/HawalekNow.Domain/Modules/Reports/ReportValidated.cs) | توثيق أوحالة مرحلة أوبوابة تحقق |
| [backend/src/HawalekNow.Domain/Shared/Auditing/AuditEntry.cs](../../backend/src/HawalekNow.Domain/Shared/Auditing/AuditEntry.cs) | توثيق أوحالة مرحلة أوبوابة تحقق |
| [backend/src/HawalekNow.Infrastructure/Modules/Analytics/AnalyticsActorKey.cs](../../backend/src/HawalekNow.Infrastructure/Modules/Analytics/AnalyticsActorKey.cs) | تنفيذ الوحدة أوالبنية التقنية |
| [backend/src/HawalekNow.Infrastructure/Modules/Analytics/AnalyticsCapture.cs](../../backend/src/HawalekNow.Infrastructure/Modules/Analytics/AnalyticsCapture.cs) | تنفيذ الوحدة أوالبنية التقنية |
| [backend/src/HawalekNow.Infrastructure/Modules/Analytics/AnalyticsEventConfiguration.cs](../../backend/src/HawalekNow.Infrastructure/Modules/Analytics/AnalyticsEventConfiguration.cs) | تنفيذ الوحدة أوالبنية التقنية |
| [backend/src/HawalekNow.Infrastructure/Modules/Analytics/AnalyticsRegistration.cs](../../backend/src/HawalekNow.Infrastructure/Modules/Analytics/AnalyticsRegistration.cs) | تنفيذ الوحدة أوالبنية التقنية |
| [backend/src/HawalekNow.Infrastructure/Modules/Analytics/MerchantAnalytics.cs](../../backend/src/HawalekNow.Infrastructure/Modules/Analytics/MerchantAnalytics.cs) | تنفيذ الوحدة أوالبنية التقنية |
| [backend/src/HawalekNow.Infrastructure/Modules/Analytics/README.md](../../backend/src/HawalekNow.Infrastructure/Modules/Analytics/README.md) | تنفيذ الوحدة أوالبنية التقنية |
| [backend/src/HawalekNow.Infrastructure/Modules/Catalog/CatalogAnalyticsSource.cs](../../backend/src/HawalekNow.Infrastructure/Modules/Catalog/CatalogAnalyticsSource.cs) | تنفيذ الوحدة أوالبنية التقنية |
| [backend/src/HawalekNow.Infrastructure/Modules/Catalog/CatalogAuditChanges.cs](../../backend/src/HawalekNow.Infrastructure/Modules/Catalog/CatalogAuditChanges.cs) | تنفيذ الوحدة أوالبنية التقنية |
| [backend/src/HawalekNow.Infrastructure/Modules/Catalog/CatalogRegistration.cs](../../backend/src/HawalekNow.Infrastructure/Modules/Catalog/CatalogRegistration.cs) | تنفيذ الوحدة أوالبنية التقنية |
| [backend/src/HawalekNow.Infrastructure/Modules/Catalog/ProductAdministration.cs](../../backend/src/HawalekNow.Infrastructure/Modules/Catalog/ProductAdministration.cs) | تنفيذ الوحدة أوالبنية التقنية |
| [backend/src/HawalekNow.Infrastructure/Modules/Favorites/FavoriteCounts.cs](../../backend/src/HawalekNow.Infrastructure/Modules/Favorites/FavoriteCounts.cs) | تنفيذ الوحدة أوالبنية التقنية |
| [backend/src/HawalekNow.Infrastructure/Modules/Favorites/FavoriteRegistration.cs](../../backend/src/HawalekNow.Infrastructure/Modules/Favorites/FavoriteRegistration.cs) | تنفيذ الوحدة أوالبنية التقنية |
| [backend/src/HawalekNow.Infrastructure/Modules/Favorites/FavoriteService.cs](../../backend/src/HawalekNow.Infrastructure/Modules/Favorites/FavoriteService.cs) | تنفيذ الوحدة أوالبنية التقنية |
| [backend/src/HawalekNow.Infrastructure/Modules/Identity/AccountAuditChanges.cs](../../backend/src/HawalekNow.Infrastructure/Modules/Identity/AccountAuditChanges.cs) | تنفيذ الوحدة أوالبنية التقنية |
| [backend/src/HawalekNow.Infrastructure/Modules/Identity/AdminOperations.cs](../../backend/src/HawalekNow.Infrastructure/Modules/Identity/AdminOperations.cs) | تنفيذ الوحدة أوالبنية التقنية |
| [backend/src/HawalekNow.Infrastructure/Modules/Identity/EmailOtpHandler.cs](../../backend/src/HawalekNow.Infrastructure/Modules/Identity/EmailOtpHandler.cs) | تنفيذ الوحدة أوالبنية التقنية |
| [backend/src/HawalekNow.Infrastructure/Modules/Identity/IdentityPersistenceRegistration.cs](../../backend/src/HawalekNow.Infrastructure/Modules/Identity/IdentityPersistenceRegistration.cs) | تنفيذ الوحدة أوالبنية التقنية |
| [backend/src/HawalekNow.Infrastructure/Modules/Locations/LocationAuditChanges.cs](../../backend/src/HawalekNow.Infrastructure/Modules/Locations/LocationAuditChanges.cs) | تنفيذ الوحدة أوالبنية التقنية |
| [backend/src/HawalekNow.Infrastructure/Modules/Locations/LocationRegistration.cs](../../backend/src/HawalekNow.Infrastructure/Modules/Locations/LocationRegistration.cs) | تنفيذ الوحدة أوالبنية التقنية |
| [backend/src/HawalekNow.Infrastructure/Modules/Merchants/MerchantAccounts.cs](../../backend/src/HawalekNow.Infrastructure/Modules/Merchants/MerchantAccounts.cs) | تنفيذ الوحدة أوالبنية التقنية |
| [backend/src/HawalekNow.Infrastructure/Modules/Merchants/MerchantAuditChanges.cs](../../backend/src/HawalekNow.Infrastructure/Modules/Merchants/MerchantAuditChanges.cs) | تنفيذ الوحدة أوالبنية التقنية |
| [backend/src/HawalekNow.Infrastructure/Modules/Merchants/MerchantAuditDetails.cs](../../backend/src/HawalekNow.Infrastructure/Modules/Merchants/MerchantAuditDetails.cs) | تنفيذ الوحدة أوالبنية التقنية |
| [backend/src/HawalekNow.Infrastructure/Modules/Merchants/MerchantReviewService.cs](../../backend/src/HawalekNow.Infrastructure/Modules/Merchants/MerchantReviewService.cs) | تنفيذ الوحدة أوالبنية التقنية |
| [backend/src/HawalekNow.Infrastructure/Modules/Merchants/StoreAdministration.cs](../../backend/src/HawalekNow.Infrastructure/Modules/Merchants/StoreAdministration.cs) | تنفيذ الوحدة أوالبنية التقنية |
| [backend/src/HawalekNow.Infrastructure/Modules/Notifications/NotificationRegistration.cs](../../backend/src/HawalekNow.Infrastructure/Modules/Notifications/NotificationRegistration.cs) | تنفيذ الوحدة أوالبنية التقنية |
| [backend/src/HawalekNow.Infrastructure/Modules/Notifications/ValidatedReportHandler.cs](../../backend/src/HawalekNow.Infrastructure/Modules/Notifications/ValidatedReportHandler.cs) | تنفيذ الوحدة أوالبنية التقنية |
| [backend/src/HawalekNow.Infrastructure/Modules/Notifications/ValidatedReportNotifications.cs](../../backend/src/HawalekNow.Infrastructure/Modules/Notifications/ValidatedReportNotifications.cs) | تنفيذ الوحدة أوالبنية التقنية |
| [backend/src/HawalekNow.Infrastructure/Modules/Reports/ReportAuditChanges.cs](../../backend/src/HawalekNow.Infrastructure/Modules/Reports/ReportAuditChanges.cs) | تنفيذ الوحدة أوالبنية التقنية |
| [backend/src/HawalekNow.Infrastructure/Modules/Reports/ReportConfiguration.cs](../../backend/src/HawalekNow.Infrastructure/Modules/Reports/ReportConfiguration.cs) | تنفيذ الوحدة أوالبنية التقنية |
| [backend/src/HawalekNow.Infrastructure/Modules/Reports/ReportOperations.cs](../../backend/src/HawalekNow.Infrastructure/Modules/Reports/ReportOperations.cs) | تنفيذ الوحدة أوالبنية التقنية |
| [backend/src/HawalekNow.Infrastructure/Modules/Reports/ReportRegistration.cs](../../backend/src/HawalekNow.Infrastructure/Modules/Reports/ReportRegistration.cs) | تنفيذ الوحدة أوالبنية التقنية |
| [backend/src/HawalekNow.Infrastructure/Modules/Reports/ReportReviewService.cs](../../backend/src/HawalekNow.Infrastructure/Modules/Reports/ReportReviewService.cs) | تنفيذ الوحدة أوالبنية التقنية |
| [backend/src/HawalekNow.Infrastructure/Modules/Search/SearchAuditChanges.cs](../../backend/src/HawalekNow.Infrastructure/Modules/Search/SearchAuditChanges.cs) | تنفيذ الوحدة أوالبنية التقنية |
| [backend/src/HawalekNow.Infrastructure/Modules/Search/SearchRefreshHandler.cs](../../backend/src/HawalekNow.Infrastructure/Modules/Search/SearchRefreshHandler.cs) | تنفيذ الوحدة أوالبنية التقنية |
| [backend/src/HawalekNow.Infrastructure/Modules/Search/SynonymAdministration.cs](../../backend/src/HawalekNow.Infrastructure/Modules/Search/SynonymAdministration.cs) | تنفيذ الوحدة أوالبنية التقنية |
| [backend/src/HawalekNow.Infrastructure/Shared/Auditing/AuditChange.cs](../../backend/src/HawalekNow.Infrastructure/Shared/Auditing/AuditChange.cs) | تنفيذ الوحدة أوالبنية التقنية |
| [backend/src/HawalekNow.Infrastructure/Shared/Auditing/AuditInterceptor.cs](../../backend/src/HawalekNow.Infrastructure/Shared/Auditing/AuditInterceptor.cs) | تنفيذ الوحدة أوالبنية التقنية |
| [backend/src/HawalekNow.Infrastructure/Shared/Auditing/AuditService.cs](../../backend/src/HawalekNow.Infrastructure/Shared/Auditing/AuditService.cs) | تنفيذ الوحدة أوالبنية التقنية |
| [backend/src/HawalekNow.Infrastructure/Shared/Auditing/AuditSnapshots.cs](../../backend/src/HawalekNow.Infrastructure/Shared/Auditing/AuditSnapshots.cs) | تنفيذ الوحدة أوالبنية التقنية |
| [backend/src/HawalekNow.Infrastructure/Shared/Auditing/IAuditChangeSource.cs](../../backend/src/HawalekNow.Infrastructure/Shared/Auditing/IAuditChangeSource.cs) | تنفيذ الوحدة أوالبنية التقنية |
| [backend/src/HawalekNow.Infrastructure/Shared/Messaging/BackgroundRegistration.cs](../../backend/src/HawalekNow.Infrastructure/Shared/Messaging/BackgroundRegistration.cs) | تنفيذ الوحدة أوالبنية التقنية |
| [backend/src/HawalekNow.Infrastructure/Shared/Messaging/ChangeOutboxInterceptor.cs](../../backend/src/HawalekNow.Infrastructure/Shared/Messaging/ChangeOutboxInterceptor.cs) | تنفيذ الوحدة أوالبنية التقنية |
| [backend/src/HawalekNow.Infrastructure/Shared/Messaging/OutboxHandlerRegistration.cs](../../backend/src/HawalekNow.Infrastructure/Shared/Messaging/OutboxHandlerRegistration.cs) | تنفيذ الوحدة أوالبنية التقنية |
| [backend/src/HawalekNow.Infrastructure/Shared/Messaging/OutboxMessage.cs](../../backend/src/HawalekNow.Infrastructure/Shared/Messaging/OutboxMessage.cs) | تنفيذ الوحدة أوالبنية التقنية |
| [backend/src/HawalekNow.Infrastructure/Shared/Messaging/OutboxPump.cs](../../backend/src/HawalekNow.Infrastructure/Shared/Messaging/OutboxPump.cs) | تنفيذ الوحدة أوالبنية التقنية |
| [backend/src/HawalekNow.Infrastructure/Shared/Messaging/OutboxRecovery.cs](../../backend/src/HawalekNow.Infrastructure/Shared/Messaging/OutboxRecovery.cs) | تنفيذ الوحدة أوالبنية التقنية |
| [backend/src/HawalekNow.Infrastructure/Shared/Messaging/OutboxWriter.cs](../../backend/src/HawalekNow.Infrastructure/Shared/Messaging/OutboxWriter.cs) | تنفيذ الوحدة أوالبنية التقنية |
| [backend/src/HawalekNow.Infrastructure/Shared/Operations/JobOperations.cs](../../backend/src/HawalekNow.Infrastructure/Shared/Operations/JobOperations.cs) | تنفيذ الوحدة أوالبنية التقنية |
| [backend/src/HawalekNow.Infrastructure/Shared/Operations/OutboxAuditChanges.cs](../../backend/src/HawalekNow.Infrastructure/Shared/Operations/OutboxAuditChanges.cs) | تنفيذ الوحدة أوالبنية التقنية |
| [backend/src/HawalekNow.Infrastructure/Shared/Operations/OutboxOperations.cs](../../backend/src/HawalekNow.Infrastructure/Shared/Operations/OutboxOperations.cs) | تنفيذ الوحدة أوالبنية التقنية |
| [backend/src/HawalekNow.Infrastructure/Shared/Persistence/Migrations/20261213135907_P08OutboxRecoveryBudget.cs](../../backend/src/HawalekNow.Infrastructure/Shared/Persistence/Migrations/20261213135907_P08OutboxRecoveryBudget.cs) | Migration مولدة أوmodel snapshot |
| [backend/src/HawalekNow.Infrastructure/Shared/Persistence/Migrations/20261213135907_P08OutboxRecoveryBudget.Designer.cs](../../backend/src/HawalekNow.Infrastructure/Shared/Persistence/Migrations/20261213135907_P08OutboxRecoveryBudget.Designer.cs) | Migration مولدة أوmodel snapshot |
| [backend/src/HawalekNow.Infrastructure/Shared/Persistence/Migrations/20261213141218_P08ApprovedAuditValues.cs](../../backend/src/HawalekNow.Infrastructure/Shared/Persistence/Migrations/20261213141218_P08ApprovedAuditValues.cs) | Migration مولدة أوmodel snapshot |
| [backend/src/HawalekNow.Infrastructure/Shared/Persistence/Migrations/20261213141218_P08ApprovedAuditValues.Designer.cs](../../backend/src/HawalekNow.Infrastructure/Shared/Persistence/Migrations/20261213141218_P08ApprovedAuditValues.Designer.cs) | Migration مولدة أوmodel snapshot |
| [backend/src/HawalekNow.Infrastructure/Shared/Persistence/Migrations/20261213143633_P08AnalyticsCapture.cs](../../backend/src/HawalekNow.Infrastructure/Shared/Persistence/Migrations/20261213143633_P08AnalyticsCapture.cs) | Migration مولدة أوmodel snapshot |
| [backend/src/HawalekNow.Infrastructure/Shared/Persistence/Migrations/20261213143633_P08AnalyticsCapture.Designer.cs](../../backend/src/HawalekNow.Infrastructure/Shared/Persistence/Migrations/20261213143633_P08AnalyticsCapture.Designer.cs) | Migration مولدة أوmodel snapshot |
| [backend/src/HawalekNow.Infrastructure/Shared/Persistence/Migrations/20261214080023_P08CountedWindowIndex.cs](../../backend/src/HawalekNow.Infrastructure/Shared/Persistence/Migrations/20261214080023_P08CountedWindowIndex.cs) | Migration مولدة أوmodel snapshot |
| [backend/src/HawalekNow.Infrastructure/Shared/Persistence/Migrations/20261214080023_P08CountedWindowIndex.Designer.cs](../../backend/src/HawalekNow.Infrastructure/Shared/Persistence/Migrations/20261214080023_P08CountedWindowIndex.Designer.cs) | Migration مولدة أوmodel snapshot |
| [backend/src/HawalekNow.Infrastructure/Shared/Persistence/Migrations/20261214094249_P08OutboxCorrelation.cs](../../backend/src/HawalekNow.Infrastructure/Shared/Persistence/Migrations/20261214094249_P08OutboxCorrelation.cs) | Migration مولدة أوmodel snapshot |
| [backend/src/HawalekNow.Infrastructure/Shared/Persistence/Migrations/20261214094249_P08OutboxCorrelation.Designer.cs](../../backend/src/HawalekNow.Infrastructure/Shared/Persistence/Migrations/20261214094249_P08OutboxCorrelation.Designer.cs) | Migration مولدة أوmodel snapshot |
| [backend/src/HawalekNow.Infrastructure/Shared/Persistence/Migrations/HawalekDbContextModelSnapshot.cs](../../backend/src/HawalekNow.Infrastructure/Shared/Persistence/Migrations/HawalekDbContextModelSnapshot.cs) | Migration مولدة أوmodel snapshot |
| [backend/src/HawalekNow.Infrastructure/Shared/Persistence/PersistenceRegistration.cs](../../backend/src/HawalekNow.Infrastructure/Shared/Persistence/PersistenceRegistration.cs) | تنفيذ الوحدة أوالبنية التقنية |
| [backend/tests/IntegrationTests/AdminOperationsTests.cs](../../backend/tests/IntegrationTests/AdminOperationsTests.cs) | اختبار سلوك أوعقد متأثر |
| [backend/tests/IntegrationTests/AnalyticsCaptureTests.cs](../../backend/tests/IntegrationTests/AnalyticsCaptureTests.cs) | اختبار سلوك أوعقد متأثر |
| [backend/tests/IntegrationTests/AnalyticsDeduplicationTests.cs](../../backend/tests/IntegrationTests/AnalyticsDeduplicationTests.cs) | اختبار سلوك أوعقد متأثر |
| [backend/tests/IntegrationTests/ApiFoundationTests.cs](../../backend/tests/IntegrationTests/ApiFoundationTests.cs) | اختبار سلوك أوعقد متأثر |
| [backend/tests/IntegrationTests/AuditInterceptorTests.cs](../../backend/tests/IntegrationTests/AuditInterceptorTests.cs) | اختبار سلوك أوعقد متأثر |
| [backend/tests/IntegrationTests/Fixtures/Analytics/AnalyticsTestData.cs](../../backend/tests/IntegrationTests/Fixtures/Analytics/AnalyticsTestData.cs) | دعم اختبار مستقل |
| [backend/tests/IntegrationTests/Fixtures/Analytics/MerchantAnalyticsTestData.cs](../../backend/tests/IntegrationTests/Fixtures/Analytics/MerchantAnalyticsTestData.cs) | دعم اختبار مستقل |
| [backend/tests/IntegrationTests/Fixtures/Analytics/RejectFavoriteCommit.cs](../../backend/tests/IntegrationTests/Fixtures/Analytics/RejectFavoriteCommit.cs) | دعم اختبار مستقل |
| [backend/tests/IntegrationTests/Fixtures/Auditing/AuditTestData.cs](../../backend/tests/IntegrationTests/Fixtures/Auditing/AuditTestData.cs) | دعم اختبار مستقل |
| [backend/tests/IntegrationTests/Fixtures/FoundationAnalyticsPorts/FoundationAnalyticsPorts.cs](../../backend/tests/IntegrationTests/Fixtures/FoundationAnalyticsPorts/FoundationAnalyticsPorts.cs) | دعم اختبار مستقل |
| [backend/tests/IntegrationTests/Fixtures/FoundationAnalyticsPorts/UnusedAnalytics.cs](../../backend/tests/IntegrationTests/Fixtures/FoundationAnalyticsPorts/UnusedAnalytics.cs) | دعم اختبار مستقل |
| [backend/tests/IntegrationTests/Fixtures/FoundationIdentityPorts/FoundationIdentityPorts.cs](../../backend/tests/IntegrationTests/Fixtures/FoundationIdentityPorts/FoundationIdentityPorts.cs) | دعم اختبار مستقل |
| [backend/tests/IntegrationTests/Fixtures/FoundationIdentityPorts/UnusedAdminOperations.cs](../../backend/tests/IntegrationTests/Fixtures/FoundationIdentityPorts/UnusedAdminOperations.cs) | دعم اختبار مستقل |
| [backend/tests/IntegrationTests/Fixtures/Operations/AdminOperationsTestData.cs](../../backend/tests/IntegrationTests/Fixtures/Operations/AdminOperationsTestData.cs) | دعم اختبار مستقل |
| [backend/tests/IntegrationTests/Fixtures/Operations/RejectRecoveryCommit.cs](../../backend/tests/IntegrationTests/Fixtures/Operations/RejectRecoveryCommit.cs) | دعم اختبار مستقل |
| [backend/tests/IntegrationTests/Fixtures/Outbox/RecoverableOutboxHandler.cs](../../backend/tests/IntegrationTests/Fixtures/Outbox/RecoverableOutboxHandler.cs) | دعم اختبار مستقل |
| [backend/tests/IntegrationTests/Fixtures/Tracing/CanceledOutboxHandler.cs](../../backend/tests/IntegrationTests/Fixtures/Tracing/CanceledOutboxHandler.cs) | دعم اختبار مستقل |
| [backend/tests/IntegrationTests/Fixtures/Tracing/FailOnceNotificationTransport.cs](../../backend/tests/IntegrationTests/Fixtures/Tracing/FailOnceNotificationTransport.cs) | دعم اختبار مستقل |
| [backend/tests/IntegrationTests/Fixtures/Tracing/LeaseStealingOutboxHandler.cs](../../backend/tests/IntegrationTests/Fixtures/Tracing/LeaseStealingOutboxHandler.cs) | دعم اختبار مستقل |
| [backend/tests/IntegrationTests/Fixtures/Tracing/TraceAttempts.cs](../../backend/tests/IntegrationTests/Fixtures/Tracing/TraceAttempts.cs) | دعم اختبار مستقل |
| [backend/tests/IntegrationTests/Fixtures/Tracing/TraceTestData.cs](../../backend/tests/IntegrationTests/Fixtures/Tracing/TraceTestData.cs) | دعم اختبار مستقل |
| [backend/tests/IntegrationTests/MerchantAnalyticsTests.cs](../../backend/tests/IntegrationTests/MerchantAnalyticsTests.cs) | اختبار سلوك أوعقد متأثر |
| [backend/tests/IntegrationTests/OtpOutboxTests.cs](../../backend/tests/IntegrationTests/OtpOutboxTests.cs) | اختبار سلوك أوعقد متأثر |
| [backend/tests/IntegrationTests/OutboxAtomicityTests.cs](../../backend/tests/IntegrationTests/OutboxAtomicityTests.cs) | اختبار سلوك أوعقد متأثر |
| [backend/tests/IntegrationTests/OutboxLoggingTests.cs](../../backend/tests/IntegrationTests/OutboxLoggingTests.cs) | اختبار سلوك أوعقد متأثر |
| [backend/tests/IntegrationTests/OutboxRecoveryTests.cs](../../backend/tests/IntegrationTests/OutboxRecoveryTests.cs) | اختبار سلوك أوعقد متأثر |
| [backend/tests/IntegrationTests/OutboxTraceTests.cs](../../backend/tests/IntegrationTests/OutboxTraceTests.cs) | اختبار سلوك أوعقد متأثر |
| [backend/tests/IntegrationTests/P08ApiDescriptionTests.cs](../../backend/tests/IntegrationTests/P08ApiDescriptionTests.cs) | اختبار سلوك أوعقد متأثر |
| [backend/tests/UnitTests/AnalyticsInputTests.cs](../../backend/tests/UnitTests/AnalyticsInputTests.cs) | اختبار سلوك أوعقد متأثر |
| [backend/tests/UnitTests/AnalyticsWindowTests.cs](../../backend/tests/UnitTests/AnalyticsWindowTests.cs) | اختبار سلوك أوعقد متأثر |
| [backend/tests/UnitTests/AuditRedactionTests.cs](../../backend/tests/UnitTests/AuditRedactionTests.cs) | اختبار سلوك أوعقد متأثر |
| [backend/tests/UnitTests/Fixtures/Outbox/UnexpectedConstructionHandler.cs](../../backend/tests/UnitTests/Fixtures/Outbox/UnexpectedConstructionHandler.cs) | دعم اختبار مستقل |
| [backend/tests/UnitTests/Fixtures/Reports/RecordingValidatedReports.cs](../../backend/tests/UnitTests/Fixtures/Reports/RecordingValidatedReports.cs) | دعم اختبار مستقل |
| [backend/tests/UnitTests/OutboxRegistrationTests.cs](../../backend/tests/UnitTests/OutboxRegistrationTests.cs) | اختبار سلوك أوعقد متأثر |
| [backend/tests/UnitTests/ReportDomainEventTests.cs](../../backend/tests/UnitTests/ReportDomainEventTests.cs) | اختبار سلوك أوعقد متأثر |
| [docs/CURRENT_STATE.md](../../docs/CURRENT_STATE.md) | توثيق أوحالة مرحلة أوبوابة تحقق |
| [docs/DECISIONS.md](../../docs/DECISIONS.md) | توثيق أوحالة مرحلة أوبوابة تحقق |
| [docs/GIT_WORKFLOW.md](../../docs/GIT_WORKFLOW.md) | توثيق أوحالة مرحلة أوبوابة تحقق |
| [docs/SCOPE.md](../../docs/SCOPE.md) | توثيق أوحالة مرحلة أوبوابة تحقق |
| [planning/initialize-p05-gate-fixture.ps1](../../planning/initialize-p05-gate-fixture.ps1) | توثيق أوحالة مرحلة أوبوابة تحقق |
| [planning/phase-08/ATTEMPTS.md](../../planning/phase-08/ATTEMPTS.md) | توثيق أوحالة مرحلة أوبوابة تحقق |
| [planning/phase-08/attempts/S05-before-privacy-ci.json](../../planning/phase-08/attempts/S05-before-privacy-ci.json) | دليل منسوب لمصدره أومحاولة مستقلة |
| [planning/phase-08/attempts/S07-before-foundation-ci.json](../../planning/phase-08/attempts/S07-before-foundation-ci.json) | دليل منسوب لمصدره أومحاولة مستقلة |
| [planning/phase-08/attempts/S07-foundation-regression.json](../../planning/phase-08/attempts/S07-foundation-regression.json) | دليل منسوب لمصدره أومحاولة مستقلة |
| [planning/phase-08/attempts/S08-before-lazy-handlers-ci.json](../../planning/phase-08/attempts/S08-before-lazy-handlers-ci.json) | دليل منسوب لمصدره أومحاولة مستقلة |
| [planning/phase-08/attempts/S09-local-regressions.json](../../planning/phase-08/attempts/S09-local-regressions.json) | دليل منسوب لمصدره أومحاولة مستقلة |
| [planning/phase-08/ci-filter.txt](../../planning/phase-08/ci-filter.txt) | توثيق أوحالة مرحلة أوبوابة تحقق |
| [planning/phase-08/DELIVERY_REPORT.md](../../planning/phase-08/DELIVERY_REPORT.md) | توثيق أوحالة مرحلة أوبوابة تحقق |
| [planning/phase-08/DESIGN.md](../../planning/phase-08/DESIGN.md) | توثيق أوحالة مرحلة أوبوابة تحقق |
| [planning/phase-08/evidence/local-docker-unavailable.json](../../planning/phase-08/evidence/local-docker-unavailable.json) | دليل منسوب لمصدره أومحاولة مستقلة |
| [planning/phase-08/evidence/S01-ci.json](../../planning/phase-08/evidence/S01-ci.json) | دليل منسوب لمصدره أومحاولة مستقلة |
| [planning/phase-08/evidence/S02-ci.json](../../planning/phase-08/evidence/S02-ci.json) | دليل منسوب لمصدره أومحاولة مستقلة |
| [planning/phase-08/evidence/S03-ci.json](../../planning/phase-08/evidence/S03-ci.json) | دليل منسوب لمصدره أومحاولة مستقلة |
| [planning/phase-08/evidence/S04-ci.json](../../planning/phase-08/evidence/S04-ci.json) | دليل منسوب لمصدره أومحاولة مستقلة |
| [planning/phase-08/evidence/S05-ci.json](../../planning/phase-08/evidence/S05-ci.json) | دليل منسوب لمصدره أومحاولة مستقلة |
| [planning/phase-08/evidence/S06-ci.json](../../planning/phase-08/evidence/S06-ci.json) | دليل منسوب لمصدره أومحاولة مستقلة |
| [planning/phase-08/evidence/S07-ci.json](../../planning/phase-08/evidence/S07-ci.json) | دليل منسوب لمصدره أومحاولة مستقلة |
| [planning/phase-08/evidence/S08-ci.json](../../planning/phase-08/evidence/S08-ci.json) | دليل منسوب لمصدره أومحاولة مستقلة |
| [planning/phase-08/evidence/S09-ci.json](../../planning/phase-08/evidence/S09-ci.json) | دليل منسوب لمصدره أومحاولة مستقلة |
| [planning/phase-08/evidence/source-docker-job.json](../../planning/phase-08/evidence/source-docker-job.json) | دليل منسوب لمصدره أومحاولة مستقلة |
| [planning/phase-08/evidence/source-full-ci.json](../../planning/phase-08/evidence/source-full-ci.json) | دليل منسوب لمصدره أومحاولة مستقلة |
| [planning/phase-08/evidence/source-pr.json](../../planning/phase-08/evidence/source-pr.json) | دليل منسوب لمصدره أومحاولة مستقلة |
| [planning/phase-08/evidence/source-preservation.json](../../planning/phase-08/evidence/source-preservation.json) | دليل منسوب لمصدره أومحاولة مستقلة |
| [planning/phase-08/FILES.md](../../planning/phase-08/FILES.md) | توثيق أوحالة مرحلة أوبوابة تحقق |
| [planning/phase-08/handoffs/S01-to-S02.md](../../planning/phase-08/handoffs/S01-to-S02.md) | تسليم داخلي أوP09 Draft |
| [planning/phase-08/handoffs/S02-to-S03.md](../../planning/phase-08/handoffs/S02-to-S03.md) | تسليم داخلي أوP09 Draft |
| [planning/phase-08/handoffs/S03-to-S04.md](../../planning/phase-08/handoffs/S03-to-S04.md) | تسليم داخلي أوP09 Draft |
| [planning/phase-08/handoffs/S04-to-S05.md](../../planning/phase-08/handoffs/S04-to-S05.md) | تسليم داخلي أوP09 Draft |
| [planning/phase-08/handoffs/S05-to-S06.md](../../planning/phase-08/handoffs/S05-to-S06.md) | تسليم داخلي أوP09 Draft |
| [planning/phase-08/handoffs/S06-to-S07.md](../../planning/phase-08/handoffs/S06-to-S07.md) | تسليم داخلي أوP09 Draft |
| [planning/phase-08/handoffs/S07-to-S08.md](../../planning/phase-08/handoffs/S07-to-S08.md) | تسليم داخلي أوP09 Draft |
| [planning/phase-08/handoffs/S08-to-S09.md](../../planning/phase-08/handoffs/S08-to-S09.md) | تسليم داخلي أوP09 Draft |
| [planning/phase-08/handoffs/S09-to-P09.md](../../planning/phase-08/handoffs/S09-to-P09.md) | تسليم داخلي أوP09 Draft |
| [planning/phase-08/PHASE_REVIEW.md](../../planning/phase-08/PHASE_REVIEW.md) | توثيق أوحالة مرحلة أوبوابة تحقق |
| [planning/phase-08/PREDECESSOR.md](../../planning/phase-08/PREDECESSOR.md) | توثيق أوحالة مرحلة أوبوابة تحقق |
| [planning/phase-08/predecessor/D029-MERGE_RECEIPT.txt](../../planning/phase-08/predecessor/D029-MERGE_RECEIPT.txt) | دليل منسوب لمصدره أومحاولة مستقلة |
| [planning/phase-08/predecessor/P07-closure-state.txt](../../planning/phase-08/predecessor/P07-closure-state.txt) | دليل منسوب لمصدره أومحاولة مستقلة |
| [planning/phase-08/predecessor/P07-handoff.txt](../../planning/phase-08/predecessor/P07-handoff.txt) | دليل منسوب لمصدره أومحاولة مستقلة |
| [planning/phase-08/predecessor/P07-MERGE_RECEIPT.txt](../../planning/phase-08/predecessor/P07-MERGE_RECEIPT.txt) | دليل منسوب لمصدره أومحاولة مستقلة |
| [planning/phase-08/predecessor/P07-merge-verification.json](../../planning/phase-08/predecessor/P07-merge-verification.json) | دليل منسوب لمصدره أومحاولة مستقلة |
| [planning/phase-08/REQUIREMENTS_AUDIT.md](../../planning/phase-08/REQUIREMENTS_AUDIT.md) | توثيق أوحالة مرحلة أوبوابة تحقق |
| [planning/phase-08/steps/S01.md](../../planning/phase-08/steps/S01.md) | توثيق أوحالة مرحلة أوبوابة تحقق |
| [planning/phase-08/steps/S02.md](../../planning/phase-08/steps/S02.md) | توثيق أوحالة مرحلة أوبوابة تحقق |
| [planning/phase-08/steps/S03.md](../../planning/phase-08/steps/S03.md) | توثيق أوحالة مرحلة أوبوابة تحقق |
| [planning/phase-08/steps/S04.md](../../planning/phase-08/steps/S04.md) | توثيق أوحالة مرحلة أوبوابة تحقق |
| [planning/phase-08/steps/S05.md](../../planning/phase-08/steps/S05.md) | توثيق أوحالة مرحلة أوبوابة تحقق |
| [planning/phase-08/steps/S06.md](../../planning/phase-08/steps/S06.md) | توثيق أوحالة مرحلة أوبوابة تحقق |
| [planning/phase-08/steps/S07.md](../../planning/phase-08/steps/S07.md) | توثيق أوحالة مرحلة أوبوابة تحقق |
| [planning/phase-08/steps/S08.md](../../planning/phase-08/steps/S08.md) | توثيق أوحالة مرحلة أوبوابة تحقق |
| [planning/phase-08/steps/S09.md](../../planning/phase-08/steps/S09.md) | توثيق أوحالة مرحلة أوبوابة تحقق |
| [planning/phase-08/verification.json](../../planning/phase-08/verification.json) | توثيق أوحالة مرحلة أوبوابة تحقق |
| [planning/ROADMAP.md](../../planning/ROADMAP.md) | توثيق أوحالة مرحلة أوبوابة تحقق |
| [planning/test-d029-closure-gates.ps1](../../planning/test-d029-closure-gates.ps1) | توثيق أوحالة مرحلة أوبوابة تحقق |
| [planning/test-p02-gates.ps1](../../planning/test-p02-gates.ps1) | توثيق أوحالة مرحلة أوبوابة تحقق |
| [planning/test-p03-gates.ps1](../../planning/test-p03-gates.ps1) | توثيق أوحالة مرحلة أوبوابة تحقق |
| [planning/test-p04-gates.ps1](../../planning/test-p04-gates.ps1) | توثيق أوحالة مرحلة أوبوابة تحقق |
| [planning/test-p05-closure-gates.ps1](../../planning/test-p05-closure-gates.ps1) | توثيق أوحالة مرحلة أوبوابة تحقق |
| [planning/test-p05-gates.ps1](../../planning/test-p05-gates.ps1) | توثيق أوحالة مرحلة أوبوابة تحقق |
| [planning/test-p06-closure-gates.ps1](../../planning/test-p06-closure-gates.ps1) | توثيق أوحالة مرحلة أوبوابة تحقق |
| [planning/test-p06-gates.ps1](../../planning/test-p06-gates.ps1) | توثيق أوحالة مرحلة أوبوابة تحقق |
| [planning/test-p07-closure-gates.ps1](../../planning/test-p07-closure-gates.ps1) | توثيق أوحالة مرحلة أوبوابة تحقق |
| [planning/test-p07-gates.ps1](../../planning/test-p07-gates.ps1) | توثيق أوحالة مرحلة أوبوابة تحقق |
| [planning/test-p08-gates.ps1](../../planning/test-p08-gates.ps1) | توثيق أوحالة مرحلة أوبوابة تحقق |
| [planning/test-phase-gates.ps1](../../planning/test-phase-gates.ps1) | توثيق أوحالة مرحلة أوبوابة تحقق |
| [planning/verify-p08.ps1](../../planning/verify-p08.ps1) | توثيق أوحالة مرحلة أوبوابة تحقق |
| [planning/verify-phase.ps1](../../planning/verify-phase.ps1) | توثيق أوحالة مرحلة أوبوابة تحقق |
| [planning/verify-roadmap.ps1](../../planning/verify-roadmap.ps1) | توثيق أوحالة مرحلة أوبوابة تحقق |
| [README.md](../../README.md) | توثيق أوحالة مرحلة أوبوابة تحقق |

عدد الملفات المدرجة: **246**.


الفهرس أعلاه لقطة تسليم التنفيذ حتى الرأس المراجع efe261bbff0d063aaff51843ed19e97fe2d1ebfe، وليس فهرس تعديلات الإغلاق اللاحقة. [ملفات الإغلاق D034](CLOSURE_FILES.md) منفصلة، والأدلة القديمة لا تُنسب لرأس جديد.
