# Catalog — Api

Namespace: HawalekNow.Api.Modules.Catalog
Owner: Catalog

الأنشطة والتصنيفات والمنتجات والصور والنشر والسعر والتوافر لكل فرع.
Controllers ومدخل HTTP لحالات استخدام الوحدة عند تنفيذها؛ تركيب الخدمات في Program.

قواعد الملكية والتواصل والمصادر في [حدود الوحدات](../../../../MODULES.md).
ProductControllers وProductImageControllers وProductLifecycleController وProductAdministrationController تعرض Commands/Queries للتجهيز والنشر والصور وTrash والاسترجاع والتحكم الإداري. Cookie/CSRF والتحقق الحي في حالات الاستخدام؛ المسارات والأخطاء وحدود الملفات والمعاملات في [تشغيل المنتجات](../../../../PRODUCT_OPERATIONS.md). لا Business داخل Controller أوكشف لمفاتيح التخزين.
