# مراجعة توثيق API والتشغيل — S06

Status: InProgress
UserApproval: Pending
ReviewStatus: Pending
V4: Pending
UserScalarReview: Deferred
UserPostmanReview: Deferred
EducationalWalkthrough: Deferred

بدأت بعد تحقق S05 على `41d87228bbe6560677a5bc85858a8699978d78bb`.
دليل التشغيل المجمع في [P09_OPERATIONS](../../backend/P09_OPERATIONS.md)،
وأوامر الأدوات في [p09/README](../../backend/p09/README.md).

## النقص المثبت والإصلاح

كانت OpenAPI لا تعرف Cookie الجلسة ولا تربط العمليات المحمية بسياساتها الفعلية.
اختبار `OpenApiSecurityTests` فشل قبل الإصلاح، ثم نجح بعد إضافة SessionCookie
وoperation transformer تقرأ metadata التفويض الحالية وتحترم AllowAnonymous.
لا تغيير في authorization أو Cookies أو العقود التنفيذية.

اختبار `OpenApiProblemTests` كشف أن بعض مخططات problem+json كانت أوسع من رد
التنفيذ المغلق. توثيق كل الردود الآن يصف الحقول الخمسة فقط:
type/title/status/code/correlationId. الاختبار فشل قبل الإصلاح ونجح بعده؛
ProblemDetails وValidation الحالية لم تتغير. لا حزم أو migrations جديدة.

## تحقق محلي

SDK معزولة 10.0.405 وRuntime 10.0.16 على Windows؛ Release build بلا تحذيرات
أو أخطاء، Format ناجحة، و457 اختبارًا: 370 Unit و55 Architecture و32 Integration
لا تحتاج SQL. الاختباران الجديدان ضمن العدد. فحص المصدر فحص 24 ملف Markdown
و181 رابطًا محليًا و15 اسم إعداد و7 lockfiles؛ هذه أرقام قبل إضافة هذا التقرير،
وتسجل CI الأرقام النهائية. فحص الروابط الخارجية خارج نطاق الأداة الثابتة.

Docker المحلية Unavailable. الفحص الثابت واختبارات ApiFactory لا يعوضان
walkthrough الفعلية المطلوبة. تشغيل HTTPS المستقلة وداخل Docker، مع 88 بند
Postman وbootstrap والاستمرار، Pending حتى CI الرأس الملتزم.

## التشغيل القابل للتكرار

`verify-api-docs.cjs` يقرأ OpenAPI وScalar والأخطاء عبر HTTPS مع CA موثوقة.
يفحص inventory العمليات وCookie والسياسات وCSRF وCorrelation وJSON وmultipart
وPNG ومخططات الأخطاء، ويجرب 404 و405 الفعليتين. يسجل counts وhash ونتائج
محدودة، دون Cookie أو OTP أو response bodies. ينفذ قبل رحلتي Postman في
الـharness المستقلة وclean-room؛ لا endpoint اختبار أو backdoor في API الإنتاج.

دليل التشغيل يغطي configuration والمفاتيح الثابتة، seed وmigrations الصريحتين
على موارد اختبار جديدة فقط، التوقف والاستمرار ونسخ SQL والملفات والمفاتيح
واستعادتها، troubleshooting وحدود البريد والقياس والاحتفاظ. التجربة الشخصية
وجلسة الشرح تظلان Deferred، وProductionReady غير ممنوحة.
