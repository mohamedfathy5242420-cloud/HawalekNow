# ملكية الوحدات وحدود التواصل

قبول D034 بتاريخ 2026-12-15: P08 Approved تقنيًا عند `efe261bbff0d063aaff51843ed19e97fe2d1ebfe`، وإغلاقها وReady/Squash لـPR16 مأذونان بعد البوابات وCI رأس الإغلاق. الدمج وما بعده Pending، وتسليم P09 Draft حتى بوابته وP09 NotStarted دون تنفيذ. التجربة والشرح Deferred وLearning البشرية Pending؛ القياس بأحداث الواجهة الصريحة، والبريد Mailpit للتطوير فقط والتكرار الخارجي ممكن، والاحتفاظ النهائي قرار مستقل. [سجل الإغلاق](../planning/phase-08/CLOSURE.md). الفقرات الأقدم أدناه تاريخية.

P08 وفق D033: Analytics تملك أحداث القياس ونوافذ التكرار والتجميع المباشر. Catalog تقدم `ICatalogAnalyticsSource` كحقائق منتجات بدائية قابلة لتركيب SQL، وFavorites تقدم `IFavoriteCounts` كأعداد فقط وتستدعي `IAnalyticsFavoriteCapture` عند إضافة فعلية داخل معاملتها. Merchants وIdentity تملكان فحص المتجر والحساب الحالي؛ لا Entities أو تنفيذ وحدة يعبر الحدود ولا هوية زائر في رد التاجر. حدث ReportValidated داخل Reports يستهلكه معالج Application عبر عقد Notifications داخل معاملة القرار، مع بقاء Outbox وHangfire وAudit خدمات تقنية قائمة. التفاصيل والحالة الفعلية في [تصميم P08](../planning/phase-08/DESIGN.md) و[تشغيلها](P08_OPERATIONS.md)؛ اعتماد المرحلة Pending، والفقرات السابقة أدناه سجل تاريخي.

P07 وفق D031: Favorites تملك المفضلة، وReports تملك البلاغ والمرفق والمراجعة، وNotifications تملك نية الإشعار وتسليمه. Catalog/Merchants تملكان المحتوى وأهليته، وIdentity تملك الحساب والتأكيد والصلاحيات. التواصل عبر Contracts صريحة دون Entities أو Infrastructure عابرة أو Admin Module. [التصميم](../planning/phase-07/DESIGN.md) و[التشغيل](P07_OPERATIONS.md). الأوصاف الأقدم تاريخية.

تنفيذP06 وفق D027: Search تملك Documents والتطبيع وFTS وترتيب الاكتشاف. عقود CatalogSearchSource وMerchantSearchSource وLocationSearchSource وAccountSearchAccess نماذج قراءة بدائية قابلة لتركيب استعلامSQL داخلDbContext الواحد؛ لاEntity أوتنفيذ وحدة يعبر الحدود. كل وحدة تلتقط تغييراتها، والـinterceptor التقني يحفظ نيةSearch.Refresh.v1 المشفرة معSaveChanges نفسها؛ SearchRefreshHandler تستخدم العقود لتحديث الإسقاط. الأهلية والأسعار والتوافر والموقع تقرأ حية قبلpagination؛ [التصميم](../planning/phase-06/DESIGN.md). سجلات الملكية الأقدم محفوظة.

OwnerStep: P01-S03
Updated: 2026-12-01

تحديث P05-S09: Catalog تملك المنتجات والصور وListings والنشر والإخفاء الإداري وTrash والاسترجاع وpurge. Merchants تملك وصول المالك وAdmin وأهلية Store/Branch وصيانة قفل المالك؛ Identity تملك الحساب والجلسات وOTP. العقود بدائية داخل UoW القائمة، والتغيير وAudit والنوايا تحفظ معًا. خدمات الصور والتخزين الحالية تعاد الاستفادة منها مع تعويض محافظ عند Commit المبهمة. سجلات التأسيس وP04 التالية تاريخية؛ [تشغيل المنتجات](PRODUCT_OPERATIONS.md) يصف العقود الحالية.

تحديث P04-S07: Merchants تملك المتجر والفروع والمواعيد وطلبات النشاط والإدارة المدققة؛ Identity تملك الجلسات والبريد، وCatalog تملك الأنشطة والتصنيفات ودورة المنتجات المستقبلية، وLocations تملك الدليل الإداري. لا وحدة Products جديدة. تحققت S01–S07 محليًا مع597 اختبارًا، وتثبت [مراجعة P04](../planning/phase-04/PHASE_REVIEW.md) و[تقرير التسليم](../planning/phase-04/DELIVERY_REPORT.md) الأدلة وحالة CI. تعليقات غياب الأنواع أدناه تخص سجل التأسيس التاريخي.


