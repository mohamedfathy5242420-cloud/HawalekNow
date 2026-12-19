# P09 — خطة التقوية والتحقق

Authorization: D035
AcceptanceDecision: D036
ReviewedHead: 3bcec7a4a7f7f90836d6f369d98c2b6305491141
AcceptanceBasis: ExplicitTechnicalEvidence
Status: Done
UserApproval: Approved
ReviewStatus: Approved
V4: Approved
ProductionReady: NotGranted
UserScalarReview: Deferred
UserPostmanReview: Deferred
EducationalWalkthrough: Deferred
HumanLearningReview: Pending

الإذن هو طلب المستخدم المرفق بتاريخ 2026-12-16، ويشمل S01–S07 والكود والاختبارات والتوثيق وCommit/Push وDraft PR واحدة وانتظار CI الرأس النهائي. التنفيذ بالتتابع وفق D012؛ لا اعتماد أوReady أوMerge أوRelease عامة أوRegistry أوإنتاج.

## حقائق البداية

قرأنا إيصال P08 على فرعها قبل الانتقال. main المحلية والبعيدة وGitHub عند `24de586ecc1ac51d88a0c33a640546e672235d16`. أكد GitHub أثناء هذه المهمة أن PR16 closed/merged بنفس SHA وأن CI push49566625164 completed/success. الإيصال محفوظ عند `6b9a4ebc13dcf2faf65db3544198e2d60db9ab22`؛ النسخ في [predecessor](predecessor/P08-MERGE_RECEIPT.txt) و[أدلة الدمج](predecessor/P08-merge-verification.json) و[التسليم](predecessor/P08-S09-to-P09.txt) سجل تاريخي لا يعاد تصنيفه كدليل P09. لا إعادة دمج أوكتابة تاريخ.

الفروع القديمة محفوظة. فرع P09 بدأ من main المتحقق منها. baseline السابقة 1077 اختبارًا (370 Unit، 55 Architecture، 652 Integration). SDK10.0.405 وRuntime10.0.16 معزولتان؛ لا تغييرPATH أوSDK الجهاز. Docker Linux المحلية غير متاحة عند البداية؛ التشغيل الحقيقي المطلوب ينفذ في CI Linux معزولة، ولا يسجل عدم التوفر Passed.

## مصفوفة التنفيذ والدليل

| الخطوة | المخرج والتحقق المطلوب | البيئة والدليل |
| --- | --- | --- |
| S01 | مراجعة الأسرار والإعدادات وCookies/CSRF/Rate Limits والصلاحيات والملكية والملفات والخصوصية والتعافي وLogging/Audit؛ إصلاح المثبت فقط | analyzers وforced locked restore وتدقيق حديث للمشاريع السبعة محليًا/CI؛ abuse tests حقيقية API+SQL في CI، مع نتائج عددية ورأس مصدر |
| S02 | مصفوفة قيود/FK/index/RowVersion/transactions؛ migrations من الصفر والبيانات السابقة والرجوع المدعوم؛ backup/restore إلى قاعدة مستقلة والتحقق من التطبيق | SQL/FTS جديدة بملكية صريحة في CI؛ لا قاعدة الجهاز الأصلية؛ hashes/counts وسلوك بعد الاستعادة، وتوثيق استعادة الملفات والمفاتيح |
| S03 | Postman collection قابلة للتكرار: حسابات/OTP/Mailpit وPending/Approve ومتجر وفرعين ومنتج وصور ونشر وبحث ومفضلة وبلاغ خاص ومراجعة وإشعار وAnalytics وفشل | API Kestrel حقيقية عبرHTTPS وSQL/Mailpit معزولة؛ أدوات إعداد محمية خارج API الإنتاج؛ Newman أو runner متوافق مع Postman؛ الوقت الطويل في اختبارات TimeProvider القائمة |
| S04 | baselines للبحث والقوائم وAnalytics والJobs؛ dataset متنوعة وwarmup/concurrency/samples/latency/throughput/errors/plans | harness في CI مع حدود مكتوبة قبل القياس النهائي؛ إصلاح أي bottleneck مثبت وإعادة القياس؛ لاSLA إنتاجية |
| S05 | clone جديد لرأس محدد، bootstrap موثق وبناء بلاbin/obj محلية وصور مثبتة وmigrations وخدمات ورحلات وruntime/non-root/read-only/permissions/persistence | clone فعلي في CI وموارد جديدة معلّمة؛ حفظ revision والأوامر ونتائج runtime؛ لا صورة قديمة كدليل |
| S06 | OpenAPI/Scalar/Postman وConfiguration/bootstrap/troubleshooting والتوقف والتعافي والنسخ والاستعادة وعقود الأمن والأخطاء | فحص روابط وإعدادات واختبار التوثيق مقابل API الحقيقية وwalkthrough آلي؛ التجربة والشرح البشريان Deferred |
| S07 | مطابقة المتطلبات والأدلة وKnown Issues/Deferred Scope والقرارات وتوصية RC وحدودها | مراجعة كل متطلب ثم forced restore/audit/gates/Release build/format/full tests/Docker/journeys/performance/restore وdiff؛ Draft PR واحدة وCI الرأس النهائي |

كل خطوة لها ملف عمل عند بدئها. Failed/Unavailable/Pending محفوظة منفصلة عن Passed، ولا انتقال تقني عبر مانع؛ يستمر العمل المستقل الذي يسمح به الطلب. الأدلة تنسب إلى sourceHead وبيئة وأمر فعلي، ولا تعني موافقة المستخدم.

## حدود ثابتة

Clean Architecture وملكية الوحدات وContracts وعقودHTTP/Validation/ProblemDetails وRequestHandlerLayoutTests محفوظة. لا Features جديدة أوتغييرBusiness أوتخفيفassertions/timeouts/audit. الملفات والطلبات والمعالجات والمدققات مستقلة وفق AGENTS.md. لا تحديث حزم دون عيب مثبت ومصدر رسمي وتوافق وترخيص.

القياس بأحداث الواجهة الصريحة؛ GET وحدها لا تسجل. Mailpit للتطوير فقط؛ إنتاج البريد غير متحقق والتكرار الخارجي ممكن. سياسة الاحتفاظ النهائية بالبلاغات قرار مستقل Pending. نسخ SQL وحدها لا تثبت استعادة الملفات أوkey ring أومفاتيح تشفير Outbox/HMAC والتخزين.

Word وSeed وتراخيصها والفروع وworktree والبيانات والخدمات والvolumes محفوظة. `docs/TARGET_SCHEDULE.md` دون تعديل أوstaging. لاFrontend أوMaps أوخدمات مدفوعة أوأسرار إنتاج أوحمل على خدمة حقيقية أوreset/prune/حذف جماعي. تنظيف موارد الاختبار فقط بعد إثبات ملكيتها ومساراتها.

## حصيلة التنفيذ التقني

S01–S07 Verified، وP09 InReview في Draft PR17 واحدة، مع UserApproval/ReviewStatus/V4
Pending والتجربة والشرح Deferred. [التقرير](DELIVERY_REPORT.md) و[الأدلة](verification.json)
يحفظان رؤوس التنفيذ وقيودها. إيصال S07 المعبأ يخص5bc89de؛ فحوص commit تعبئة
الإيصالات النهائي تنشر مستقلة في PR17 ورسالة التسليم، ولا تنسب إلىرأس سابق.
