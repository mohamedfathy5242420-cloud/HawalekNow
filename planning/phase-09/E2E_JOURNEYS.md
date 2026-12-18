# P09 S03 — الرحلات الفعلية

Status: InReview
VerificationStatus: Passed
UserApproval: Pending
ReviewStatus: Pending
V4: Pending

التشغيل المطلوب هنا آلي على API فعلية. التجربة الشخصية في Scalar/Postman وجلسة الشرح يظلان Deferred. نتيجة توليد JSON أو فحص السكربتات لا تحقق الخطوة.

## المخرجات والتغطية

[Collection قابلة للاستيراد](../../backend/postman/HawalekNow.P09.postman_collection.json) و[Environment فارغة](../../backend/postman/HawalekNow.P09.Local.postman_environment.json). مولدها [build-collection.cjs](../../backend/p09/build-collection.cjs) يفحص التطابق بـ`--check`، ولا يرسل HTTP. تشغيلها الكامل متسلسل وله 88 طلبًا ثابتًا، إضافة إلى إعادة استعلام البريد والبحث عند الحاجة.

| الرحلة | التأكيد الفعلي المطلوب |
|---|---|
| Identity | تسجيل عميل وتاجرين، رفض Terms غير مقبولة، رد عام للتكرار، استخراج OTP من SMTP في Mailpit، تأكيد البريد، Login وCookies آمنة، منع إعداد تاجر غير مؤكد |
| Pending والنشر | إعداد متجر وفرعين ومنتج وصورة وأسعار مختلفة قبل الموافقة؛ منع الظهور العام والنشر؛ موافقة Admin؛ نشر المحتوى المؤهل |
| البحث | عامل الإنتاج يحدث projection؛ FTS بالنص والمنطقة، فرعان بسعرين، بحث موقع دقيق بمسافات؛ رفض النطاق المختلط |
| حدود الكتابة | ملكية تاجر آخر، صلاحيات العميل/التاجر/Admin، RowVersion قديمة، CSRF ناقصة مع بقاء الجلسة، Idempotent favorite، بلاغ متكرر بإيصال مستقل حسب العقد الحالي، ورفض تكرار القرار النهائي |
| البلاغ | مرفق PNG خاص؛ منع العميل والتاجر والمسار العام؛ تنزيل Admin بلا cache، UnderReview ثم Resolved، بريد حقيقي للتاجر بلا ملاحظة خاصة أو بريد المبلغ |
| Analytics | GET لا يزيد المشاهدات؛ visitor receipt محمية؛ إعادة نفس الحدث؛ نفس EventId بعد Login تاريخ مستقل؛ إجمالي مشاهدتين وحفظ واحد لكل هدف وأرقام خاصة بمالك المتجر |

## تشغيل معزول قابل للتكرار

يلزم Linux Docker وSQL/FTS المبنية من Dockerfile المثبتة وSDK10.0.405 و.NET/ASP.NET10.0.16 وNode24.15+ وnpm وPython3 وOpenSSL. Docker المحلية على جهاز العمل Unavailable؛ التشغيل الفعلي في CI، ولا تُستخدم قاعدة التطبيق الأصلية.

```bash
dotnet restore backend/HawalekNow.slnx --locked-mode --force --no-http-cache -p:HawalekNowAuditGate=true
dotnet build backend/HawalekNow.slnx --configuration Release --no-restore
docker build --platform linux/amd64 --tag hawaleknow/sql-fts:p06-tests docker/sql
npm ci --prefix backend/p09 --ignore-scripts --no-fund
npm audit --prefix backend/p09 --audit-level=low
node backend/p09/build-collection.cjs --check
python3 backend/p09/run-isolated.py --output /absolute/new/p09-journey.json
```

[run-isolated.py](../../backend/p09/run-isolated.py) ينشئ حاويتي SQL وMailpit بأسماء عشوائية ووسم ملكية، وقاعدة جديدة داخل SQL المملوكة، ثم يطبق كل Migrations ويتحقق من عددها الفعلي. يشغل أوامر CLI الحالية للبيانات المرجعية وأول Admin فقط؛ بقية الحسابات تؤسس عبر HTTP. يبدأ Program/Kestrel كعملية مستقلة في Development بشهادة اختبار يتأكد منها Python وPostman؛ لا `--insecure` أو تعديل trust/SDK/PATH العام للجهاز. مصادقة SQL تستخدم شهادة الحاوية المحلية وفق fixture الاتصال الحالية؛ هذا لا يثبت TLS إنتاجية لـSQL.

الأسرار والمفاتيح وCookies وOTP والبيئة الكاملة وتقارير CLI الخام تظل داخل مجلد اختبار مؤقت محمي. [run-collection.cjs](../../backend/p09/run-collection.cjs) يصدر قائمة سماح فقط: اسم الطلب وstatus والمدة وأسماء assertions ونتائجها والأعداد. لا يُرفع التقرير الخام إلى artifact ولا يُستدعى Login أوCloud workspace في Postman؛ `--no-report-events` يعطل إرسال أحداث التشغيل. قالب Git كل قيمه فارغة. حذف الموارد يتطلب الاسم والوسم الصحيحين؛ لا prune أوحذف volume أوبيانات خدمة موجودة.