تحديث P02-S01 بتاريخ 2026-11-10: أضيف AccountType في Domain.Identity وApplicationUser المعتمد على ASP.NET في Infrastructure.Identity؛ MerchantAccount وتكوينه وخدمة حساب التاجر داخل Merchants. أول عقد فعلي IMerchantAccounts وMerchantAccountInfo في Application.Merchants.Contracts لا يكشف Entity. Shared.Persistence التقني يملك DbContext واحدًا وUoW، ويكتشف تكوينات الوحدات دون مرجع إلى أنواعها؛ لا Repository عام. الاختبارات تتحقق من المعاملة المشتركة ومنع الكتابة القديمة على SQL. تفاصيل الاستخدام والتحقق في [S01](../planning/phase-02/steps/S01.md) و[التصميم](../planning/phase-02/DESIGN.md). عبارات «لا أنواع/عقود بعد» في وصف التأسيس أدناه تاريخية؛ قواعد الملكية والاعتماد نفسها لم تتغير.

المصدر: [المتطلبات المعتمدة](../Hawalek_Now_Approved_Requirements_AR.docx)، الأقسام المذكورة أدناه؛ [خطة التنفيذ](../Hawalek_Now_Backend_Master_Execution_Plan_AR.docx)، P01-S03 ومراحل P02–P08؛ [القرارات](../docs/DECISIONS.md)، D001 وD003/D004 وD010/D011. هذه خريطة ملكية تشمل وظائف منفذة وأخرى مخططة؛ تحدد أقسام التحديث سجلات التنفيذ، ولا يعني الجدول تنفيذ مراحل P05–P08.

| Module | الملكية والمسؤولية | المصدر والحد الفاصل |
| --- | --- | --- |
| Identity | حساب الدخول وEmail/Password وتأكيد البريد وOTP والجلسات وصلاحيات Admin | المتطلبات 2–3 و11؛ P02؛ D005/D010/D011. لا يملك MerchantAccount أو موافقة التاجر |
| Merchants | MerchantAccount وحالات اعتماد التاجر والمتجر والفروع ونقاط الاستلام والمواعيد ووسائل الاتصال | المتطلبات 3–4؛ P02-S01 وP04؛ D010. تنفيذ نموذج حساب التاجر في P02 لا ينقل ملكيته إلى Identity. لا يملك أسعار المنتجات لكل فرع |
| Catalog | الأنشطة والتصنيفات والمنتجات وصورها ودورة النشر وProductListing بسعر وتوافر لكل فرع | المتطلبات 5؛ P03-S01/P03-S02 وP05. الفرع نفسه مملوك لـMerchants؛ Locations يملك التقسيم الإداري للمكان |
| Locations | المحافظات والمدن والمناطق والتسلسل الإداري والبيانات المرجعية الجغرافية ثنائية اللغة | المتطلبات 6 و10؛ P03-S03/P03-S04. موقع الفرع وبياناته في Merchants؛ حساب النطاق والمسافة للنتائج في Search |
| Search | اكتشاف المنتجات والمتاجر والتصنيفات والتطابق والترتيب والنطاق والمسافة والمرادفات المدارة إداريًا | المتطلبات 6 و10–11؛ P03-S05 وP06. لا يملك المنتج أو المتجر أو التصنيف؛ يقرأ عبر عقود التطبيق عند تأسيسها |
| Favorites | حفظ المنتجات والمتاجر وقائمتا العميل المستقلتان وملكية المفضلة | المتطلبات 8؛ P07-S01/P07-S02؛ D011. لا حجز أو شراء أو نسخ ملكية العناصر المحفوظة |
| Reports | بلاغات المنتجات ونقاط الاستلام والأسباب والمرفقات وخصوصية المبلغ والمراجعة اليدوية | المتطلبات 8 و11؛ P07-S03/P07-S04/P07-S05؛ D011. إجراء الإخفاء أو التعليق ينفذ داخل الوحدة صاحبة المحتوى، ولا ينفذ تلقائيًا بسبب عدد البلاغات |
| Notifications | الإشعارات التشغيلية للمستخدم والتاجر المنصوص عليها، ومنها إشعار البلاغ الصحيح | المتطلبات 8؛ P07-S06؛ D011. Identity يظل صاحب OTP وقواعد التأكيد والاسترجاع؛ نقل رسالة أو إرسال بريد لا ينقل ملكية العملية إلى Notifications |
| Analytics | أحداث الظهور والمشاهدات وPhone/WhatsApp والمفضلة والأرقام المجمعة والتتبع المجهول | المتطلبات 9؛ P08-S05/P08-S06/P08-S07؛ D011. لا يدمج النشاط المجهول بالحساب لاحقًا؛ لا هوية زائر للتاجر، ولا احتساب الاتجاهات في لوحة التاجر |

عمليات Admin الخاصة بالموافقات والتصنيفات والمرادفات والبلاغات والمحتوى والإحصاءات موجودة في الوحدة صاحبة البيانات. Admin صلاحية داخل Identity وليست Module. Audit يسجل فعل الإدارة؛ لا يملك العملية التجارية. الخدمات التشغيلية مثل Outbox وHangfire وLogging والتخزين ليست وحدات تجارية جديدة؛ تتأسس في توقيتها المحدد في Q003-01 إلى Q003-06.

## تأسيس P03 المتحقق

