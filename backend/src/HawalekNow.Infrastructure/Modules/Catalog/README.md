# Catalog — Infrastructure

Namespace: HawalekNow.Infrastructure.Modules.Catalog
Owner: Catalog

الأنشطة والتصنيفات والمنتجات والصور والنشر والسعر والتوافر لكل فرع.
تنفيذ عقود الوحدة والتكاملات عند الحاجة؛ لا يغير ملكية المجال.

قواعد الملكية والتواصل والمصادر في [حدود الوحدات](../../../../MODULES.md).
ProductService وProductImageService وProductLifecycleService وProductAdministration تشارك نواة التعديل والنسخ وUoW/Audit الحالية. تكوينات SQL وMigrations وCatalogTreeLock وعقود النشاط والصور وProductPurgeJob في هذه الوحدة. التخزين ومعالجة الملفات وOutbox تقنية Shared قائمة يعاد استخدامها، دون تغيير ملكية المجال أو معاملة ملفات مزعومة.
