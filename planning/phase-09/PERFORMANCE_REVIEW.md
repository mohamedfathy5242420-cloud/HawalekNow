# P09 S04 — القياس الأساسي

Status: InReview
VerificationStatus: Passed
UserApproval: Pending
ReviewStatus: Pending
V4: Pending

[خطة القياس](PERFORMANCE_PLAN.md) أعلنت حدودHTTP وOutbox فيf873b04 قبل التنفيذ؛ أضيف حدSearch reconciliation قبل أول قياس أيضًا. لا يوجد قياسPassed في هذا الملف حتى يصل دليل التنفيذ الفعلي.

## ما سينفذ

[PerformanceBaselineTests](../../backend/tests/IntegrationTests/PerformanceBaselineTests.cs) تنشئ قاعدةSQL جديدة عبرحراسSqlDatabase القائمة، ثمProgram/Kestrel فعلية بشهادةاختبار يتأكدمنهاHttpClient. لاTestServer لقياساتHTTP، ولاRateLimit override أوتغييرIP. كلحدودالانتظار والنجاح معلنة قبلالقياس. تظلDocker المحليةUnavailable والتشغيل فيLinux CI.

البيانات:12تاجرًا مؤكدًا ومعتمدًا بمتجرلكلمنهم،36فرعًا بمنطقتين ومواقعداخل/خارجالنطاق،300منتجمنشور،900listing بثلاثحالاتتوافر وأسعارمختلفة،3أنشطة و6تصنيفات و3مجموعاتمرادفات، و12000حدثsynthetic. تجهيزالحسابات بfixture الهوية الحالية؛ بقيةالبيانات تستخدمDomain factories وSQL context مملوكة. لااستيرادأوتعديلللـSeed المعتمدة أوتراخيصها، ولااتصاللقاعدةالتطبيق. الصورmetadata صالحة فقط، فلاتُستنتجمنهذهالعينة نتيجةلنقلالصور أوتخزينها؛ تغطيتهاالفعليةفيS03 وS05.

تقاس5workloads فيتزامن1ثم4: البحثالمتنوعبالمنطقة/الموقع/المرادفات/التصنيف/الترتيب؛ قائمةمتاجرAdmin؛ منتجاتالتاجر؛ Analytics المتجر؛ وصفحةAnalytics المنتجات. تتحققكلعينةمنHTTP200 وصحةالبيانات والصفحاتوالأرقام قبلقبولها. تحفظمدةكلعينة وp95/max والمدةالكلية والمعدل والأخطاء. إعدادالبيانات وwarmup خارجالعينات. البحث48طلبًا معwarmup، دونتجاوزlimit60/min أوإعادةمحاولةتخفي429.

Jobs تعملعبرHangfire حقيقية بعاملواحد؛ warmup مستقل ثم25نيةإشعارمشفر إلىMailpit، معالتحققمن26قبولًا إجمالًا بمافيهاwarmup ومنSent SQL وبريدمطابقللمراجع. القياسالمعلن يشملبدءالعامل والانتظار حتىقبولSMTP وSent، بحد25ثانيةومعدل1message/s علىالأقل. مهلةالملاحظة90ثانية تسمحبحفظالفشلالبطيء؛ لاترفعتعريفالنجاح25ثانية. Search reconciliation لهاwarmup و5jobs مستقلة، بحالاتSucceeded وprojection300منتج، وحدودهاالمعلنة.

## خطط SQL وخصوصية الدليل

DbCommandInterceptor خاصةبـfixture تجمعنصوصSELECT المنفذةأثناءالقياس وفيقاعدةالfixture فقط، دونparameters أوConnectionStrings أوresponses. تستخدمDMVs للخططالمخزنة وLAST_QUERY_PLAN_STATS داخلقاعدةالاختبارقبلwarmup، وترتبطالخطةبنصالطلبالمقاس وqueryHash. يجبظهورالبحثFulltext وقوائمStore/Product وتجميعAnalytics؛ لاتكفيأسماءفهارسمنschema.

الخططتوسمLastKnownActual فقطعندوجودRunTimeCountersPerThread، وإلاCachedEstimatedOrSimplified؛ القيمالنهائيةللقراءات والصفوف وزمنSQL منDMVs موسومةبوحداتها. تحذفقيمParameterCompiledValue وParameterRuntimeValue منXML، ويحفظSHA256 للنسخةالمنقحة. تنشرخططالاختبارالمنقحةمضغوطةفيstdout، ويفكجامعالأدلةالضغط ويتحققمنالبصمة قبلإضافتها للمراجعة. لاOTP أوCookie أوJWT أومفتاحأوbody خاصفيالدليل.

## التشغيل وإعادة التجربة