تحديث S04–S07: Catalog تملك الأنشطة ومفاتيحاستيرادها، وLocations تملك المصدرالمثبت وSeed ومفاتيحها؛ التواصل عبرIInitialActivities فيApplication.Catalog.Contracts داخلUoW واحدة. Search تملكSynonymGroup/Term وإدارتها فقط. GeoPoint مفهومتقني مستقل فيDomain.Shared.Geography والتحويلNTS/EF فيInfrastructure.Shared.Geography؛ مستهلكهالمنتظرP04-S04 ولاكيانإنتاجي أضيفلههنا. Cache الاختيارالعامةلهاعقدSnapshot محدودفيApplication.Shared وتنفيذIMemoryCache فيInfrastructure.Shared؛ Decorators الوحدةتعيدDTOs الخاصةبها، والإدارةتبطل بعدCommit. [سياسة الذاكرة](REFERENCE_CACHE.md) و[حزم geography](P03_DEPENDENCIES.md). لا تغييرملكيةالأعمال أوطبقاتالإنتاج أوحساباتP02.

تحديث S03: Locations تملك Governorate وCity وArea وعقود الإدارة والاختيار، وschema locations. FK مركبة للمدينة والمحافظة تحمي المنطقة من زوج غير متطابق؛ لا مرجع إلى Entities في Catalog أوMerchants. إدارة Catalog وLocations تستخدم محدد المعدل التقني ReferenceDataRateLimits في Api.Shared.Security، دون نقل ملكية البيانات إلىShared أوتغيير سياسات Identity. لا Seed أوgeography أومرادفات أوCache منفذة في هذا التحديث؛ لكل منها خطوتها التالية.

P03-S01 أضاف Activity وCategory وقواعد الأسماء في Domain.Catalog وتكويناتها في Infrastructure.Catalog؛ schema catalog ومفاتيح الأنشطة والأشقاء والانتماء للنشاط. [تصميم P03](../planning/phase-03/DESIGN.md) يحدد بقية كيانات Locations وSearch وخدماتها؛ لا نقل ملكية أو مدخل عام لجداول الوحدات. لا منتجات أو متاجر أو فروع ضمن P03. عبارات عدم وجود أنواع في سجل P01 أدناه تاريخية، وحدود الاعتماد نفسها ملزمة.

## الطبقات والمجلدات وNamespaces

داخل كل مشروع إنتاج توجد `Modules/<Module>/README.md` لتثبيت المجلد وNamespace `HawalekNow.<Layer>.Modules.<Module>`. اختيار `<Layer>` من Domain وApplication وInfrastructure وApi فقط. الـREADME يحجز Namespace ويحدد دور الطبقة؛ لا أنواع compiled في الوحدات حاليًا، ولا Marker أو Base classes لإعطاء مظهر تنفيذ غير موجود.
أي ملف C# لاحق داخل مجلد الوحدة يعلن Namespace مطابقًا لمسار المجلد؛ Namespace فرعي يعني مجلدًا فرعيًا مطابقًا. لا يسمح بتعريف نوع الوحدة في جذر المشروع أو وحدة أخرى. لا يغير namespace مكان ملكية البيانات. الـProject References الحالية ثابتة:

| المشروع | يعتمد على |
| --- | --- |
| Domain | لا مشاريع إنتاج |
| Application | Domain فقط |
| Infrastructure | Application وDomain |
| Api | Application وInfrastructure |

`Api/Program.cs` هو composition root الحالي؛ يركب خدمات Application وInfrastructure. يُستثنى من قاعدة مجلد الوحدة وNamespace فقط، لكنه يخضع لفحص مراجع الطبقات؛ ليس منفذًا لنقل Business logic إلى Api أو للوصول المباشر إلى Domain.

## قواعد التواصل وملكية الكود

- Domain الخاص بوحدة يعتمد على Domain نفس الوحدة والمشترك المثبت عند وجوده؛ لا يعتمد على Domain وحدة أخرى أو نوع Application.
- Application الخاص بوحدة يستخدم Domain نفس الوحدة وأنواع تطبيقها. التواصل مع وحدة أخرى يتم عبر عقود صريحة في `Application/Modules/<Owner>/Contracts` وNamespace المناظر `.Contracts` فقط. العقود مملوكة للوحدة المقدمة وتعرض بيانات مستقلة عن Entities أو Infrastructure؛ لا مسار Contracts مفتوحًا في Domain أو Infrastructure أو Api.
- Infrastructure ينفذ عقود الوحدة ويستخدم Domain وApplication الخاصين بها؛ لا يصل لتنفيذ Infrastructure أو Domain وحدة أخرى. عند احتياج عقد وحدة أخرى، يستخدم عقد Application الصريح نفسه دون تجاوز الملكية.
- Api الخاص بوحدة يستخدم Application نفس الوحدة وعقود Application العامة للوحدات الأخرى عند الحاجة، وليس أنواع Domain أو تفاصيل Infrastructure. تركيب الخدمات في Program هو المكان المخصص للاعتماد على Infrastructure.
- عند تأسيس P01-S03 لم تكن Contracts موجودة؛ تنشأ الآن عند وجود الاستخدام الفعلي في الوحدات المالكة. لا Interfaces أو DTOs افتراضية أو Commands/Queries أو Events شكلية. ينشأ العقد عند وجود استخدام حقيقي ويُراجع كشفه للبيانات والصلاحيات. الاختبارات تحفظ موضعه وقواعده للمستقبل، ويثبت تحقق P02–P04 التواصل الفعلي عبر العقود اللازمة فقط.
- تغيير بيانات وحدة يتم داخل حالاتها وعقودها، لا بالتعديل المباشر على Entity أو Repository وحدة أخرى. D003 يثبت DbContext واحدًا وSchemas منطقية؛ الوحدة ليست قاعدة بيانات أو Transaction مستقلة. D004 يحدد حد المعاملة لكل Use Case عند تنفيذه، وOutbox عند الحاجة وفق قرارات التوقيت؛ لا Bus أو Orchestrator عام هنا.

