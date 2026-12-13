# فهرس ملفات P07

DeliverySourceHead: fcb63d88daf8eaa89d82bc5b969904ad576336d4
Status: InReview

الفهرس يغطي تغييرات المرحلة من main `311ede1`، مع Migrations المولدة وأدلة كل رأس. الحزم والـlockfiles وWord وSeed والتراخيص وSDK والجدول دون تغيير. [التقرير](DELIVERY_REPORT.md) و[المراجعة](PHASE_REVIEW.md). دليل CI آخر commit في [فحوص PR](https://github.com/mohamedfathy5242420-cloud/HawalekNow/pull/15/checks) ووصف PR ورد التسليم.

| الملف | الغرض |
|---|---|
| [.github/workflows/p07-step-verification.yml](../../.github/workflows/p07-step-verification.yml) | CI متأثرة؛ workflow الأصلية محفوظة |
| [README.md](../../README.md) | توثيق أو دليل أو بوابة تحقق |
| [backend/MODULES.md](../../backend/MODULES.md) | توثيق أو دليل أو بوابة تحقق |
| [backend/P07_OPERATIONS.md](../../backend/P07_OPERATIONS.md) | توثيق أو دليل أو بوابة تحقق |
| [backend/README.md](../../backend/README.md) | توثيق أو دليل أو بوابة تحقق |
| [backend/postman/HawalekNow.P07.Local.postman_environment.json](../../backend/postman/HawalekNow.P07.Local.postman_environment.json) | Postman والتحقق |
| [backend/postman/HawalekNow.P07.postman_collection.json](../../backend/postman/HawalekNow.P07.postman_collection.json) | Postman والتحقق |
| [backend/postman/verify-p07.cjs](../../backend/postman/verify-p07.cjs) | Postman والتحقق |
| [backend/src/HawalekNow.Api/Modules/Favorites/ProductFavoritesController.cs](../../backend/src/HawalekNow.Api/Modules/Favorites/ProductFavoritesController.cs) | مصدر إنتاج |
| [backend/src/HawalekNow.Api/Modules/Favorites/README.md](../../backend/src/HawalekNow.Api/Modules/Favorites/README.md) | توثيق أو دليل أو بوابة تحقق |
| [backend/src/HawalekNow.Api/Modules/Favorites/StoreFavoritesController.cs](../../backend/src/HawalekNow.Api/Modules/Favorites/StoreFavoritesController.cs) | مصدر إنتاج |
| [backend/src/HawalekNow.Api/Modules/Notifications/README.md](../../backend/src/HawalekNow.Api/Modules/Notifications/README.md) | توثيق أو دليل أو بوابة تحقق |
| [backend/src/HawalekNow.Api/Modules/Reports/AdminReportsController.cs](../../backend/src/HawalekNow.Api/Modules/Reports/AdminReportsController.cs) | مصدر إنتاج |
| [backend/src/HawalekNow.Api/Modules/Reports/PickupPointReportForm.cs](../../backend/src/HawalekNow.Api/Modules/Reports/PickupPointReportForm.cs) | مصدر إنتاج |
| [backend/src/HawalekNow.Api/Modules/Reports/PickupPointReportsController.cs](../../backend/src/HawalekNow.Api/Modules/Reports/PickupPointReportsController.cs) | مصدر إنتاج |
| [backend/src/HawalekNow.Api/Modules/Reports/ProductReportForm.cs](../../backend/src/HawalekNow.Api/Modules/Reports/ProductReportForm.cs) | مصدر إنتاج |
| [backend/src/HawalekNow.Api/Modules/Reports/ProductReportsController.cs](../../backend/src/HawalekNow.Api/Modules/Reports/ProductReportsController.cs) | مصدر إنتاج |
| [backend/src/HawalekNow.Api/Modules/Reports/README.md](../../backend/src/HawalekNow.Api/Modules/Reports/README.md) | توثيق أو دليل أو بوابة تحقق |
| [backend/src/HawalekNow.Api/Modules/Reports/ReportReviewRequest.cs](../../backend/src/HawalekNow.Api/Modules/Reports/ReportReviewRequest.cs) | مصدر إنتاج |
| [backend/src/HawalekNow.Api/Program.cs](../../backend/src/HawalekNow.Api/Program.cs) | مصدر إنتاج |
| [backend/src/HawalekNow.Api/Shared/OpenApi/ApiDocumentTransformer.cs](../../backend/src/HawalekNow.Api/Shared/OpenApi/ApiDocumentTransformer.cs) | مصدر إنتاج |
| [backend/src/HawalekNow.Application/Modules/Catalog/Contracts/IProductInteractions.cs](../../backend/src/HawalekNow.Application/Modules/Catalog/Contracts/IProductInteractions.cs) | مصدر إنتاج |
| [backend/src/HawalekNow.Application/Modules/Catalog/Contracts/ProductInteractionInfo.cs](../../backend/src/HawalekNow.Application/Modules/Catalog/Contracts/ProductInteractionInfo.cs) | مصدر إنتاج |
| [backend/src/HawalekNow.Application/Modules/Favorites/Abstractions/IFavoriteService.cs](../../backend/src/HawalekNow.Application/Modules/Favorites/Abstractions/IFavoriteService.cs) | مصدر إنتاج |
| [backend/src/HawalekNow.Application/Modules/Favorites/Features/Products/GetProductFavorites/GetProductFavoritesHandler.cs](../../backend/src/HawalekNow.Application/Modules/Favorites/Features/Products/GetProductFavorites/GetProductFavoritesHandler.cs) | مصدر إنتاج |
| [backend/src/HawalekNow.Application/Modules/Favorites/Features/Products/GetProductFavorites/GetProductFavoritesQuery.cs](../../backend/src/HawalekNow.Application/Modules/Favorites/Features/Products/GetProductFavorites/GetProductFavoritesQuery.cs) | مصدر إنتاج |
| [backend/src/HawalekNow.Application/Modules/Favorites/Features/Products/GetProductFavorites/GetProductFavoritesValidator.cs](../../backend/src/HawalekNow.Application/Modules/Favorites/Features/Products/GetProductFavorites/GetProductFavoritesValidator.cs) | مصدر إنتاج |
| [backend/src/HawalekNow.Application/Modules/Favorites/Features/Products/SetProductFavorite/SetProductFavoriteCommand.cs](../../backend/src/HawalekNow.Application/Modules/Favorites/Features/Products/SetProductFavorite/SetProductFavoriteCommand.cs) | مصدر إنتاج |
| [backend/src/HawalekNow.Application/Modules/Favorites/Features/Products/SetProductFavorite/SetProductFavoriteHandler.cs](../../backend/src/HawalekNow.Application/Modules/Favorites/Features/Products/SetProductFavorite/SetProductFavoriteHandler.cs) | مصدر إنتاج |
| [backend/src/HawalekNow.Application/Modules/Favorites/Features/Products/SetProductFavorite/SetProductFavoriteValidator.cs](../../backend/src/HawalekNow.Application/Modules/Favorites/Features/Products/SetProductFavorite/SetProductFavoriteValidator.cs) | مصدر إنتاج |
| [backend/src/HawalekNow.Application/Modules/Favorites/Features/Stores/GetStoreFavorites/GetStoreFavoritesHandler.cs](../../backend/src/HawalekNow.Application/Modules/Favorites/Features/Stores/GetStoreFavorites/GetStoreFavoritesHandler.cs) | مصدر إنتاج |
| [backend/src/HawalekNow.Application/Modules/Favorites/Features/Stores/GetStoreFavorites/GetStoreFavoritesQuery.cs](../../backend/src/HawalekNow.Application/Modules/Favorites/Features/Stores/GetStoreFavorites/GetStoreFavoritesQuery.cs) | مصدر إنتاج |
| [backend/src/HawalekNow.Application/Modules/Favorites/Features/Stores/GetStoreFavorites/GetStoreFavoritesValidator.cs](../../backend/src/HawalekNow.Application/Modules/Favorites/Features/Stores/GetStoreFavorites/GetStoreFavoritesValidator.cs) | مصدر إنتاج |
| [backend/src/HawalekNow.Application/Modules/Favorites/Features/Stores/SetStoreFavorite/SetStoreFavoriteCommand.cs](../../backend/src/HawalekNow.Application/Modules/Favorites/Features/Stores/SetStoreFavorite/SetStoreFavoriteCommand.cs) | مصدر إنتاج |
| [backend/src/HawalekNow.Application/Modules/Favorites/Features/Stores/SetStoreFavorite/SetStoreFavoriteHandler.cs](../../backend/src/HawalekNow.Application/Modules/Favorites/Features/Stores/SetStoreFavorite/SetStoreFavoriteHandler.cs) | مصدر إنتاج |
| [backend/src/HawalekNow.Application/Modules/Favorites/Features/Stores/SetStoreFavorite/SetStoreFavoriteValidator.cs](../../backend/src/HawalekNow.Application/Modules/Favorites/Features/Stores/SetStoreFavorite/SetStoreFavoriteValidator.cs) | مصدر إنتاج |
| [backend/src/HawalekNow.Application/Modules/Favorites/Models/FavoriteDto.cs](../../backend/src/HawalekNow.Application/Modules/Favorites/Models/FavoriteDto.cs) | مصدر إنتاج |
| [backend/src/HawalekNow.Application/Modules/Favorites/Models/FavoritePage.cs](../../backend/src/HawalekNow.Application/Modules/Favorites/Models/FavoritePage.cs) | مصدر إنتاج |
| [backend/src/HawalekNow.Application/Modules/Favorites/README.md](../../backend/src/HawalekNow.Application/Modules/Favorites/README.md) | توثيق أو دليل أو بوابة تحقق |
| [backend/src/HawalekNow.Application/Modules/Merchants/Contracts/IStoreInteractions.cs](../../backend/src/HawalekNow.Application/Modules/Merchants/Contracts/IStoreInteractions.cs) | مصدر إنتاج |
| [backend/src/HawalekNow.Application/Modules/Merchants/Contracts/StoreInteractionInfo.cs](../../backend/src/HawalekNow.Application/Modules/Merchants/Contracts/StoreInteractionInfo.cs) | مصدر إنتاج |
| [backend/src/HawalekNow.Application/Modules/Notifications/Abstractions/INotificationEmailTransport.cs](../../backend/src/HawalekNow.Application/Modules/Notifications/Abstractions/INotificationEmailTransport.cs) | مصدر إنتاج |
| [backend/src/HawalekNow.Application/Modules/Notifications/Contracts/IValidatedReportNotifications.cs](../../backend/src/HawalekNow.Application/Modules/Notifications/Contracts/IValidatedReportNotifications.cs) | مصدر إنتاج |
| [backend/src/HawalekNow.Application/Modules/Notifications/Models/NotificationEmail.cs](../../backend/src/HawalekNow.Application/Modules/Notifications/Models/NotificationEmail.cs) | مصدر إنتاج |
| [backend/src/HawalekNow.Application/Modules/Notifications/README.md](../../backend/src/HawalekNow.Application/Modules/Notifications/README.md) | توثيق أو دليل أو بوابة تحقق |
| [backend/src/HawalekNow.Application/Modules/Reports/Abstractions/IReportReviewService.cs](../../backend/src/HawalekNow.Application/Modules/Reports/Abstractions/IReportReviewService.cs) | مصدر إنتاج |
| [backend/src/HawalekNow.Application/Modules/Reports/Abstractions/IReportService.cs](../../backend/src/HawalekNow.Application/Modules/Reports/Abstractions/IReportService.cs) | مصدر إنتاج |
| [backend/src/HawalekNow.Application/Modules/Reports/Features/Creation/CreatePickupPointReport/CreatePickupPointReportCommand.cs](../../backend/src/HawalekNow.Application/Modules/Reports/Features/Creation/CreatePickupPointReport/CreatePickupPointReportCommand.cs) | مصدر إنتاج |
| [backend/src/HawalekNow.Application/Modules/Reports/Features/Creation/CreatePickupPointReport/CreatePickupPointReportHandler.cs](../../backend/src/HawalekNow.Application/Modules/Reports/Features/Creation/CreatePickupPointReport/CreatePickupPointReportHandler.cs) | مصدر إنتاج |
| [backend/src/HawalekNow.Application/Modules/Reports/Features/Creation/CreatePickupPointReport/CreatePickupPointReportValidator.cs](../../backend/src/HawalekNow.Application/Modules/Reports/Features/Creation/CreatePickupPointReport/CreatePickupPointReportValidator.cs) | مصدر إنتاج |
| [backend/src/HawalekNow.Application/Modules/Reports/Features/Creation/CreateProductReport/CreateProductReportCommand.cs](../../backend/src/HawalekNow.Application/Modules/Reports/Features/Creation/CreateProductReport/CreateProductReportCommand.cs) | مصدر إنتاج |
| [backend/src/HawalekNow.Application/Modules/Reports/Features/Creation/CreateProductReport/CreateProductReportHandler.cs](../../backend/src/HawalekNow.Application/Modules/Reports/Features/Creation/CreateProductReport/CreateProductReportHandler.cs) | مصدر إنتاج |
| [backend/src/HawalekNow.Application/Modules/Reports/Features/Creation/CreateProductReport/CreateProductReportValidator.cs](../../backend/src/HawalekNow.Application/Modules/Reports/Features/Creation/CreateProductReport/CreateProductReportValidator.cs) | مصدر إنتاج |
| [backend/src/HawalekNow.Application/Modules/Reports/Features/Review/GetAdminReport/GetAdminReportHandler.cs](../../backend/src/HawalekNow.Application/Modules/Reports/Features/Review/GetAdminReport/GetAdminReportHandler.cs) | مصدر إنتاج |
| [backend/src/HawalekNow.Application/Modules/Reports/Features/Review/GetAdminReport/GetAdminReportQuery.cs](../../backend/src/HawalekNow.Application/Modules/Reports/Features/Review/GetAdminReport/GetAdminReportQuery.cs) | مصدر إنتاج |
| [backend/src/HawalekNow.Application/Modules/Reports/Features/Review/GetAdminReport/GetAdminReportValidator.cs](../../backend/src/HawalekNow.Application/Modules/Reports/Features/Review/GetAdminReport/GetAdminReportValidator.cs) | مصدر إنتاج |
| [backend/src/HawalekNow.Application/Modules/Reports/Features/Review/GetAdminReports/GetAdminReportsHandler.cs](../../backend/src/HawalekNow.Application/Modules/Reports/Features/Review/GetAdminReports/GetAdminReportsHandler.cs) | مصدر إنتاج |
| [backend/src/HawalekNow.Application/Modules/Reports/Features/Review/GetAdminReports/GetAdminReportsQuery.cs](../../backend/src/HawalekNow.Application/Modules/Reports/Features/Review/GetAdminReports/GetAdminReportsQuery.cs) | مصدر إنتاج |
| [backend/src/HawalekNow.Application/Modules/Reports/Features/Review/GetAdminReports/GetAdminReportsValidator.cs](../../backend/src/HawalekNow.Application/Modules/Reports/Features/Review/GetAdminReports/GetAdminReportsValidator.cs) | مصدر إنتاج |
| [backend/src/HawalekNow.Application/Modules/Reports/Features/Review/GetReportAttachment/GetReportAttachmentHandler.cs](../../backend/src/HawalekNow.Application/Modules/Reports/Features/Review/GetReportAttachment/GetReportAttachmentHandler.cs) | مصدر إنتاج |
| [backend/src/HawalekNow.Application/Modules/Reports/Features/Review/GetReportAttachment/GetReportAttachmentQuery.cs](../../backend/src/HawalekNow.Application/Modules/Reports/Features/Review/GetReportAttachment/GetReportAttachmentQuery.cs) | مصدر إنتاج |
| [backend/src/HawalekNow.Application/Modules/Reports/Features/Review/GetReportAttachment/GetReportAttachmentValidator.cs](../../backend/src/HawalekNow.Application/Modules/Reports/Features/Review/GetReportAttachment/GetReportAttachmentValidator.cs) | مصدر إنتاج |
| [backend/src/HawalekNow.Application/Modules/Reports/Features/Review/ReviewReport/ReviewReportCommand.cs](../../backend/src/HawalekNow.Application/Modules/Reports/Features/Review/ReviewReport/ReviewReportCommand.cs) | مصدر إنتاج |
| [backend/src/HawalekNow.Application/Modules/Reports/Features/Review/ReviewReport/ReviewReportHandler.cs](../../backend/src/HawalekNow.Application/Modules/Reports/Features/Review/ReviewReport/ReviewReportHandler.cs) | مصدر إنتاج |
| [backend/src/HawalekNow.Application/Modules/Reports/Features/Review/ReviewReport/ReviewReportValidator.cs](../../backend/src/HawalekNow.Application/Modules/Reports/Features/Review/ReviewReport/ReviewReportValidator.cs) | مصدر إنتاج |
| [backend/src/HawalekNow.Application/Modules/Reports/Models/AdminReportDto.cs](../../backend/src/HawalekNow.Application/Modules/Reports/Models/AdminReportDto.cs) | مصدر إنتاج |
| [backend/src/HawalekNow.Application/Modules/Reports/Models/ReportPage.cs](../../backend/src/HawalekNow.Application/Modules/Reports/Models/ReportPage.cs) | مصدر إنتاج |
| [backend/src/HawalekNow.Application/Modules/Reports/Models/ReportReceipt.cs](../../backend/src/HawalekNow.Application/Modules/Reports/Models/ReportReceipt.cs) | مصدر إنتاج |
| [backend/src/HawalekNow.Application/Modules/Reports/README.md](../../backend/src/HawalekNow.Application/Modules/Reports/README.md) | توثيق أو دليل أو بوابة تحقق |
| [backend/src/HawalekNow.Application/Modules/Reports/Validation/ReportReviewInput.cs](../../backend/src/HawalekNow.Application/Modules/Reports/Validation/ReportReviewInput.cs) | مصدر إنتاج |
| [backend/src/HawalekNow.Domain/Modules/Favorites/ProductFavorite.cs](../../backend/src/HawalekNow.Domain/Modules/Favorites/ProductFavorite.cs) | مصدر إنتاج |
| [backend/src/HawalekNow.Domain/Modules/Favorites/README.md](../../backend/src/HawalekNow.Domain/Modules/Favorites/README.md) | توثيق أو دليل أو بوابة تحقق |
| [backend/src/HawalekNow.Domain/Modules/Favorites/StoreFavorite.cs](../../backend/src/HawalekNow.Domain/Modules/Favorites/StoreFavorite.cs) | مصدر إنتاج |
| [backend/src/HawalekNow.Domain/Modules/Notifications/README.md](../../backend/src/HawalekNow.Domain/Modules/Notifications/README.md) | توثيق أو دليل أو بوابة تحقق |
| [backend/src/HawalekNow.Domain/Modules/Notifications/ReportNotification.cs](../../backend/src/HawalekNow.Domain/Modules/Notifications/ReportNotification.cs) | مصدر إنتاج |
| [backend/src/HawalekNow.Domain/Modules/Reports/README.md](../../backend/src/HawalekNow.Domain/Modules/Reports/README.md) | توثيق أو دليل أو بوابة تحقق |
| [backend/src/HawalekNow.Domain/Modules/Reports/Report.cs](../../backend/src/HawalekNow.Domain/Modules/Reports/Report.cs) | مصدر إنتاج |
| [backend/src/HawalekNow.Domain/Modules/Reports/ReportReasonRules.cs](../../backend/src/HawalekNow.Domain/Modules/Reports/ReportReasonRules.cs) | مصدر إنتاج |
| [backend/src/HawalekNow.Domain/Modules/Reports/ReportStatus.cs](../../backend/src/HawalekNow.Domain/Modules/Reports/ReportStatus.cs) | مصدر إنتاج |
| [backend/src/HawalekNow.Domain/Modules/Reports/ReportTargetKind.cs](../../backend/src/HawalekNow.Domain/Modules/Reports/ReportTargetKind.cs) | مصدر إنتاج |
| [backend/src/HawalekNow.Infrastructure/Modules/Catalog/CatalogRegistration.cs](../../backend/src/HawalekNow.Infrastructure/Modules/Catalog/CatalogRegistration.cs) | مصدر إنتاج |
| [backend/src/HawalekNow.Infrastructure/Modules/Catalog/ProductInteractions.cs](../../backend/src/HawalekNow.Infrastructure/Modules/Catalog/ProductInteractions.cs) | مصدر إنتاج |
| [backend/src/HawalekNow.Infrastructure/Modules/Favorites/FavoriteRegistration.cs](../../backend/src/HawalekNow.Infrastructure/Modules/Favorites/FavoriteRegistration.cs) | مصدر إنتاج |
| [backend/src/HawalekNow.Infrastructure/Modules/Favorites/FavoriteService.cs](../../backend/src/HawalekNow.Infrastructure/Modules/Favorites/FavoriteService.cs) | مصدر إنتاج |
| [backend/src/HawalekNow.Infrastructure/Modules/Favorites/ProductFavoriteConfiguration.cs](../../backend/src/HawalekNow.Infrastructure/Modules/Favorites/ProductFavoriteConfiguration.cs) | مصدر إنتاج |
| [backend/src/HawalekNow.Infrastructure/Modules/Favorites/README.md](../../backend/src/HawalekNow.Infrastructure/Modules/Favorites/README.md) | توثيق أو دليل أو بوابة تحقق |
| [backend/src/HawalekNow.Infrastructure/Modules/Favorites/StoreFavoriteConfiguration.cs](../../backend/src/HawalekNow.Infrastructure/Modules/Favorites/StoreFavoriteConfiguration.cs) | مصدر إنتاج |
| [backend/src/HawalekNow.Infrastructure/Modules/Identity/EmailDelivery.cs](../../backend/src/HawalekNow.Infrastructure/Modules/Identity/EmailDelivery.cs) | مصدر إنتاج |
| [backend/src/HawalekNow.Infrastructure/Modules/Merchants/MerchantAccounts.cs](../../backend/src/HawalekNow.Infrastructure/Modules/Merchants/MerchantAccounts.cs) | مصدر إنتاج |
| [backend/src/HawalekNow.Infrastructure/Modules/Merchants/StoreInteractions.cs](../../backend/src/HawalekNow.Infrastructure/Modules/Merchants/StoreInteractions.cs) | مصدر إنتاج |
| [backend/src/HawalekNow.Infrastructure/Modules/Notifications/NotificationEmailTransport.cs](../../backend/src/HawalekNow.Infrastructure/Modules/Notifications/NotificationEmailTransport.cs) | مصدر إنتاج |
| [backend/src/HawalekNow.Infrastructure/Modules/Notifications/NotificationRegistration.cs](../../backend/src/HawalekNow.Infrastructure/Modules/Notifications/NotificationRegistration.cs) | مصدر إنتاج |
| [backend/src/HawalekNow.Infrastructure/Modules/Notifications/README.md](../../backend/src/HawalekNow.Infrastructure/Modules/Notifications/README.md) | توثيق أو دليل أو بوابة تحقق |
| [backend/src/HawalekNow.Infrastructure/Modules/Notifications/ReportNotificationConfiguration.cs](../../backend/src/HawalekNow.Infrastructure/Modules/Notifications/ReportNotificationConfiguration.cs) | مصدر إنتاج |
| [backend/src/HawalekNow.Infrastructure/Modules/Notifications/ReportNotificationLock.cs](../../backend/src/HawalekNow.Infrastructure/Modules/Notifications/ReportNotificationLock.cs) | مصدر إنتاج |
| [backend/src/HawalekNow.Infrastructure/Modules/Notifications/ValidatedReportHandler.cs](../../backend/src/HawalekNow.Infrastructure/Modules/Notifications/ValidatedReportHandler.cs) | مصدر إنتاج |
| [backend/src/HawalekNow.Infrastructure/Modules/Notifications/ValidatedReportNotifications.cs](../../backend/src/HawalekNow.Infrastructure/Modules/Notifications/ValidatedReportNotifications.cs) | مصدر إنتاج |
| [backend/src/HawalekNow.Infrastructure/Modules/Notifications/ValidatedReportPayload.cs](../../backend/src/HawalekNow.Infrastructure/Modules/Notifications/ValidatedReportPayload.cs) | مصدر إنتاج |
| [backend/src/HawalekNow.Infrastructure/Modules/Reports/README.md](../../backend/src/HawalekNow.Infrastructure/Modules/Reports/README.md) | توثيق أو دليل أو بوابة تحقق |
| [backend/src/HawalekNow.Infrastructure/Modules/Reports/ReportAttachmentReferences.cs](../../backend/src/HawalekNow.Infrastructure/Modules/Reports/ReportAttachmentReferences.cs) | مصدر إنتاج |
| [backend/src/HawalekNow.Infrastructure/Modules/Reports/ReportConfiguration.cs](../../backend/src/HawalekNow.Infrastructure/Modules/Reports/ReportConfiguration.cs) | مصدر إنتاج |
| [backend/src/HawalekNow.Infrastructure/Modules/Reports/ReportRegistration.cs](../../backend/src/HawalekNow.Infrastructure/Modules/Reports/ReportRegistration.cs) | مصدر إنتاج |
| [backend/src/HawalekNow.Infrastructure/Modules/Reports/ReportReviewService.cs](../../backend/src/HawalekNow.Infrastructure/Modules/Reports/ReportReviewService.cs) | مصدر إنتاج |
| [backend/src/HawalekNow.Infrastructure/Modules/Reports/ReportService.cs](../../backend/src/HawalekNow.Infrastructure/Modules/Reports/ReportService.cs) | مصدر إنتاج |
| [backend/src/HawalekNow.Infrastructure/Shared/Messaging/DevelopmentSmtpTransport.cs](../../backend/src/HawalekNow.Infrastructure/Shared/Messaging/DevelopmentSmtpTransport.cs) | مصدر إنتاج |
| [backend/src/HawalekNow.Infrastructure/Shared/Messaging/OutgoingEmail.cs](../../backend/src/HawalekNow.Infrastructure/Shared/Messaging/OutgoingEmail.cs) | مصدر إنتاج |
| [backend/src/HawalekNow.Infrastructure/Shared/Persistence/Migrations/20261212151121_P07ProductFavorites.Designer.cs](../../backend/src/HawalekNow.Infrastructure/Shared/Persistence/Migrations/20261212151121_P07ProductFavorites.Designer.cs) | Migration مولدة |
| [backend/src/HawalekNow.Infrastructure/Shared/Persistence/Migrations/20261212151121_P07ProductFavorites.cs](../../backend/src/HawalekNow.Infrastructure/Shared/Persistence/Migrations/20261212151121_P07ProductFavorites.cs) | Migration مولدة |
| [backend/src/HawalekNow.Infrastructure/Shared/Persistence/Migrations/20261212153223_P07StoreFavorites.Designer.cs](../../backend/src/HawalekNow.Infrastructure/Shared/Persistence/Migrations/20261212153223_P07StoreFavorites.Designer.cs) | Migration مولدة |
| [backend/src/HawalekNow.Infrastructure/Shared/Persistence/Migrations/20261212153223_P07StoreFavorites.cs](../../backend/src/HawalekNow.Infrastructure/Shared/Persistence/Migrations/20261212153223_P07StoreFavorites.cs) | Migration مولدة |
| [backend/src/HawalekNow.Infrastructure/Shared/Persistence/Migrations/20261212155153_P07PrivateReports.Designer.cs](../../backend/src/HawalekNow.Infrastructure/Shared/Persistence/Migrations/20261212155153_P07PrivateReports.Designer.cs) | Migration مولدة |
| [backend/src/HawalekNow.Infrastructure/Shared/Persistence/Migrations/20261212155153_P07PrivateReports.cs](../../backend/src/HawalekNow.Infrastructure/Shared/Persistence/Migrations/20261212155153_P07PrivateReports.cs) | Migration مولدة |
| [backend/src/HawalekNow.Infrastructure/Shared/Persistence/Migrations/20261212161304_P07ManualReportReview.Designer.cs](../../backend/src/HawalekNow.Infrastructure/Shared/Persistence/Migrations/20261212161304_P07ManualReportReview.Designer.cs) | Migration مولدة |
| [backend/src/HawalekNow.Infrastructure/Shared/Persistence/Migrations/20261212161304_P07ManualReportReview.cs](../../backend/src/HawalekNow.Infrastructure/Shared/Persistence/Migrations/20261212161304_P07ManualReportReview.cs) | Migration مولدة |
| [backend/src/HawalekNow.Infrastructure/Shared/Persistence/Migrations/20261212163114_P07ReportNotificationOutbox.Designer.cs](../../backend/src/HawalekNow.Infrastructure/Shared/Persistence/Migrations/20261212163114_P07ReportNotificationOutbox.Designer.cs) | Migration مولدة |
| [backend/src/HawalekNow.Infrastructure/Shared/Persistence/Migrations/20261212163114_P07ReportNotificationOutbox.cs](../../backend/src/HawalekNow.Infrastructure/Shared/Persistence/Migrations/20261212163114_P07ReportNotificationOutbox.cs) | Migration مولدة |
| [backend/src/HawalekNow.Infrastructure/Shared/Persistence/Migrations/HawalekDbContextModelSnapshot.cs](../../backend/src/HawalekNow.Infrastructure/Shared/Persistence/Migrations/HawalekDbContextModelSnapshot.cs) | Migration مولدة |
| [backend/tests/IntegrationTests/ApiFoundationTests.cs](../../backend/tests/IntegrationTests/ApiFoundationTests.cs) | اختبار أو Fixture |
| [backend/tests/IntegrationTests/Fixtures/Favorites/FavoriteTestRequests.cs](../../backend/tests/IntegrationTests/Fixtures/Favorites/FavoriteTestRequests.cs) | اختبار أو Fixture |
| [backend/tests/IntegrationTests/Fixtures/FoundationFavoritePorts/FoundationFavoritePorts.cs](../../backend/tests/IntegrationTests/Fixtures/FoundationFavoritePorts/FoundationFavoritePorts.cs) | اختبار أو Fixture |
| [backend/tests/IntegrationTests/Fixtures/FoundationFavoritePorts/UnusedFavorites.cs](../../backend/tests/IntegrationTests/Fixtures/FoundationFavoritePorts/UnusedFavorites.cs) | اختبار أو Fixture |
| [backend/tests/IntegrationTests/Fixtures/FoundationIdentityPorts/FoundationIdentityPorts.cs](../../backend/tests/IntegrationTests/Fixtures/FoundationIdentityPorts/FoundationIdentityPorts.cs) | اختبار أو Fixture |
| [backend/tests/IntegrationTests/Fixtures/FoundationReportPorts/FoundationReportPorts.cs](../../backend/tests/IntegrationTests/Fixtures/FoundationReportPorts/FoundationReportPorts.cs) | اختبار أو Fixture |
| [backend/tests/IntegrationTests/Fixtures/FoundationReportPorts/UnusedReportReview.cs](../../backend/tests/IntegrationTests/Fixtures/FoundationReportPorts/UnusedReportReview.cs) | اختبار أو Fixture |
| [backend/tests/IntegrationTests/Fixtures/FoundationReportPorts/UnusedReports.cs](../../backend/tests/IntegrationTests/Fixtures/FoundationReportPorts/UnusedReports.cs) | اختبار أو Fixture |
| [backend/tests/IntegrationTests/Fixtures/Notifications/CaptureNotificationTransport.cs](../../backend/tests/IntegrationTests/Fixtures/Notifications/CaptureNotificationTransport.cs) | اختبار أو Fixture |
| [backend/tests/IntegrationTests/Fixtures/Notifications/NotificationScenario.cs](../../backend/tests/IntegrationTests/Fixtures/Notifications/NotificationScenario.cs) | اختبار أو Fixture |
| [backend/tests/IntegrationTests/Fixtures/Notifications/NotificationTestData.cs](../../backend/tests/IntegrationTests/Fixtures/Notifications/NotificationTestData.cs) | اختبار أو Fixture |
| [backend/tests/IntegrationTests/Fixtures/Notifications/RejectNotificationAcceptance.cs](../../backend/tests/IntegrationTests/Fixtures/Notifications/RejectNotificationAcceptance.cs) | اختبار أو Fixture |
| [backend/tests/IntegrationTests/Fixtures/Reports/LoseReportCommitAcknowledgement.cs](../../backend/tests/IntegrationTests/Fixtures/Reports/LoseReportCommitAcknowledgement.cs) | اختبار أو Fixture |
| [backend/tests/IntegrationTests/Fixtures/Reports/RejectReportSave.cs](../../backend/tests/IntegrationTests/Fixtures/Reports/RejectReportSave.cs) | اختبار أو Fixture |
| [backend/tests/IntegrationTests/Fixtures/Reports/ReportReviewRequests.cs](../../backend/tests/IntegrationTests/Fixtures/Reports/ReportReviewRequests.cs) | اختبار أو Fixture |
| [backend/tests/IntegrationTests/Fixtures/Reports/ReportReviewTestData.cs](../../backend/tests/IntegrationTests/Fixtures/Reports/ReportReviewTestData.cs) | اختبار أو Fixture |
| [backend/tests/IntegrationTests/Fixtures/Reports/ReportTestData.cs](../../backend/tests/IntegrationTests/Fixtures/Reports/ReportTestData.cs) | اختبار أو Fixture |
| [backend/tests/IntegrationTests/PickupPointReportTests.cs](../../backend/tests/IntegrationTests/PickupPointReportTests.cs) | اختبار أو Fixture |
| [backend/tests/IntegrationTests/ProductFavoriteTests.cs](../../backend/tests/IntegrationTests/ProductFavoriteTests.cs) | اختبار أو Fixture |
| [backend/tests/IntegrationTests/ProductReportTests.cs](../../backend/tests/IntegrationTests/ProductReportTests.cs) | اختبار أو Fixture |
| [backend/tests/IntegrationTests/ReportNotificationTests.cs](../../backend/tests/IntegrationTests/ReportNotificationTests.cs) | اختبار أو Fixture |
| [backend/tests/IntegrationTests/ReportReviewPagingTests.cs](../../backend/tests/IntegrationTests/ReportReviewPagingTests.cs) | اختبار أو Fixture |
| [backend/tests/IntegrationTests/ReportReviewTests.cs](../../backend/tests/IntegrationTests/ReportReviewTests.cs) | اختبار أو Fixture |
| [backend/tests/IntegrationTests/StoreFavoriteTests.cs](../../backend/tests/IntegrationTests/StoreFavoriteTests.cs) | اختبار أو Fixture |
| [backend/tests/UnitTests/FavoriteInputTests.cs](../../backend/tests/UnitTests/FavoriteInputTests.cs) | اختبار أو Fixture |
| [backend/tests/UnitTests/Fixtures/Reports/ReportExamples.cs](../../backend/tests/UnitTests/Fixtures/Reports/ReportExamples.cs) | اختبار أو Fixture |
| [backend/tests/UnitTests/PickupPointReportInputTests.cs](../../backend/tests/UnitTests/PickupPointReportInputTests.cs) | اختبار أو Fixture |
| [backend/tests/UnitTests/ProductReportInputTests.cs](../../backend/tests/UnitTests/ProductReportInputTests.cs) | اختبار أو Fixture |
| [backend/tests/UnitTests/ReportNotificationTests.cs](../../backend/tests/UnitTests/ReportNotificationTests.cs) | اختبار أو Fixture |
| [backend/tests/UnitTests/ReportReviewInputTests.cs](../../backend/tests/UnitTests/ReportReviewInputTests.cs) | اختبار أو Fixture |
| [backend/tests/UnitTests/ReportReviewTests.cs](../../backend/tests/UnitTests/ReportReviewTests.cs) | اختبار أو Fixture |
| [backend/tests/UnitTests/StoreFavoriteInputTests.cs](../../backend/tests/UnitTests/StoreFavoriteInputTests.cs) | اختبار أو Fixture |
| [docs/CURRENT_STATE.md](../../docs/CURRENT_STATE.md) | توثيق أو دليل أو بوابة تحقق |
| [docs/DECISIONS.md](../../docs/DECISIONS.md) | توثيق أو دليل أو بوابة تحقق |
| [docs/GIT_WORKFLOW.md](../../docs/GIT_WORKFLOW.md) | توثيق أو دليل أو بوابة تحقق |
| [docs/SCOPE.md](../../docs/SCOPE.md) | توثيق أو دليل أو بوابة تحقق |
| [planning/ROADMAP.md](../../planning/ROADMAP.md) | توثيق أو دليل أو بوابة تحقق |
| [planning/initialize-p05-gate-fixture.ps1](../../planning/initialize-p05-gate-fixture.ps1) | توثيق أو دليل أو بوابة تحقق |
| [planning/phase-07/ATTEMPTS.md](../../planning/phase-07/ATTEMPTS.md) | توثيق أو دليل أو بوابة تحقق |
| [planning/phase-07/COMPLETION_AUDIT.md](../../planning/phase-07/COMPLETION_AUDIT.md) | توثيق أو دليل أو بوابة تحقق |
| [planning/phase-07/DELIVERY_REPORT.md](../../planning/phase-07/DELIVERY_REPORT.md) | توثيق أو دليل أو بوابة تحقق |
| [planning/phase-07/DESIGN.md](../../planning/phase-07/DESIGN.md) | توثيق أو دليل أو بوابة تحقق |
| [planning/phase-07/FILES.md](../../planning/phase-07/FILES.md) | توثيق أو دليل أو بوابة تحقق |
| [planning/phase-07/PHASE_REVIEW.md](../../planning/phase-07/PHASE_REVIEW.md) | توثيق أو دليل أو بوابة تحقق |
| [planning/phase-07/PREDECESSOR.md](../../planning/phase-07/PREDECESSOR.md) | توثيق أو دليل أو بوابة تحقق |
| [planning/phase-07/README.md](../../planning/phase-07/README.md) | توثيق أو دليل أو بوابة تحقق |
| [planning/phase-07/attempts/S01-full-ci.json](../../planning/phase-07/attempts/S01-full-ci.json) | توثيق أو دليل أو بوابة تحقق |
| [planning/phase-07/attempts/S02-affected-ci.json](../../planning/phase-07/attempts/S02-affected-ci.json) | توثيق أو دليل أو بوابة تحقق |
| [planning/phase-07/evidence/S01-ci.json](../../planning/phase-07/evidence/S01-ci.json) | توثيق أو دليل أو بوابة تحقق |
| [planning/phase-07/evidence/S02-ci.json](../../planning/phase-07/evidence/S02-ci.json) | توثيق أو دليل أو بوابة تحقق |
| [planning/phase-07/evidence/S03-ci.json](../../planning/phase-07/evidence/S03-ci.json) | توثيق أو دليل أو بوابة تحقق |
| [planning/phase-07/evidence/S04-ci.json](../../planning/phase-07/evidence/S04-ci.json) | توثيق أو دليل أو بوابة تحقق |
| [planning/phase-07/evidence/S05-ci.json](../../planning/phase-07/evidence/S05-ci.json) | توثيق أو دليل أو بوابة تحقق |
| [planning/phase-07/evidence/S06-ci.json](../../planning/phase-07/evidence/S06-ci.json) | توثيق أو دليل أو بوابة تحقق |
| [planning/phase-07/evidence/code-docker.json](../../planning/phase-07/evidence/code-docker.json) | توثيق أو دليل أو بوابة تحقق |
| [planning/phase-07/evidence/code-full-ci.json](../../planning/phase-07/evidence/code-full-ci.json) | توثيق أو دليل أو بوابة تحقق |
| [planning/phase-07/handoffs/S01-to-S02.md](../../planning/phase-07/handoffs/S01-to-S02.md) | توثيق أو دليل أو بوابة تحقق |
| [planning/phase-07/handoffs/S02-to-S03.md](../../planning/phase-07/handoffs/S02-to-S03.md) | توثيق أو دليل أو بوابة تحقق |
| [planning/phase-07/handoffs/S03-to-S04.md](../../planning/phase-07/handoffs/S03-to-S04.md) | توثيق أو دليل أو بوابة تحقق |
| [planning/phase-07/handoffs/S04-to-S05.md](../../planning/phase-07/handoffs/S04-to-S05.md) | توثيق أو دليل أو بوابة تحقق |
| [planning/phase-07/handoffs/S05-to-S06.md](../../planning/phase-07/handoffs/S05-to-S06.md) | توثيق أو دليل أو بوابة تحقق |
| [planning/phase-07/handoffs/S06-to-P08.md](../../planning/phase-07/handoffs/S06-to-P08.md) | توثيق أو دليل أو بوابة تحقق |
| [planning/phase-07/predecessor-recheck.json](../../planning/phase-07/predecessor-recheck.json) | توثيق أو دليل أو بوابة تحقق |
| [planning/phase-07/predecessor/D029-MERGE_RECEIPT.txt](../../planning/phase-07/predecessor/D029-MERGE_RECEIPT.txt) | توثيق أو دليل أو بوابة تحقق |
| [planning/phase-07/predecessor/D029-merge-verification.json](../../planning/phase-07/predecessor/D029-merge-verification.json) | توثيق أو دليل أو بوابة تحقق |
| [planning/phase-07/predecessor/base-state.txt](../../planning/phase-07/predecessor/base-state.txt) | توثيق أو دليل أو بوابة تحقق |
| [planning/phase-07/steps/S01.md](../../planning/phase-07/steps/S01.md) | توثيق أو دليل أو بوابة تحقق |
| [planning/phase-07/steps/S02.md](../../planning/phase-07/steps/S02.md) | توثيق أو دليل أو بوابة تحقق |
| [planning/phase-07/steps/S03.md](../../planning/phase-07/steps/S03.md) | توثيق أو دليل أو بوابة تحقق |
| [planning/phase-07/steps/S04.md](../../planning/phase-07/steps/S04.md) | توثيق أو دليل أو بوابة تحقق |
| [planning/phase-07/steps/S05.md](../../planning/phase-07/steps/S05.md) | توثيق أو دليل أو بوابة تحقق |
| [planning/phase-07/steps/S06.md](../../planning/phase-07/steps/S06.md) | توثيق أو دليل أو بوابة تحقق |
| [planning/phase-07/verification.json](../../planning/phase-07/verification.json) | توثيق أو دليل أو بوابة تحقق |
| [planning/test-d029-closure-gates.ps1](../../planning/test-d029-closure-gates.ps1) | توثيق أو دليل أو بوابة تحقق |
| [planning/test-p02-gates.ps1](../../planning/test-p02-gates.ps1) | توثيق أو دليل أو بوابة تحقق |
| [planning/test-p03-gates.ps1](../../planning/test-p03-gates.ps1) | توثيق أو دليل أو بوابة تحقق |
| [planning/test-p04-gates.ps1](../../planning/test-p04-gates.ps1) | توثيق أو دليل أو بوابة تحقق |
| [planning/test-p05-closure-gates.ps1](../../planning/test-p05-closure-gates.ps1) | توثيق أو دليل أو بوابة تحقق |
| [planning/test-p05-gates.ps1](../../planning/test-p05-gates.ps1) | توثيق أو دليل أو بوابة تحقق |
| [planning/test-p06-closure-gates.ps1](../../planning/test-p06-closure-gates.ps1) | توثيق أو دليل أو بوابة تحقق |
| [planning/test-p06-gates.ps1](../../planning/test-p06-gates.ps1) | توثيق أو دليل أو بوابة تحقق |
| [planning/test-p07-gates.ps1](../../planning/test-p07-gates.ps1) | توثيق أو دليل أو بوابة تحقق |
| [planning/test-phase-gates.ps1](../../planning/test-phase-gates.ps1) | توثيق أو دليل أو بوابة تحقق |
| [planning/verify-p06-closure.ps1](../../planning/verify-p06-closure.ps1) | توثيق أو دليل أو بوابة تحقق |
| [planning/verify-p06.ps1](../../planning/verify-p06.ps1) | توثيق أو دليل أو بوابة تحقق |
| [planning/verify-p07.ps1](../../planning/verify-p07.ps1) | توثيق أو دليل أو بوابة تحقق |
| [planning/verify-phase.ps1](../../planning/verify-phase.ps1) | توثيق أو دليل أو بوابة تحقق |
| [planning/verify-roadmap.ps1](../../planning/verify-roadmap.ps1) | توثيق أو دليل أو بوابة تحقق |

إضافات D032 للقبول والإغلاق منفصلة في [فهرس الإغلاق](CLOSURE_FILES.md)؛ قائمة205 ملفًا أعلاه تخص تنفيذ المرحلة قبل الإغلاق.
