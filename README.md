# HawalekNow — حوالك ناو

إغلاق D036 الفعلي: P09 Done/Approved وPR17 Merged/Closed بـSquash عند `b13b62ffea2aa259d14ceda8fdf36b1d10c66e50`؛ main متحققة على نفس SHA بفحوص كاملة ومعزولة. [الإيصال](planning/phase-09/MERGE_RECEIPT.md) و[تسليم Backend P00–P09](planning/phase-09/BACKEND_HANDOVER.md) على فرع P09 المحتفظ به. ProductionReady NotGranted؛ Frontend/Hosting غير مأذونتين والتجربة والشرح Deferred وLearning Pending. الفقرات الأقدم تاريخية.

D036 —2026-12-18: P09 S01–S07 Approved تقنيًا على `3bcec7a4a7f7f90836d6f369d98c2b6305491141`. الإغلاق وReady/Squash لـPR17 مأذونان بعد البوابات وCI رأس الإغلاق ثم main والتحقق بعد الدمج، وفق [سجل الإغلاق](planning/phase-09/CLOSURE.md). لا ProductionReady أوإذن نشر أوFrontend أوالاستضافة. التجربة والشرح Deferred وLearning البشرية Pending؛ الأوصاف الأقدم أدناه تاريخية.


P09 S01–S07 Verified تقنيًا، والمرحلة InReview. [حزمة RC](planning/phase-09/DELIVERY_REPORT.md) و[دليل التشغيل](backend/P09_OPERATIONS.md) و[القيود المفتوحة](planning/phase-09/KNOWN_ISSUES.md). التسليم في Draft PR17 واحدة؛ اعتماد المستخدم وReviewStatus وV4 Pending، والتجربة والشرح Deferred، وProductionReady غير ممنوحة. السجلات الأقدم أدناه تاريخية.

D035 —2026-12-16: بدأ تنفيذ P09-S01–S07 من main24de586ecc1ac51d88a0c33a640546e672235d16 بعد التحقق منPR16 وCI49566625164 وإيصالP08 المحفوظ. [خطة التحقق](planning/phase-09/PLAN.md)؛ النهاية Draft PR/InReview واعتمادالمستخدم وV4 Pending والتجربةوالشرح Deferred. لاReady أوMerge أوإنتاج. فقرات منعP09 الأقدم تاريخية قبل هذا الإذن.

قبول D034 بتاريخ 2026-12-15: P08 Approved تقنيًا عند `efe261bbff0d063aaff51843ed19e97fe2d1ebfe`، وإغلاقها وReady/Squash لـPR16 مأذونان بعد البوابات وCI رأس الإغلاق. الدمج وما بعده Pending، وتسليم P09 Draft حتى بوابته وP09 NotStarted دون تنفيذ. التجربة والشرح Deferred وLearning البشرية Pending؛ القياس بأحداث الواجهة الصريحة، والبريد Mailpit للتطوير فقط والتكرار الخارجي ممكن، والاحتفاظ النهائي قرار مستقل. [سجل الإغلاق](planning/phase-08/CLOSURE.md). الأوصاف الأقدم تاريخية.

P07 **Done/Approved تقنيًا وفق D032**؛ [الإغلاق](planning/phase-07/CLOSURE.md) نجح على الرأس المراجع وينتظر CI Commit الإغلاق وReady/Squash لـPR15. الدمج وما بعده Pending، وتسليم P08 Draft حتى بوابته وP08 NotStarted وغير مأذونة. الفقرات الأقدم تاريخية.

قبول D032 بتاريخ 2026-12-13: P07 Approved تقنيًا عند `5e3adfb3203368379a61f22e9f6c10629fddc329`؛ إغلاقها وReady/Squash لـPR15 مأذونان بعد فحوص الإغلاق وCI رأسها. تسليم P08 Draft حتى نجاح بوابة ما بعد الدمج، وP08 NotStarted دون تنفيذ. التجربة والشرح Deferred وLearning البشرية Pending؛ البريد Mailpit للتطوير فقط، لا exactly-once، والاحتفاظ النهائي قرار مستقل. الإيصال الفعلي يسجل على فرع P07 المحفوظ دون Commit مباشر على main. الفقرات الأقدم تاريخية. [سجل الإغلاق](planning/phase-07/CLOSURE.md).

