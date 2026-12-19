# تقرير تسليم Backend Release Candidate — P09

Status: Done
Authorization: D035
AcceptanceDecision: D036
ReviewedHead: 3bcec7a4a7f7f90836d6f369d98c2b6305491141
AcceptanceBasis: ExplicitTechnicalEvidence
UserApproval: Approved
ReviewStatus: Approved
V4: Approved
ProductionReady: NotGranted
UserScalarReview: Deferred
UserPostmanReview: Deferred
EducationalWalkthrough: Deferred
HumanLearningReview: Pending

P09 S01–S07 **Done/Approved تقنيًا وفق D036**؛ PR17 Merged/Closed وmain متحققة على SHA الدمج. [الإيصال الفعلي](MERGE_RECEIPT.md) يربط CI رأس الإغلاق وmain كلًا بمصدره.
Ready/Squash لـPR17 مأذونان بعد بوابات الإغلاق وCI رأسها؛ لا نشر أوRelease عامة أوRegistry push.
[PR17](https://github.com/mohamedfathy5242420-cloud/HawalekNow/pull/17)،
[مراجعة RC](RC_REVIEW.md)، [مطابقة المتطلبات](REQUIREMENTS_TRACEABILITY.md)،
[القيود والقرارات](KNOWN_ISSUES.md)، [سجل الأدلة](verification.json).

## اللي اتنفذ واتصلح

راجعنا الأمن والأسرار والإعدادات والصلاحيات والملكية والخصوصية والملفات و Logging
و Audit والحزم. أضيف اختبار وصول مباشر لمرفق بلاغ خاص موجود فعليًا، وأثبت رفض
مسارات raw storage مع بقاء تحميل Admin المصرح لها. المراجعة محدودة، مش شهادة أمان.

شغلنا 33 migration من قاعدة فارغة، والرجوع إلى 0 وإعادة التطبيق، وراجعنا 24 FK
و 40 check constraint و 102 index و 20 rowversion. بيانات P07-shaped اصطناعية
وحمولة Outbox v1 بقيت بعد ترقية P08 والرجوع المدعوم. نفذنا COPY_ONLY/CHECKSUM
و VERIFYONLY و restore إلى قاعدة وملفات جديدة و CHECKDB ومقارنة 37 جدولًا و 58 صفًا،
ثم استرجاع جلسة HTTPS و PNG خاص و visitor receipt ورسالة مشفرة إلى Mailpit مع
الملفات والمفاتيح. المفتاح الخطأ رُفض. لا عملية على قاعدة التطبيق الأصلية.

جهزنا 88 بند Postman قابلة للتكرار على Kestrel/SQL/FTS/Mailpit فعلية: تسجيل
العميل والتاجر و OTP والجلسات و Pending وتجهيز متجر وفرعين ومنتج وصورة، موافقة
Admin والنشر والبحث بالمنطقة والموقع والأسعار، Favorites والبلاغ الخاص ومراجعته
والإشعار، Analytics للزائر والمسجل وفصل التاريخ والصلاحيات والتعارض والتكرار.
الحدود الزمنية الطويلة اختبرت ب TimeProvider و SQL معزولة، بلا ساعة أو backdoor
اختبار في API الإنتاج. تشغيل CI منفصل عن تجربة المستخدم المؤجلة.

الرحلة الحقيقية كشفت خلل DI في أوامر CLI للـ seed: كان تسجيل HTTP الكامل يطلب
خدمات غير لازمة للأمر عند ValidateOnBuild. أوامر reference/Admin الآن تسجل
اعتماداتها المحددة، مع بقاء تسجيل HTTP والتحقق والـ exit codes. اختبارات composition
فشلت قبل التصحيح ونجحت بعده. لا تعطيل ValidateOnBuild أوتغيير Business.

clean-room شغلت Clone مستقلة بلا bin/obj/node_modules أوإعدادات محلية، وبناء
وصور جديدة وموارد مملوكة معلّمة وأسرار اختبار مولدة. umask077 كشف خلل تغليف:
ملفات appsettings العامة 600 بقيت root-owned داخل الصورة، ومنعت UID1654 من
قراءتها. Dockerfile تثبت مجلدات publish العامة 755 وملفاتها 644. المقارنة الفعلية
بنفس مصدر التطبيق أعادت فشل التغليف السابق ونجاح المصحح، ثم نجح bootstrap
والرحلات. التخزين الخاص والمفاتيح ما زالت 700/600، و API non-root/read-only.

أضفنا تشخيص CLI محدودًا إلى stage/category و HRESULT/SQL code فقط، بلارسالة
استثناء أو stack أو Exception.Data. وُثّق فشل الوصول الفعلي قبل إصلاح التغليف؛
لم تُحوّل رسالة تشخيص أو prototype محذوف إلىدليل إصلاح.

OpenAPI كانت تفتقد تعريف Cookie وربط العملية بسياسة التفويض، وبعض مخططات
problem+json كانت أوسع من الرد الحقيقي. اختباران فشلا قبل التصحيح ونجحا بعده.
metadata الآن تصف السياسات القائمة و AllowAnonymous والعقد المغلق ذي 5 حقول؛
لا تغيير HTTP أو Validation أو Cookies أو authorization. دليل التشغيل جمع
Configuration و bootstrap والتوقف والاستعادة والمفاتيح و troubleshooting.
walkthrough فعلية عبر HTTPS فحصت 115 مسارًا و 147 عملية و 86 كتابة و 765 مخطط خطأ.

## نتائج الخطوات وبيئاتها

| الخطوة | المصدر و CI | النتيجة الفنية |
| --- | --- | --- |
| S01 | f12741a / [49773577743](https://github.com/mohamedfathy5242420-cloud/HawalekNow/actions/runs/49773577743) |721 اختبارًا،26 مجموعة أمان، audit حديث 7/7 بلا findings |
| S02 |505407b / [49783341809](https://github.com/mohamedfathy5242420-cloud/HawalekNow/actions/runs/49783341809) |464 اختبارًا و 3 drills فعلية للم igrations والتوافق والاستعادة |
| S03 |bc31ed9 / [49795352901](https://github.com/mohamedfathy5242420-cloud/HawalekNow/actions/runs/49795352901) |531 اختبارًا،88 بندًا و 399 assertion بلا فشل أوتخطٍ |
| S04 |34099be / [50014744745](https://github.com/mohamedfathy5242420-cloud/HawalekNow/actions/runs/50014744745) |445 اختبارًا و 360 عينة HTTP و 25 إشعارًا و 5 Search jobs و 12 خطة SQL فعلية منقحة |
| S05 |41d8722 / [50199455785](https://github.com/mohamedfathy5242420-cloud/HawalekNow/actions/runs/50199455785) |446 اختبارًا، bootstrap من Clone وصور جديدة،88 بند Docker و 366 assertion، صلاحيات واستمرار وتنظيف |
| S06 |e3c704e / [50205133151](https://github.com/mohamedfathy5242420-cloud/HawalekNow/actions/runs/50205133151) |475 اختبارًا؛18 check توثيق في كل بيئة؛88 بند مستقل 381 assertion و Docker388، فحص 26 ملفًا و 186 رابطًا و 15 إعدادًا |
| S07 |5bc89de / [full50208677821](https://github.com/mohamedfathy5242420-cloud/HawalekNow/actions/runs/50208677821) و[runtime50208677888](https://github.com/mohamedfathy5242420-cloud/HawalekNow/actions/runs/50208677888) |1086 اختبارًا كاملة و 513 معزولة؛ restore/audit7/7/build/format/gates/Docker والاستعادة والأداء والرحلات والوثائق والتنظيف نجحت |

دي أدلة تاريخية على رؤوسها، وليست نقلًا لنتائج رأس قديم إلى commit التسليم.
Linux CI هي بيئة SQL/FTS/Mailpit/Docker الفعلية. SDK10.0.405 و.NET/ASP.NET10.0.16
معزولة؛ SDK و PATH الجهاز العامة لم تتغير. Docker Linux المحلية Unavailable.
محليًا نجح آخر Release build بلا warnings/errors و Format و 457 اختبارًا لا تحتاج SQL،
بما فيها 55 Architecture، وكل بوابات المراحل؛ P09 رفضت 115 ادعاءً غير صحيح قبل S07.

baseline الأداء استخدمت 12 متجرًا و 36 فرعًا و 300 منتج و 900listing و 12000 حدث،
و 3 أنشطة و 6 تصنيفات و 3 مجموعات مرادفات ومنطقتين. عينة S04:Search p95 عند
تزامن 4 كانت 374.48ms، وأقصى HTTP428.57ms؛25 إشعارًا Sent في 2148.46ms، و Search
job max106.22ms. كلها داخل الحدود المعلنة مسبقًا، دون أخطاء؛ throughput البحث
لم يتحسن عند 4. [التفاصيل والخطط والحدود](PERFORMANCE_REVIEW.md)؛ لا SLA أوسعة إنتاج.

كل المحاولات الفاشلة وتصحيحاتها منفصلة في [ATTEMPTS](ATTEMPTS.md)، بما فيها
فشل مصدر APT403، وتوقع test exception أو contract خاطئ، وافتراض منافذ شبكة Docker
داخلية، وتشخيص CLI، وفشل fixture D029 التاريخية بعد تغيير تغليف مأذون. الأخيرة
تستخدم الآن blobs التاريخية المراجعة ونفس SHA manifest، مع 31 حالة رفض؛ مصدر P09
الحالي يفحص بشكل مستقل. لا assertions أو timeouts أو NuGetAudit خُففت لإخفاء فشل.

## التحقق الشامل لمراجعة RC

SourceHead: `5bc89dec220513142d377a780b260d0a8c674ca5`.
[Full push](https://github.com/mohamedfathy5242420-cloud/HawalekNow/actions/runs/50208677821)
و[Runtime push](https://github.com/mohamedfathy5242420-cloud/HawalekNow/actions/runs/50208677888)
نجحتا على نفس SHA، و[PR merge-ref](https://github.com/mohamedfathy5242420-cloud/HawalekNow/actions/runs/50208684000)
نجحت منفصلة. كل الوظائف والخطوات ناجحة؛ لا مصدر تدقيق غير متاح أو اختبار
صفري أو متخطٍ. الحل الكامل 370 Unit و 55 Architecture و 661 Integration، والمعزول
370/55/88. بوابة S07 قبلت الأدلة ورفضت 149 ادعاءً غير صحيح، منها نتائج full suite
الجزئية أو مصدر مختلف أو نقص الاستعادة أو الخطط أو الاستمرار أو التوثيق.

الإعادة الشاملة شغلت drills الثلاثة و 33 migration و 360 عينة HTTP والـ Jobs
والرحلات من جديد. API المستقلة نفذت 88 بندًا و 388 assertion، و Docker 88 بندًا
و 394 assertion؛ كل checks الـ 18 للتوثيق نجحت في كل بيئة. وثائق المصدر النظيفة:
34 ملفًا و 241 رابطًا و 15 إعدادًا، و Environment متتبعة فاضية.

بيئة القياس: Ubuntu 24.04.5/X64، و 4 CPU و 16,464,277,504 bytes RAM متاحة،
و.NET 10.0.16 و SQL17 بحد ذاكرة مطلوب 2048MB. في full-suite هذه: Search p95
تزامن 1/4 =12.69/189.89ms، وأقصى HTTP267.46ms.25 رسالة SMTP/Sent في 1694.84ms
بمعدل 14.75/s، و 5 Search jobs بحد أقصى 112.03ms. صفر أخطاء وكل الحدود الأصلية
نجحت. لا مقارنة سببية لتغير سرعة runner ولا SLA.
[خطط SQL12 الفعلية المنقحة وبصماتها](evidence/rc-performance/README.md) محفوظة.

فحص الحفظ على نفس المصدر أكد 4 ملفات محمية، و 7 blobs لبيانات Seed والتراخيص،
و 18 إيصال P08 مطابقًا، ووجود 17 فرعًا سابقًا مع main و P08 على رأسيهما المحفوظين.
[دليله](evidence/S07-preservation.json). فحص أنماط الأسرار شمل 3599 blob نصية
و 39,025,783 bytes ولم يجد matches؛ [النطاق والحدود](evidence/S07-secret-patterns.json).
هذه ليست شهادة شاملة للأسرار. يتكرر الفحص والحفظ على commit التسليم النهائي
خارج إيصالات المصدر المعبأة، ونتيجتهما في التسليم و PR.

## الملفات والحزم و Migrations والحفظ

تغييرات الإنتاج محدودة في Program وتسجيلات CLI والتشخيص المحدود و Dockerfile
و OpenAPI transformers. أضيفت fixtures واختبارات recovery/performance/regression،
وأدوات Python/Node المعزولة و Collection/Environment فارغة و CI والبوابات والتوثيق.
كل طلب ومعالج ومدقق ومدخل HTTP في ملفه المطابق وفق AGENTS، وحدود Modules/Contracts
واختبارات RequestHandlerLayoutTests محفوظة. [التنظيم](../../backend/CODE_ORGANIZATION.md).

لا حزم .NET أو SDK أو migrations جديدة في P09؛33 migration القائمة اختبرت.
Postman CLI1.99.0 أداة اختبار مستقلة مثبتة lockfile، hooks معطلة؛ شروطها وحدود
تدقيق binary موثقة في [PACKAGES](../../backend/PACKAGES.md). لا dependency جديدة للتطبيق.
لا تغيير Word أو Seed أوتراخيصها أوبيانات أوخدمات أو volumes أصلية أوالفروع السابقة،
و TARGET_SCHEDULE دون تعديل أو staging. لا reset/prune أوحذف جماعي.

## أوامر التكرار والمراجعة

المتطلبات والـ configuration الخاصة والشهادة والموارد الجديدة في
[P09_OPERATIONS](../../backend/P09_OPERATIONS.md). على Linux من clone نظيفة، مع
SDK و Docker/Node/Python/OpenSSL الصحيحة:

```bash
python3 backend/p09/run-clean-room.py --output /tmp/p09-clean-room-result.json
```

الأداة تنفذ fresh bootstrap وكل الرحلات والتنظيف المحروس. لاستهداف فحوص الحل بعد
تجهيز SQL/FTS/Mailpit جديدة ومملوكة وربط متغيرات الاختبار المحمية:

```powershell
dotnet restore backend/HawalekNow.slnx --locked-mode --force --no-http-cache -p:HawalekNowAuditGate=true
dotnet package list --project backend/HawalekNow.slnx --vulnerable --include-transitive --no-restore --format json --output-version 1 > tmp/nuget-audit.json
./backend/verify-nuget-audit.ps1 -ReportPath tmp/nuget-audit.json
./backend/test-nuget-audit-gate.ps1
dotnet build backend/HawalekNow.slnx --configuration Release --no-restore
dotnet test backend/HawalekNow.slnx --configuration Release --no-build --no-restore --logger 'console;verbosity=normal'
dotnet format backend/HawalekNow.slnx --verify-no-changes --no-restore
./planning/verify-roadmap.ps1
./planning/verify-git-workflow.ps1
./planning/test-phase-gates.ps1
git diff --check
```

الحل كاملًا يحتاج SQL/FTS/Mailpit Linux مملوكة للاختبار؛ لا اتصال قاعدة التطبيق.
السكريبتات ترفض الإخراج الموجود لحفظ المحاولات. افتح Scalar في Development عبر HTTPS
واستخدم Cookie jar و CSRF حديثة، ثم راجع الرحلات في الدليل؛ لا insecure TLS أو قيم سرية
في Collection المتتبعة. تعليمات الفحص المستقل والنسخ والاستعادة وحدودها في الدليل.

## توصية المراجعة والإغلاق

**TechnicallyApproved** وفق D036. UserApproval وReviewStatus وV4 Approved قبولًا
تقنيًا صريحًا بالتنفيذ والأدلة والقيود على الرأس المراجع، وليس تنفيذًا للتجربة
الشخصية أوالشرح. [إغلاق D036](CLOSURE.md) يتابع فحوصًا جديدة وCI رأس الإغلاق
ثم Ready/Squash وmain وما بعد الدمج وإيصال الفرع المحفوظ.

ProductionReady غير ممنوحة. الاستضافة والبريد الإنتاجي والاحتفاظ النهائي والسعة
تحتاج قرارات مستقلة؛ Mailpit تطوير فقط والتكرار الخارجي ممكن وGET لا تسجل القياس.
[Known Issues](KNOWN_ISSUES.md) تحفظ الأثر والخطورة. التجربة والشرح Deferred
وLearning البشرية Pending؛ Frontend والاستضافة والنشر غير منفذة وغير مأذونة هنا.
