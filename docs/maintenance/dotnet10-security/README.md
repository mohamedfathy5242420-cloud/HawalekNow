# صيانة .NET 10 الأمنية المستقلة

Authorization: D029
Status: Done
ReviewStatus: Approved
MergeAuthorization: Merged
BaseMain: bd945b583a31a46baaaf9b3e182812df5b546605
P06Status: Done
P06Review: Approved
P07Handoff: Ready
P07Status: NotStarted
P07Execution: NotAuthorized
AcceptanceDecision: D030
ReviewedHead: 3ae396de74e23382b967cd3d5c6a5acdaf5cd230

حالة الصيانة الحالية: Done/Approved وPR14 Merged/Closed؛ [الإيصال الفعلي](MERGE_RECEIPT.md) و[التحقق من الدمج](merge-verification.json). حالة الاعتماد وفق D030 في [سجل الإغلاق](CLOSURE.md). القبول تقني صريح ومحدود بالمستودع والصور المختبرة؛ الفقرات التالية تحفظ سجل التنفيذ قبل القبول وحدوده، ولا تعيد تصنيف محاولة Windows أو SDK الجهاز.

هذه صيانة مستقلة للتنبيهات المعلنة بعد إغلاق P06، على فرع منفصل وDraft PR للمراجعة. [الإذن D029](../../DECISIONS.md) لا يشمل الدمج أو بدء P07 أو إعادة فتح P06. نُقلت بيانات [إيصال P06 التاريخي](../../../planning/phase-06/MERGE_RECEIPT.md) من commit `0d847a2` مطابقة بالبايت قبل إضافة توثيق الصيانة؛ [بصمات النقل](p06-receipt-import.json) تحفظ المصدر. لا يعاد تصنيف نسخ P06 القديمة ونتائجها وتحذيراتها كدليل للترقيع.

## التشخيص والإصلاح

[التدقيق السابق](audit-before.json) شمل المشاريع السبعة والحزم المباشرة والانتقالية، بعد forced locked restore مع HTTP cache معزول. سجل 13 مشاهدة للتنبيهين في ثلاث حزم مميزة. وجود إصدارات متأثرة مثبت؛ قابلية استغلال هذا التطبيق تحديدًا لم تُثبت، وغياب إثباتها ليس معالجة.