```bash
dotnet restore backend/HawalekNow.slnx --locked-mode --force --no-http-cache -p:HawalekNowAuditGate=true
dotnet build backend/HawalekNow.slnx --configuration Release --no-restore
# HAWALEKNOW_TEST_SQL=master on a newly owned SQL/FTS test container;
# HAWALEKNOW_TEST_SMTP_PORT and HAWALEKNOW_TEST_MAILPIT_URL identify its owned Mailpit.
dotnet test backend/HawalekNow.slnx --configuration Release --no-build --no-restore --filter FullyQualifiedName~PerformanceBaselineTests --logger 'console;verbosity=normal'
```

استخدمSDK10.0.405 وRuntime10.0.16 المعزولتين، والصورالمثبتةوفحوصالملكيةفيworkflow. لايستخدماتصالالتطبيقللاختبار. benchmark معزولةعنجدولةمجموعاتxUnit الأخرى؛ لاتتعطلسباقاتTask.WhenAll أوالتوازيالمقاس1/4 أوassertions القائمة. [الحالة والحدود](steps/S04.md).

## النتائج والحدود

Pending للتنفيذالفعلية. Build0/0 وUnit370 وArchitecture55 وBootstrapComposition2 نجحت محليًا؛ format Passed. هذهفحوصكودوليستقياساتأداء. النتيجةاللاحقةمحدودةببياناتsynthetic وحجمها وعتادCI؛ لاSLA إنتاجية أوحمل علىخدمةحقيقية. أيفشليحفظبالرأسوالحدالأصلي، دونتحريكthresholds لإخفائه.

## نتيجة34099be الفعلية

[CI50014744745](https://github.com/mohamedfathy5242420-cloud/HawalekNow/actions/runs/50014744745) Passed على34099be34cec4d2f7b21d223030539c8f6887c86:445اختبارًا (370Unit/55Architecture/20Integration)، معحالةالأداءالفعلية ورحلةPostman وFormat والتنظيف. [الدليل](evidence/S04-ci.json) يحفظ360عينةHTTP مقاسة و48warmup إجمالًا، والأخطاءصفر فيكلworkload، والحدودالأصليةكماهي.

|Workload|p95 ms تزامن1|p95 ms تزامن4|request/s تزامن1|request/s تزامن4|
|---|---:|---:|---:|---:|
|Search|22.84|374.48|49.13|46.63|
|AdminStores|15.21|28.61|75.14|183.23|
|MerchantProducts|12.89|27.54|100.11|218.90|
|StoreAnalytics|16.93|48.55|74.58|95.33|
|ProductAnalytics|17.90|52.46|67.44|86.35|

أقصىHTTP428.57ms دونحد5000ms؛ p95 كلها دون2000ms. دفعة25إشعارًا مشفرًا:25SMTPaccepted و25Sent في2148.46ms، بمعدل11.64message/s، شاملًا بدءالعامل والانتظار. Search job:5عيناتSucceeded بعدwarmup، p95/max106.22ms ومعدل9.46job/s، معprojection300منتج صحيحة.

البيئة:Ubuntu24.04.5 LTS،X64،.NET10.0.16،4processors و16760315904availableMemoryBytes كمايراها.NET؛ runnerImage20261129.29.1، وحدSQL المطلوب2048MB. SQLversion الدقيقة فيالدليل. حجمdataset مطابق للإعداد المعلن؛ مصدرالتحضير والـmetadata-only للصور موضحانأعلاه.

حُفظت12خطةLastKnownActual ببصماتXML متطابقة وقيمparameters محذوفة في[evidence/performance](evidence/performance/README.md). تجميعAnalytics يستخدمIX_Events_StoreId_TargetKind_TargetId_Kind_Counted:15قراءةمنطقية لإجماليالمتجر و89لصفحةالمنتجات فيآخرتنفيذمخزن. قوائم300منتج/12متجرًا أظهرتscans وsorts صغيرة (17–27قراءةمنطقية فيأمثلتها)، فوجودscan وحدهليسبينةعيب. خططالبحث تعرضCONTAINSTABLE/TVF معseeks/scans و1704–2075قراءةمنطقية لآخرالطلباتالمسجلة؛ ليستأرقامًا لكلعينةHTTP ولا مجموعكلworkload.

زادp95 البحثعندالتزامن4 ولميزدمعدلهفيهذهالعينة. هذهحدودتوسع مرصودة، والبياناتالحاليةلاتعزلسببًا وحيدًا أوتثبتإصلاحًا بعينه؛ لميُنشأindex أوتغييرBusiness افتراضي لمجردتحسينرقم. كلحدودsmoke المعلنةنجحت، ولاSLA إنتاجية أوادعاءقدرةتوسع. يلزمتكراربتنوعوأحجاموحملأكبر فيبيئةتشبهالنشر قبلقرارالسعة. نقلالصورغيرمقاسهنا، والبريدمازالMailpit.
