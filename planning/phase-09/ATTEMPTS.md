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

تشغيل baseline العام [CI50020075301](https://github.com/mohamedfathy5242420-cloud/HawalekNow/actions/runs/50020075301)
على الرأس السابق نفسه أُلغي تلقائيًا بسبب push التصحيح؛ الحالة Cancelled وليست
Passed. المتاح قبل الإلغاء 370 Unit و55 Architecture فقط، ولا يستنتج منه نجاح
Integration أو الحل كاملًا. [الإيصال](evidence/S05-baseline-cancelled.json).

فحص روابط مسودة S05 أكمل كل التأكيدات بنجاح، لكن wrapper محلي قرأ LASTEXITCODE
المتبقي من أمر Git داخلي وسمّاه فشلًا. أعيد باستدعاء PowerShell مع إيقاف الأخطاء
الفعلي وفحص `git diff --check` المستقل؛ نجح الفاحص بـ2747 رابطًا. لم تتغير أي
قاعدة رفض أو assertion في الفاحص بسبب ذلك.

## S05 — المحاولة الثانية: CLI داخل الصورة

[CI50023527480](https://github.com/mohamedfathy5242420-cloud/HawalekNow/actions/runs/50023527480)
على `95a6d53f3a56cc227610a7c218cb2309e591257e` فشلت عند seed داخل الصورة.
نجحت 445 حالة اختبار والرحلة المستقلة ذات 88 طلبًا مميزًا و379 assertion دون
فشل أو تخطٍ. نجحت الوصلات الثلاث على loopback داخل الشبكة internal، وطبقت 33
migration فعلية من الـClone على القاعدة الجديدة. لم يبدأ فحص HTTPS داخل Docker
أو الاستمرار؛ Format والخطوات اللاحقة Skipped. توقفت الوصلات ونظفت الموارد
والصور والـClone المملوكة. [الأدلة الأصلية](evidence/S05-ci-attempt2.json).

رسائل CLI الإنتاجية الثابتة لا تكشف سبب الاستثناء، لذلك أضيفت أداة تشخيص تحت
Fixtures/Bootstrap، تبنى من مصدر الـClone فقط إذا فشل أمر seed الفعلي. تطبع
مرحلة التشخيص وأنواع الاستثناءات وSQL/HResult كأرقام، دون message أو stack أو
إعدادات أو بيانات. تمنع replay إلا على Server=sql,1433 وقاعدة HN_P09_Clean ذات
معرف مولد وعلامة مالك صحيحة. نتيجتها لا تغير فشل الأمر الأصلي، ولا تستبدل seed
المطلوبة. مشروعها المؤقت بلا PackageReference؛ المشاريع السبعة وlockfiles باقية.

فصلت تجربة clean-room إلى وظيفة CI مستقلة بنفس المتطلبات المثبتة وميزانية
الـ30 دقيقة الأصلية. وظيفة الاختبارات والرحلة المستقلة باقية، ونجاح الوظيفتين
مطلوب. لم تزد مهلات التطبيق أو الاختبارات، ولم تتغير assertions أو بوابة التدقيق.

أول build لأداة التشخيص أعاد warning CS8892 لتزاحم Main مع مدخل Test SDK المولد؛
نقلت الوظيفة إلى RunAsync واستعمل المشروع المؤقت Program.cs منفصلة. إعادة البناء
نجحت بلا تحذيرات أو أخطاء. محاولة format الأولى رفضت اتصال named pipe داخل
sandbox؛ أعيدت بالإذن الآلي المعتاد ونجحت، ثم نجحت 427 حالة محلية
(370 Unit و55 Architecture و2 Bootstrap). فحص الأداة المستقلة بلا حزم نجح في
قراءة composition والـdataset الفعلية ومنع هدف غير clean-room قبل SQL.
لا يسجل أي من ذلك كنجاح Docker أو كتشخيص نهائي لسبب فشل seed؛ السبب قيد التحقق.

## S05 — المحاولة الثالثة: prototype التشخيص لم ينتج دليلًا

[CI50027780355](https://github.com/mohamedfathy5242420-cloud/HawalekNow/actions/runs/50027780355)
على `baa3071a9999e4dfd7ea098fd4b97b00f2c382ef` فشلت إجمالًا. وظيفة الاختبارات
والرحلة المستقلة نجحت: 445 حالة و88 طلبًا مميزًا و358 assertion دون فشل أو تخطٍ،
مع Format والعقود القائمة. وظيفة clean-room طبقت 33 migration ثم فشل أمر
reference seed الأصلي. prototype الـreplay خرج بـ139 دون JSON تشخيصي؛ لا يستنتج
منه نوع خطأ الأمر الأصلي أو نجاحه. التنظيف والوصلات توقفا بنجاح.
[الدليل](evidence/S05-ci-attempt3.json) يحفظ الوظيفتين والنتائج الجزئية.

أزيل prototype الـreplay من المسار النهائي. بدلًا منه يضيف CLI الأصلي مرحلة
الفشل وتصنيفات ثابتة وHResult وSQL number عند توفره، دون قراءة message أو stack
أو Data. الرسالة الأصلية وexit1 باقـيان، ولا يتغير HTTP أو التسجيل أو سلوك seed
الناجحة. يقرأ harness فقط أسطر الأكواد ذات الصيغة المغلقة. مصدر البيانات يقرأ
في مرحلة source قبل تنفيذ seed؛ القراءة نفسها lazy وثابتة وموجودة أصلًا في seeder.

التحقق المحلي بعد التغيير: Build بلا تحذيرات أو أخطاء، Format، و428 حالة
(370 Unit و55 Architecture و3 Bootstrap). الحالة الجديدة تحققت من غياب رسالة
حساسة وException.Data وحقن الأسطر من الأكواد. تشغيل CLI حقيقية على socket
مملوكة للاختبار لا تقدم SQL أعاد exit1 وأكواد مرحلة seed فقط دون بيانات الدخول؛
ليس ذلك فحص SQL أو Docker. سبب فشل seed داخل الصورة مازال Pending حتى دليل CI
الأصلي الجديد؛ لا تسجل الإضافة كإصلاح مثبت لذلك السبب بعد.

## 2026-12-18 — S05 المحاولة الرابعة: منع قراءة الإعدادات

[CI50031280721](https://github.com/mohamedfathy5242420-cloud/HawalekNow/actions/runs/50031280721)
على `a5b7aa478a611c6c27194be56ec5813e3591e2ca` فشلت في configuration لأمر
reference seed، بأكواد FileAccess/HRESULT=0x80070005 ثم FileSystem/0x0000000D
(منع وصول). لم تصل إلى source أو seed. نجحت 446 حالة اختبار والرحلة المستقلة
(88 طلبًا مميزًا و362 assertion)، و33 migration في clean-room والتنظيف.
[الدليل](evidence/S05-ci-attempt4.json) محفوظ دون رسالة الاستثناء أو مساراته.

على الرأس نفسه نجحت [baseline50031291150](https://github.com/mohamedfathy5242420-cloud/HawalekNow/actions/runs/50031291150)
بـ1084 اختبارًا (370 Unit و55 Architecture و659 Integration)، مع وظائف الصور
والتخزين والتوثيق. [إيصالها](evidence/S05-baseline-attempt4.json) مستقل؛ لا يعوض
فشل clean-room أو يرقّي S05 إلى Passed.

يراجع التصحيح أذونات تغليف الملفات العامة: Clone التجربة تحت umask077، وCOPY
تحافظ على أذونات الملفات. يثبت Dockerfile أذونات شجرة publish العامة إلى755
للمجلدات و644 للملفات قبل نسخها إلى صورة UID1654؛ لا يمس env أو المفاتيح أو
الملفات الخاصة. أضيفت مقارنة فعلية مطلوبة: نفس مصدر التطبيق الجديد، بمدخلات
appsettings600، يبني التغليف السابق من revision أعلاه والتغليف المصحح. يجب أن
تفشل القراءة القديمة وتنجح الجديدة، ثم تنفذ bootstrap والرحلات على الصورة
المصححة. نجاح المقارنة والتشغيل الكامل مازال Pending حتى CI الجديدة؛ لا تخفيف
لشرط non-root/read-only أو أذونات التخزين الخاصة أو assertions أو timeouts.

## 2026-12-18 — اكتمال S05 وبوابة تاريخية في baseline

[CI50199455785](https://github.com/mohamedfathy5242420-cloud/HawalekNow/actions/runs/50199455785)
نجحت على `41d87228bbe6560677a5bc85858a8699978d78bb`: المقارنة الفعلية أعادت
فشل قراءة ملفات600 تحت UID1654 بالتغليف السابق، ونجاح ملفات644 بالتغليف المصحح،
ثم نجح bootstrap و88 بندًا في Docker والاستمرار والصلاحيات والتنظيف.
[دليل S05](evidence/S05-ci.json) و[التقرير](CLEAN_ROOM_REVIEW.md) منفصلان عن المحاولات الفاشلة.

[baseline50199461871](https://github.com/mohamedfathy5242420-cloud/HawalekNow/actions/runs/50199461871)
على نفس الرأس فشلت إجمالًا في Documentation، رغم نجاح1084 اختبارًا والصور.
fixture بوابة D029 كانت تنسخ Dockerfile الحالية ثم تقارنها بـhash مراجعة D030
التاريخية. إصلاح التغليف المأذون كشف هذا الخلط. حفظت المحاولة Failed في
[إيصال مستقل](evidence/S05-baseline-documentation-failed.json).

التصحيح في fixture فقط: نسختا Dockerfile وworkflow من Git blob عند رأس D030
المراجع، مع نفس manifest ونفس فاحص الإغلاق دون تغيير. أضيف رفض تعديل النسختين؛
نجحت31 حالة رفض محليًا. بوابات P09 تفحص المصدر الحالي بشكل مستقل؛ ليست هذه
النسخ التاريخية دليلًا على صلاحية تغليف P09.

## 2026-12-18 — S06 اختبارات التوثيق قبل الإصلاح وبعده

اختبار Cookie/security policy فشل قبل إضافة metadata الصحيحة، واختبار مخططات
problem+json فشل قبل إغلاق المخططات على الحقول الخمسة الحالية. نجح الاثنان
بعد التصحيح، ثم Release build وFormat و457 حالة محلية، منها55 Architecture.
لا تغيير لعقود HTTP التنفيذية أو Business أو packages أو migrations.

الفحص الثابت الأول على Windows فشل بسبب encoding الافتراضية عند قراءة Collection؛
صُحح إلى UTF-8 صريحة، ثم نجح. لا يصنف هذا الفحص أو ApiFactory كتشغيل Docker
أو walkthrough HTTPS فعلية. نتائج CI الخاصة بـS06 ما زالت Pending.

## 2026-12-18 — تحقق S06 وRC على رأسيهما

اكتملت النتيجة المعلقة أعلاه: [S06 runtime50205133151](https://github.com/mohamedfathy5242420-cloud/HawalekNow/actions/runs/50205133151)
و[baseline50205141039](https://github.com/mohamedfathy5242420-cloud/HawalekNow/actions/runs/50205141039)
نجحتا على `e3c704eb3dcf2564477328bf6d4cd2c7b400eb99`. الأولى475 اختبارًا مع
walkthrough والرحلات وclean-room الفعلية، والثانية1086 اختبارًا كاملة والصور
والبوابات. [إيصال baseline](evidence/S06-baseline-ci.json) يحفظ نجاح إصلاح fixture
D029 دون تغيير فاحص الإغلاق أو إعادة تصنيف baseline الفاشلة السابقة.

نجحت مراجعة RC على `5bc89dec220513142d377a780b260d0a8c674ca5`: [full push50208677821](https://github.com/mohamedfathy5242420-cloud/HawalekNow/actions/runs/50208677821)،
[runtime push50208677888](https://github.com/mohamedfathy5242420-cloud/HawalekNow/actions/runs/50208677888)،
و[PR merge-ref50208684000](https://github.com/mohamedfathy5242420-cloud/HawalekNow/actions/runs/50208684000).
1086 حالة كاملة و513 معزولة، وaudit7/7 وdrills الثلاثة والأداء والرحلات والتوثيق
والصور والصلاحيات والاستمرار والتنظيف. بوابة S07 رفضت149 ادعاءً غير صحيح.
لم تظهر محاولة فاشلة جديدة في هذه المجموعة. هذه إيصالات الرأس المراجع؛ فحوص
commit تعبئة التسليم النهائي مستقلة وتنشر في PR17 ورسالة التسليم.