مثال الملكية المؤسس والمطبق في P04 للمتجر والفروع: Identity يثبت تأكيد البريد؛ Merchants يملك Pending/Approved. التاجر المؤكد وPending يستطيع الدخول وتجهيز بياناته، لكن المتجر والفروع والمنتجات لا تظهر للجمهور قبل Approved وفق D010. تطبق Merchants بوابة الظهور الحالية، ويجب أن تستهلكها حالات منتجات P05 المستقبلية دون نسخ منطق اعتماد التاجر إلى Shared أو Search أو Catalog.

## المشترك الحقيقي

المشترك مسؤولية تقنية أو مفهوم مستقل عن أي وحدة، له احتياج مثبت وقرار وملكية واضحة؛ تشابه أسماء أو استخدام نوع في وحدتين لا يكفي. Entity أو قاعدة اعتماد التاجر أو التصنيف أو OTP تظل في وحدتها. لا تجريدات EntityBase أو RepositoryBase أو Result أو IClock أو IFileStorage جديدة في P01-S03.
P01-S03 لم تضف Shared؛ أضافت P01-S04 المشترك التقني المثبت أدناه، ثم أضيف التخزين اللازم في P04-S03. عند إثبات الحاجة في خطوة لاحقة، يمكن إنشاء `Shared` داخل الطبقة المناسبة فقط مع Namespace `HawalekNow.<Layer>.Shared`؛ لا مشروع Shared جديد. المشترك لا يعتمد على Modules، والوحدة تعتمد على Shared باتجاهات الطبقات نفسها فقط. كل إضافة تذكر مستهلكها الحقيقي واختبارها وقرارها، ولا تفتح الباب لنسخ أنواع وحدات إليها.
Result/ProblemDetails في P01-S05، Persistence في P02-S01، Audit في P04-S02، وIFileStorage في P04-S03 وفق القرارات؛ لا يبدأ أي منها هنا. SDK والمعمارية ثابتان وDocker مؤجل إلى P01-S06 وفق D009 وليس Passed.

## ما يحميه الفاحص وحدوده

[ModuleBoundaryTests](tests/ArchitectureTests/ModuleBoundaryTests.cs) تستخدم [ModuleBoundaryInspector](tests/ArchitectureTests/Fixtures/ModuleBoundaryInspector/ModuleBoundaryInspector.cs) لفحص قائمة المجلدات وNamespaces الموثقة، وكل مصدر C# فعلي خارج bin/obj، وتطابق Namespace مع ملكية مساره. تستخدم Roslyn compiler من الـSDK المثبت لتحليل الرموز والأنواع ومراجعها بما فيها الأسماء الكاملة وaliases وglobal usings والوراثة وAttributes وGenerics وتواقيع الأعضاء. لا PackageReference جديد؛ اعتماد compiler محصور في مشروع الاختبارات ومساراته مشتقة من MSBuildSDKsPath.
فحص الطبقات يحمي source dependencies أيضًا، بما فيها وصول Api المباشر إلى Domain عبر مرجع transitive. العقود العابرة للوحدات محصورة في Application Contracts؛ لا تكشف Entities حتى في نفس الوحدة. مصادر مخالفة سليمة compilation في نسخ ذاكرة معزولة تثبت الرفض، والمصدر الحقيقي لا يعدل. baseline سليم قبل كل تجربة، وتجارب سماح تثبت أن العقد الصحيح واتجاهات الطبقات الطبيعية مقبولان.
هذا فحص static مع compilation تحليلي داخل الاختبارات، وليس MSBuild بديلًا؛ Restore وBuild وفحوص ProjectReference/Assembly المستقلة تظل مطلوبة. لا يثبت SQL أو runtime workflows أو صحة الأعمال أو reflection/dynamic/string-based access أو queries على جداول وحدة أخرى؛ تضاف اختبارات مناسبة عند وجود الاستخدام. المجلدات لا تصنع عزل Assemblies، والوحدات لا تحتوي وظائف بعد. IntegrationTests تختبر CQRS وDI والتسجيل وHTTP middleware في S04؛ UnitTests لم تضف اختبارات بعد.

