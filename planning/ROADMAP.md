# خريطة مراحل HawalekNow واعتماداتها

D035 —2026-12-16: بدأ تنفيذ P09-S01–S07 من main24de586ecc1ac51d88a0c33a640546e672235d16 بعد التحقق منPR16 وCI49566625164 وإيصالP08 المحفوظ. [خطة التحقق](phase-09/PLAN.md)؛ النهاية Draft PR/InReview واعتمادالمستخدم وV4 Pending والتجربةوالشرح Deferred. لاReady أوMerge أوإنتاج. فقرات منعP09 الأقدم تاريخية قبل هذا الإذن.

قبول D034 بتاريخ 2026-12-15: P08 Approved تقنيًا عند `efe261bbff0d063aaff51843ed19e97fe2d1ebfe`، وإغلاقها وReady/Squash لـPR16 مأذونان بعد البوابات وCI رأس الإغلاق. الدمج وما بعده Pending، وتسليم P09 Draft حتى بوابته وP09 NotStarted دون تنفيذ. التجربة والشرح Deferred وLearning البشرية Pending؛ القياس بأحداث الواجهة الصريحة، والبريد Mailpit للتطوير فقط والتكرار الخارجي ممكن، والاحتفاظ النهائي قرار مستقل. [سجل الإغلاق](phase-08/CLOSURE.md). الفقرات الأقدم أدناه تاريخية.

Updated: 2026-11-10
Status: Approved
OwnerStep: P00-S03

توزيع التأسيس المعتمد هنا يصحح توقيته في مستند Word الأصلي، الذي لم يُعدّل. اعتماد المستخدم بتاريخ 2026-10-01 مسجل في Q003-01 إلى Q003-06؛ الأسماء والمخرجات والتحقق الأساسي الأصلية محفوظة، وتضاف شروط التأسيس والاختبار الملزمة تحت الخطوات المتأثرة. حالة تنفيذ كل تأسيس تؤخذ من CURRENT_STATE وملف خطوته؛ تأسيس Logging في P01 تحقق تقنيًا ولا يعني اكتمال استكمال P08.

المصدر: [خطة Backend المعتمدة](../Hawalek_Now_Backend_Master_Execution_Plan_AR.docx)، [القرارات](../docs/DECISIONS.md)، [النطاق](../docs/SCOPE.md)، [الحالة الحالية](../docs/CURRENT_STATE.md).
أسماء الخطوات ومخرجاتها والتحقق الأساسي منقولة حرفيًا من جداول الخطة. الاعتمادات التفصيلية هنا تفسير محافظ للترتيب، لأن الخطة تحدد اعتماد المرحلة وترتيب الخطوات ولا تقدم رسم اعتماد لكل خطوة.

## طريقة التنفيذ وبوابة الانتقال

وفق D012 بتاريخ 2026-11-09 تنفذ المرحلة المأذونة في مهمة واحدة، وخطواتها بالتتابع دون توازٍ وبعد نجاح تنفيذ وتحقق السابقة. يحتفظ كل صف بمعرفه ومخرجاته واعتماداته وطبقات V1–V4 وDefinition of Done الأصلية. ExecutionStatus Verified وInternalReady يسمحان بالتقدم داخل المرحلة مع UserApproval وV4 Pending إلى مراجعة المرحلة؛ لا يعنيان Done أو اعتمادًا بشريًا.
أول خطوة في المرحلة التالية تنتظر Phase Review واعتماد المستخدم وHandoff Ready وإذن البدء؛ الإغلاق يشمل Definition of Done للمرحلة من المصدر كله. لكل صف راجع Diff ووثق التحقق الفعلي والفشل والقيود، واجمع مراجعة المستخدم والشرح المفصل في المرحلة. Commit وDraft PR والدمج وفق [Git](../docs/GIT_WORKFLOW.md)؛ لا إذن دمج أو P02 في استكمال P01.
الفحوص الآلية لا تعني اعتمادًا بشريًا. بتاريخ 2026-11-10 اعتمد المستخدم مخرجات P01 التقنية وفق D013 وأذن بإغلاقها ودمج PR #8 مشروطًا بنجاح فحوص الإغلاق؛ S07/S08 Done وVerified تقنيًا، ومراجعة P01 Approved وتسليم P02 Ready. التجربة الشخصية Scalar/Postman والشرح الكامل Deferred عن بوابة الإغلاق بقراره، وليست Passed؛ التعليمات محفوظة. P02 NotStarted بلا ملف تنفيذ أو إذن بدء. الاعتمادات والأخفاقات التاريخية محفوظة؛ فحوص D009 في S06 تاريخية ولا تعتبر Health حالية. [سجل الإغلاق](phase-01/CLOSURE.md).

## المراحل واعتمادات المصدر

| المرحلة | الاسم | الاعتماد في الخطة | بوابة المرحلة |
| --- | --- | --- | --- |
| P00 | حوكمة التنفيذ وتثبيت المرجع | المتطلبات والقرارات المثبتة | حالة موثوقة وقوالب قابلة للاستخدام وتمييز Frontend المؤجل؛ مراجعة توافق المتطلبات وتسليم P01 |
| P01 | الأساس الهندسي والبيئة | اكتمال P00 واعتماد أسماء المشاريع والمستودع | تشغيل محلي وDocker واختبار كسر المعمارية وScalar وHealth وCI ناجح؛ مراجعة الحزم والتراخيص وأوامر bootstrap |
| P02 | الهوية والأمان | اكتمال P01 وSQL وMailpit وProblemDetails | مصفوفة الصلاحيات ومنع غير المؤكد وMerchant Pending وحماية OTP/Tokens؛ مراجعة أمنية ورحلة Postman |
| P03 | البيانات المرجعية والمواقع | اكتمال P02 وAdminOnly | إدارة ثنائية اللغة وشجرة بلا دورات وSeed متكرر وSRID صحيح؛ مراجعة البيانات والحذف والتعطيل |
| P04 | التاجر والمتجر والفروع | اكتمال P02 وP03 | متجر واحد وDraft للمعلق واتصال fallback ومواعيد صحيحة؛ رحلة تاجر وAudit قرارات Admin |
| P05 | المنتجات والصور | اكتمال P04 واعتماد المتجر وبيانات مرجعية | شروط النشر وListing مستقل وصور آمنة وتخزين مستمر وحذف مؤجل؛ رحلة خمس صور وفرعين وتعارض Admin |
| P06 | البحث والاكتشاف المحلي | اكتمال P03 وP04 وP05 وSeed واختبار | بحث اللغتين والمرادفات ونطاق 1000 بلا توسع وعدم مسافة للمنطقة وأسعار صحيحة وقياسات؛ مراجعة نتائج وExecution Plan |
| P07 | تفاعل العميل والبلاغات | اكتمال P02 وP05 وP06 | مستخدم مؤكد وخصوصية المبلغ ولا Auto Hide وحفظ متكرر متسق؛ رحلة بلاغ ومراجعة صور وRate Limits |
| P08 | الإدارة والتحليلات والموثوقية | اكتمال الرحلات P02–P07 | إرسال موثوق ومعالجة متكررة بلا تكرار أثر وAudit بلا تعديل وأرقام بلا هوية؛ أعطال وإعادة تشغيل وDataset ثابتة |
| P09 | التقوية والاستعداد للتسليم | اكتمال P01–P08 | Clone نظيف وMigrations وrestore ورحلات وأسرار آمنة وقائمة جاهز/مؤجل؛ مراجعة المتطلبات واعتماد Release Candidate وتسليم الواجهة والاستضافة |

## شرح الاعتماد والتأسيس

الاعتماد يعني «لازم المخرج ده يكون جاهز قبل ما نبدأ». لو A مستنية B وB مستنية A، دي دورة بتوقف التنفيذ. التأسيس الأولي هو أقل جزء شغّال ومختبر يسمح بأول استخدام؛ الاستكمال في P08 يضيف التغطية والتحمل والمراقبة العامة. التأسيس أدناه معتمد من المستخدم، لكن التنفيذ الفعلي لسه في خطواته.
Hangfire بيشغل المهام في الخلفية؛ Outbox بيحفظ نية الإرسال في نفس معاملة البيانات وبعدين عامل خلفية يبعتها؛ Audit بيحفظ مين غيّر إيه وسبب التغيير من غير أسرار. D004 مهم: SQL Transaction مش بترجع Email اتبعت، والـOrchestrator لوحده مش بيخلي معاملات متعددة Atomic.

## توزيع التأسيس المعتمد وتصحيح تعارضات المصدر

Q003-01 إلى Q003-06 Approved في [سجل القرارات](../docs/DECISIONS.md). لا يبدأ استخدام خدمة قبل تأسيسها واختبارها في الخطوة المحددة. لا نضيف اعتمادًا من مرحلة مبكرة على P08؛ لأن P08 تنتظر اكتمال الرحلات المبكرة. كل معرفات الخطة محفوظة.

| القرار | التأسيس الأولي المعتمد | الاستكمال وبوابة التحقق |
| --- | --- | --- |
| Q003-01 | P02-S04: Hangfire SQL storage وWorker مع OTP وإعادة المحاولة والتعامل مع التكرار | rollback وإعادة التشغيل؛ سيناريوهات الجدولة في P02-S09 والحذف في P05-S08 والتسليم في P07-S06؛ P08-S03 تستكمل التعافي والمعالجة والمراقبة |
| Q003-02 | P02-S04: Outbox وحفظ نية الإرسال مع البيانات في نفس Transaction وعقد الأحداث/الرسائل الأدنى | اختبار rollback وإعادة التشغيل والتكرار وفقد استجابة مزود البريد؛ P08-S01/S02/S03 تستكمل التغطية والتعافي والمراقبة. منع تكرار المعالجة لا يضمن عدم تكرار Email عند فشل الشبكة؛ لا ضمان exactly-once أو وصول صندوق المستلم |
| Q003-03 | P04-S02: Audit فعلي مع أول موافقة، يشمل الفاعل ومعنى العملية والسبب والوقت ويحفظ ذريًا ويحجب الأسرار | اختبار السجل والصلاحيات وrollback وحجب الأسرار؛ P08-S04 تستكمل التغطية وService/Interceptor والقيم قبل وبعد |
| Q003-04 | P04-S03: IFileStorage وتنفيذ محلي آمن لرفع لوجو المتجر، والتحقق من الملفات واستمرار التخزين | restart وpath safety؛ P05-S04 تختبر سياسة النشر ببيانات اختبار؛ P05-S05/S06 توسع معالجة صور المنتجات والتخزين ثم تختبر رحلة الرفع والنشر كاملة |
| Q003-05 | P01: Logging وCorrelation ID قبل أول استخدام يحتاجهما، وحجب الأسرار من البداية بما فيها كلمات المرور وOTP وTokens | تحقق الأساس عند P01-S04 وأول API يحتاج التتبع؛ P08-S09 تستكمل التغطية والتتبع والمراقبة، ولا تؤجل حماية الأسرار |
| Q003-06 | P02-S01: DbContext واحد وSchemas وUoW والعقود المطلوبة مع أول تخزين فعلي | اختبارات التخزين والمعاملة وMigration عند التنفيذ؛ Repositories وQuery Services تتوسع عند الحاجة وفق D003/D004 دون تجريدات بلا استخدام |

