# صيانة .NET10 الأمنية المستقلة

Authorization: D029
Status: InProgress
ReviewStatus: Pending
MergeAuthorization: NotAuthorized
BaseMain: bd945b583a31a46baaaf9b3e182812df5b546605
P06Status: Done
P06Review: Approved
P07Handoff: Ready
P07Status: NotStarted
P07Execution: NotAuthorized

تعالج المهمة التنبيهات المعلنة بعد إغلاق P06 في فرع وDraft PR مستقلين. [الإذن](../../DECISIONS.md) و[إيصال P06 التاريخي](../../../planning/phase-06/MERGE_RECEIPT.md) منفصلان عن الأدلة الجديدة. بيانات إيصال0d847a2 منسوخة مطابقة بالبايت إلى هذا الفرع وفق [بصمات المصدر](p06-receipt-import.json)، دون إعادة دمج كود P06 أو تعديل نتائجها أو نسخها التاريخية. تخص تغييرات README/CURRENT_STATE الحالية الصيانة الجديدة.

## التشخيص والإصلاح

[التدقيق قبل التحديث](audit-before.json) حديث منSDK الجهاز10.0.401 مع forced locked restore وHTTP cache معزول، ويشمل المشاريع السبعة والمباشر والانتقالي. سجل13 مشاهدة للتنبيهين، في3 حزم مميزة؛ SDK الجهاز و.NET/ASP.NET Runtime10.0.12 كانت متأثرة. وجود نسخ متأثرة مثبت؛ قابلية استغلال التطبيق تحديدًا لم تثبت، وغياب إثباتها ليس معالجة.