الحالة الحالية **P07 InReview** وفق D031 في [Draft PR #15](https://github.com/mohamedfathy5242420-cloud/HawalekNow/pull/15) واحدة. S01–S06 Verified تقنيًا، واعتماد المستخدم وV4 Pending، وتسليم P08 Draft/NotStarted. [التقرير](planning/phase-07/DELIVERY_REPORT.md) و[التشغيل](backend/P07_OPERATIONS.md) و[الأدلة](planning/phase-07/verification.json). الشرح والتجربة الشخصية Deferred وLearning البشرية Pending. لا Ready أو Merge أو بدء P08. الفقرات الأقدم أدناه تاريخية.

D030: قبول تقني صريح للصيانة D029 على `3ae396d`، مع إذن Ready/Squash لـPR14 بعد بوابات الإغلاق وCI الرأس الفعلي. [الإغلاق](docs/maintenance/dotnet10-security/CLOSURE.md) يحفظ الحدود؛ لا تثبيت SDK عام أو بدء P07 أو إعادة تصنيف محاولة Windows. الفقرات الأقدم تاريخية.

الصيانة D029 مستقلة عن المراحل وفي InReview: [ترقيع .NET10 الأمني](docs/maintenance/dotnet10-security/README.md)، حتى Draft PR والتحقق، دون دمج أوP07. سجل P06 التالي تاريخي ويحفظ نسخها وقت الإغلاق.

إغلاق P06 الفعلي وفق D028: P06 Done/Approved وPR13 Merged/Closed بـSquash عند `bd945b583a31a46baaaf9b3e182812df5b546605`. تطابقت main محليًا وبعيدًا بعد ff-only ونجحت فحوص ما بعد الدمج وCI على نفس SHA. [إيصال الدمج](planning/phase-06/MERGE_RECEIPT.md) محفوظ على فرع P06؛ يتضمن قيد تحذيرات NuGetAudit الأمنية الحالية غير المعالجة، ولا يمثل اعتمادًا أمنيًا أو إنتاجيًا. تسليم P07 Ready وP07 NotStarted وغير مأذونة للتنفيذ. التجربة الشخصية والشرح Deferred ومراجعة Learning البشرية Pending. الفقرات الأقدم تاريخية.

الحالة الحالية2026-12-07: تنفيذP06 مأذون وفق D027 منmain المتحقق منها86fba9366d14586dac956b280168929559603d30. [التصميم](planning/phase-06/DESIGN.md) و[مرجع بوابةP05](planning/phase-06/PREDECESSOR.md)؛ الأوصاف الأقدم أدناه تاريخية. التسليم المستهدفDraft PR/InReview واعتماد المستخدم وV4 Pending، وP07 Draft/NotStarted، دونReady أوMerge أوP07.

الحالة الحالية وفق D026: قبول P05 بشري تقني صريح بناءً على التنفيذ وأدلة التحقق، بما فيها تنظيم الكود وقائمة منتجات المالك. الإغلاق وReady/Squash وفحوص ما بعد الدمج قيد التحقق وفق [سجل الإغلاق](planning/phase-05/CLOSURE.md). التجربة الشخصية والشرح Deferred وليسا Passed؛ تسليم P06 Draft حتى نجاح بوابة main، وتنفيذها غير مأذون. الأذونات والفقرات السابقة أدناه تاريخية في نطاقها.

الفقرة التالية تحفظ سجل بدء P04 وتسليمها قبل قبول D022:

أغلقت P03 ودمجت وفق D020، ونجحت فحوص ما بعد الدمج وCI main؛ [الإيصال](planning/phase-03/MERGE_RECEIPT.md). بدأ تنفيذ P04 وفق D021 من main المتحقق منها. [الحالة الحالية](docs/CURRENT_STATE.md) و[التصميم](planning/phase-04/DESIGN.md) و[مراجعة المرحلة](planning/phase-04/PHASE_REVIEW.md). تسلم P04 كاملة InReview في Draft PR واحدة مع UserApproval/V4 Pending وتسليم P05 Draft؛ لا دمج P04 أوبدء P05. التجربة الشخصية والشرح السابقان Deferred وليسا Passed.

منصة لاكتشاف المنتجات والتجار القريبين في مصر ومقارنة السعر والتوافر لكل فرع ثم التواصل مباشرة مع التاجر. البيع يتم خارج المنصة؛ لا سلة أو دفع أو شحن داخلها.

## بداية أي Agent

اقرأ [CURRENT_STATE](docs/CURRENT_STATE.md) ثم [DECISIONS](docs/DECISIONS.md) و[SCOPE](docs/SCOPE.md) و[GIT_WORKFLOW](docs/GIT_WORKFLOW.md) و[ROADMAP](planning/ROADMAP.md)، وملف الخطوة والتسليم السابق. وفق D012 نفذ خطوات المرحلة المأذونة بالتتابع بعد نجاح التحقق التقني؛ المراجعة والاعتماد على مستوى المرحلة. لا تبدأ التالية أو تدمج قبل إذنها واعتماد السابقة.

## هيكل المستودع

قاعدة تنظيم الكود لكل الخطوات القادمة: ملف مستقل لكل Request/Command/Query وHandler وValidator، واسم الملف مطابق لاسم النوع، في جميع الطبقات والوحدات وطلبات HTTP والاختبارات. تجمع ملفات كل use case تحت Feature واضحة، وتوضع أدوات الاختبارات في Fixtures. راجع [دليل تنظيم الكود](backend/CODE_ORGANIZATION.md) و[تعليمات المستودع](AGENTS.md).

| المسار | الغرض |
| --- | --- |
| [backend/](backend/README.md) | Solution ومشاريع Clean Architecture والاختبارات؛ تفاصيل التشغيل في backend/README |
| [docs/](docs/CURRENT_STATE.md) | حالة المشروع والقرارات والنطاق وقواعد Git |
| [planning/](planning/ROADMAP.md) | الخريطة والقوالب والخطوات والتسليم وفاحصا التوثيق |
| [docker/](docker/README.md) | Compose محلي لـSQL Server 2025 Full Text وMailpit؛ أوامر التشغيل والفحص |
| global.json | اختيار .NET SDK |

الواجهة مؤجلة؛ لم ينشأ مجلد frontend أو Angular أو أدواته. مرجعا المتطلبات وخطة Backend في جذر المستودع محفوظان دون تعديل.

## متطلبات التطوير

SDK المثبتة للمستودع .NET **10.0.405** وفقD029؛ التحقق المحلي يستخدم نسخة معزولة، وSDK الجهاز العامة لم تتغير. [global.json](global.json) يستخدم `latestPatch` داخل feature band `10.0.4xx` فقط، و`allowPrerelease: false`. لا انتقال تلقائي إلى band أحدث أو .NET major آخر. يفشل الاختيار عند غياب SDK متوافق؛ تغيير السياسة يحتاج مراجعة.

Git وPowerShell 7 لفحوص التوثيق، وDocker Linux/amd64 للخدمات والصور. نتائج SQL/FTS/Mailpit والاستمرار التاريخية في S06؛ لا تفترض صحة خدمة متوقفة. [Workflow P01](.github/workflows/p01-baseline.yml) يتحقق على GitHub دون أسرار أو نشر؛ نتائجه الفعلية في مراجعة المرحلة. API بلا ميزات تجارية.

## الأوامر المتاحة الآن

من جذر المستودع:

```powershell
dotnet --version
dotnet sln backend/HawalekNow.slnx list
dotnet restore backend/HawalekNow.slnx --locked-mode
dotnet build backend/HawalekNow.slnx --no-restore
dotnet test backend/HawalekNow.slnx --no-build --no-restore
dotnet format backend/HawalekNow.slnx --verify-no-changes --no-restore
& ./planning/verify-roadmap.ps1
& ./planning/verify-git-workflow.ps1
& ./planning/test-phase-gates.ps1
git diff --check
```

[Backend](backend/README.md) يشرح الطبقات والتشغيل، و[Modules](backend/MODULES.md) يوضح الملكية، و[الحزم والتراخيص](backend/PACKAGES.md) تسجل النسخ والتوافق. الحل عند إغلاق P03 يضم 370 اختبارًا ناجحًا (47 Architecture و247 Integration و76 Unit)؛ الهوية والأمان والبيانات المرجعية والمواقع وSeed وCache منفذة وفق مراجعات مراحلها. خدمات Docker وFTS والاستمرار في S06 لها أدلة تاريخية؛ حالتها الحالية في مراجعة P01. Git على هذا الجهاز يحتاج -c safe.directory=D:/HwalekNow لاختلاف الملكية؛ الفاحص يحسب المسار الفعلي ليعمل على Linux وWindows.


تحديث D026 —2026-12-02: قبول P05 تقني صريح يشمل التنظيم وقائمة المالك؛ الإغلاق وReady/Squash وفحوص ما بعد الدمج قيد التنفيذ وفق [CLOSURE](planning/phase-05/CLOSURE.md). التجربة الشخصية والشرح Deferred؛ لا تنفيذ P06، وتسليمها Draft حتى البوابة. الفقرات الأقدم سجل تاريخي.
