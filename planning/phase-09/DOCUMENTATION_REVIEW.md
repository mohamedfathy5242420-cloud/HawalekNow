# مراجعة توثيق API والتشغيل — S06

Status: InReview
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
walkthrough الفعلية المطلوبة. التشغيل الفعلي تحقق في CI على الرأس الملتزم كما هو موضح أدناه.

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

## نتيجة CI الفعلية

[CI50205133151](https://github.com/mohamedfathy5242420-cloud/HawalekNow/actions/runs/50205133151)
نجحت على `e3c704eb3dcf2564477328bf6d4cd2c7b400eb99` في الوظيفتين وكل خطواتهما.
475 اختبارًا:370 Unit و55 Architecture و50 Integration، ومنها27 ApiFoundation
وحالة OpenApiSecurity وحالة OpenApiProblem. [الدليل](evidence/S06-ci.json).

الفحص الثابت على مصدر نظيف:26 ملفًا و186 رابطًا محليًا و15 اسم إعداد و7 lockfiles؛
القيم المتتبعة للـEnvironment فاضية. في كل من API المستقلة وDocker، نجحت18
check عبر5 اتصالات HTTPS بشهادة متحقق منها، وفُحصت115 route و147 operation
و86 mutation و765 problem response. لا استبدال لها بـmock أو فحص ملف ثابت.

رحلة API المستقلة:88 بندًا مميزًا،202 تنفيذًا شبكيًا و381 assertion. رحلة
Docker:88 بندًا،205 تنفيذات و388 assertion. كل النتائج Passed دون فشل أوتخطٍ.
تتغير أعداد polling بحسب اكتمال العمل الفعلي؛ الثابت هو تنفيذ كل88 بندًا
وتحقق كل assertions. نجحت bootstrap وmigrations33 والصلاحيات700/600 وRuntime16
وUID1654 وread-only وإعادة الإنشاء والاستمرار والتنظيف في clean-room نفسها.

التشغيل تقني آلي في Linux CI. UserApproval وReviewStatus وV4 Pending؛ التجربة
الشخصية والشرح Deferred. النتيجة تؤهل S07 تقنيًا بعد بوابتها، ولا تمنح جاهزية إنتاج.
