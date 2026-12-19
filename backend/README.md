# Backend

إغلاق P09 الفعلي وفق D036: PR17 Merged/Closed وmain `b13b62ffea2aa259d14ceda8fdf36b1d10c66e50` متحققة كاملة ومعزولة. [إيصال الدمج](../planning/phase-09/MERGE_RECEIPT.md) و[التسليم النهائي](../planning/phase-09/BACKEND_HANDOVER.md). ProductionReady NotGranted، والتجربة والشرح Deferred وLearning Pending؛ الأوصاف الأقدم تاريخية.

D036 —2026-12-18: P09 S01–S07 Approved تقنيًا على `3bcec7a4a7f7f90836d6f369d98c2b6305491141`. الإغلاق وReady/Squash لـPR17 مأذونان بعد البوابات وCI رأس الإغلاق ثم main والتحقق بعد الدمج، وفق [سجل الإغلاق](../planning/phase-09/CLOSURE.md). لا ProductionReady أوإذن نشر أوFrontend أوالاستضافة. التجربة والشرح Deferred وLearning البشرية Pending؛ الأوصاف الأقدم أدناه تاريخية.


P09 InReview وفق D035: S01–S07 Verified تقنيًا. دليل التشغيل
والعقود الجاري هو [P09_OPERATIONS](P09_OPERATIONS.md)، مع
[التجربة النظيفة وأدلتها](../planning/phase-09/CLEAN_ROOM_REVIEW.md).
UserApproval وReviewStatus وV4 Pending؛ التجربة الشخصية والشرح Deferred.
الفقرات التالية سجل تاريخي، وعبارات منع P09 فيها سبقت إذن D035.

قبول D034 بتاريخ 2026-12-15: P08 Approved تقنيًا عند `efe261bbff0d063aaff51843ed19e97fe2d1ebfe`، وإغلاقها وReady/Squash لـPR16 مأذونان بعد البوابات وCI رأس الإغلاق. الدمج وما بعده Pending، وتسليم P09 Draft حتى بوابته وP09 NotStarted دون تنفيذ. التجربة والشرح Deferred وLearning البشرية Pending؛ القياس بأحداث الواجهة الصريحة، والبريد Mailpit للتطوير فقط والتكرار الخارجي ممكن، والاحتفاظ النهائي قرار مستقل. [سجل الإغلاق](../planning/phase-08/CLOSURE.md). الفقرات الأقدم أدناه تاريخية.

