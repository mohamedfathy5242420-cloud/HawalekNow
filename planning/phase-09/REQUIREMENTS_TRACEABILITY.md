# مطابقة المتطلبات بالمخرجات والأدلة

المرجعان هما Word المعتمدة وخطة Backend في جذر المستودع، دون تعديلهما. القرارات
D014 و D019 وما بعدها تفسر الحدود المعتمدة؛ المرجع التشغيلي D035 والحالة الحالية.
المصفوفة تخص Backend؛ نجاح API لا يثبت اكتمال الواجهة أو Maps أو الإنتاج.

| المتطلب | المخرج القابل للمراجعة | دليل التنفيذ وحدوده |
| --- | --- | --- |
| P09-S01 التقوية الأمنية | Cookies/CSRF/quotas/ملكية/ملفات/خصوصية/Logging/Audit وأسرار وحزم | [SECURITY_REVIEW](SECURITY_REVIEW.md)، S01-ci و 26 مجموعة أمان فعلية؛ لا شهادة شاملة |
| P09-S02 قاعدة البيانات والتعافي | قيود وفهارس و RowVersion ومعاملات و 33 migration ونسخ مستقلة | [DATABASE_REVIEW](DATABASE_REVIEW.md)،3 drills؛ SQL وحدها لا تكفي دون الملفات والمفاتيح |
| P09-S03 الرحلات |88 بند Postman على API/SQL/FTS/Mailpit فعلية | [JOURNEY_REVIEW](E2E_JOURNEYS.md)، زمن طويل في SQL/TimeProvider بلا backdoor؛ تجربة المستخدم Deferred |
| P09-S04 الأداء |5 HTTP workloads في تزامن 1/4 و 360 عينة و Jobs وخطط | [PERFORMANCE_REVIEW](PERFORMANCE_REVIEW.md)، thresholds معلنة مسبقًا؛ لا SLA |
| P09-S05 Clone جديدة | bootstrap وصور جديدة و CLI و HTTPS و non-root/read-only واستمرار | [CLEAN_ROOM_REVIEW](CLEAN_ROOM_REVIEW.md)، مقارنة أذونات حقيقية؛ لا موارد أصلية |
| P09-S06 التوثيق | OpenAPI/Scalar و Cookie/policies و CSRF/Correlation/errors ودليل تشغيل | [DOCUMENTATION_REVIEW](DOCUMENTATION_REVIEW.md)، walkthrough فعلية في بيئتين؛ الشرح Deferred |
| P09-S07 مراجعة RC | هذه المصفوفة و Known Issues والتقرير والتسليم المؤجل | [RC_REVIEW](RC_REVIEW.md)، التحقق الشامل نجح على5bc89de بإيصالات S07؛ CI رأس تعبئة التسليم مستقلة والاعتماد بشري |
| Word1: الاكتشاف والبيع الخارجي | API للقراءة والبحث والتواصل؛ لا checkout أو معاملات بيع | [SCOPE](../../docs/SCOPE.md)، Search/Product journey؛ الواجهة مؤجلة |
| Word2–3: فصل الأدوار والتسجيل و OTP والجلسات والحذف 30 يومًا | Identity و Policies وتفرد ضمن نوع الحساب وفق D014 ومعرّفات محجوزة | [IDENTITY_OPERATIONS](../../backend/IDENTITY_OPERATIONS.md)، اختبارات Authorization/Session/AccountLifecycle/OtpOutbox و S03 |
| Word3–4: Pending/Changes/Approve والمالك الواحد والفروع ونقاط الاستلام والاتصالات والمواعيد | Merchants و Admin policies و Draft/Publish وأهلية فعلية | [MERCHANT_OPERATIONS](../../backend/MERCHANT_OPERATIONS.md)، اختبارات Merchant/Store/Branch و S03؛ لا مستندات إلزامية جديدة |
| Word5: تصنيفات إدارية ومنتجات وصور وقوائم سعر/توافر لكل فرع | Catalog و LocalFileStorage ومعاملات RowVersion | [PRODUCT_OPERATIONS](../../backend/PRODUCT_OPERATIONS.md)، Product/Image/Listing/Trash tests و S03؛ الصور يعاد ترميزها |
| Word6–7: بحث عربي/إنجليزي ومرادفات و 1000 م وترتيب وصفحات وفروع مستقلة | Search/SQL geography و FTS و projection قابلة للتجديد | [SEARCH_OPERATIONS](../../backend/SEARCH_OPERATIONS.md)، Search tests و S03/S04؛ areaId لا تعطي Distance/Nearest |
| Word8: Favorites وبلاغات خاصة ومراجعة وإشعار | Favorites/Reports، قرار يدوي و PNG خاص و notification بلا هوية المبلغ | [P07_OPERATIONS](../../backend/P07_OPERATIONS.md)، ReportReview/Notification/Favorite tests و S03؛ إنشاء بلاغ آخر يعطي إيصالًا مستقلًا |
| Word9: Analytics وزائر مستقل ومجاميع للتاجر | Analytics صريحة من العميل و dedup في SQL والحفظ من المعاملة | [P08_OPERATIONS](../../backend/P08_OPERATIONS.md)، Capture/Dedup/MerchantAnalytics و S03؛ GET لا تسجل ولا دمج تاريخ أو إثبات مبيعات |
| Word10: بيانات مرجعية ثنائية اللغة و Seed محفوظة | Catalog/Locations/Search reference APIs و seed offline معلومة المصدر | [SOURCE](../../backend/src/HawalekNow.Infrastructure/Modules/Locations/SeedData/SOURCE.md)، ReferenceSeed tests؛ اكتمال كل المناطق غير مدعى |
| Word11: Admin و Audit وتعافٍ محمي | لا Admin module مستقلة؛ الصلاحيات داخل المالك و Contracts | [MODULES](../../backend/MODULES.md)، AdminOperations/OutboxRecovery/Audit/Atomicity tests؛ metadata آمنة فقط |
| Word12: Clean Architecture و Modular Monolith و.NET/EF/SQL | Domain→Application→Infrastructure/API وحدود الوحدات والطلبات المستقلة | [CODE_ORGANIZATION](../../backend/CODE_ORGANIZATION.md)،55 Architecture منها RequestHandlerLayoutTests بلا تخفيف |
| Word10/12: Angular و RTL/LTR و Maps | Deferred؛ تسليم تخطيطي فقط | [تسليم الواجهة](handoffs/S07-to-Frontend.md)، لا إنشاء أو تنفيذ Frontend |
| Word13–14: ما بعد RC والاستضافة والقرارات | Known Issues وخطة استضافة مؤجلة | [تسليم الاستضافة](handoffs/S07-to-Hosting.md)، ProductionReady غير ممنوحة |

تفاصيل الأدلة الآلية وحالتها ورؤوسها في [verification.json](verification.json).
لا تحول المصفوفة المراجعة البشرية أو الشرح المؤجل إلى Passed، ولا تعيد تصنيف
المحاولات الفاشلة. [ATTEMPTS](ATTEMPTS.md) تحفظ أسبابها وتصحيحاتها على رؤوسها.