| التنبيه | السابق | التحديث | سلسلة الاعتماد |
| --- | --- | --- | --- |
| [GHSA-47j5-f64q-w7xc](https://github.com/advisories/GHSA-47j5-f64q-w7xc) | Identity.EntityFrameworkCore وExtensions.Identity.Core10.0.14؛ ASP.NET shared runtime10.0.12 | حزمتا Identity10.0.16 وRuntime10.0.16 | Infrastructure → Identity EF → Identity.Stores → Identity.Core؛ Core توفرها أيضًا ASP.NET في تطبيق الويب |
| [GHSA-jhxf-6qff-p2jg](https://github.com/advisories/GHSA-jhxf-6qff-p2jg) | Bcl.Cryptography10.0.2؛ .NET shared runtime10.0.12 | pin صريح Bcl.Cryptography10.0.16 داخل Infrastructure وRuntime10.0.16 | Tokens.Jwt8.19.2 → IdentityModel.Tokens8.19.2 → Bcl.Cryptography10.0.2؛ توجد أيضًا سلسلة SqlClient/IdentityModel الانتقالية |

فُحصت metadata الرسمية لIdentityModel.Tokens8.20 و8.21 و8.22 و8.23 و8.25: كلها ما زالت تطلب Cryptography10.0.2. لذلك لم تتغير عائلة JWT؛ override exact محدود للحزمة المتأثرة إلى [10.0.16](https://www.nuget.org/packages/Microsoft.Bcl.Cryptography/10.0.16). يراجع إزالته عند تحديث مناسب للمصدر يغني عنه. لا ترقية MediatR12.5.0 أوSerilog أوHangfire أوMagick أوحزم غير مرتبطة مباشرة.

Identity EF16 تتطلب Relational/Identity.Stores16، ولذلك ضُبطت حزم SQLServer وNTS وDesign والأداة dotnet-ef على16، وLogging.Abstractions16 لتلبية الحد الأدنى. SqlClient6.1.8 تغيير انتقالي يفرضه SQLServer16، وتبعته ConfigurationManager/EventLog/ProtectedData9.0.21. لا downgrades مقصودة أو override لتعارض. [الرسم والفروق لكل مشروع والتراخيص](package-delta.json):125 زوجًا قبل وبعد، و32 زوج نسخة جديدًا، كلها MIT بحسب nuspec المستعادة. شروط الحزم القديمة LGPL وشروط Microsoft الخاصة وإشعاراتها محفوظة.

فُحصت بقية أسماء الحزم في التنبيهين وفق [نطاق المصدر الرسمي الكامل](advisory-scope.json): System.Formats.Cbor وSystem.Text.Json لا تظهر كحزم NuGet مستقلة في lockfiles السبعة، ولا أضيفتا لإخفاء اعتماد Runtime. System.Text.Json الموجودة في shared runtime تعالج بتحديثه إلى16. Web.ProjectTemplates10.0 كانت ضمنSDK401؛ ملف templates فيSDK405 المعزولة هوmicrosoft.dotnet.web.projecttemplates.10.0.10.0.16.nupkg. لا.NET11 أوself-contained runtime packs لمنصات أخرى في الرسم؛ الاستخدام الحالي Windows/x64 محلي وLinux/amd64 فيDocker/CI. أسماء حزم runtime للمعماريات الأخرى موثقة كتوفرات غير مستخدمة، وليست فحوصًا منفذة لتلك المعماريات.

## SDK والصور

[بيانات Microsoft وقت التنفيذ](https://builds.dotnet.microsoft.com/dotnet/release-metadata/10.0/releases.json) تربط إصدار الأمان10.0.16 بـSDK10.0.405. بقي feature band10.0.4xx وrollForward=latestPatch وallowPrerelease=false وnet10.0. SDK معزولة فيtmp بعد تحققSHA512 الرسمي؛ لاPATH أوتثبيت جهاز عام تغير. SDK الجهاز10.0.401 وRuntime10.0.12 ما زالت مثبتة، ولا تحسب دليلًا للترقيع. لتشغيل أوامر المشروع باسمdotnet مباشرة خارج التحقق المعزول، يلزم تثبيتSDK405 المتوافق لاحقًا؛ لم ينفذ تثبيت عام.

| الموضع | قبل | الهدف الجديد |
| --- | --- | --- |
| SDK المستودع/CI/build | 10.0.401 | 10.0.405 |
| .NET وASP.NET shared runtime | 10.0.12 | 10.0.16 |
| SDK image digest | e70cdb7f80b0348f5cb85f19a8f670fca061f033d57eed12fa003d58b0e06317 | aff8e56307cc2389d1b07d60a2d9512402361d445be6e24630e1edf89ae50bcd |
| ASP.NET image digest | 222759b391a1aaf241166672c8f99b2d4ada452e7b5319f3c6e8f265a37b5ad4 | e4f02c02f087efd118ac2d279306df7ef2c686945dd9e42e53a5666564830cd7 |

الـdigests منMCR الرسمية. SQL وMailpit وصورهما بقيت كما هي. فحص صورةAPI الفعلية وRuntime وdeps.json والنشر والتخزين قيد التنفيذ؛ لا يعتبر توافرTag وحده تحققًا للصورة الناتجة.

## بوابة التدقيق

NuGet.Config يحدد مصدرNuGetV3 ومصدرAudit صريحًا. Directory.Build.props يفعّلNuGetAudit=true وMode=all؛ لاNoWarn أوNuGetAuditSuppress. شرطHawalekNowAuditGate=true يحول فقط NU1900/1902/1903/1904/1905 إلى أخطاء، لا كل تحذيرات المترجم. Directory.Solution.targets يرفضRestore لايدقق كل المشاريع. تستخدمCI forced locked restore معno-http-cache، ثم JSON حديثًا يشمل الانتقالي و[فاحص التقرير](../../../backend/verify-nuget-audit.ps1). لا مصدر متعذر أوتقرير ناقص يعتبر نظيفًا. تظهر low findings في تقريرJSON وتقبلها البوابة؛ التدقيق الحالي سجلصفرًا.

نجحت تحديث graph وlocked restore تحتSDK405، وتأكدAudit7/7 وصفر findings في [التقرير بعد التحديث](audit-after.json). نجحBuild بصفرwarnings/errors وFormat وArchitecture55/55. نجح[اختبار الفاحص](../../../backend/test-nuget-audit-gate.ps1) بقبول2 ورفض10، ورفض التقرير الفعلي القديم. الحل الكامل وDocker وCI والفاحصان والبوابات ما زالت Pending؛ لاResolved شامل قبل اكتمالها. لا تغييرassertions أوtimeouts أوBusiness أوHTTP أوMigrations أوSeed. الموارد المملوكة للاختبار معزولة وتحفظالبيانات والـvolumes؛ لاApp DB migration أوreset أوprune.

## الحدود والتسليم

## محاولة Windows الأولى وفجوة الطاقة

التشغيل الكامل عندc9bf0c9 بدأ علىSDK405 وCoreCLR16 الفعلية، واجتازArchitecture55. ظهر فشل فيتهيئة قاعدةSessionTests عندتنفيذMigration داخلSQL المعزولة، بـExecution Timeout بعدفجوة تجاوزت10ساعات. سجلKernel-Power دخولModern Standby بسببLid بتاريخ10 ديسمبر16:59 بالتوقيت المحلي، وخروجًا11 ديسمبر02:45–02:46؛ SQL وMailpit بقيتاrunning وOOM=false. هذا تزامن مثبت وليس إثباتًا قاطعًا لكلسببSQL. المحاولة فاشلة ولا تسجلPassed أوك890ناجحة. تبقىassertions وtimeouts والمصدرالسلوكي كماهي؛ لا ترحيلللتطبيق أوتنظيفبيانات.

تستخدمإعادةالتحقق runnerCI معزولًا بنفسSDK405 وRuntime16، وتُحفظنسخ وأعدادنتيجته مستقلة عنالمحاولةالمحلية. تطبعCI تقريريالصورةوالتخزين العموميين لإبقاءنسخRuntime وdeps.json والبصمات والصلاحيات متاحةبعدانتهاءrunner، دونأسرار. لا تعنيإعادةتشغيلCI إصلاحًا لإعداداتطاقةالجهاز أوترقيةSDK العامة.

النهاية المستهدفة Draft PR/InReview للصيانة، دونMerge أوReady أوP07. تبقىP06 Done/Approved وتسليمهاP07 Ready تاريخيًا؛ P07 NotStarted وغير مأذونة. التجربة الشخصية والشرح Deferred ومراجعةLearning البشرية Pending. تحفظWord وSeed وتراخيصها والفروع والبيانات والخدمات الأصلية وTARGET_SCHEDULE دون تعديل أوstaging. حدودFTS والأداء عندP06 لا يعاد قياسها أوتصنيفها كسعة إنتاج بهذه الصيانة.