## المشترك التقني المؤسس في S04

OwnerStep: P01-S04؛ D002/D006 وQ003-05. لا تغيير لملكية الوحدات أو D010/D011.

| الموضع | المسؤولية | المستهلك الفعلي ودليل الحاجة |
| --- | --- | --- |
| Application/Shared/DependencyInjection.cs | تسجيل MediatR وValidators وترتيب Behaviors | Api/Program.cs يستدعي AddApplication؛ IntegrationTests تستدعي نفس التسجيل مع assembly الاختبارات |
| Application/Shared/Behaviors | Validation وLogging وPerformance لكل Send | MediatR DI يبنيها فعليًا في 18 اختبار تكامل؛ production host مسجل لكن لا Business requests بعد |
| Application/Shared/Diagnostics | CorrelationContext scoped وtemplates تقنية ثابتة | LoggingBehavior يستهلك context وPerformanceBehavior يستهلك templates؛ Api middleware يهيئ context وfilter يستخدم المخطط |
| Api/Shared/Diagnostics | HTTP correlation وSerilog sink policy | Program يركب middleware وإعداد السجل؛ IntegrationTests تختبرهما دون endpoints إنتاج |

Application يستخدم ILogger abstraction ولا يعرف Serilog أو HttpContext؛ Api يربط implementation. CorrelationContext مفهوم تقني scoped ذو استخدام فعلي في middleware والـPipeline، دون interface بلا implementation. Shared لا يعتمد على Modules؛ لا Domain Shared أو Infrastructure Shared أو مشروع جديد. الأمثلة والـHandlers والـValidators التجريبية في IntegrationTests فقط. لا Contracts تجارية أو معاملات أو تخزين.
فاحص المعمارية عالج namespace nullable للرموز المركبة من Roslyn مع استمرار فحص TypeArguments وContainingType؛ تجارب tuple سليمة ومخالفة تثبت استمرار المنع. قواعد الطبقات والوحدات لم تخفف.

## المشترك التقني المؤسس في S05

OwnerStep: P01-S05؛ D002 وQ003-05. Application/Shared/Results يملك Result وResult<T> وErrorKind/Error بدون HTTP؛ Api/Shared/Errors مستهلكه الحقيقي ويحوّله إلى IActionResult وProblemDetails. IExceptionHandler وMVC factory وstatus pages تقنية HTTP داخل Api فقط، وتستخدم CorrelationContext scoped الموجود. UnitTests تختبر invariants، وIntegrationTests تستعمل handlers/controllers داخل test assembly فقط عبر TestServer وتسجيل الإنتاج نفسه؛ لا اختبار assembly في Program. Domain/Infrastructure ووحدات Business بلا إضافات؛ لا تغيير للـProjectReferences أو قواعد الفاحص المعماري.
Api/Shared/Diagnostics/RemoveHostMetadata يحذف RequestId/RequestPath/ConnectionId/ActionId/ActionName المضافة من scopes الخاصة بـASP.NET قبل فلتر S04؛ قائمة الأحداث والخصائص المسموحة لم تتوسع. الرفض للأسرار والخصائص الأخرى والاستثناءات محفوظ، ولا HTTP metadata في السجل. السجلات العامة محجوبة والتشخيص التشغيلي غير مكتمل.

## المشترك التقني المؤسس في S07

OwnerStep: P01-S07؛ D001/D006 وQ003-05. Api/Shared/Routing يطبق بادئة api/v1 على Controllers ويرفض المسارات المطلقة؛ Api/Shared/Health يملك Controller فحص حياة التطبيق باستخدام HealthCheckService، دون اعتماد على Domain أو Infrastructure أو فحص SQL/البريد. Api/Shared/OpenApi يضبط وصف العقود الفعلية وCorrelation والاستجابة الآمنة في المستند. Program هو المستهلك الفعلي ويسجل الخدمات والبوابة Development فقط؛ الاختبارات تشغل Program عبر WebApplicationFactory. Logger لكل Host مملوك له مع preserveStaticLogger: true، ولا تغيير لمخطط Logging أو الفلتر. لا تعديل لقواعد المعمارية أو إضافة في الطبقات الأخرى أو ملكية الوحدات؛ probes والـControllers الوهمية في الاختبارات فقط وخارج مستند الإنتاج. [شرح الحدود والعقود](API_EXPLORATION.md).


## تأسيس P04-S01/S02

Merchants تملك انتقالات اعتماد التاجر وقرارات الإدارة وإعادة الإرسال وحقول آخر مراجعة، دون امتلاك تأكيد البريد والجلسات. IAccountAccess فيApplication.Identity.Contracts يعرض حقائق Identity الضرورية فقط، وينفذه AccountAccess داخل Identity؛ FindForMutationAsync يستخدم قفل حالة Identity القائم ويتطلب Transaction يملكها المستدعي. MerchantReviewService يملك المعاملة الخارجية والحالة وAudit، ولا يستدعي معاملات مستقلة عبرMediatR.

