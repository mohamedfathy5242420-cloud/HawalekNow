# حزمة التسليم النهائي لخطة Backend الحالية

Status: Done
AcceptanceDecision: D036
ReviewedHead: 3bcec7a4a7f7f90836d6f369d98c2b6305491141
TechnicalAcceptance: Approved
ProductionReady: NotGranted
FrontendExecution: NotAuthorized
HostingExecution: NotAuthorized
UserScalarReview: Deferred
UserPostmanReview: Deferred
EducationalWalkthrough: Deferred
HumanLearningReview: Pending

النطاق المقبول هو خطة Backend الحالية P00–P09 والقيود المعلنة، وفق D036.
الموافقة لا تعني اكتمال منتج بواجهة أو اعتماد إنتاج. [إغلاق P09](CLOSURE.md)
يحفظ فحوص ما قبل الدمج؛ وقائع الدمج وCI main مثبتة في [الإيصال الفعلي](MERGE_RECEIPT.md) على فرع P09 المحفوظ.

## الحالة الفعلية للمراحل

| المرحلة | المخرج | الحالة والمرجع |
| --- | --- | --- |
| P00 | تثبيت المتطلبات والقرارات وخطة التنفيذ وقواعد Git | التخطيط Approved والخطوات مغلقة؛ [المراجعة](../phase-00/PHASE_REVIEW.md) |
| P01 | Monorepo وClean Architecture وCQRS/pipeline/errors والبيئة والتوثيق | Done/Approved؛ [المراجعة](../phase-01/PHASE_REVIEW.md) |
| P02 | الهوية والحسابات وOTP والجلسات وCSRF والصلاحيات والتعافي | Done/Approved؛ [المراجعة](../phase-02/PHASE_REVIEW.md) |
| P03 | Catalog/Locations المرجعية وSeed معلومة المصدر وCache | Done/Approved؛ [المراجعة](../phase-03/PHASE_REVIEW.md) |
| P04 | التاجر وحالاته ومراجعة Admin والمتجر والفروع ونقاط الاستلام والمواعيد | Done/Approved؛ [المراجعة](../phase-04/PHASE_REVIEW.md) |
| P05 | المنتجات والنشر وقوائم الفروع والأسعار والتوافر والصور الخاصة بالتخزين | Done/Approved؛ [المراجعة](../phase-05/PHASE_REVIEW.md) |
| P06 | SQL FTS/geography والبحث والترتيب والصفحات والمرادفات | Done/Approved؛ [المراجعة](../phase-06/PHASE_REVIEW.md) |
| صيانة D029/D030 | ترقيع حزم .NET وصور Runtime المعتمدة دون إصلاح المضيف العام | Done/Approved في نطاقها؛ [الإيصال المحفوظ](../phase-07/predecessor/D029-MERGE_RECEIPT.txt) |
| P07 | Favorites وبلاغات المنتج ونقطة الاستلام ومرفق خاص ومراجعة وإشعار | Done/Approved؛ [الإيصال المحفوظ](../phase-08/predecessor/P07-MERGE_RECEIPT.txt) |
| P08 | Domain Events/Outbox/Audit/Analytics وJobs والتعافي والـlogging | Done/Approved؛ [الإيصال](../phase-08/MERGE_RECEIPT.md) |
| P09 | الأمان وقاعدة البيانات والاستعادة والرحلات والأداء وclean-room والتوثيق وRC | Done/Approved تقنيًا وفق D036، وPR17 Merged/Closed وmain متحققة على SHA الدمج؛ [RC](RC_REVIEW.md) و[التقرير](DELIVERY_REPORT.md) |

## ما تم تسليمه

API Modular Monolith بحدود Domain/Application/Infrastructure/API وContracts بين
الوحدات، وملف مستقل لكل request/handler/validator ومدخل HTTP وفق
[CODE_ORGANIZATION](../../backend/CODE_ORGANIZATION.md). لا سلة أو دفع أو شحن داخل
المنصة. التفاعل والاكتشاف والتواصل لا يثبتون مبيعات.

إصلاحات P09 المثبتة: تسجيلات CLI الخاصة بالـseed، وأذونات publish العامة في
Docker، وتشخيص أخطاء CLI المحدود، وmetadata أمن الجلسات والسياسات ومخططات
ProblemDetails. لا تغيير Business أوالحزم أوSDK أوMigrations أوHTTP أثناء الإغلاق.

baseline المعتمدة 1086 اختبارًا كاملة:370 Unit و55 Architecture و661 Integration.
التشغيل المعزول513 حالة متداخلة مع الحل الكامل، وليسا مجموعًا لاختبارات مستقلة.
فحوص الإغلاق الجديدة وCI رأس الإغلاق وmain تنسب كل واحدة لرأسها وبيئتها؛ لا
تعتبر إيصالات التنفيذ السابقة دليلًا جديدًا عليها.

## التشغيل والمراجعة

[P09_OPERATIONS](../../backend/P09_OPERATIONS.md) يضم Configuration وHTTPS وCookies
وCSRF وCorrelation وRowVersion والأخطاء والتوقف والاستمرار والنسخ والاستعادة.
المتطلبات: SDK10.0.405 و.NET/ASP.NET10.0.16 المعزولة، Linux Docker وSQL/FTS
وMailpit وGit/PowerShell/Python/OpenSSL وNode24.24.0. المضيف العام لم يتغير،
وDocker المحلية Unavailable؛ النتائج الفعلية لهذه الخدمات من Linux CI.

من Clone ملتزمة وبموارد اختبار جديدة وأسرار مولدة فقط:

```bash
python3 backend/p09/run-clean-room.py --output /tmp/p09-clean-room-result.json
```

الأداة تختبرbootstrap والرحلات والأذونات والاستمرار وتنظف مواردها المحروسة.
لا تستخدم قاعدة التطبيق أوvolumes أصلية، ولا تعطل TLS. للتشغيل اليدوي والتجربة
المستمرة الخاصة بالمستخدم، اتبع الدليل وجهز بيئة اختبار مملوكة وقناة أسرار منفصلة.

## ما يلزم قبل التشغيل الفعلي

[Known Issues](KNOWN_ISSUES.md) تحفظ الخطورة والأثر. يلزم قرار مستقل للاستضافة
وTLS/proxy/AllowedHosts وحماية الأسرار وkey ring والتخزين والنسخ المتسقة المشفرة
خارج المضيف والمراقبة والتعافي والسعة والمعدلات الموزعة. SQL backup وحدها لا
تكفي دون الملفات ومفاتيح HMAC/OTP/JWT/Outbox وData Protection وسياقها.

Mailpit تطوير فقط؛ مزود الإنتاج وتسليمه لم يختبرا، والتكرار الخارجي ممكن. القياس
بأحداث الواجهة الصريحة وGET وحدها لا تسجله. سياسة الاحتفاظ النهائية بالبلاغات
قرار مستقل Pending؛ لا مدة مخترعة أو rollback lossless لAnalytics ممتلئة.
المناطق المقبولة من D019 ليست شهادة اكتمال جغرافي حالي، والأداء الاصطناعي ليس SLA.

[خطة Frontend](handoffs/S07-to-Frontend.md) و[خطة الاستضافة](handoffs/S07-to-Hosting.md)
Draft/NotStarted وغير مأذونتين للتنفيذ هنا. الواجهة وRTL/LTR وResponsive وMaps
والتكاملات المدفوعة وأسرار الإنتاج والنشر أعمال لاحقة مستقلة. التجربة الشخصية
والشرح Deferred وLearning البشرية Pending رغم القبول التقني الصريح.