P08 S01–S09 في InReview وفق D033 داخل [Draft PR16](https://github.com/mohamedfathy5242420-cloud/HawalekNow/pull/16) واحدة. [التقرير](../planning/phase-08/DELIVERY_REPORT.md) و[دليل التشغيل والتجربة](P08_OPERATIONS.md) و[الأدلة](../planning/phase-08/verification.json) يوضحوا الأحداث وOutbox وAudit والتحليلات وأرقام التاجر والتشغيل وCorrelation. فحوص رأس الكود نجحت بـ1077 اختبارًا؛ فحوص رأس التسليم النهائي تُراجع مستقلة في PR Checks. UserApproval وReviewStatus وV4 Pending، وتسليم P09 Draft/NotStarted؛ لاReady أوMerge أوبدء P09. السجلات الأقدم أدناه تاريخية.

P07 InReview وفق D031: المفضلة وبلاغ المنتج ونقطة الاستلام والمراجعة اليدوية وإشعار التاجر. [التشغيل](P07_OPERATIONS.md) و[التقرير](../planning/phase-07/DELIVERY_REPORT.md) و[Draft PR](https://github.com/mohamedfathy5242420-cloud/HawalekNow/pull/15). اعتماد المستخدم وV4 Pending؛ تسليم P08 Draft/NotStarted. الفقرات الأقدم تاريخية.

D029 — SDK المستودع10.0.405 ضمن10.0.4xx وRuntime.NET/ASP.NET10.0.16. [الصيانة المستقلة والأدلة](../docs/maintenance/dotnet10-security/README.md) هي المرجع الحالي للنسخ؛ أرقام المراحل في الشرح الأقدم تاريخية. للتشغيل المحلي يلزمSDK405؛ لم يتغيرPATH أوSDK الجهاز العام.

P06 وفق D027: البحث العام المحلي وإعداد غير المتوفر موثقان في [SEARCH_OPERATIONS](SEARCH_OPERATIONS.md)، مع [Postman P06](postman/HawalekNow.P06.postman_collection.json) وOpenAPI/Scalar. التسليم Draft PR/InReview واعتماد المستخدم وV4 Pending؛ التجربة الشخصية والشرح Deferred وP07 NotStarted. الفقرات الأقدم أدناه تاريخية في نطاقها.

الحالة الحالية وفق D023: أغلقت ودمجت P04 عند01dc8f631add967852cc134cb0113967845a75e3 بعدنجاحالبوابة. تسلم P05-S01–S09 InReview فيDraft PR12 واحدة؛791 اختبارًا محليًا وفيCI المصدر، وBuild0/0 وlocked restore وFormat وDocker/storage ناجحة. [تقريرالتسليم](../planning/phase-05/DELIVERY_REPORT.md) يفصلإيصالات المصدر وفحص رأس تحديث الوثائق المستقل. UserApproval/V4 Pending وتسليمP06 Draft؛ التجربة الشخصية والشرحDeferred، ولاReady/Merge أوP06.

الفقرة التالية سجل التسليم السابق قبل D022:

الحالة الجارية: P04 كاملة InReview بخطواتها S01–S07، و597 اختبارًا ناجحًا محليًا وفي CI46145684103 على رأس التنفيذ0c88c6b، وبناء0/0 وlocked restore وFormat وDocker والتخزين المستمر والصلاحيات. تبقى Draft PR #11 واحدة وUserApproval/V4 Pending والتجربة والشرح Deferred. تثبت CI وDocker لرأس تحديث التسليم النهائي في وصف PR وChecks. [CURRENT_STATE](../docs/CURRENT_STATE.md) و[تقرير التسليم](../planning/phase-04/DELIVERY_REPORT.md) هما مرجعا الحالة والأدلة.

للتشغيل والإعداد الآمن وHTTPS وCookie/CSRF استخدم [دليل Identity](IDENTITY_OPERATIONS.md). تشرح [عمليات البيانات المرجعية](REFERENCE_DATA_OPERATIONS.md) Catalog وLocations وSeed والمرادفات، ويشرح [دليل Merchants](MERCHANT_OPERATIONS.md) المتجر واللوجو والفروع والمواعيد وطلبات النشاط والإدارة وPostman وحدود المعاملات. لا تطبق Migrations على قاعدة تطبيق موجودة لمجرد تشغيل الاختبارات؛ فاحص الاختبارات ينشئ قواعدSQL جديدة مملوكة له ويزيلها تحت حراس الملكية.

```powershell
dotnet restore backend/HawalekNow.slnx --locked-mode
dotnet build backend/HawalekNow.slnx --configuration Release --no-restore --disable-build-servers -m:1
./backend/test-p02.ps1 -NoBuild
dotnet format backend/HawalekNow.slnx --verify-no-changes --no-restore
./planning/verify-roadmap.ps1
./planning/verify-git-workflow.ps1
```

يحدد المشغل توازي مجموعات الاختبار بحد `min(4, CPUs)`. تُسلسل تهيئة قواعد الاختبار وترحيلها وتنظيفها وحدها ببوابة داخل SqlDatabase، لأنها تشترك في مواردmaster/model والقرص؛ أجسام الاختبارات وسباقات المعاملات خارجها. يمكن تحديد `-MaxParallelThreads 4 -Diagnostics` لتسجيل الإعداد؛ تبقى جميع الاختبارات وسباقات `Task.WhenAll` داخلها فعالة. يستخدم ذلك إعداد [xUnit.MaxParallelThreads الرسمي](https://xunit.net/docs/config-runsettings#maxparallelthreads)، ولا يغيّر مهلات SQL أوتعريف النجاح.

لم تتغير نسخة SDK أوالحزم الموجودة؛ الحزمة الإضافية اللازمة للوجو وتراخيصها موثقة في [P04 dependencies](P04_DEPENDENCIES.md). لا منتجات أوبحث منتجات أوخرائط أوFrontend ضمن هذا التنفيذ، ولا دمجP04 أوبدءP05. الفقرات التالية سجل تأسيس P01 تاريخي؛ أوصاف غياب Business endpoints والخدمات المؤجلة تخص وقتها ولا تصف الشفرة الحالية.

## سجل التأسيس P01 التاريخي

P01 InReview وفق D012: S07/S08 Verified تقنيًا وCI ناجح و126 اختبارًا بلا فشل أو تخطٍّ. [مراجعة المرحلة](../planning/phase-01/PHASE_REVIEW.md) تجمع الأدلة والفشل والإصلاح ومراجعات المستخدم Pending. [CI/Docker](CI.md) و[Scalar/Postman](API_EXPLORATION.md). GET /api/v1/health/live فقط؛ التوثيق Development دون Readiness أو Business. نتائج S04–S06 أدناه تاريخية.

S05 يؤسس [نتائج التطبيق وسياسة أخطاء HTTP والشرح خطوة بخطوة](API_ERRORS.md)؛ [ملف التنفيذ](../planning/phase-01/steps/S05.md) يسجل التحقق والمراجعة. الحالة الجارية في CURRENT_STATE.

.NET 10 Clean Architecture داخل Modular Monolith؛ SDK 10.0.401 يحكمه [global.json](../global.json).

| المشروع | المسؤولية | Project References |
| --- | --- | --- |
| Domain | قواعد المجال لاحقًا؛ مستقل عن الويب والتخزين | لا شيء |
| Application | حالات الاستخدام لاحقًا، وCQRS Pipeline التقني | Domain |
| Infrastructure | تنفيذ العقود والتكاملات لاحقًا | Application وDomain |
| Api | HTTP host وتركيب DI وSerilog وCorrelation ID | Application وInfrastructure |

[الحل](HawalekNow.slnx) يضم أربعة مشاريع إنتاج وUnitTests وArchitectureTests وIntegrationTests. [MODULES](MODULES.md) يحفظ ملكية التسع وحدات وD010/D011. الوحدات بلا Business types أو Contracts حاليًا؛ Shared في Application وApi له مستهلك فعلي موثق. Domain وInfrastructure بلا أنواع إنتاج. الأمثلة والـHandlers والـValidators في الاختبارات فقط، وMapControllers بلا endpoints تجارية أو تجريبية.

## تشغيل والتحقق

```powershell
 dotnet restore backend/HawalekNow.slnx --locked-mode
 dotnet build backend/HawalekNow.slnx --no-restore --disable-build-servers -m:1
 dotnet test backend/HawalekNow.slnx --no-build --no-restore --disable-build-servers -m:1
 dotnet format backend/HawalekNow.slnx --verify-no-changes --no-restore
 dotnet run --project backend/src/HawalekNow.Api --no-build --no-restore --no-launch-profile --urls http://localhost:5080
 & ./planning/verify-roadmap.ps1
 & ./planning/verify-git-workflow.ps1
 & ./planning/test-phase-gates.ps1
```

[الحزم والتراخيص](PACKAGES.md): MediatR 12.5.0، FluentValidation وDI extensions 12.1.1، Logging.Abstractions 10.0.0، Serilog 4.3.0 وHosting 10.0.0 وConsole 6.0.0؛ exact ranges وlockfiles. حزم الاختبارات السابقة محفوظة: Microsoft.NET.Test.Sdk 17.14.1 وxunit 2.9.3 وrunner 3.1.4 وcoverlet 6.0.4. لا حزمة ويب في Application أو حزمة جديدة في Domain.

## مسار الطلب والتسجيل الآمن

Program يستدعي AddApplication؛ التسجيل يفحص assembly Application، ويمكن إضافة assemblies معروفة من composition root؛ الاختبارات تضيف assembly الاختبارات فقط. لا فحص لكل assemblies المحملة أو module implementation dependencies في Shared.
ISender.Send يدخل Logging ثم Performance ثم Validation ثم Handler، والرجوع بالعكس. Performance يقيس مجموع التحقق والتنفيذ حتى لو فشل الطلب، دون threshold أو SLA تجاري مفترض. Validators transient وتنفذ بالتتابع بValidateAsync ونفس CancellationToken؛ أي فشل يمنع Handler. غياب Validator يسمح بالتنفيذ. الأخطاء والإلغاء تنتقل كما هي داخل Application؛ Api يحولها حسب سياسة S05.
Logger لا يسجل body أو response أو exception message/object أو ValidationFailure؛ يسجل RequestType وOutcome والمدة فقط داخل scope يحمل CorrelationId. Sink يقبل ثلاث templates ثابتة ومفاتيح وأنواع محددة ويمنع exceptions والخصائص الأخرى؛ السجلات العامة للـhost محجوبة في هذا الأساس المقصود، وتوسعتها تحتاج سياسة بيانات مراجعة. لا UseSerilogRequestLogging أو HTTP request logging أو configuration يعيد تفعيل providers أخرى. Console template يعرض CorrelationId، ولا منصة تجميع.
X-Correlation-ID يقبل قيمة واحدة من 1 إلى 64 حرف ASCII من A-Z/a-z/0-9/-/_؛ القيم الأخرى أو المتعددة تستبدل Guid عشوائي N بطول 32. Middleware يهيئ context scoped ويرجع نفس المعرف في header، وnon-HTTP Send يستخدم fallback scoped. المعرف metadata غير موثوق للأمان؛ ليس هوية أو صلاحية أو idempotency key، ولا نعامل تطابقه كدليل على نفس المستخدم.

## المعاملات والاختبارات والقيود

D004: Workflow Step تعني Command أو Query؛ MediatR لا ينشئ Transaction. يمكن تنفيذ عدة خطوات داخل Transaction واحدة، وعدة Transactions ليست Atomic تلقائيًا. الحدود تتحدد مع Use Case؛ لا UoW أو Transaction Behavior أو Orchestrator في S04.
47 ArchitectureTests تحمي ProjectReferences وAssembly وملكية المسارات وNamespaces واتجاهات الطبقات وعقود الوحدات مع تجارب رفض وسماح معزولة. Roslyn من SDK للاختبارات فقط؛ إصلاح namespace nullable للرموز المركبة لا يغير الحدود، واختبارا tuple يحفظان الرفض والسماح. static checks لا تثبت SQL أو reflection/dynamic.
18 IntegrationTests الأصلية تختبر Send وDI وValidators والـBehaviors والسرية والمدة والفشل والإلغاء وHTTP middleware وعزل scoped requests متزامنة. S05 بعد تصحيح مراجعة null بتاريخ 2026-10-19 تشمل 23 حالة HTTP TestServer و7 UnitTests لـResult، ومع إضافة 4 حالات Regression لعزل Logger بتاريخ 2026-10-20 يصبح الحل 99 اختبارًا: 47 Architecture و45 Integration و7 Unit، بلا failed/skipped في 3 تشغيلات متتالية؛ الاختباران الإلغاء وnull معًا نجحا في 5 تشغيلات. إعدادا الاختبارات يستخدمان preserveStaticLogger: true دون تغيير إنتاج أو تعطيل توازٍ. اختبار null أثبت الفشل قبل الإصلاح والنجاح بعده؛ Result<T>.Success(null) يرجع 200 وapplication/json والـbody JSON null، بينما Result.Success() يظل 204. فحص host التاريخي في S04 أكد 404 وCorrelation ID فقط؛ اختبارات S05 تثبت API error contract دون إضافة endpoints إنتاج أو رحلة Business.
[S04](../planning/phase-01/steps/S04.md) Done بعد اعتماد المستخدم بتاريخ 2026-10-13 و[S05](../planning/phase-01/steps/S05.md) Done بعد اعتماد 2026-10-21؛ [تسليم S06](../planning/phase-01/handoffs/S05-to-S06.md) Ready وP01-S06 NotStarted بلا ملف تنفيذ. Docker Engine وLinux containers مؤجلان إلى P01-S06 وفق D009 وليس Passed؛ لا تشغيل Docker في الإغلاق. التخزين والمعاملات في P02-S01.

## خدمات التطوير المحلية في S06

[Docker README](../docker/README.md) يشرح SQL Server 2025 وFTS وMailpit وVolumes والفحص. لا ربط للتطبيق أو DbContext/Migrations/OTP في S06؛ التخزين الفعلي يبدأ في P02. سجلات التأجيل السابقة تخص خطواتها التاريخية؛ النتائج الجارية في [S06](../planning/phase-01/steps/S06.md).

## إغلاق P01-S06 — 2026-10-22

S06 Done بعد مراجعة المستخدم وV4 Approved؛ تسليم S07 Ready وP01-S07 NotStarted بلا ملف تنفيذ. الإغلاق توثيقي فقط؛ الخدمات والبيانات والصور محفوظة دون تغيير. فحوص الإغلاق للقراءة فقط وتفاصيلها في سجل S06؛ الجاهزية محلية ولا تعني تخزين التطبيق أو إعداد Production.