AuditEntry فيDomain.Shared.Auditing مفهوم تقني محدود الحقول، وتكوينه فيInfrastructure.Shared.Auditing عبرDbContext الحالية. المستهلك الفعلي MerchantReviewService؛ تكتب الحالة والسجل معًا قبلCommit. actor/target معرفات مستقلة دون حذف متتابع لحفظ التاريخ، ولا تصويرEntities أوOTP أوTokens أوPasswordHash، ولا تغيير لسياسةLogging. [دليل التشغيل والعقود](MERCHANT_OPERATIONS.md). تعاد تغطية Audit العامة وinterceptors فيP08-S04 وفقQ003-03.

## تأسيس S03

Merchants تملكStore وبياناته ونشاطه الرئيسي وإدارة اللوجو. لا مرجع إلىEntity منCatalog أوIdentity؛ IActivityDirectory عقدCatalog لقراءة نشاط متاح تحت قفلCatalog داخل UoW الخارجية، وIAccountAccess عقدIdentity للتحقق الحي وقفل حالتها. FK فعلي primitive بينmerchants.Stores.ActivityId وcatalog.Activities.Id فيMigration العامة يمنع حذف المرجع، دونnavigation عابر للوحدات. Store-Account علاقةداخلMerchants وUnique يضمن متجرًا واحدًا.

IFileStorage فيApplication.Shared.Storage ومنفذLocalFileStorage وdecoder والصلاحيات والقفل فيInfrastructure.Shared.Storage. Outbox primitives فيShared مستقلة عن تشغيلHangfire؛ Profile removal يؤجل طلبها حتى وجود ملفات تجارية، ويكتب نية حذفها داخل معاملةPurge القائمة. StoreService تملك معاملةSQL واحدة للتغيير وAudit وOutbox؛ الملف يكتب قبل المرجع، والتعويض يعيد فحصSQL بعدفشلCommit المحتمل. لا اعتمادمتبادل بينالوحدات أوتصويرEntities فيAudit. Shared لا تعرفStore؛ LogoCleanup وconsumer وreconciliation job فيMerchants وتستعملالعقد التقني. [العقود والتشغيل وحدودالفشل](MERCHANT_OPERATIONS.md) و[الحزمة والإشعارات](P04_DEPENDENCIES.md).

## تأسيس S04

Merchants تملكMerchantBranchللفرع/نقطةالاستلام وGeoPointوقنواتالاتصالالاختيارية. IAdministrativeDirectory فيApplication.Locations.Contracts عقدLocationsللمسارالإداريالمتاح تحتقفلSharedحتىCommit؛لاEntityأوnavigationعابر. UniqueIndexالمملوكةلـLocations تدعمFKمركبةprimitiveفيMigrationالعامة، فتحميArea/City/Governorate منالكسر. تبقىإعادةإسنادAreaغيرالمستخدمةممكنةعبرواجهتهاالمالكة. GeographyPointMappingالتقنيةفيSharedتستهلكفعليًا منMerchants دونNTSفيDomain/Application، وكلسياقاتSQLالاختباريةأصبحتUseNetTopologySuite. BranchServiceتملكUoWواحدةللتغييروAudit؛لاEvent/Job/Outboxجديدةبلا حاجة. [دليلالمساراتوالمراجع](MERCHANT_OPERATIONS.md).

## تأسيس S05

