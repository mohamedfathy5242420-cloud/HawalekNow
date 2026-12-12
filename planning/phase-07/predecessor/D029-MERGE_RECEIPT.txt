# إيصال إغلاق ودمج الصيانة D029 الفعلي

AcceptanceDecision: D030
ClosureHead: b0fb352c9a997698276cf8fb09122826927f9552
MergeSha: 311ede1190fcb5d3517bcf98a8697f64408a928b
PostMergeVerification: Passed
GlobalHostRemediated: False
NativeAttempt: Failed/Aborted
P06Status: Done/Approved
P07Handoff: ReadyHistorical
P07Status: NotStarted
P07Execution: NotAuthorized
ProductionCertification: NotGranted
UserPersonalReview: Deferred
EducationalWalkthrough: Deferred
HumanLearningReview: Pending

دمجت [PR14](https://github.com/mohamedfathy5242420-cloud/HawalekNow/pull/14) باستخدام Squash يوم 2026-12-12 بتوقيت القاهرة بعد قبول D030 ونجاح [CI رأس الإغلاق](https://github.com/mohamedfathy5242420-cloud/HawalekNow/actions/runs/48961339229) وفحص الحماية والمراجعات والـthreads والتعارضات مباشرة. لم يستخدم admin bypass أو force push، ولم تتغير Branch Protection. كان الرأس المراجع `3ae396de74e23382b967cd3d5c6a5acdaf5cd230`، وCI الخاصة به تاريخية مستقلة عن CI الإغلاق الجديدة.

حدثت main باستخدام fetch محدود وfast-forward فقط إلى SHA الدمج أعلاه، وطابقت main المحلية والبعيدة SHA الدمج وشجرة رأس الإغلاق. نجحت [CI main](https://github.com/mohamedfathy5242420-cloud/HawalekNow/actions/runs/48963084180) بحدث push على SHA الدمج نفسها. كل تشغيل جديد أثبت 890 اختبارًا: 55 Architecture، و561 Integration، و274 Unit، دون فشل أو تخطٍ، بما فيها RequestHandlerLayoutTests. نجح Release Build وFormat، وفاحصا التوثيق وGit، و302 حالة رفض للمراحل والإغلاق، وgit whitespace وفحوص Postman وعقود Docker smoke.

في كل تشغيل CI جديد نفذ forced locked Restore ببوابة التدقيق وبدون HTTP cache، ثم تدقيق مباشر وانتقالي للمشاريع السبعة: صفر findings، بما فيها صفر متوسطة أو عالية أو حرجة، وغياب التنبيهين المستهدفين GHSA-47j5-f64q-w7xc وGHSA-jhxf-6qff-p2jg. قبلت بوابة NuGetAudit حالتين نظيفتين ورفضت عشر حالات متأثرة أو ناقصة أو بمصدر غير متاح. لا تعطيل أو suppression أو اعتبار فشل المصدر نتيجة نظيفة.

النسخ المتحققة: SDK 10.0.405، و.NET/ASP.NET Runtime 10.0.16، وIdentity/EF 10.0.16 وBcl.Cryptography 10.0.16؛ SqlClient 6.1.8 وConfigurationManager/EventLog/ProtectedData 9.0.21 حسب الرسم المثبت. أثبتت صور CI على SHA الدمج Runtime16 الفعلية والحزمتين المنشورتين IdentityEF16 وBcl16؛ سياق البناء 671 ملفًا مسموحًا و82 عينة ممنوعة، وSeed والنشر سليمان. نجح التشغيل non-root/read-only، وحفظ اللوجو ونسختي المنتج عبر إعادة تشغيل العملية والحاوية وإعادة إنشائها، وصلاحيات 0700/0600 ورفض UID65534 وحفظ volume الاختبار. [البيانات الفعلية](merge-verification.json) تربط كل تشغيل ورأس وسجل بالدليل.

مراجع الصور المثبتة التي بنيت منها صور CI:

| الصورة | المرجع المثبت |
|---|---|
| SDK | `mcr.microsoft.com/dotnet/sdk:10.0.405@sha256:aff8e56307cc2389d1b07d60a2d9512402361d445be6e24630e1edf89ae50bcd` |
| ASP.NET | `mcr.microsoft.com/dotnet/aspnet:10.0.16@sha256:e4f02c02f087efd118ac2d279306df7ef2c686945dd9e42e53a5666564830cd7` |

فحوص ما بعد الدمج الكاملة نفذت داخل CI مصححة ومعزولة. محليًا نجح Restore/Audit وRelease Build وFormat وبوابات التوثيق والإغلاق باستخدام SDK المعزول على SHA الدمج؛ ونجح فحص جزئي جديد من 55 Architecture و274 Unit فقط دون فشل أو تخطٍ. ضمن Architecture نجحت حالات RequestHandlerLayoutTests الثماني حسب ملف TRX الفعلي. لم يشمل هذا الفحص المحلي 561 Integration، ولا يحسب نجاحًا محليًا كاملًا من 890. لم تكرر محاولة Windows الكاملة القديمة. SDK 10.0.401 وRuntime 10.0.12 العامتان على الجهاز غير مصححتين. لتشغيل Visual Studio أو dotnet العادي يلزم لاحقًا تهيئة SDK 10.0.405 وRuntime 10.0.16 مناسبين خارج هذا الإغلاق؛ يمكن استخدام المسار المعزول أو صور التشغيل المثبتة. لم يحدث تثبيت عام أو تغيير PATH أو إعدادات الجهاز.

تظل [محاولة Windows](native-attempt.json) Failed/Aborted: 758 ناجحة، واحدة فاشلة، و131 Integration غير منفذة، مع أسبابها وحدودها الأصلية. نجاح CI الجديد لا يحولها إلى Passed. Docker المحلي غير متاح ولم يشغل أو ينظف؛ لا ادعاء بفحص الوجود الحالي للـvolumes المحلية. احتفظت موارد المستخدم والبيانات والخدمات والفروع وWord وSeed وتراخيصها والجدول دون تعديل أو staging. لم يتغير Business أو HTTP أو Migrations أثناء الإغلاق.

هذا الإيصال محفوظ على فرع الصيانة بعد وقوع الدمج ونجاح CI main. main تبقى عند SHA الـSquash المتحقق منها، دون Commit مباشر أو إعادة كتابة التاريخ. [لقطة ما قبل الدمج](closure-verification.json) و[سجل ما قبل القبول](REVIEW_BEFORE_D030.md) وأدلة D029 وP06 القديمة محفوظة بتاريخها ونسخها؛ حقول Pending في اللقطة السابقة لا تصف النتيجة الحالية. الصيانة Done/Approved وPR14 Merged/Closed؛ P06 Done/Approved، وتسليم P07 Ready تاريخيًا وP07 NotStarted وغير منفذة. التجربة والشرح Deferred وLearning البشرية Pending؛ القبول محدود بهذه الصيانة ولا يمثل اعتماد إنتاج شامل.
