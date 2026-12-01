# Catalog — Application

Namespace: HawalekNow.Application.Modules.Catalog
Owner: Catalog

الأنشطة والتصنيفات والمنتجات والصور والنشر والسعر والتوافر لكل فرع.
حالات الاستخدام وعقود الوحدة عند الحاجة؛ عقود التواصل العامة في Contracts فقط.

قواعد الملكية والتواصل والمصادر في [حدود الوحدات](../../../../MODULES.md).
Commands/Queries وHandlers وValidators وDTOs للتجهيز والنشر والصور ودورة الحذف وإدارة Admin. Contracts تشمل IProductActivityChanges للانضمام إلى معاملة تغيير النشاط وIProductAccountFiles لنوايا الصور قبل cascade الحساب؛ لا Entities عابرة أو Save/Commit داخل العقد.