WeeklyHours قيمة غير قابلة للتعديل الجزئي فيDomain.Merchants، بقواعد أسبوع كامل وفترات ومنع التداخل وحساب زمني عبر TimeZoneInfo/Africa/Cairo. تستخدم BranchService حقن TimeProvider وتحسب الحالة في وقت القراءة دون تخزين openNow متقادم أوJob دوري. HoursInput فيApplication يتحقق من عقد HH:mm ويحوله إلىقيمةDomain، وWeeklyHoursJson فيInfrastructure وحدها تملك تحويل JSON الخاص بـEF. تحفظ الساعات ضمن صف MerchantBranch وRowVersion وAudit والمعاملة الحالية. لا EF أوJSON أوNTS أوحزم جديدة فيDomain/Application، ولا علاقة بالبحث أوبالمنتجات المؤجلة إلىP05/P06. [العقد وسياسة DST](MERCHANT_OPERATIONS.md#s05-weekly-hours).

## تأسيس S06

Merchants تملكStoreActivityChange وطلبها ومراجعتها. يستخدمActivityChangeService عقديIdentity وCatalog القائمين داخل معاملته الخارجية، وتبقىحمايةFK للأنشطة primitive فيMigration العامة. الطلب لايعدلStore.ActivityId، والقبول يحدّثStore والقرار وAudit قبلCommit واحدة معنسختيهما. رفض الطلب لا يغير النشاط. لا تنفيذ منتجات أوحزمة أوعقد no-op أوEvent/Job جديد؛ [نقطة تكاملP05](MERCHANT_OPERATIONS.md#s06-main-activity-changes) تتطلبإضافةتأثيرالمنتجاتالمستقبلي إلىهذهالمعاملةواختباره قبلتمكينها، وليستادعاءتنفيذهفيP04.

## تأسيس S07

StoreAdministration وعقدها فيApplication.Merchants يقدمان مساراتAdmin المحدودة وقراءةAudit وأفعالStore. تستخدم تفاصيلالمتجر واللوجو والفروع نواةالحالاتالموجودة فيStoreService/BranchService معبوابةAdmin داخل المعاملة نفسها، دون تكرار قواعدالتخزين أو معاملةمتداخلة. تبقىالهويةوالأقفال مملوكة لـIdentity، والبيانات والمراجعة لـMerchants. تفصل علامةتعليقStore عنتعليقMerchantAccount المؤثرعلىالدخول، وتوحدMerchantStoreAccess أثرالحالة علىكل القراءاتالعامة وتعديلاتالمالك. enum العقود فيApplication يحوَّل إلىenumDomain داخلInfrastructure؛لااعتمادمباشرمنControllers علىDomain. [العقود والحالات وحدودالمعاملة](MERCHANT_OPERATIONS.md#s07-store-administration).

## P05-S01 — نموذج المنتج وبيانات الصور

Catalog تملك Product وProductImage ودورة المنتج؛ لا وحدة Products جديدة. ProductText يحفظ Name وDetails وNotes كلًا في عمود Unicode واحد يختار التاجر لغته. الاسم والتفاصيل مطلوبان والملاحظات اختيارية، مع حدود تخزين200/4000/2000؛ لا حد أدنى تجاري زائد. يبدأ المنتج Draft، ولا تضاف عملية نشر قبل سياسة S04.

ProductConfiguration وProductImageConfiguration داخل Catalog؛ HawalekDbContext وUnitOfWork دون تغيير. علاقة Category داخل الوحدة مقيدة الحذف. FK Store primitive في Migration العامة دون Entity أوnavigation عابر. صور metadata تابعة للمنتج، مع خمسة مواضع فريدة وصورة رئيسية فريدة ومفتاحين داخليين مستقلين للعرض وthumbnail. لا ملفات فعلية أوHTTP في S01؛ S05/S06 توسع التخزين المؤسس بدل تكراره. يظل RowVersion على المنتج حد تعارض تعديل المجموعة، ويجب على خدمات الصور اللاحقة لمس صفه داخل المعاملة نفسها.

## P05-S02 — سعر وتوافر الفرع

Catalog تملك ProductListing؛ ProductId/StoreId يشيران إلى مفتاح مركب للمنتج داخل الوحدة، وBranchId/StoreId يشيران إلى مفتاح مركب تملكه Merchants عبر FK primitive في Migration العامة. هذا يمنع عبور المتجر حتى عند تجاوز حالة الاستخدام. Unique(ProductId,BranchId) يمنع التكرار؛ RowVersion مستقل لكل Listing وdecimal(18,2) غير سالب وثلاث حالات توافر. لا عروض أوخصومات أوكمية مخزون. المنتج يحذف Listings التابعة له، والفرع المرتبط محمي بـNoAction حتى تعالج حالة الاستخدام قواعد النشر والمراجع. أضيف المفتاح البديل إلى تكوين Branch داخل وحدته المالكة، دون Entities أوnavigations عابرة أوDbContext جديدة.

## P05-S03 — حالات استخدام Draft

IStoreContentAccess في Application.Merchants.Contracts تعرض حقائق مملوكة لـMerchants عن الملكية والحالة الحية والمتجر والفرع، ومنفذها StoreContentAccess ينضم إلى UoW الخارجية عبر MerchantStoreAccess وIAccountAccess القائمة. Catalog لا ترى Entity منMerchants أوIdentity. ProductDraftService تملك المعاملة وتحفظ Product/Listing وAudit معًا، وتتحقق من Category وآبائها داخل وحدتها تحت CatalogTreeLock. بناء DTO بعد Save وقبل Commit يتجنب قراءة SQL جديدة بعد نجاح Commit. لا Event أوJob أوOutbox جديدة لهذه التغييرات.

Controllers في Api.Catalog وCommands/Handlers/Validators في Application.Catalog. الهوية منCookie/Sub والسياسة VerifiedMerchantSetup، ويعيد التحقق داخل الخدمة منعًا لتجاوزController أوالصلاحية القديمة. RowVersion على المنتج وListing، وتفرض الخدمات UPDATE حتى عند ثباتTimeProvider؛ لا زيادة مصطنعة فيLastUpdatedAt. DTO الصور يستبعد مفاتيح التخزين. [دليل المنتجات](PRODUCT_OPERATIONS.md) يشرح العقود الحالية، وقد نجح تحقق S03 المركز23 حالة مع Build0/0 وFormat verification؛ اعتماد المستخدم وV4 Pending.

## P05-S04 — سياسة النشر وتكامل النشاط

ProductPublicationFacts وسياسة ContentReady فيDomain.Catalog، وProductService/عقد IProductService في طبقتيهما المالكتين بعد توسيع Draft إلىPublished. تقرأ Catalog أهلية Store/Branch عبر IStoreContentAccess المملوكة لـMerchants؛ لا Entity أوDTO تنفيذ عابر. عامة المنتج تعيد التحقق الحي وتستبعد مفاتيح الملفات ونسخ التعديل. تبقى صور S04 metadata اختبارية إلى S05/S06.

IProductActivityChanges عقدCatalog ينفذه ProductActivityChanges داخل UoW المستدعي. ActivityChangeService فيMerchants يستدعيه قبل Save/Commit مراجعة النشاط، مع تحويل غير المتوافق إلىDraft وAudit لكل منتج. لا Event مؤجل أومعاملة متداخلة أونقطة no-op. اختبارات SQL تثبت rollback بعد Save للمتجر والطلب والمنتج والسجلين، وتعارض RowVersion وتزامن نشر/تعديل عبر أقفال الحالة القائمة. حفظ النية القديمة أثناءPending والرفض مثبت.

## P05-S05 — متغيرات الصور الآمنة

IFileStorage فيApplication.Shared.Storage توسعت إلىStoredProductImages بdisplay/thumbnail، وLocalFileStorage وLogoImageDecoder المشتركتان تعيدان استعمالdecoder/policyوالكتابةوالmanifestوالصلاحيات. لاEntityCatalogفيShared، ولا Magick.NETفيDomain/Application، ولا تخزينمنتجاتمكرر. حدLogo2MiB/2048 محفوظ، وProduct8MiB/4096 ثم1600/320. EXIFوالتعليقاتتحذفبعدتصحيحالاتجاه وقبلPNGمُعادترميزه. الكودراتتبقىJPEG/PNGفقط؛ fixtureJPEGاستُبدلتبPNGمستقلةلتجنبcoderXCالمحظوردونتوسيعالسياسة.

المعالجةserializedبمافيهabuffering، وAreaNativeتأخذ4097² كهامشcacheحتىينجحالمدخل4096²معDisk0وMemory128MiB. سقفالأبعادالتطبيقي4096واللوجو2048يُفحصانقبلالبكسلاتوبعدها. كتابةزوجالملفاتقدتفشلجزئيًا؛ S06تستهلكالواجهةمعRegistryالمراجعونواياالحذفوالتعويضالآمنعندCommitمبهم. لا JobأوEventجديدةفيS05.

## P05-S06 — مراجع الملفات وربط الصور

IStoredImageReferences في Shared لا تعرف Entities. كل من ProductImageReferences وStoreImageReferences يقرأ بيانات وحدته المملوكة دون تصفية العرض العام؛ StoredImageCleanup تفحص الجميع داخل معاملة جديدة وقفل المفتاح. LogoCleanup adapter متوافق لأسماء Jobs وOutbox القديمة، وStorage.DeleteImage.v1 تخدم الإزالة الفعلية الجديدة دون مصالحة دورية مكررة. فشل SQL يحتفظ بالملف، وCommit المبهم يعيد قراءة المراجع الملتزمة قبل أي تعويض.

IProductImageService/Commands/Handlers/Validators في Application.Catalog، وخدمة ProductImageService وmetadata في Infrastructure.Catalog، وControllers في Api.Catalog. تستخدم الخدمة ProductService داخل الوحدة نفسها للملكية وDTO؛ لا تُكشف Entities عبر العقود. تعديلات metadata وAudit ونوايا الحذف في UoW واحدة، والملفات خارج Atomic SQL مع تعويض محروس. مسارات الصور العامة تستعمل سياسة المنتج الحية قبل وبعد File IO. Docker verifier الحالي يقرأ اللوجو والمتغيرين بعد restart وإعادة إنشاء الحاوية، مع حفظ volume مملوكة واختبار UID آخر.
## P05-S07 — تحديث مباشر للسعر والتوافر

SaveListing في ProductService تملك UoW نفسها للـDraft وPublished؛ التحديث يحفظ حالة النشر، ويتحقق من الملكية الحالية ونسختي المنتج وListing ومرجع الفرع، ثم يحفظ وقت TimeProvider وAudit ذريًا. لا حزمة أوMigration أوOutbox أوإشعار أوبحث جديد. UPDATE الإجباري يحفظ تعارض RowVersion عند ثبات الوقت دون وقت مصطنع. تبقى الأهلية العامة عبر عقد Merchants؛ LastUpdatedAt ليس تاريخ انتهاء، وحماية المراجع تمنع تنظيف الصور القديمة المرتبطة.
P05-S08: Catalog تملك Trash30 يومًا والاسترجاع وProductPurgeJob وIProductAccountFiles. Merchants تملك IStoreContentMaintenance لقفل Identity owner داخل معاملة الجدولة/الحذف، وتستدعي عقد Catalog قبل cascade الحساب داخل معاملة Identity القائمة. العقود تحمل primitive IDs فقط، ولا Save/Commit داخلي أوEntities عابرة. نوايا الجدولة مشفرة، وQueue storage وOutbox/تنظيف الملفات الحاليان يعاد استعمالهما. Audit وSQL والحذف المنطقي أوالنهائي ذرية؛ الملفات تحذف بعد Commit وبعد فحص جميع المراجع الحية.