Outbox يحتفظ بجدوله الحقيقي كل دقيقة. حددت ميزانية120ثانية لكل وصول بريد أو projection قبل التنفيذ، و15ثانية للطلب و130ثانية للسكربت و10دقائق للمجموعة. لا تغير مهلات الإنتاج أوتعريف النجاح. البدايات والحدود الطويلة تختبر في مجموعات SQL القائمة باستخدام TimeProvider معزولة: AnalyticsDeduplication وAccountLifecycle وProductTrashPersistence وOtpOutbox؛ لا ساعة اختبار أوbackdoor داخل API.

## الأداة والاعتمادات

شجرة Newman6.2.3 استبعدت قبل الالتزام: فحص npm الفعلي كشف20finding منها1Critical و12High و7Moderate، و[توثيق Postman](https://learning.postman.com/docs/reference/newman-cli/command-line-integration-with-newman/) يعلن توقف تحديثها. لم يستخدم `npm audit fix --force` أوتجاوز التدقيق. الدليل الأولي في سجل المحاولات، ولا يخص حزم.NET.

الأداة البديلة Postman CLI1.99.0، مثبتة محليًا في [package.json](../../backend/p09/package.json) و[lockfile](../../backend/p09/package-lock.json) منregistry.npmjs.org معintegrity لكل package ومنصتها. `--ignore-scripts` مهم: hook المثبت قد يعدل تعليمات أدوات البرمجة عند تثبيت عام، ولا نحتاجه لتشغيل binary الاختبار. لا تثبيت عام أو تغيير AGENTS.md. [المصدر الرسمي](https://learning.postman.com/docs/postman-cli/postman-cli-overview/)، [تشغيل Collection وTLS وتعطيل report-events](https://learning.postman.com/docs/postman-cli/postman-cli-collections/postman-collection-run/)، [شروط المورد](https://www.postman.com/legal/terms/) و[إشعارات الطرف الثالث](https://www.postman.com/legal/third-party-software/). الأداة موزعة بواسطة المورد دون SPDX license فيmanifest؛ ليست مكتبة Open Source نعيد ترخيصها أو dependency إنتاج. npm audit يغطي package graph الظاهر فقط، ولا يعد فحصًا شاملًا لكل مكونات binary المورد.

التثبيت المحلي المصحح نجح وnpm audit سجل0finding فيgraph الظاهر. فحص CLI صغير غير سري أثبت JSON reporter وexit code محليًا فقط؛ لا يُحسب رحلة Backend أوSQL. لا تغييرات في حزم.NET السبعة أوSDK أوMigrations أوعقود HTTP ضمن S03.

## إصلاح أوامر التجهيز

أول CI على436cd06 طبقت33migration ثم فشلت قبل بدء HTTPS/Postman: التسجيل العام لخدمات Catalog/Identity داخل أوامر Seed أدخل اعتمادات تجارية وWorkers لا يوفرها host الأمر. اختباراBootstrapComposition أثبتا الفشل نفسه فيDevelopment قبل أي اتصال SQL؛ لم يُعطل ValidateOnBuild أوScopes ولم تُبدلEnvironment لتجاوزه.

Program، باعتبارهcomposition root، يستخدم الآن تسجيلات مخصصة للبيانات المرجعية وأولAdmin داخل الوحدات المالكة. يحتفظ الاستيراد بنفس المصدر والبصمات والأقفال والمعاملة والـcache وAudit؛ يحتفظAdmin بنفسUserStore وخياراتIdentity والمدققات الحالية، المشتركة معHTTP دون تكرار قواعدها. التسجيل الكامل لخادمHTTP باقٍ. لا يعملHostedService فيhost أوامرSeed، ولا أضيفHTTP endpoint. [المحاولة الفاشلة](evidence/S03-ci-attempt1.json) و[اختبار التراجع قبل الإصلاح](evidence/S03-bootstrap-regression-before.json) منفصلان؛ نجاح الاختبارين محليًا لا يعوض تشغيلCLI الفعلية علىSQL فيCI المصححة.

## نتائج التشغيل

المحاولة الأولى فشلت ولم تبدأ Collection؛ النتيجة المصححة موثقة في الفقرة التالية. 513اختبارًا نجحت منفصلة، والخطوات اللاحقة للفشل لمتنفذ. نجاح S02 الكامل على505407b موثق أيضًا في[baseline CI](evidence/S02-baseline-ci.json):1080اختبارًا دون فشل أوتخطٍ، معDocker؛ هذه نتيجة S02 وليست إثبات S03.

نجحت [CI49795352901](https://github.com/mohamedfathy5242420-cloud/HawalekNow/actions/runs/49795352901) علىbc31ed9f16450f6075dcaeaf13a411fe0ef20cc3:531اختبارًا، وكل88طلبًا مستقلًا، و399assertion ناجحة بلافشل أوتخطٍ، و211طلبشبكةيتضمنCSRF/polling. [الدليلالفعلي](evidence/S03-ci.json) يشملTLS و33migration وCLI وحاوياتمملوكةنُظفت، و32حالةSQL/TimeProvider منالمجموعاتالأربع. التجربةالشخصيةوالشرحDeferred؛ لااعتمادإنتاج.