## توافق القرارات

D001: الحدود واتجاه الاعتماد وModular Monolith ثابتة. D002: MediatR 12.5.0 وFluentValidation وProblemDetails كما هي؛ 12.5 في صف المصدر اختصار، والنسخة الملزمة 12.5.0.
D003: DbContext واحد وGuid v7 وRowVersion حسب الحاجة. D004: P01-S04 يتضمن شرح Command/Query وحدود المعاملة، ولا ينشئ Orchestrator عامًا بدون احتياج؛ Use Cases لاحقًا توثق Atomic أو Workflow متعدد المعاملات.
D005: الهوية وOTP وCookies والأدوار ثابتة. D006: Hangfire/Outbox/Audit والتخزين والبحث والتقنيات لا تتغير؛ القرارات Q003 المعتمدة تصحح توقيت التأسيس وتحدد اختبارات الحد الأدنى وحدود ضمان التسليم. D007 يصف الأسلوب التاريخي؛ D012 يجمع التنفيذ والمراجعة على مستوى المرحلة مع ترتيب الخطوات. D008: كل المعرفات الأصلية محفوظة، وقواعد Git اعتمدت في P00-S04 بتاريخ 2026-10-04.
لا Frontend أو استضافة أو Redis أو دفع في هذه الخطوة. يوجد Angular 22 كاختيار مبدئي في المصدر؛ سجل القرارات يثبت Angular ويؤجل التفاصيل، ولا تُرقّى نسخة أو تُعتمد تفاصيل هنا.

## فهرس الخطوات

الاعتمادات في الصفوف أدناه «ترتيب التنفيذ»؛ شروط الخدمة الإضافية المعتمدة مذكورة عند الصف المتأثر وملزمة بمراجعة المستخدم؛ التأسيس لا يعني اكتمال P08 مقدمًا.
## P00 حوكمة التنفيذ وتثبيت المرجع

<a id="p00-s01"></a>

### P00-S01 تأسيس ملفات الحالة والقرارات

- الاعتمادات السابقة: None؛ المتطلبات والقرارات المعتمدة.
- المخرج المطلوب: سجل قرارات تقني وسجل Scope وحالة المشروع الحالية.
- بوابة التحقق: V1 مراجعة الاتساق وV4 اعتماد المحتوى.
- بوابة الانتقال: نجاح التحقق المناسب + مراجعة المستخدم وHandoff وفق القاعدة العامة أعلاه.
<a id="p00-s02"></a>

### P00-S02 إنشاء قالب Step وقالب Handoff