| التنبيه | السابق | المصحح المختبر | سلسلة الاعتماد |
| --- | --- | --- | --- |
| [GHSA-47j5-f64q-w7xc](https://github.com/advisories/GHSA-47j5-f64q-w7xc) | Identity.EntityFrameworkCore وExtensions.Identity.Core ‏10.0.14؛ ASP.NET runtime ‏10.0.12 | الحزمتان وASP.NET runtime ‏10.0.16 | Infrastructure → Identity EF → Identity.Stores → Identity.Core؛ توفر ASP.NET أيضًا Core لتطبيق الويب |
| [GHSA-jhxf-6qff-p2jg](https://github.com/advisories/GHSA-jhxf-6qff-p2jg) | Bcl.Cryptography ‏10.0.2؛ .NET runtime ‏10.0.12 | الحزمة و.NET runtime ‏10.0.16 | Tokens.Jwt ‏8.19.2 → IdentityModel.Tokens ‏8.19.2 → Bcl.Cryptography؛ توجد كذلك سلسلة SqlClient/IdentityModel الانتقالية |

راجعت metadata الرسمية لـIdentityModel.Tokens ‏8.20 و8.21 و8.22 و8.23 و8.25؛ كلها ما زالت تطلب Cryptography ‏10.0.2. لذلك بقيت عائلة JWT كما هي، وأضيف pin مباشر exact لـ[Bcl.Cryptography ‏10.0.16](https://www.nuget.org/packages/Microsoft.Bcl.Cryptography/10.0.16) داخل Infrastructure. يراجع إلغاء هذا override عندما يوفر تحديث مناسب للمصدر الاعتماد المصحح.

Identity EF ‏10.0.16 تتطلب Relational وIdentity.Stores ‏10.0.16؛ ضُبطت حزم EF SQLServer وNTS وDesign والأداة dotnet-ef على نفس patch، وLogging.Abstractions ‏10.0.16 لتلبية الحد الأدنى. SqlClient ‏6.1.8 تغيير انتقالي يفرضه EF SQLServer، وتبعته ConfigurationManager وEventLog وProtectedData ‏9.0.21. لا ترقية لـMediatR ‏12.5.0 أوJWT أوSerilog أوHangfire أوMagick أوالمباشر غير المرتبط.

[الفروق لكل مشروع والتراخيص](package-delta.json): بقي العدد 125 زوج اسم/نسخة قبل وبعد؛ فُحصت nuspec للأزواج ذات النسخ الجديدة، وعددها 32، وكلها MIT. شروط الحزم القديمة LGPL وشروط Microsoft الخاصة وإشعاراتها محفوظة؛ لا توصف كل الحزم بأنها MIT.

## بقية النطاق وSDK والصور

[نطاق المصدر الرسمي الكامل](advisory-scope.json) يحفظ جميع الأسماء والنطاقات. System.Formats.Cbor وSystem.Text.Json لا تظهر كحزم NuGet مستقلة في lockfiles السبعة؛ لم تضف مراجع غير لازمة لهما. System.Text.Json الموجودة في shared runtime عولجت بتحديثه إلى 10.0.16، وسُجل ProductVersion الفعلي داخل النسخة المعزولة.

ملف Web.ProjectTemplates داخل SDK ‏10.0.405 المعزولة هو `microsoft.dotnet.web.projecttemplates.10.0.10.0.16.nupkg`. لا .NET 11 أوself-contained runtime packs لمنصات أخرى في الرسم. الاستخدام المختبر Windows/x64 محليًا وLinux/amd64 في CI وDocker؛ لا ادعاء باختبار المعماريات الأخرى.

[بيانات Microsoft](https://builds.dotnet.microsoft.com/dotnet/release-metadata/10.0/releases.json)، المراجعة مجددًا يوم12 ديسمبر، تربط إصدار الأمان 10.0.16 بـSDK ‏10.0.405. بقي feature band ‏10.0.4xx وrollForward=latestPatch وallowPrerelease=false وnet10.0. نُزلت SDK معزولة بعد تحقق SHA512 الرسمي دون تغيير PATH أو تثبيت الجهاز العام.

| الموضع | قبل | الجديد المختبر |
| --- | --- | --- |
| SDK المستودع وCI وbuild image | 10.0.401 | 10.0.405 |
| .NET وASP.NET shared runtime | 10.0.12 | 10.0.16 |

الـdigests مثبتة من MCR الرسمية ومذكورة كاملة في [الإيصال](verification.json) مع SHA512 للنسخة المعزولة. صور SQL وMailpit بقيت كما هي. [تقرير الصورة الفعلي](docker-ci-verification.json) يحفظ imageId وRuntime والحزم المنشورة والصلاحيات، وليس مجرد توافر tag.

## التدقيق والنتائج

NuGet.Config يحدد مصدرNuGetV3 ومصدرAudit صريحًا. Directory.Build.props يفعّل NuGetAudit=true وMode=all وLevel=moderate. شرط HawalekNowAuditGate=true يحول فقط NU1900/1902/1903/1904/1905 إلى أخطاء، دون تحويل كل تحذيرات المترجم. لا NoWarn أوNuGetAuditSuppress أوتعطيل للتدقيق.

Directory.Solution.targets يرفض restore لا يدقق كل المشاريع. تستخدم CI forced locked restore مع no-http-cache، ثم JSON يشمل الانتقالي و[فاحص التقرير](../../../backend/verify-nuget-audit.ps1). لا يعتبر مصدر متعذر أوتقرير ناقص نتيجة نظيفة. تقبل البوابة Low وتُبقيها ظاهرة في JSON؛ التدقيق الحالي سجل صفرًا بكل الشدات.

نجح [اختبار الفاحص](../../../backend/test-nuget-audit-gate.ps1) بقبول حالتين ورفض عشر، ورفض التقرير القديم الفعلي. ورفضت بوابة NuGet الأصلية حزمة متوسطة NU1902 وحزمة عالية NU1903 ومصدرًا متعذرًا NU1900. [التدقيق المحلي الجديد بتاريخ12 ديسمبر](audit-final.json) أكد7/7 مشاريع وصفر findings بعد forced locked restore دونHTTP cache.

نجحت [CI التمهيدية](https://github.com/mohamedfathy5242420-cloud/HawalekNow/actions/runs/48685926823) على `1c6ccc0dd139ff77dcfd4748722db73de20abdb4` بثلاث وظائف: Restore/Audit7/7 وRelease Build وFormat و890 اختبارًا كاملًا:55 Architecture و561 Integration و274 Unit، بلا فشل أوتخطٍ. تشمل Architecture ثماني حالات RequestHandlerLayout. لا اختلاف عن العدد الأساسي890؛ اختبارات بوابة التدقيق PowerShell منفصلة عنه. [دليل CI](ci-preliminary.json) يحدد الرأس والمصدر.

نجح Docker فعليًا:671 مدخلًا مسموحًا و82 عينة ممنوعة، وسلامة Seed وتراخيصها والنشر، وRuntime.NET/ASP.NET10.0.16 وIdentityEF/Cryptography10.0.16 داخل الصورة، وnon-root/read-only وstartup/environment gates. استمر اللوجو وصورتا المنتج عبر إعادة تشغيل العملية والحاوية وإعادة إنشائها؛ نجحت صلاحيات0700/0600 ورفضUID65534. مواردCI مؤقتة تخصrunner ولا تمثل بيانات الجهاز. [الأدلة التفصيلية](docker-ci-verification.json).

هذه النتائج تخص الرأس المذكور؛ رأسCommit التوثيق النهائي يحتاج CI مستقلة بعدPush. تثبت روابطها ورأسها فيالـDraft PR والتقرير النهائي، دون نسبة نتيجة رأس سابق إليه أو ادعاء نتيجة مستقبلية داخل هذا الإيصال.

## محاولة Windows الفاشلة

بدأ التشغيل المحلي الكامل عند `c9bf0c9bfea8a0ef6cf05a628ae634baeffc396b` علىSDK405 وCoreCLR16 الفعلية. ظهر SQL Execution Timeout فيتهيئة قاعدةSessionTests داخل SQL المعزولة. أثبتKernel-Power دخولModern Standby بسببLid في10 ديسمبر16:59 وخروجًا11 ديسمبر02:45–02:46 بتوقيت القاهرة. لوحظ لاحقًا14MiB ذاكرة حرة. هذا تزامن مثبت؛ سلسلة السبب الكاملة لعملية SQL لم تثبت.

أُوقف فقط testhost المملوك للمحاولة بعد فشلها المثبت وضغط الذاكرة، مع تحقق مساره وأبيه. انتهت **Failed/Aborted**:55 Architecture و429 Integration و274 Unit ناجحة، بإجمالي758؛ اختبارIntegration واحد فاشل و131 Integration لم تُشغّل. لا تعد نجاح890 ولا تخطيًا ناجحًا، ولا تغيرها CI المستقلة إلىPassed. تحرر طلب الطاقة المؤقت فيfinally دون تغيير خطة الطاقة أوPATH. [المحاولة بأعدادها وأحداثها](native-attempt.json).

## الحفظ والإجراءات المحلية المتبقية

[البصمات](preservation.json) تؤكد حفظWord وSeed وتراخيصها وMagick notices وTARGET_SCHEDULE دون تعديل أوstaging، وحفظ كودBusiness وHTTP وMigrations وملفاتC# والفروع. لا ترحيل لقاعدة التطبيق الأصلية أوreset/prune/حذف جماعي. لم تتغير assertions أوtimeouts.

لم ينفذ تثبيتSDK عام؛ الجهاز يظلSDK10.0.401 وRuntime10.0.12. لتشغيل المشروع باسمdotnet خارج التحقق المعزول يلزمSDK405/host16 مناسب. استخدم الصورة المثبتة16 أوالنسخة المعزولة؛ ناتجframework-dependent يعتمد علىRuntime الهوست، ولا يعتبر تشغيله علىهوست قديم دليلًا للترقيع.

Docker Desktop غيرمتاح محليًا بتاريخ12 ديسمبر، ولم أعد تشغيله حفاظًا على حالته الحالية. محاولة إيقاف موارد الاختبار لم تتصل بالمحرك ولم تغير حاويات أوبيانات. لم تُحذف أيvolume؛ لا ادعاء بفحص وجودها الحالي مع غياب المحرك. [رصد الموارد](resources-observation.json) يحفظ أسماءSQL/Mailpit والvolume المملوكة للمحاولة. عند إتاحةDocker يمكن إعادة فحص ملكيتها وإيقاف حاويات الاختبار إن لزم، مع حفظ كل البيانات والـvolumes. لم تُلمس الخدمات الأصلية.

## التسليم

الصيانة InReview للمراجعة فيDraft PR مستقلة، واعتمادها البشريPending، ولاMerge أوReady. تبقىP06 Done/Approved وإيصالها التاريخي دون إعادة تصنيف؛ تسليمP07 Ready تاريخيًا وP07 NotStarted وغيرمأذونة. التجربة الشخصية والشرحDeferred ومراجعةLearning البشريةPending. المعالجة مثبتة للحزم والهوستات والصور المختبرة؛ لا ادعاء بإصلاحSDK الجهاز العامة أو اعتماد إنتاج شامل.
