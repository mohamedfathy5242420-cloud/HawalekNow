# P09 — المحاولات والقيود

## 2026-12-16 — البداية

- Git المحلي احتاج `-c safe.directory=D:/HwalekNow` لاختلاف الملكية؛ لم تتغير إعداداتGit العامة.
- `git ls-remote` داخل sandbox فشل DNS؛ نفس القراءة بصلاحية الشبكة نجحت وأثبتت main المطلوبة. GitHub API أكدتPR16 وCI main فعليًا.
- `docker version` وجدCLI29.7.2 دونServer؛ pipe `dockerDesktopLinuxEngine` غير موجودة. النتيجة المحلية Unavailable، وليستPassed. لا تشغيل أوتغيير خدمات الجهاز.
- بعض قراءات الملفات المجمعة تجاوزت حد عرض المخرجات؛ أعيدت القراءات المهمة منفصلة. ليس هذا فحصًا تقنيًا ناجحًا أوفاشلًا.
- محاولة الاختبارات المحلية الأولى انتهت قبل إصدار نتائج اختبارات، وتركت MSBuild workers يتيمة أبقت قناة العملية مفتوحة. تحققنا من غياب العملية الأم ومن executable ووقت بدء وparent للـworkers الخاصة بهذه المحاولة وحدها قبل إيقافها. النتيجة Aborted/Unverified؛ لا اختبارات ناجحة مستنتجة. أعيد التشغيل باستخدام `--disable-build-servers -m:1` بصلاحية التنفيذ المطلوبة؛ إعدادات xUnit وassertions وtimeouts لم تتغير.
- محاولة بوابات التخطيط الأولى فشلت عند رابط P08 داخل fixture تاريخية لـP02، لأن اختيار اللقطات واستبعاد الروابط لم يشملا P09 بعد. امتدت قواعد اختيار اللقطات والاستبعاد داخل tmp فقط إلى P09؛ الحالات السلبية التاريخية محفوظة. إعادة التشغيل منفصلة في `s01-gates-attempt2.log`.
- أول مقارنة لنسخة إيصال P08 كشفت اختلاف line endings بسبب إخراجPowerShell، دون تغيير حقائقJSON. أعيد نقل ملفات الإيصال منGit دون تحويل وأصبحت المقارنة مع النسخة الأصلية ناجحة؛ لم تخفف المقارنة.
- المراجعة الآلية رفضت أمر staging/commit/push المجمع الذي ضم مسار مجلدP08 كاملًا؛ لم ينفذ الأمر. السبب احتمال إدخال تغييرات تاريخية غير مقصودة دون مراجعة الفرق المجهز. البديل: إثبات تطابق18 ملف إيصال مع revision الأصلية، وقائمة ملفات صريحة، ثم staging ومراجعةcached diff، ثمcommit/push بأوامر منفصلة.

## 2026-12-16 — S01 وبدء S02

- CI49773577743 نجحت علىf12741a:370Unit و55Architecture و296Integration، وكل مجموعاتالأمان26 لهاحالاتناجحة. إخراجconsole بتفصيلnormal استخدم ملخصVSTest الأصلي بدلصيغةPassed! المختصرة؛ حُفظت كتلTest Run Successful/Total/Passed الأصلية وطوبقت مععددأسطرالحالات المؤهلة بالكامل لكلassembly. بوابةالدليل ترفضعدم التطابق والتخطي والعددصفر، ولم تتغيرassertions أوtimeouts.
- CI49773801869 attempt1 علىالرأسنفسه Failed إجمالًا: وظيفةbackend نجحت بـ1077اختبارًا دون فشل أوتخطٍ، ووظيفةالتوثيق نجحت. وظيفةالصور فشلت عندapt-get بسبب403 منpackages.microsoft.com لمصدريprod وmssql-server-2025. لم يتجاوز التوقيع أوالتدقيق أوتثبيتالحزم؛ Docker build الفاشلة لا تسجلPassed. تشغيلS01 المستقل نجح فيبناءSQL/FTS علىالرأسنفسه. بوابةDocker النهائية مازالت مطلوبة علىرأسالتسليم.
- أولBuild لـS02 نجحت بتجميع الاختبارات الجديدة معتحذيرxUnit2009 واحد لاستخدامAssert.True معStartsWith. استبدل التأكيد بـAssert.StartsWith معالحفاظ علىشرطالتوقيع؛ لا يسجلBuild الأولى كنجاحبلاwarnings.