- الاعتمادات السابقة: [P00-S01](#p00-s01).
- المخرج المطلوب: قوالب موحدة للهدف والتحقق وDoD والتسليم.
- بوابة التحقق: V1 فحص اكتمال الحقول وV4 تجربة القالب.
- بوابة الانتقال: نجاح التحقق المناسب + مراجعة المستخدم وHandoff وفق القاعدة العامة أعلاه.
<a id="p00-s03"></a>

### P00-S03 تثبيت خريطة المراحل والاعتمادات

- الاعتمادات السابقة: [P00-S02](#p00-s02).
- المخرج المطلوب: قائمة مراحل وخطوات ومعرفات ثابتة وروابط الاعتماد.
- بوابة التحقق: V1 فحص عدم وجود دورات وV4 مراجعة التسلسل.
- بوابة الانتقال: نجاح التحقق المناسب + مراجعة المستخدم وHandoff وفق القاعدة العامة أعلاه.
<a id="p00-s04"></a>

### P00-S04 تجهيز Git workflow

- الاعتمادات السابقة: [P00-S03](#p00-s03).
- المخرج المطلوب: قواعد Branch وCommit وPR وReview.
- بوابة التحقق: V1 مراجعة الأسماء وV4 تجربة PR فارغ أو توثيقي.
- بوابة الانتقال: نجاح التحقق المناسب + مراجعة المستخدم وHandoff وفق القاعدة العامة أعلاه.

## P01 الأساس الهندسي والبيئة

<a id="p01-s01"></a>

### P01-S01 إنشاء Monorepo وSolution

- الاعتمادات السابقة: [P00-S04](#p00-s04) + Phase Review وHandoff للمرحلة السابقة.
- المخرج المطلوب: مجلدات backend وfrontend المؤجل وdocs وplanning وdocker.
- بوابة التحقق: V1 dotnet build وبنية الملفات.
- بوابة الانتقال: نجاح التحقق المناسب + مراجعة المستخدم وHandoff وفق القاعدة العامة أعلاه.
- شرط خدمة أو قرار: Q003-05 Approved: خطط لتأسيس Logging وCorrelation ID في P01 قبل أول استخدام يحتاجهما، وحجب كلمات المرور وOTP وTokens من البداية.

<a id="p01-s02"></a>

### P01-S02 إنشاء مشاريع Clean Architecture

- Status: Done؛ UserApproval: Approved؛ ApprovalDate: 2026-10-06؛ [نتائج الخطوة](phase-01/steps/S02.md).

- الاعتمادات السابقة: [P01-S01](#p01-s01).
- المخرج المطلوب: Domain وApplication وInfrastructure وApi ومشاريع الاختبار.
- بوابة التحقق: V1 Direction checks وArchitecture Tests.
- بوابة الانتقال: نجاح التحقق المناسب + مراجعة المستخدم وHandoff وفق القاعدة العامة أعلاه.
<a id="p01-s03"></a>

### P01-S03 تأسيس Modules والمشتركات

- Status: Done؛ UserApproval: Approved؛ ApprovalDate: 2026-10-11؛ [ملف التنفيذ](phase-01/steps/S03.md) و[حدود الوحدات](../backend/MODULES.md) و[تسليم S04 Ready](phase-01/handoffs/S03-to-S04.md). D010/D011 محفوظان؛ المستخدم اعتمد المخرج النهائي وأذن إغلاق S03 وSquash Merge لـPR #4 فقط، دون بدء S04.

- الاعتمادات السابقة: [P01-S02](#p01-s02).
- المخرج المطلوب: حدود Identity وMerchants وCatalog وLocations وSearch وغيرها.
- بوابة التحقق: V1 فحص namespaces والاعتمادات.
- بوابة الانتقال: نجاح التحقق المناسب + مراجعة المستخدم وHandoff وفق القاعدة العامة أعلاه.
<a id="p01-s04"></a>

### P01-S04 تأسيس CQRS pipeline

- Status: Done؛ UserApproval: Approved؛ ApprovalDate: 2026-10-13؛ [ملف التنفيذ](phase-01/steps/S04.md) و[تسليم S05 Ready](phase-01/handoffs/S04-to-S05.md)؛ اعتماد الرأس da151d66b5c7c98ed0437d2e05899fcb8a3ed786 وإذن Squash Merge لـPR #5 فقط؛ سياسة Logging محصورة في Pipeline وسجلات Host محجوبة، التشخيص التشغيلي غير مكتمل.

- الاعتمادات السابقة: [P01-S03](#p01-s03).
- المخرج المطلوب: MediatR 12.5 وFluentValidation وBehaviors للـValidation والـLogging والأداء.
- بوابة التحقق: V2 اختبارات ترتيب الـPipeline والفشل.
- بوابة الانتقال: نجاح التحقق المناسب + مراجعة المستخدم وHandoff وفق القاعدة العامة أعلاه.
- شرط خدمة أو قرار: Q003-05 Approved: Logging وCorrelation ID وحجب الأسرار جاهزة قبل أول استخدام يحتاجهما؛ شرح D004.

<a id="p01-s05"></a>

### P01-S05 تأسيس Result وProblemDetails

- Status: Done؛ UserApproval: Approved؛ ReviewStatus: Approved؛ ApprovalDate: 2026-10-21؛ ReviewedHead: 9b0150669b718a0012e7413fc5bcb4e78f2e1ba9؛ [ملف التنفيذ](phase-01/steps/S05.md) و[تسليم S06 Ready](phase-01/handoffs/S05-to-S06.md). اعتمد المستخدم تصحيح null وعزل السجل وأذن الإغلاق ودمج PR #6 فقط؛ لا بدء S06.

- الاعتمادات السابقة: [P01-S04](#p01-s04).
- المخرج المطلوب: أخطاء API موحدة وGlobal Exception Handler.
- بوابة التحقق: V2 Unit وV3 API responses.
- بوابة الانتقال: نجاح التحقق المناسب + مراجعة المستخدم وHandoff وفق القاعدة العامة أعلاه.
<a id="p01-s06"></a>

### P01-S06 تجهيز Docker Compose

- Status: Done؛ UserApproval: Approved؛ ReviewStatus: Approved؛ ApprovalDate: 2026-10-22؛ ReviewedHead: 6244fa36e1a802be07cb69b072093453e1ef5cc9؛ [ملف التنفيذ](phase-01/steps/S06.md) و[تسليم S07 Ready](phase-01/handoffs/S06-to-S07.md).

- الاعتمادات السابقة: [P01-S05](#p01-s05).
- المخرج المطلوب: SQL Server Full Text وMailpit وVolumes وHealth Checks.
- بوابة التحقق: V3 تشغيل نظيف وإعادة تشغيل دون فقد البيانات.
- بوابة الانتقال: نجاح التحقق المناسب + مراجعة المستخدم وHandoff وفق القاعدة العامة أعلاه.
<a id="p01-s07"></a>

### P01-S07 OpenAPI وScalar وAPI v1

- Status: Done؛ ExecutionStatus: Verified؛ VerificationStatus: Passed؛ UserApproval: Approved؛ ReviewStatus: Approved؛ V4: Approved؛ ApprovalDate: 2026-11-10؛ ReviewedHead: 4b4d5a574dd459eda0e091311eab908439cb2fd0؛ [سجل الإغلاق](phase-01/CLOSURE.md). D013؛ المراجعات التعليمية Deferred وليست Passed؛ تسليم P02 Ready، وP02 NotStarted.

- الاعتمادات السابقة: [P01-S06](#p01-s06).
- المخرج المطلوب: توثيق حي ومسارات api v1 وHealth endpoints.
- بوابة التحقق: V3 فتح Scalar وV4 تجربة Postman.
- بوابة الانتقال: نجاح التحقق المناسب + مراجعة المستخدم وHandoff وفق القاعدة العامة أعلاه.
- شرط خدمة أو قرار: Q003-05 Approved: التحقق من Correlation ID وحجب كلمات المرور وOTP وTokens في أول API يحتاج التتبع.

<a id="p01-s08"></a>

### P01-S08 GitHub Actions baseline

- Status: Done؛ ExecutionStatus: Verified؛ VerificationStatus: Passed؛ UserApproval: Approved؛ ReviewStatus: Approved؛ V4: Approved؛ ApprovalDate: 2026-11-10؛ ReviewedHead: 4b4d5a574dd459eda0e091311eab908439cb2fd0؛ [سجل الإغلاق](phase-01/CLOSURE.md). D013؛ المراجعات التعليمية Deferred وليست Passed؛ تسليم P02 Ready، وP02 NotStarted.

- الاعتمادات السابقة: [P01-S07](#p01-s07).
- المخرج المطلوب: Restore وBuild وTests وFormat وDocker build.
- بوابة التحقق: V3 Workflow ناجح على Pull Request.
- بوابة الانتقال: نجاح التحقق المناسب + مراجعة المستخدم وHandoff وفق القاعدة العامة أعلاه.

## P02 الهوية والأمان

<a id="p02-s01"></a>

### P02-S01 تأسيس Identity model

- Status: Done؛ Handoff P01 Ready؛ ExecutionStatus: Verified؛ VerificationStatus: Passed؛ UserApproval: Approved؛ V4: Approved؛ ReviewStatus: Approved؛ ApprovalDate: 2026-11-21؛ ReviewedHead: d08e057e11516b25dca7fb22403a39a12b5b976b؛ AcceptanceDecision: D017؛ UserScalarReview: Deferred؛ UserPostmanReview: Deferred؛ EducationalWalkthrough: Deferred؛ [سجل التنفيذ](phase-02/steps/S01.md).
- الاعتمادات السابقة: [P01-S08](#p01-s08) + Phase Review وHandoff للمرحلة السابقة.
- المخرج المطلوب: ApplicationUser وAccountType وMerchantAccount وGuid v7 وSchemas.
- بوابة التحقق: V2 Domain وV3 Migration.
- بوابة الانتقال: نجاح التحقق المناسب + مراجعة المستخدم وHandoff وفق القاعدة العامة أعلاه.
- شرط خدمة أو قرار: Q003-06 Approved: تأسيس DbContext الواحد وSchemas وUoW والعقود المطلوبة مع أول تخزين فعلي؛ D003/D004؛ لا تجريدات بلا استخدام.

<a id="p02-s02"></a>

### P02-S02 Seeding آمن للـAdmin

- Status: Done؛ ExecutionStatus: Verified؛ VerificationStatus: Passed؛ UserApproval: Approved؛ V4: Approved؛ ReviewStatus: Approved؛ ApprovalDate: 2026-11-21؛ ReviewedHead: d08e057e11516b25dca7fb22403a39a12b5b976b؛ AcceptanceDecision: D017؛ UserScalarReview: Deferred؛ UserPostmanReview: Deferred؛ EducationalWalkthrough: Deferred؛ [سجل التنفيذ](phase-02/steps/S02.md).

- الاعتمادات السابقة: [P02-S01](#p02-s01).
- المخرج المطلوب: Admin أول من Environment Variables وSeeder قابل لإعادة التشغيل.
- بوابة التحقق: V3 Seed مرتين دون تكرار.
- بوابة الانتقال: نجاح التحقق المناسب + مراجعة المستخدم وHandoff وفق القاعدة العامة أعلاه.
<a id="p02-s03"></a>

### P02-S03 تسجيل العميل والتاجر

- Status: Done؛ ExecutionStatus: Verified؛ VerificationStatus: Passed؛ UserApproval: Approved؛ V4: Approved؛ ReviewStatus: Approved؛ ApprovalDate: 2026-11-21؛ ReviewedHead: d08e057e11516b25dca7fb22403a39a12b5b976b؛ AcceptanceDecision: D017؛ UserScalarReview: Deferred؛ UserPostmanReview: Deferred؛ EducationalWalkthrough: Deferred؛ [سجل التنفيذ](phase-02/steps/S03.md).

- الاعتمادات السابقة: [P02-S02](#p02-s02).
- المخرج المطلوب: Endpoints منفصلة وقواعد التفرد والشروط وحالة Pending.
- بوابة التحقق: V2 Validators وV3 API وSQL.
- بوابة الانتقال: نجاح التحقق المناسب + مراجعة المستخدم وHandoff وفق القاعدة العامة أعلاه.
<a id="p02-s04"></a>

### P02-S04 Email OTP

- Status: Done؛ ExecutionStatus: Verified؛ VerificationStatus: Passed؛ UserApproval: Approved؛ V4: Approved؛ ReviewStatus: Approved؛ ApprovalDate: 2026-11-21؛ ReviewedHead: d08e057e11516b25dca7fb22403a39a12b5b976b؛ AcceptanceDecision: D017؛ UserScalarReview: Deferred؛ UserPostmanReview: Deferred؛ EducationalWalkthrough: Deferred؛ [سجل التنفيذ](phase-02/steps/S04.md).

- الاعتمادات السابقة: [P02-S03](#p02-s03).
- المخرج المطلوب: توليد آمن وHash وانتهاء ومحاولات وإرسال Mailpit عبر Hangfire.
- بوابة التحقق: V2 قواعد OTP وV3 Email job وV4 Postman.
- بوابة الانتقال: نجاح التحقق المناسب + مراجعة المستخدم وHandoff وفق القاعدة العامة أعلاه.
- شرط خدمة أو قرار: Q003-01/Q003-02 Approved: SQL storage وWorker وOutbox؛ حفظ نية الإرسال مع البيانات في نفس Transaction؛ Retry والتعامل مع التكرار واختبار rollback وإعادة التشغيل وفقد استجابة البريد. منع تكرار المعالجة لا يضمن عدم تكرار Email عند فشل الشبكة؛ لا ضمان exactly-once، وتوثق حدود ضمان التسليم.

<a id="p02-s05"></a>

### P02-S05 Login وJWT cookies

- Status: Done؛ ExecutionStatus: Verified؛ VerificationStatus: Passed؛ UserApproval: Approved؛ V4: Approved؛ ReviewStatus: Approved؛ ApprovalDate: 2026-11-21؛ ReviewedHead: d08e057e11516b25dca7fb22403a39a12b5b976b؛ AcceptanceDecision: D017؛ UserScalarReview: Deferred؛ UserPostmanReview: Deferred؛ EducationalWalkthrough: Deferred؛ [سجل التنفيذ](phase-02/steps/S05.md).

- الاعتمادات السابقة: [P02-S04](#p02-s04).
- المخرج المطلوب: Access وRefresh rotation داخل HttpOnly Secure Cookies.
- بوابة التحقق: V2 token rules وV3 cookie flow.
- بوابة الانتقال: نجاح التحقق المناسب + مراجعة المستخدم وHandoff وفق القاعدة العامة أعلاه.
<a id="p02-s06"></a>

### P02-S06 CSRF وRate Limiting

- Status: Done؛ ExecutionStatus: Verified؛ VerificationStatus: Passed؛ UserApproval: Approved؛ V4: Approved؛ ReviewStatus: Approved؛ ApprovalDate: 2026-11-21؛ ReviewedHead: d08e057e11516b25dca7fb22403a39a12b5b976b؛ AcceptanceDecision: D017؛ UserScalarReview: Deferred؛ UserPostmanReview: Deferred؛ EducationalWalkthrough: Deferred؛ [سجل التنفيذ](phase-02/steps/S06.md).

- الاعتمادات السابقة: [P02-S05](#p02-s05).
- المخرج المطلوب: حماية العمليات المعدلة وسياسات OTP وLogin والبحث.
- بوابة التحقق: V3 هجمات متوقعة و429 وCSRF failure.
- بوابة الانتقال: نجاح التحقق المناسب + مراجعة المستخدم وHandoff وفق القاعدة العامة أعلاه.
<a id="p02-s07"></a>

### P02-S07 Authorization policies

- Status: Done؛ ExecutionStatus: Verified؛ VerificationStatus: Passed؛ UserApproval: Approved؛ V4: Approved؛ ReviewStatus: Approved؛ ApprovalDate: 2026-11-21؛ ReviewedHead: d08e057e11516b25dca7fb22403a39a12b5b976b؛ AcceptanceDecision: D017؛ UserScalarReview: Deferred؛ UserPostmanReview: Deferred؛ EducationalWalkthrough: Deferred؛ [سجل التنفيذ](phase-02/steps/S07.md).

- الاعتمادات السابقة: [P02-S06](#p02-s06).
- المخرج المطلوب: AdminOnly وVerifiedCustomer وApprovedMerchant.
- بوابة التحقق: V2 Policies وV3 matrix للصلاحيات.
- بوابة الانتقال: نجاح التحقق المناسب + مراجعة المستخدم وHandoff وفق القاعدة العامة أعلاه.
<a id="p02-s08"></a>

### P02-S08 Password reset وsessions

- Status: Done؛ ExecutionStatus: Verified؛ VerificationStatus: Passed؛ UserApproval: Approved؛ V4: Approved؛ ReviewStatus: Approved؛ ApprovalDate: 2026-11-21؛ ReviewedHead: d08e057e11516b25dca7fb22403a39a12b5b976b؛ AcceptanceDecision: D017؛ UserScalarReview: Deferred؛ UserPostmanReview: Deferred؛ EducationalWalkthrough: Deferred؛ [سجل التنفيذ](phase-02/steps/S08.md).

- الاعتمادات السابقة: [P02-S07](#p02-s07).
- المخرج المطلوب: Reset بالبريد وإلغاء Refresh Tokens وتسجيل الخروج.
- بوابة التحقق: V3 رحلة كاملة ومحاولات إعادة الاستخدام.
- بوابة الانتقال: نجاح التحقق المناسب + مراجعة المستخدم وHandoff وفق القاعدة العامة أعلاه.
<a id="p02-s09"></a>

### P02-S09 حذف الحساب والاسترجاع

- Status: Done؛ ExecutionStatus: Verified؛ VerificationStatus: Passed؛ UserApproval: Approved؛ V4: Approved؛ ReviewStatus: Approved؛ ApprovalDate: 2026-11-21؛ ReviewedHead: d08e057e11516b25dca7fb22403a39a12b5b976b؛ AcceptanceDecision: D017؛ UserScalarReview: Deferred؛ UserPostmanReview: Deferred؛ EducationalWalkthrough: Deferred؛ [سجل التنفيذ](phase-02/steps/S09.md).

- الاعتمادات السابقة: [P02-S08](#p02-s08).
- المخرج المطلوب: Soft Delete لمدة 30 يومًا وRecovery OTP وجدولة الحذف النهائي.
- بوابة التحقق: V2 state transitions وV3 Hangfire schedule.
- بوابة الانتقال: نجاح التحقق المناسب + مراجعة المستخدم وHandoff وفق القاعدة العامة أعلاه.

## P03 البيانات المرجعية والمواقع
- شرط خدمة أو قرار: Q003-01 Approved: Hangfire المؤسس في P02-S04؛ اختبر الجدولة وحراسة/إلغاء الحذف عند الاسترجاع.

<a id="p03-s01"></a>

### P03-S01 نموذج الأنشطة والتصنيفات

- Status: Done؛ ExecutionStatus: Verified؛ VerificationStatus: Passed؛ UserApproval: Approved؛ V4: Approved؛ [سجل التنفيذ](phase-03/steps/S01.md)؛ AcceptanceDecision: D020؛ ApprovalDate: 2026-11-25؛ التجربة الشخصية والشرح Deferred

- الاعتمادات السابقة: [P02-S09](#p02-s09) + Phase Review وHandoff للمرحلة السابقة.
- المخرج المطلوب: شجرة غير محدودة العمق واسم عربي وإنجليزي وحالات تفعيل.
- بوابة التحقق: V2 قواعد الشجرة وV3 Migration.
- بوابة الانتقال: نجاح التحقق المناسب + مراجعة المستخدم وHandoff وفق القاعدة العامة أعلاه.
<a id="p03-s02"></a>

### P03-S02 إدارة التصنيفات للـAdmin

- Status: Done؛ ExecutionStatus: Verified؛ VerificationStatus: Passed؛ UserApproval: Approved؛ V4: Approved؛ [سجل التنفيذ](phase-03/steps/S02.md)؛ AcceptanceDecision: D020؛ ApprovalDate: 2026-11-25؛ التجربة الشخصية والشرح Deferred

- الاعتمادات السابقة: [P03-S01](#p03-s01).
- المخرج المطلوب: CRUD آمن ومنع الدورات والحذف المؤثر.
- بوابة التحقق: V2 Domain وV3 API وConcurrency.
- بوابة الانتقال: نجاح التحقق المناسب + مراجعة المستخدم وHandoff وفق القاعدة العامة أعلاه.
<a id="p03-s03"></a>

### P03-S03 المحافظات والمدن والمناطق

- Status: Done؛ ExecutionStatus: Verified؛ VerificationStatus: Passed؛ UserApproval: Approved؛ V4: Approved؛ [سجل التنفيذ](phase-03/steps/S03.md)؛ AcceptanceDecision: D020؛ ApprovalDate: 2026-11-25؛ التجربة الشخصية والشرح Deferred

- الاعتمادات السابقة: [P03-S02](#p03-s02).
- المخرج المطلوب: Hierarchy ثنائي اللغة وEndpoints للاختيار.
- بوابة التحقق: V2 hierarchy وV3 API pagination.
- بوابة الانتقال: نجاح التحقق المناسب + مراجعة المستخدم وHandoff وفق القاعدة العامة أعلاه.
<a id="p03-s04"></a>

### P03-S04 Seed البيانات الأولية

- Status: Done؛ ExecutionStatus: Verified؛ VerificationStatus: Passed؛ UserApproval: Approved؛ V4: Approved؛ [سجل التنفيذ](phase-03/steps/S04.md)؛ AcceptanceDecision: D020؛ ApprovalDate: 2026-11-25؛ التجربة الشخصية والشرح Deferred

- الاعتمادات السابقة: [P03-S03](#p03-s03).
- المخرج المطلوب: الأنشطة الأربعة وبيانات مواقع قابلة لإعادة التشغيل.
- بوابة التحقق: V3 Seed idempotency وفحص العد.
- بوابة الانتقال: نجاح التحقق المناسب + مراجعة المستخدم وHandoff وفق القاعدة العامة أعلاه.
<a id="p03-s05"></a>

### P03-S05 المرادفات

- Status: Done؛ ExecutionStatus: Verified؛ VerificationStatus: Passed؛ UserApproval: Approved؛ V4: Approved؛ [سجل التنفيذ](phase-03/steps/S05.md)؛ AcceptanceDecision: D020؛ ApprovalDate: 2026-11-25؛ التجربة الشخصية والشرح Deferred

- الاعتمادات السابقة: [P03-S04](#p03-s04).
- المخرج المطلوب: إدارة Synonym Groups عربية وإنجليزية للبحث.
- بوابة التحقق: V2 normalization وV3 Admin API.
- بوابة الانتقال: نجاح التحقق المناسب + مراجعة المستخدم وHandoff وفق القاعدة العامة أعلاه.
<a id="p03-s06"></a>

### P03-S06 نقاط geography

- Status: Done؛ ExecutionStatus: Verified؛ VerificationStatus: Passed؛ UserApproval: Approved؛ V4: Approved؛ [سجل التنفيذ](phase-03/steps/S06.md)؛ AcceptanceDecision: D020؛ ApprovalDate: 2026-11-25؛ التجربة الشخصية والشرح Deferred

- الاعتمادات السابقة: [P03-S05](#p03-s05).
- المخرج المطلوب: Point SRID 4326 والتحقق من Latitude وLongitude.
- بوابة التحقق: V2 coordinates وV3 SQL geography.
- بوابة الانتقال: نجاح التحقق المناسب + مراجعة المستخدم وHandoff وفق القاعدة العامة أعلاه.
<a id="p03-s07"></a>

### P03-S07 Caching البيانات المرجعية

- Status: Done؛ ExecutionStatus: Verified؛ VerificationStatus: Passed؛ UserApproval: Approved؛ V4: Approved؛ [سجل التنفيذ](phase-03/steps/S07.md)؛ AcceptanceDecision: D020؛ ApprovalDate: 2026-11-25؛ التجربة الشخصية والشرح Deferred

- الاعتمادات السابقة: [P03-S06](#p03-s06).
- المخرج المطلوب: IMemoryCache مع إبطال عند تعديل Admin.
- بوابة التحقق: V2 cache rules وV3 stale-data test.
- بوابة الانتقال: نجاح التحقق المناسب + مراجعة المستخدم وHandoff وفق القاعدة العامة أعلاه.

## P04 التاجر والمتجر والفروع

<a id="p04-s01"></a>

### P04-S01 استكمال MerchantAccount

- Status: Done؛ ExecutionStatus: Verified؛ VerificationStatus: Passed؛ UserApproval: Approved؛ V4: Approved؛ [سجل التنفيذ](phase-04/steps/S01.md).
- AcceptanceDecision: D022؛ أغلقت P04 ودمجت عند01dc8f631add967852cc134cb0113967845a75e3 بعدنجاحبوابة ما بعدالدمج، معحفظالفرع؛ التجربة والشرح Deferred. [الإيصال](phase-04/MERGE_RECEIPT.md).

- الاعتمادات السابقة: [P03-S07](#p03-s07) + Phase Review وHandoff للمرحلة السابقة.
- المخرج المطلوب: حالات Pending وChangesRequested وApproved وRejected وSuspended.
- بوابة التحقق: V2 state machine وV3 persistence.
- بوابة الانتقال: نجاح التحقق المناسب + مراجعة المستخدم وHandoff وفق القاعدة العامة أعلاه.
<a id="p04-s02"></a>


### P04-S02 مراجعة واعتماد التاجر

- Status: Done؛ ExecutionStatus: Verified؛ VerificationStatus: Passed؛ UserApproval: Approved؛ V4: Approved؛ [سجل التنفيذ](phase-04/steps/S02.md).
- AcceptanceDecision: D022؛ أغلقت P04 ودمجت عند01dc8f631add967852cc134cb0113967845a75e3 بعدنجاحبوابة ما بعدالدمج، معحفظالفرع؛ التجربة والشرح Deferred. [الإيصال](phase-04/MERGE_RECEIPT.md).

- الاعتمادات السابقة: [P04-S01](#p04-s01).
- المخرج المطلوب: Admin approve وrequest changes وreject مع السبب.
- بوابة التحقق: V2 policies وV3 API وAudit.
- بوابة الانتقال: نجاح التحقق المناسب + مراجعة المستخدم وHandoff وفق القاعدة العامة أعلاه.
- شرط خدمة أو قرار: Q003-03 Approved: تأسيس Audit فعلي مع أول موافقة؛ الفاعل ومعنى العملية والسبب والوقت؛ حفظ ذري وحجب الأسرار؛ اختبار rollback.

<a id="p04-s03"></a>


### P04-S03 إنشاء المتجر

- Status: Done؛ ExecutionStatus: Verified؛ VerificationStatus: Passed؛ UserApproval: Approved؛ V4: Approved؛ [سجل التنفيذ](phase-04/steps/S03.md).
- AcceptanceDecision: D022؛ أغلقت P04 ودمجت عند01dc8f631add967852cc134cb0113967845a75e3 بعدنجاحبوابة ما بعدالدمج، معحفظالفرع؛ التجربة والشرح Deferred. [الإيصال](phase-04/MERGE_RECEIPT.md).

- الاعتمادات السابقة: [P04-S02](#p04-s02).
- المخرج المطلوب: متجر واحد للحساب ونشاط رئيسي واتصال ولوجو اختياري.
- بوابة التحقق: V2 invariants وV3 API.
- بوابة الانتقال: نجاح التحقق المناسب + مراجعة المستخدم وHandoff وفق القاعدة العامة أعلاه.
- شرط خدمة أو قرار: Q003-04 Approved: تأسيس IFileStorage وتنفيذ محلي آمن لرفع اللوجو، والتحقق من الملفات واستمرار التخزين؛ restart وpath safety.

<a id="p04-s04"></a>


### P04-S04 الفروع ونقاط الاستلام

- Status: Done؛ ExecutionStatus: Verified؛ VerificationStatus: Passed؛ UserApproval: Approved؛ V4: Approved؛ [سجل التنفيذ](phase-04/steps/S04.md).
- AcceptanceDecision: D022؛ أغلقت P04 ودمجت عند01dc8f631add967852cc134cb0113967845a75e3 بعدنجاحبوابة ما بعدالدمج، معحفظالفرع؛ التجربة والشرح Deferred. [الإيصال](phase-04/MERGE_RECEIPT.md).

- الاعتمادات السابقة: [P04-S03](#p04-s03).
- المخرج المطلوب: أماكن متعددة وبيانات اتصال fallback وموقع geography.
- بوابة التحقق: V2 fallback وV3 distance-ready data.
- بوابة الانتقال: نجاح التحقق المناسب + مراجعة المستخدم وHandoff وفق القاعدة العامة أعلاه.
<a id="p04-s05"></a>


### P04-S05 مواعيد العمل

- Status: Done؛ ExecutionStatus: Verified؛ VerificationStatus: Passed؛ UserApproval: Approved؛ V4: Approved؛ [سجل التنفيذ](phase-04/steps/S05.md).
- AcceptanceDecision: D022؛ أغلقت P04 ودمجت عند01dc8f631add967852cc134cb0113967845a75e3 بعدنجاحبوابة ما بعدالدمج، معحفظالفرع؛ التجربة والشرح Deferred. [الإيصال](phase-04/MERGE_RECEIPT.md).

- الاعتمادات السابقة: [P04-S04](#p04-s04).
- المخرج المطلوب: جدول أسبوعي وحساب مفتوح الآن والفتح القادم.
- بوابة التحقق: V2 time edge cases وV3 endpoint.
- بوابة الانتقال: نجاح التحقق المناسب + مراجعة المستخدم وHandoff وفق القاعدة العامة أعلاه.
<a id="p04-s06"></a>


### P04-S06 تغيير النشاط الرئيسي

- Status: Done؛ ExecutionStatus: Verified؛ VerificationStatus: Passed؛ UserApproval: Approved؛ V4: Approved؛ [سجل التنفيذ](phase-04/steps/S06.md).
- AcceptanceDecision: D022؛ أغلقت P04 ودمجت عند01dc8f631add967852cc134cb0113967845a75e3 بعدنجاحبوابة ما بعدالدمج، معحفظالفرع؛ التجربة والشرح Deferred. [الإيصال](phase-04/MERGE_RECEIPT.md).

- الاعتمادات السابقة: [P04-S05](#p04-s05).
- المخرج المطلوب: طلب موافقة وبقاء النشاط القديم ومعالجة المنتجات لاحقًا.
- بوابة التحقق: V2 transitions وV3 admin flow.
- بوابة الانتقال: نجاح التحقق المناسب + مراجعة المستخدم وHandoff وفق القاعدة العامة أعلاه.
<a id="p04-s07"></a>


### P04-S07 إدارة المتجر بواسطة Admin

- Status: Done؛ ExecutionStatus: Verified؛ VerificationStatus: Passed؛ UserApproval: Approved؛ V4: Approved؛ [سجل التنفيذ](phase-04/steps/S07.md).
- AcceptanceDecision: D022؛ أغلقت P04 ودمجت عند01dc8f631add967852cc134cb0113967845a75e3 بعدنجاحبوابة ما بعدالدمج، معحفظالفرع؛ التجربة والشرح Deferred. [الإيصال](phase-04/MERGE_RECEIPT.md).

- الاعتمادات السابقة: [P04-S06](#p04-s06).
- المخرج المطلوب: تعديل وتعليق وإخفاء مع سبب وAudit.
- بوابة التحقق: V3 permissions وAudit records.
- بوابة الانتقال: نجاح التحقق المناسب + مراجعة المستخدم وHandoff وفق القاعدة العامة أعلاه.

## P05 المنتجات والصور

تسليم المرحلة: InReview في Draft PR12 واحدة؛ S01–S09 Verified، واعتماد المستخدم وV4 Pending وتسليم P06 Draft. [تقرير التنفيذ](phase-05/DELIVERY_REPORT.md) و[المراجعة](phase-05/PHASE_REVIEW.md).
- شرط خدمة أو قرار: Q003-03 Approved: استخدام Audit المؤسس في P04-S02 وحفظ السجل ذريًا مع التغيير وحجب الأسرار.

<a id="p05-s01"></a>


### P05-S01 نموذج المنتج

- Status: Done؛ ExecutionStatus: Verified؛ VerificationStatus: Passed؛ UserApproval: Approved؛ V4: Approved؛ [سجل التنفيذ](phase-05/steps/S01.md).

- الاعتمادات السابقة: [P04-S07](#p04-s07) + Phase Review وHandoff للمرحلة السابقة.
- المخرج المطلوب: اسم وتفاصيل إلزامية وملاحظات وصور وحالة Draft أوPublished.
- بوابة التحقق: V2 invariants وV3 Migration.
- بوابة الانتقال: نجاح التحقق المناسب + مراجعة المستخدم وHandoff وفق القاعدة العامة أعلاه.
<a id="p05-s02"></a>


- AcceptanceDecision: D026؛ قبول تقني صريح، والتجربة الشخصية والشرح Deferred؛ الإغلاق والدمج قيد التحقق، وP06 غير مأذونة.
### P05-S02 سعر وتوافر الفرع

- Status: Done؛ ExecutionStatus: Verified؛ VerificationStatus: Passed؛ UserApproval: Approved؛ V4: Approved؛ [سجل التنفيذ](phase-05/steps/S02.md).

- الاعتمادات السابقة: [P05-S01](#p05-s01).
- المخرج المطلوب: ProductListing لكل فرع بسعر وحالة مستقلة.
- بوابة التحقق: V2 branch rules وV3 unique constraints.
- بوابة الانتقال: نجاح التحقق المناسب + مراجعة المستخدم وHandoff وفق القاعدة العامة أعلاه.
<a id="p05-s03"></a>


- AcceptanceDecision: D026؛ قبول تقني صريح، والتجربة الشخصية والشرح Deferred؛ الإغلاق والدمج قيد التحقق، وP06 غير مأذونة.
### P05-S03 إنشاء وتعديل Draft

- Status: Done؛ ExecutionStatus: Verified؛ VerificationStatus: Passed؛ UserApproval: Approved؛ V4: Approved؛ [سجل التنفيذ](phase-05/steps/S03.md).

- الاعتمادات السابقة: [P05-S02](#p05-s02).
- المخرج المطلوب: Commands للتاجر مع RowVersion وUnit of Work.
- بوابة التحقق: V2 handlers وV3 conflict 409.
- بوابة الانتقال: نجاح التحقق المناسب + مراجعة المستخدم وHandoff وفق القاعدة العامة أعلاه.
- شرط خدمة أو قرار: Q003-06 Approved: استخدام UoW المؤسس في P02-S01 وحد معاملة وفق D003/D004؛ توسيع العقود حسب الاستخدام.

<a id="p05-s04"></a>


- AcceptanceDecision: D026؛ قبول تقني صريح، والتجربة الشخصية والشرح Deferred؛ الإغلاق والدمج قيد التحقق، وP06 غير مأذونة.
### P05-S04 قواعد النشر

- Status: Done؛ ExecutionStatus: Verified؛ VerificationStatus: Passed؛ UserApproval: Approved؛ V4: Approved؛ [سجل التنفيذ](phase-05/steps/S04.md).

- الاعتمادات السابقة: [P05-S03](#p05-s03).
- المخرج المطلوب: منع النشر دون صورة وفرع وسعر وتوافر وتصنيف صالح.
- بوابة التحقق: V2 policy matrix وV3 API.
- بوابة الانتقال: نجاح التحقق المناسب + مراجعة المستخدم وHandoff وفق القاعدة العامة أعلاه.
- شرط خدمة أو قرار: Q003-04 Approved: اختبار سياسة النشر ببيانات اختبار، ثم اختبار رحلة الرفع والنشر كاملة بعد تجهيز الصور في P05-S05/P05-S06.

<a id="p05-s05"></a>


- AcceptanceDecision: D026؛ قبول تقني صريح، والتجربة الشخصية والشرح Deferred؛ الإغلاق والدمج قيد التحقق، وP06 غير مأذونة.
### P05-S05 رفع الصور الآمن

- Status: Done؛ ExecutionStatus: Verified؛ VerificationStatus: Passed؛ UserApproval: Approved؛ V4: Approved؛ [سجل التنفيذ](phase-05/steps/S05.md).

- الاعتمادات السابقة: [P05-S04](#p05-s04).
- المخرج المطلوب: Magic bytes وحدود وحذف EXIF وإعادة ترميز وأحجام متعددة.
- بوابة التحقق: V2 validation وV3 malicious files.
- بوابة الانتقال: نجاح التحقق المناسب + مراجعة المستخدم وHandoff وفق القاعدة العامة أعلاه.
- شرط خدمة أو قرار: Q003-04 Approved: توسيع معالجة صور المنتجات والتحقق منها فوق IFileStorage المحلي المؤسس في P04-S03؛ اختبارات الملفات الضارة.

<a id="p05-s06"></a>


- AcceptanceDecision: D026؛ قبول تقني صريح، والتجربة الشخصية والشرح Deferred؛ الإغلاق والدمج قيد التحقق، وP06 غير مأذونة.
### P05-S06 Storage abstraction

- Status: Done؛ ExecutionStatus: Verified؛ VerificationStatus: Passed؛ UserApproval: Approved؛ V4: Approved؛ [سجل التنفيذ](phase-05/steps/S06.md).

- الاعتمادات السابقة: [P05-S05](#p05-s05).
- المخرج المطلوب: Local storage داخل Docker وMetadata في SQL.
- بوابة التحقق: V3 persistence وrestart وpath safety.
- بوابة الانتقال: نجاح التحقق المناسب + مراجعة المستخدم وHandoff وفق القاعدة العامة أعلاه.
- شرط خدمة أو قرار: Q003-04 Approved: توسيع تغطية التخزين المحلي المؤسس في P04-S03؛ اختبار استمرار التخزين وrestart وpath safety ورحلة الرفع والنشر كاملة بعد تجهيز الصور.

<a id="p05-s07"></a>


- AcceptanceDecision: D026؛ قبول تقني صريح، والتجربة الشخصية والشرح Deferred؛ الإغلاق والدمج قيد التحقق، وP06 غير مأذونة.
### P05-S07 تحديث التوافر وآخر تحديث

- Status: Done؛ ExecutionStatus: Verified؛ VerificationStatus: Passed؛ UserApproval: Approved؛ V4: Approved؛ [سجل التنفيذ](phase-05/steps/S07.md).

- الاعتمادات السابقة: [P05-S06](#p05-s06).
- المخرج المطلوب: تغييرات مباشرة وLastUpdatedAt دون إخفاء تلقائي.
- بوابة التحقق: V2 rules وV3 API.
- بوابة الانتقال: نجاح التحقق المناسب + مراجعة المستخدم وHandoff وفق القاعدة العامة أعلاه.
<a id="p05-s08"></a>


- AcceptanceDecision: D026؛ قبول تقني صريح، والتجربة الشخصية والشرح Deferred؛ الإغلاق والدمج قيد التحقق، وP06 غير مأذونة.
### P05-S08 الحذف والاسترجاع

- Status: Done؛ ExecutionStatus: Verified؛ VerificationStatus: Passed؛ UserApproval: Approved؛ V4: Approved؛ [سجل التنفيذ](phase-05/steps/S08.md).

- الاعتمادات السابقة: [P05-S07](#p05-s07).
- المخرج المطلوب: Trash لمدة 30 يومًا واستعادة وجدولة حذف الصور النهائي.
- بوابة التحقق: V2 transitions وV3 Hangfire cleanup.
- بوابة الانتقال: نجاح التحقق المناسب + مراجعة المستخدم وHandoff وفق القاعدة العامة أعلاه.
- شرط خدمة أو قرار: Q003-01/Q003-04 Approved: Hangfire المؤسس في P02-S04 وStorage في P04-S03؛ اختبار تنظيف الصور الآمن مع الاسترجاع.

<a id="p05-s09"></a>


- AcceptanceDecision: D026؛ قبول تقني صريح، والتجربة الشخصية والشرح Deferred؛ الإغلاق والدمج قيد التحقق، وP06 غير مأذونة.
### P05-S09 تحكم Admin بالمحتوى

- Status: Done؛ ExecutionStatus: Verified؛ VerificationStatus: Passed؛ UserApproval: Approved؛ V4: Approved؛ [سجل التنفيذ](phase-05/steps/S09.md).

- الاعتمادات السابقة: [P05-S08](#p05-s08).
- المخرج المطلوب: تعديل وإخفاء ونشر وحذف واسترجاع مع Audit.
- بوابة التحقق: V3 authorization وAudit وConcurrency.
- بوابة الانتقال: نجاح التحقق المناسب + مراجعة المستخدم وHandoff وفق القاعدة العامة أعلاه.

## P06 البحث والاكتشاف المحلي

تنفيذ S01–S10 مأذون وفق D027 بتاريخ2026-12-07؛ بوابةP05 متحققة كما في [مرجع البداية](phase-06/PREDECESSOR.md). المراجعة البشرية وV4 Pending، وتسليمP07 Draft/NotStarted. عباراتD026 الأقدم تصف ما قبل هذا الإذن.
- شرط خدمة أو قرار: Q003-03 Approved: استخدام Audit المؤسس في P04-S02.

<a id="p06-s01"></a>


- AcceptanceDecision: D026؛ قبول تقني صريح، والتجربة الشخصية والشرح Deferred؛ الإغلاق والدمج قيد التحقق، وP06 غير مأذونة.
### P06-S01 تجهيز SearchText

- Status: Done؛ ExecutionStatus: Verified؛ VerificationStatus: Passed؛ UserApproval: Approved؛ V4: Approved؛ [سجل التنفيذ](phase-06/steps/S01.md).

- الاعتمادات السابقة: [P05-S09](#p05-s09) + Phase Review وHandoff للمرحلة السابقة.
- المخرج المطلوب: تطبيع وتجميع حقول المنتج والتصنيف والمتجر.
- بوابة التحقق: V2 normalization وV3 index refresh.
- بوابة الانتقال: نجاح التحقق المناسب + مراجعة المستخدم وHandoff وفق القاعدة العامة أعلاه.
<a id="p06-s02"></a>


- AcceptanceDecision: D028؛ قبول تقني صريح، والتجربة والشرح Deferred وLearning البشرية Pending؛ تسليم P07 مشروط بالبوابة، وتنفيذها غير مأذون.
### P06-S02 Full Text Catalog وIndex

- Status: Done؛ ExecutionStatus: Verified؛ VerificationStatus: Passed؛ UserApproval: Approved؛ V4: Approved؛ [سجل التنفيذ](phase-06/steps/S02.md).

- الاعتمادات السابقة: [P06-S01](#p06-s01).
- المخرج المطلوب: Migration قابلة للعكس تعمل داخل SQL Server Docker.
- بوابة التحقق: V3 migration وcatalog health.
- بوابة الانتقال: نجاح التحقق المناسب + مراجعة المستخدم وHandoff وفق القاعدة العامة أعلاه.
<a id="p06-s03"></a>


- AcceptanceDecision: D028؛ قبول تقني صريح، والتجربة والشرح Deferred وLearning البشرية Pending؛ تسليم P07 مشروط بالبوابة، وتنفيذها غير مأذون.
### P06-S03 تعلم CONTAINSTABLE وRANK

- Status: Done؛ ExecutionStatus: Verified؛ VerificationStatus: Passed؛ UserApproval: Approved؛ V4: Approved؛ [سجل التنفيذ](phase-06/steps/S03.md).

- الاعتمادات السابقة: [P06-S02](#p06-s02).
- المخرج المطلوب: Learning checkpoint وتجارب عربية وإنجليزية موثقة.
- بوابة التحقق: V3 عينات ranking وV4 مراجعة النتائج.
- بوابة الانتقال: نجاح التحقق المناسب + مراجعة المستخدم وHandoff وفق القاعدة العامة أعلاه.
<a id="p06-s04"></a>


- AcceptanceDecision: D028؛ قبول تقني صريح، والتجربة والشرح Deferred وLearning البشرية Pending؛ تسليم P07 مشروط بالبوابة، وتنفيذها غير مأذون.
### P06-S04 توسيع المرادفات والأوزان

- Status: Done؛ ExecutionStatus: Verified؛ VerificationStatus: Passed؛ UserApproval: Approved؛ V4: Approved؛ [سجل التنفيذ](phase-06/steps/S04.md).

- الاعتمادات السابقة: [P06-S03](#p06-s03).
- المخرج المطلوب: Synonym expansion واسم المنتج بوزن أعلى.
- بوابة التحقق: V2 query builder وV3 relevance cases.
- بوابة الانتقال: نجاح التحقق المناسب + مراجعة المستخدم وHandoff وفق القاعدة العامة أعلاه.
<a id="p06-s05"></a>


- AcceptanceDecision: D028؛ قبول تقني صريح، والتجربة والشرح Deferred وLearning البشرية Pending؛ تسليم P07 مشروط بالبوابة، وتنفيذها غير مأذون.
### P06-S05 بحث الموقع الدقيق

- Status: Done؛ ExecutionStatus: Verified؛ VerificationStatus: Passed؛ UserApproval: Approved؛ V4: Approved؛ [سجل التنفيذ](phase-06/steps/S05.md).

- الاعتمادات السابقة: [P06-S04](#p06-s04).
- المخرج المطلوب: فلترة geography داخل 1000 متر وحساب المسافة.
- بوابة التحقق: V3 boundary tests عند 999 و1000 و1001 متر.
- بوابة الانتقال: نجاح التحقق المناسب + مراجعة المستخدم وHandoff وفق القاعدة العامة أعلاه.
<a id="p06-s06"></a>


- AcceptanceDecision: D028؛ قبول تقني صريح، والتجربة والشرح Deferred وLearning البشرية Pending؛ تسليم P07 مشروط بالبوابة، وتنفيذها غير مأذون.
### P06-S06 بحث المنطقة اليدوية

- Status: Done؛ ExecutionStatus: Verified؛ VerificationStatus: Passed؛ UserApproval: Approved؛ V4: Approved؛ [سجل التنفيذ](phase-06/steps/S06.md).

- الاعتمادات السابقة: [P06-S05](#p06-s05).
- المخرج المطلوب: نتائج داخل Area دون عرض مسافة أو ترتيب الأقرب.
- بوابة التحقق: V2 mode rules وV3 API.
- بوابة الانتقال: نجاح التحقق المناسب + مراجعة المستخدم وHandoff وفق القاعدة العامة أعلاه.
<a id="p06-s07"></a>


- AcceptanceDecision: D028؛ قبول تقني صريح، والتجربة والشرح Deferred وLearning البشرية Pending؛ تسليم P07 مشروط بالبوابة، وتنفيذها غير مأذون.
### P06-S07 الترتيب والتوافر

- Status: Done؛ ExecutionStatus: Verified؛ VerificationStatus: Passed؛ UserApproval: Approved؛ V4: Approved؛ [سجل التنفيذ](phase-06/steps/S07.md).

- الاعتمادات السابقة: [P06-S06](#p06-s06).
- المخرج المطلوب: Relevance ثم distance ثم availability ثم freshness وخيارات السعر.
- بوابة التحقق: V3 deterministic datasets.
- بوابة الانتقال: نجاح التحقق المناسب + مراجعة المستخدم وHandoff وفق القاعدة العامة أعلاه.
<a id="p06-s08"></a>


- AcceptanceDecision: D028؛ قبول تقني صريح، والتجربة والشرح Deferred وLearning البشرية Pending؛ تسليم P07 مشروط بالبوابة، وتنفيذها غير مأذون.
### P06-S08 نتائج المنتجات والمتاجر والتصنيفات

- Status: Done؛ ExecutionStatus: Verified؛ VerificationStatus: Passed؛ UserApproval: Approved؛ V4: Approved؛ [سجل التنفيذ](phase-06/steps/S08.md).

- الاعتمادات السابقة: [P06-S07](#p06-s07).
- المخرج المطلوب: Tabs data contracts ونتائج مميزة حسب النوع.
- بوابة التحقق: V3 API contracts وV4 Postman.
- بوابة الانتقال: نجاح التحقق المناسب + مراجعة المستخدم وHandoff وفق القاعدة العامة أعلاه.
<a id="p06-s09"></a>


- AcceptanceDecision: D028؛ قبول تقني صريح، والتجربة والشرح Deferred وLearning البشرية Pending؛ تسليم P07 مشروط بالبوابة، وتنفيذها غير مأذون.
### P06-S09 Pagination والأداء

- Status: Done؛ ExecutionStatus: Verified؛ VerificationStatus: Passed؛ UserApproval: Approved؛ V4: Approved؛ [سجل التنفيذ](phase-06/steps/S09.md).

- الاعتمادات السابقة: [P06-S08](#p06-s08).
- المخرج المطلوب: Page size 20 وحد أقصى 50 وفهارس وخطة استعلام.
- بوابة التحقق: V3 load dataset وquery timing.
- بوابة الانتقال: نجاح التحقق المناسب + مراجعة المستخدم وHandoff وفق القاعدة العامة أعلاه.
<a id="p06-s10"></a>


- AcceptanceDecision: D028؛ قبول تقني صريح، والتجربة والشرح Deferred وLearning البشرية Pending؛ تسليم P07 مشروط بالبوابة، وتنفيذها غير مأذون.
### P06-S10 إعداد غير المتوفر

- Status: Done؛ ExecutionStatus: Verified؛ VerificationStatus: Passed؛ UserApproval: Approved؛ V4: Approved؛ [سجل التنفيذ](phase-06/steps/S10.md).

- الاعتمادات السابقة: [P06-S09](#p06-s09).
- المخرج المطلوب: Admin toggle وAvailable ثم Limited ثم Unavailable.
- بوابة التحقق: V2 setting rules وV3 cache invalidation.
- بوابة الانتقال: نجاح التحقق المناسب + مراجعة المستخدم وHandoff وفق القاعدة العامة أعلاه.

## P07 تفاعل العميل والبلاغات

<a id="p07-s01"></a>


- AcceptanceDecision: D028؛ قبول تقني صريح، والتجربة والشرح Deferred وLearning البشرية Pending؛ تسليم P07 مشروط بالبوابة، وتنفيذها غير مأذون.
### P07-S01 مفضلة المنتجات

- Status: Done؛ ExecutionStatus: Verified؛ VerificationStatus: Passed؛ UserApproval: Approved؛ V4: Approved؛ [السجل](phase-07/steps/S01.md).

- الاعتمادات السابقة: [P06-S10](#p06-s10) + Phase Review وHandoff للمرحلة السابقة.
- المخرج المطلوب: حفظ وإلغاء حفظ idempotent للمستخدم المؤكد.
- بوابة التحقق: V2 rules وV3 repeated requests.
- بوابة الانتقال: نجاح التحقق المناسب + مراجعة المستخدم وHandoff وفق القاعدة العامة أعلاه.
<a id="p07-s02"></a>

### P07-S02 مفضلة المتاجر

- Status: Done؛ ExecutionStatus: Verified؛ VerificationStatus: Passed؛ UserApproval: Approved؛ V4: Approved؛ [السجل](phase-07/steps/S02.md).

- الاعتمادات السابقة: [P07-S01](#p07-s01).
- المخرج المطلوب: قائمة مستقلة للمتاجر مع Pagination.
- بوابة التحقق: V2 ownership وV3 API.
- بوابة الانتقال: نجاح التحقق المناسب + مراجعة المستخدم وHandoff وفق القاعدة العامة أعلاه.
<a id="p07-s03"></a>

### P07-S03 بلاغ المنتج

- Status: Done؛ ExecutionStatus: Verified؛ VerificationStatus: Passed؛ UserApproval: Approved؛ V4: Approved؛ [السجل](phase-07/steps/S03.md).

- الاعتمادات السابقة: [P07-S02](#p07-s02).
- المخرج المطلوب: سبب إلزامي وملاحظة وصورة اختيارية وهوية مخفية.
- بوابة التحقق: V2 validation وV3 permissions/media.
- بوابة الانتقال: نجاح التحقق المناسب + مراجعة المستخدم وHandoff وفق القاعدة العامة أعلاه.
<a id="p07-s04"></a>

### P07-S04 بلاغ نقطة الاستلام

- Status: Done؛ ExecutionStatus: Verified؛ VerificationStatus: Passed؛ UserApproval: Approved؛ V4: Approved؛ [السجل](phase-07/steps/S04.md).

- الاعتمادات السابقة: [P07-S03](#p07-s03).
- المخرج المطلوب: أسباب خاصة بالموقع ونفس قواعد الخصوصية.
- بوابة التحقق: V2 reason rules وV3 API.
- بوابة الانتقال: نجاح التحقق المناسب + مراجعة المستخدم وHandoff وفق القاعدة العامة أعلاه.
<a id="p07-s05"></a>

### P07-S05 مراجعة البلاغ للـAdmin

- Status: Done؛ ExecutionStatus: Verified؛ VerificationStatus: Passed؛ UserApproval: Approved؛ V4: Approved؛ [السجل](phase-07/steps/S05.md).

- الاعتمادات السابقة: [P07-S04](#p07-s04).
- المخرج المطلوب: Open وUnderReview وResolved وDismissed دون Auto Hide.
- بوابة التحقق: V2 transitions وV3 admin flow.
- بوابة الانتقال: نجاح التحقق المناسب + مراجعة المستخدم وHandoff وفق القاعدة العامة أعلاه.
<a id="p07-s06"></a>

### P07-S06 إشعار التاجر

- Status: Done؛ ExecutionStatus: Verified؛ VerificationStatus: Passed؛ UserApproval: Approved؛ V4: Approved؛ [السجل](phase-07/steps/S06.md).

- الاعتمادات السابقة: [P07-S05](#p07-s05).
- المخرج المطلوب: Outbox event وإشعار لكل بلاغ صحيح.
- بوابة التحقق: V3 transaction وHangfire delivery.
- بوابة الانتقال: نجاح التحقق المناسب + مراجعة المستخدم وHandoff وفق القاعدة العامة أعلاه.

## P08 الإدارة والتحليلات والموثوقية
- شرط خدمة أو قرار: Q003-01/Q003-02 Approved: استخدام الأحداث/الرسائل وOutbox وWorker المؤسسة في P02-S04؛ اختبار المعاملة والتسليم والتكرار مع حدود ضمان البريد.

<a id="p08-s01"></a>

### P08-S01 Domain Events

- Status: Done؛ ExecutionStatus: Verified؛ VerificationStatus: Passed؛ UserApproval: Approved؛ ReviewStatus: Approved؛ V4: Approved؛ D034؛ ApprovalDate: 2026-12-15؛ ReviewedHead: efe261bbff0d063aaff51843ed19e97fe2d1ebfe.


- الاعتمادات السابقة: [P07-S06](#p07-s06) + Phase Review وHandoff للمرحلة السابقة.
- المخرج المطلوب: أحداث داخلية واضحة دون ربط Domain بالخدمات الخارجية.
- بوابة التحقق: V2 event emission وhandler isolation.
- بوابة الانتقال: نجاح التحقق المناسب + مراجعة المستخدم وHandoff وفق القاعدة العامة أعلاه.
- شرط خدمة أو قرار: Q003-02 Approved: استكمال تغطية أحداث المجالات فوق عقد الرسائل الأولي في P02-S04.

<a id="p08-s02"></a>

### P08-S02 Transactional Outbox

- Status: Done؛ ExecutionStatus: Verified؛ VerificationStatus: Passed؛ UserApproval: Approved؛ ReviewStatus: Approved؛ V4: Approved؛ D034؛ ApprovalDate: 2026-12-15؛ ReviewedHead: efe261bbff0d063aaff51843ed19e97fe2d1ebfe.

- الاعتمادات السابقة: [P08-S01](#p08-s01).
- المخرج المطلوب: OutboxMessages محفوظة مع نفس Transaction.
- بوابة التحقق: V3 rollback وduplicate processing.
- بوابة الانتقال: نجاح التحقق المناسب + مراجعة المستخدم وHandoff وفق القاعدة العامة أعلاه.
- شرط خدمة أو قرار: Q003-02 Approved: استكمال تغطية Outbox المؤسس في P02-S04 واختبارات rollback والتكرار؛ لا ضمان عدم تكرار Email عند فشل الشبكة.

<a id="p08-s03"></a>

### P08-S03 Hangfire processing

- Status: Done؛ ExecutionStatus: Verified؛ VerificationStatus: Passed؛ UserApproval: Approved؛ ReviewStatus: Approved؛ V4: Approved؛ D034؛ ApprovalDate: 2026-12-15؛ ReviewedHead: efe261bbff0d063aaff51843ed19e97fe2d1ebfe.


- الاعتمادات السابقة: [P08-S02](#p08-s02).
- المخرج المطلوب: Worker idempotent وRetry وDead-letter handling عملي.
- بوابة التحقق: V3 restart وfailure recovery.
- بوابة الانتقال: نجاح التحقق المناسب + مراجعة المستخدم وHandoff وفق القاعدة العامة أعلاه.
- شرط خدمة أو قرار: Q003-01/Q003-02 Approved: استكمال التعافي وRetry وDead-letter والمراقبة للمعالجة المؤسسة في P02-S04.

<a id="p08-s04"></a>

### P08-S04 Audit Service وInterceptor

- Status: Done؛ ExecutionStatus: Verified؛ VerificationStatus: Passed؛ UserApproval: Approved؛ ReviewStatus: Approved؛ V4: Approved؛ D034؛ ApprovalDate: 2026-12-15؛ ReviewedHead: efe261bbff0d063aaff51843ed19e97fe2d1ebfe.


- الاعتمادات السابقة: [P08-S03](#p08-s03).
- المخرج المطلوب: سجل معنى العملية والقيم قبل وبعد دون أسرار.
- بوابة التحقق: V2 redaction وV3 same-transaction audit.
- بوابة الانتقال: نجاح التحقق المناسب + مراجعة المستخدم وHandoff وفق القاعدة العامة أعلاه.
- شرط خدمة أو قرار: Q003-03 Approved: استكمال Audit المؤسس في P04-S02؛ التغطية وService/Interceptor والقيم قبل وبعد.

<a id="p08-s05"></a>

### P08-S05 Analytics event capture

- Status: Done؛ ExecutionStatus: Verified؛ VerificationStatus: Passed؛ UserApproval: Approved؛ ReviewStatus: Approved؛ V4: Approved؛ D034؛ ApprovalDate: 2026-12-15؛ ReviewedHead: efe261bbff0d063aaff51843ed19e97fe2d1ebfe.


- الاعتمادات السابقة: [P08-S04](#p08-s04).
- المخرج المطلوب: Impression وViews وPhone وWhatsApp وFavorites وAnonymous ID.
- بوابة التحقق: V3 registered/anonymous cases.
- بوابة الانتقال: نجاح التحقق المناسب + مراجعة المستخدم وHandoff وفق القاعدة العامة أعلاه.
<a id="p08-s06"></a>

### P08-S06 Deduplication

- Status: Done؛ ExecutionStatus: Verified؛ VerificationStatus: Passed؛ UserApproval: Approved؛ ReviewStatus: Approved؛ V4: Approved؛ D034؛ ApprovalDate: 2026-12-15؛ ReviewedHead: efe261bbff0d063aaff51843ed19e97fe2d1ebfe.

- الاعتمادات السابقة: [P08-S05](#p08-s05).
- المخرج المطلوب: منع تضخيم المشاهدات 30 دقيقة والنقرات السريعة.
- بوابة التحقق: V2 windows وV3 clock-controlled tests.
- بوابة الانتقال: نجاح التحقق المناسب + مراجعة المستخدم وHandoff وفق القاعدة العامة أعلاه.
<a id="p08-s07"></a>

### P08-S07 Merchant analytics queries

- Status: Done؛ ExecutionStatus: Verified؛ VerificationStatus: Passed؛ UserApproval: Approved؛ ReviewStatus: Approved؛ V4: Approved؛ D034؛ ApprovalDate: 2026-12-15؛ ReviewedHead: efe261bbff0d063aaff51843ed19e97fe2d1ebfe.

- الاعتمادات السابقة: [P08-S06](#p08-s06).
- المخرج المطلوب: أرقام مجمعة لحظية أو شبه لحظية دون اتجاهات.
- بوابة التحقق: V3 aggregation accuracy وpagination.
- بوابة الانتقال: نجاح التحقق المناسب + مراجعة المستخدم وHandoff وفق القاعدة العامة أعلاه.
<a id="p08-s08"></a>

### P08-S08 Admin operational views

- Status: Done؛ ExecutionStatus: Verified؛ VerificationStatus: Passed؛ UserApproval: Approved؛ ReviewStatus: Approved؛ V4: Approved؛ D034؛ ApprovalDate: 2026-12-15؛ ReviewedHead: efe261bbff0d063aaff51843ed19e97fe2d1ebfe.

- الاعتمادات السابقة: [P08-S07](#p08-s07).
- المخرج المطلوب: مؤشرات الحسابات والبلاغات والJobs دون كشف أسرار.
- بوابة التحقق: V3 authorization وdata minimization.
- بوابة الانتقال: نجاح التحقق المناسب + مراجعة المستخدم وHandoff وفق القاعدة العامة أعلاه.
<a id="p08-s09"></a>

### P08-S09 Serilog وCorrelation

- Status: Done؛ ExecutionStatus: Verified؛ VerificationStatus: Passed؛ UserApproval: Approved؛ ReviewStatus: Approved؛ V4: Approved؛ D034؛ ApprovalDate: 2026-12-15؛ ReviewedHead: efe261bbff0d063aaff51843ed19e97fe2d1ebfe.

- الاعتمادات السابقة: [P08-S08](#p08-s08).
- المخرج المطلوب: Structured logs وPerformanceBehavior وسياسة Redaction.
- بوابة التحقق: V3 trace request end-to-end.
- بوابة الانتقال: نجاح التحقق المناسب + مراجعة المستخدم وHandoff وفق القاعدة العامة أعلاه.

## P09 التقوية والاستعداد للتسليم
- شرط خدمة أو قرار: Q003-05 Approved: استكمال تغطية Logging وCorrelation ID والتتبع والمراقبة المؤسسة في P01؛ حجب الأسرار مطلوب من البداية.

<a id="p09-s01"></a>

### P09-S01 مراجعة أمنية

- Status: Done؛ ExecutionStatus: Verified؛ VerificationStatus: Passed؛ UserApproval: Approved؛ ReviewStatus: Approved؛ V4: Approved؛ Authorization: D035؛ AcceptanceDecision: D036.

- الاعتمادات السابقة: [P08-S09](#p08-s09) + Phase Review وHandoff للمرحلة السابقة.
- المخرج المطلوب: Checklist للأسرار وCookies وCSRF وRate Limits والرفع والصلاحيات.
- بوابة التحقق: V1 analyzers وV3 abuse cases.
- بوابة الانتقال: نجاح التحقق المناسب + مراجعة المستخدم وHandoff وفق القاعدة العامة أعلاه.
<a id="p09-s02"></a>

### P09-S02 مراجعة قاعدة البيانات

- Status: Done؛ ExecutionStatus: Verified؛ VerificationStatus: Passed؛ UserApproval: Approved؛ ReviewStatus: Approved؛ V4: Approved؛ Authorization: D035؛ AcceptanceDecision: D036.

- الاعتمادات السابقة: [P09-S01](#p09-s01).
- المخرج المطلوب: فهارس وقيود وMigrations من الصفر وBackup/restore محلي.
- بوابة التحقق: V3 clean database وrestore drill.
- بوابة الانتقال: نجاح التحقق المناسب + مراجعة المستخدم وHandoff وفق القاعدة العامة أعلاه.
<a id="p09-s03"></a>

### P09-S03 اختبارات الرحلات الكاملة

- Status: Done؛ ExecutionStatus: Verified؛ VerificationStatus: Passed؛ UserApproval: Approved؛ ReviewStatus: Approved؛ V4: Approved؛ Authorization: D035؛ AcceptanceDecision: D036.

- الاعتمادات السابقة: [P09-S02](#p09-s02).
- المخرج المطلوب: Postman Collection لحسابات وتاجر ومنتج وبحث وبلاغ.
- بوابة التحقق: V4 repeatable collection.
- بوابة الانتقال: نجاح التحقق المناسب + مراجعة المستخدم وHandoff وفق القاعدة العامة أعلاه.
<a id="p09-s04"></a>

### P09-S04 اختبارات الأداء الأساسية

- Status: Done؛ ExecutionStatus: Verified؛ VerificationStatus: Passed؛ UserApproval: Approved؛ ReviewStatus: Approved؛ V4: Approved؛ Authorization: D035؛ AcceptanceDecision: D036.

- الاعتمادات السابقة: [P09-S03](#p09-s03).
- المخرج المطلوب: Baselines للبحث والقوائم وAnalytics والJobs.
- بوابة التحقق: V3 load profile وthresholds موثقة.
- بوابة الانتقال: نجاح التحقق المناسب + مراجعة المستخدم وHandoff وفق القاعدة العامة أعلاه.
<a id="p09-s05"></a>

### P09-S05 اختبار Docker clean-room

- Status: Done؛ ExecutionStatus: Verified؛ VerificationStatus: Passed؛ UserApproval: Approved؛ ReviewStatus: Approved؛ V4: Approved؛ Authorization: D035؛ AcceptanceDecision: D036.

- الاعتمادات السابقة: [P09-S04](#p09-s04).
- المخرج المطلوب: تشغيل من Clone جديد وتعليمات bootstrap.
- بوابة التحقق: V3 no-local-dependency run.
- بوابة الانتقال: نجاح التحقق المناسب + مراجعة المستخدم وHandoff وفق القاعدة العامة أعلاه.
<a id="p09-s06"></a>

### P09-S06 توثيق API والتشغيل

- Status: Done؛ ExecutionStatus: Verified؛ VerificationStatus: Passed؛ UserApproval: Approved؛ ReviewStatus: Approved؛ V4: Approved؛ Authorization: D035؛ AcceptanceDecision: D036.

- الاعتمادات السابقة: [P09-S05](#p09-s05).
- المخرج المطلوب: Scalar كامل وPostman وConfiguration وTroubleshooting.
- بوابة التحقق: V1 broken-link/config check وV4 walkthrough.
- بوابة الانتقال: نجاح التحقق المناسب + مراجعة المستخدم وHandoff وفق القاعدة العامة أعلاه.
<a id="p09-s07"></a>

### P09-S07 Release candidate review

- Status: Done؛ ExecutionStatus: Verified؛ VerificationStatus: Passed؛ UserApproval: Approved؛ ReviewStatus: Approved؛ V4: Approved؛ Authorization: D035؛ AcceptanceDecision: D036.
- ملف العمل: [S07](phase-09/steps/S07.md).

- الاعتمادات السابقة: [P09-S06](#p09-s06).
- المخرج المطلوب: قائمة Known Issues وDeferred Scope وقرار جاهزية.
- بوابة التحقق: جميع طبقات التحقق وموافقة المستخدم.
- بوابة الانتقال: نجاح التحقق المناسب + مراجعة المستخدم وHandoff وفق القاعدة العامة أعلاه.
