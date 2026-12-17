# P09 S04 — القياس الأساسي

Status: InProgress
VerificationStatus: Pending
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