## S02 — محاولة CI الأولى على b8c7ce7

[CI49780720650](https://github.com/mohamedfathy5242420-cloud/HawalekNow/actions/runs/49780720650) Failed:370Unit و55Architecture ناجحة، وIntegration38ناجحة وواحدةفاشلة من39؛ المجموع463ناجحة و1فاشلة دونتخطٍ. [الدليل](evidence/S02-ci-attempt1.json) يحفظالحالة وملخصاتVSTest الأصلية والنتائج الجزئية.

نجحت السلسلة الكاملة33migration: empty→latest→0→latest، مع24FK و40check constraints و102index و20rowVersion، دونقيودمعطلة أوغيرموثوقة وcatalogFTS واحدة. نجح اختبارP07-shaped Outbox/Audit وترقيةP08 والرجوع وإعادةالتطبيق معv1 ciphertext محفوظة.

اختبارالاستعادة نفذbackup وVERIFYONLY وrestore إلىقاعدةمستقلة وCHECKDB ومطابقةكلأعدادالجداول، ثم استعادةالملفات/key ring وفحوصTLS/session/PNG/visitor. فشل فيassertion للمفتاحالخاطئ قبلتشغيلSMTP: xUnit Assert.Throws يشترطتطابقالنوعبالضبط؛ توقعCryptographicException بينماAesGcm.Decrypt في.NET10 أعادAuthenticationTagMismatchException. [توثيقMicrosoft](https://learn.microsoft.com/en-us/dotnet/api/system.security.cryptography.aesgcm.decrypt?view=net-10.0) يحددهذاالنوعمن.NET8 فصاعدًا عندتعذرتحققtag. التصحيح يطلبالنوعالدقيقAuthenticationTagMismatchException، معبقاءرفضالمفتاحالخاطئ وكلفحوصالاستعادة والتسليم الأخرى. لا يُسجلSMTP أوالاختبارالكاملPassed فيالمحاولةالأولى؛ لا تغييرلإنتاج أوحزمة أوtimeout أوتوسيعنوعالاستثناءالمقبول.

## S03 — اختيار أداة Postman وفحوص ما قبل CI

Newman6.2.3 لم يعتمد: npm install/audit لشجرة الأداة فقط كشف20مشكلة (1Critical/12High/7Moderate). استبدل قبلcommit بـPostman CLI1.99.0 المدعومة منالمورد، وبـlockfile جديد وignore-scripts؛ التثبيت المحلي نجح وaudit للـpackage graph الظاهر أعاد0finding. لا تعديللحزم.NET أوتجاوزبوابتها، ولاادعاءبفحصداخلي شاملللـbinary. تقاريرالاختيارالأولمحفوظةمحليًا تحتtmp/p09/newman-audit-attempt1.json؛ لايوجدسرأوبياناتتشغيلفيها.

فحص compilation لسكربتCollection التقط escaping خاطئًا فيregex لـlocalhost قبلتشغيلHTTP؛ أصلحباستخدامString.raw، وكلالسكربتاتتجمعالآن. مراجعةالعقدصححتتوقعPending publish إلى403 (CanPublish)، وProblemDetails إلىcorrelationId/code، وأيامالفرعإلى7أيام وفقHoursInput؛ لاإنتاجتغيرولاإضعافلعقدالخادم. smoke محليمنفصلللـCLI أثبتصيغةJSON الجديدة run.summary/run.executions، وصححمحللالتقرير؛ ليسدليلSQL أوE2E.

مراجعة لاحقة قبلترقيةS03 إلىVerified أضافتشرطظهوركلأسماءالطلباتالمستقلة؛ كشفالفحصالمحلي أنثلاثةطلباتLogin لـAdmin تحملنفسالاسم رغمأنهاطلباتمنفصلة فيالمجموعة. أضيفترتيبثابتلأسماءLogin وتأكيدفيالمولد يمنعتكرارالأسماء، معفحصcompilation لكلالسكربتات. لايتغيرعدد88طلبًا أوعقدHTTP أوassertions؛ مصدر436cd06 يظل محاولةوظيفية أولى، والدليلالنهائي يتطلبالرأسالمصحح والطلباتالمميزةكلها.

## S03 — CI الأولى: تجهيز CLI، ثم عيب مثبت وإصلاحه

[CI49789664988](https://github.com/mohamedfathy5242420-cloud/HawalekNow/actions/runs/49789664988) على436cd06 Failed. نجحت370Unit و55Architecture و88Integration =513اختبارًا، ومنها4AnalyticsDeduplication و17AccountLifecycle و3ProductTrashPersistence و8OtpOutbox. Restore/audit/build نجحت؛ Postman لمتبدأ. طبقت33migration فعلية فيقاعدةجديدة ثمفشلأمرSeed؛ حذفتالحاوياتالمملوكةبنجاح. Format والخطواتاللاحقةSkipped بعدالفشل، فلاتسجلPassed. [الدليلالأصلي](evidence/S03-ci-attempt1.json).

استخرجتتسجيلاتCLI نفسها إلىدالتين فيProgram (composition root) دونتغييرها، وأضيفاختبارانلتكوينHost فيDevelopment. كلاهمافشل قبلأياتصالSQL بسببValidateOnBuild: seedالبياناتيسجلProductService/Purge ذاتاعتماداتتجاريةغيرموجودة؛ seedAdmin يسجلدورةالهوية/التجاروWorkers كاملةباعتماداتخارجنطاقأمره. [فشلالتراجع](evidence/S03-bootstrap-regression-before.json). لميُعطلValidateOnBuild/Scopes أوتُبدلEnvironment للتحايلعلىالفشل.

الإصلاح يحصرتسجيلكلCLI فيخدماتهالمالكة: أقفال/مصدر/مستوردالبياناتوالـcache/Audit، أوUserStore/AdminSeeder وIdentifierDigests. تكوينIdentity للـHTTP وللـAdmin يتشارك الآننفسPassword/User validators وخياراتالقفلوطولكلمةالمروردونتغيير. تسجيلHTTP الكامل باقٍ؛ لاWorker أوHTTP endpoint جديد، ولاحزمة أوMigration أومصدرSeed أوترخيصتغير. أضيفتفواصلstage فيharness لتحديدالأمرالفاشلبدونكشفconfig أواستثناءخام.

## S03 — CI الثانية: العقد الحالي يسمح بتعدد البلاغات

[CI49792629746](https://github.com/mohamedfathy5242420-cloud/HawalekNow/actions/runs/49792629746) علىf873b04 Failed عندتوقعغيرصحيحفيCollection. نجحت531اختبارًا (370Unit/55Architecture/106Integration)، وأوامرSeed المصححة وبدءProgram/HTTPS والتسجيل وOTP وإعدادPending والموافقة والنشر وFTS والمفضلة. بدأتPostman فعلًا:148تنفيذًا بينهاpolling، و72اسمطلبمن88؛273assertion منها271ناجحة و2فاشلة دونskip. توقفتالمجموعة قبلالمراجعةوالإشعاروالأرقامالنهائية، فلاتسجلرحلةكاملةPassed. [الدليل](evidence/S03-ci-attempt2.json).

الاختبارتوقع409 للبلاغالثانيعننفسالمنتج، لكنReportService.CreateAsync والعقدالقائم ينشئانبلاغًاجديدًا بإيصال200 مستقل، ولايوجدمنعBusiness للتكرار النشط. تصحيحCollection يتطلب200 بالضبط ومعرفًاجديدًا مختلفًا وTargetId نفسه وOpen ودونمرفق؛ لايقبلبدائلstatus ولاأضيفمنعتكرارإلىBackend. التكرارالمحمييظل مثبتًا فيFavorite PUT، وقراراتالمراجعةالنهائيةوالنسخالقديمةيتوقع409 وفقعقدها. لاassertion أوtimeout إنتاجيةتغيرت.

## 2026-12-17 — S03 مكتملة تقنيًا وS04 بدأت

CI49795352901 علىbc31ed9 نجحت بـ531اختبارًا و88طلبPostman مميزًا و399assertion دونفشل أوتخطٍ؛211طلبشبكة تشملCSRF وpolling و163عينةطلباتCollection. مصدرالدليل محفوظ فيS03-ci.json. Fullbaseline49795366835 نجحت علىنفسالرأس بـ1082اختبارًا (370/55/657)، معDocker/storage؛ S03-baseline-ci.json. اعتمادالمستخدم والتجربةالشخصيةوالشرح منفصلون Pending/Deferred.

محاولة قراءةbaseline أثناءالجولةالسابقة لمتنفذ لأنالمراجعةالآلية اصطدمت بحدالاستخدام؛ الرسالةصرحتبأنهفشلإتمامالمراجعة وليسقرارًابأنالفعلغيرآمن. لمتُتجاوزالمراجعة. بعداستئنافالمستخدم في17ديسمبر أعيدنفسالفحص معrequire_escalated والمراجعةالعادية، ونجح وأثبتالحالةالفعلية.

أولBuild لهارنيسS04 فشلت محليًا بـ2compiler errors و1warning: تعارضاسمProductAvailability معnamespace fixture، وأولويةswitch expression، وxUnit2031 لـAssert.Single. صححتالتسميةالمؤهلة والأقواس وoverload الخاصبالفلترة؛ لاحدأداء أوassertion أوtimeout إنتاجيةتغير. القياسالفعليةلميبدأفيتلكالمحاولة.

بوابةP09 نفسها نجحت في55حالةرفض، لكنwrapper محلي قرأLASTEXITCODE=1 المتبقي منGit فيحالةرفضمتعمدة فظنهفشلالفاحص. أضيفexit0 بعدنجاحكلassertions مثلverify-git-workflow؛ إعادةالتشغيلأثبتت55رفضًا وexit0، دونتخفيفشرط.

## S05 — المحاولة الأولى: منافذ الشبكة الداخلية

[CI50020065654](https://github.com/mohamedfathy5242420-cloud/HawalekNow/actions/runs/50020065654)
على `ec7077b13e8a46efec4973b2a624bc657cb89dac` فشلت إجمالًا.
نجحت 445 حالة اختبار (370 Unit، و55 Architecture، و20 Integration)، والرحلة
المستقلة نفذت 88 طلبًا مميزًا و356 assertion دون فشل أو تخطٍ. نجحت Clone مستقلة
مطابقة للرأس وبلا مدخلات محلية، وrestore/audit للمشاريع السبعة، وRelease build،
وnpm دون hooks، وبناء صورتي SQL/FTS وAPI دون cache. فشل تجهيز موارد Docker
بـKeyError قبل migrations والرحلة داخل الصورة. Format والخطوات التالية Skipped؛
لا تسجل Passed. نجح تنظيف الموارد والصور والـClone المملوكة.
[الدليل الأصلي والملخصات الجزئية](evidence/S05-ci-attempt1.json) منفصلة عن أي نجاح لاحق.

Docker الفعلية كانت 28.0.4. [مصدر المحرك لنفس النسخة](https://github.com/moby/moby/blob/v28.0.4/libnetwork/endpoint.go#L658)
يتجاوز إعداد external connectivity لشبكة internal؛ قراءة المنافذ المنشورة التي
افترضها الـharness لا تصلح لهذا التكوين. التصحيح يحتفظ بالشبكة internal وبقيد
SMTP على loopback: ثلاث وصلات TCP مؤقتة تربط 127.0.0.1 فقط بعناوين حاويات
متحقق من ملكيتها ووقوعها داخل الشبكة الجديدة. لا Docker host ports منشورة، ولا
تغيير في API أو شروط HTTPS أو CSRF أو الاستمرار أو timeouts المطلوبة. توثق
[Docker إمكانية وصول المضيف لعناوين bridge الداخلية](https://docs.docker.com/engine/network/port-publishing/#gateway-modes).

فحص النقل المحلي للأداة حافظ على أربعة payloads ثنائية متزامنة كما هي. فحص
إغلاق أولي افترض ConnectionRefusedError خلال ثانية، لكن Windows أعاد TimeoutError؛
لا يسجل ذلك الفحص ناجحًا. التحقق المصحح يفحص غياب TCP listener من نظام التشغيل
بعد إغلاق الموارد، مع بقاء مهلة الاختبار وكل تأكيدات النقل وسلوك التطبيق.
هذا فحص أداة محلي، وليس إثبات Docker أو رحلة API.
