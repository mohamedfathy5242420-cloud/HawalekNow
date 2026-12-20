# رسالة تنفيذ P10 كاملة — أساس Angular والربط والتجربة

هذه الرسالة، عندما يرسلها المستخدم إلى agent التنفيذ، إذن بتنفيذ P10-S01 إلى
P10-S07 فقط، خطوة بخطوة داخل المرحلة، مع Commit/Push وDraft PR واحدة للمراجعة.
لا ينفذها agent التخطيط لمجرد إنشاء هذا الملف.

## اقرأ أولًا واعرف نطاق الإذن

- README.md وAGENTS.md وdocs/CURRENT_STATE.md وdocs/GIT_WORKFLOW.md.
- backend/CODE_ORGANIZATION.md وbackend/IDENTITY_OPERATIONS.md
  وbackend/REFERENCE_DATA_OPERATIONS.md وbackend/P09_OPERATIONS.md.
- docs/frontend/SCREEN_MAP.md.
- planning/frontend/ROADMAP.md وplanning/frontend/CURRENT_STATE.md
  وplanning/frontend/phase-10/PLAN.md.
- planning/phase-09/BACKEND_HANDOVER.md وتسليمها إلى Frontend،
  وإيصال P09 الموجود على فرعها المحتفظ به عند الحاجة.

منع Frontend في D036 وسجلات Backend يصف نطاق المهمة التاريخية. إذن هذه
الرسالة الأحدث يفتح P10 فقط. لا تطلب إعادة اعتماد Backend المغلقة بسبب النص
القديم، ولا تعد تصنيف V4 أوتجربة المستخدم أوإيصالات Backend.

تحقق من main وorigin/main ودمج PR17 وإغلاق P09 فعليًا. نقطة الدمج المسجلة
b13b62ffea2aa259d14ceda8fdf36b1d10c66e50، لكن لا تفرضها على main أحدث سليمة.
افحص أي تغير غير متوقع واحفظه، ولا reset أوforce أوتبديل قسري.

أنشئ من main المتحقق منها الفرع:
codex/p10-establish-angular-foundation

ملفات خريطة الشاشات والخطة الحالية قد تكون غير متتبعة وموجودة أثناء الوقوف
على فرع P09؛ احفظها وانقل العمل المصرح به إلى فرع P10 دون stash شامل أوإضافة
جماعية. يظل docs/TARGET_SCHEDULE.md وحده خارج التعديلات وstaging.
احفظ فروع وإيصالات P05–P09 والصيانة والworktrees والبيانات الأصلية كلها.

## المطلوب P10-S01 إلى S07

1. S01: افحص أدوات الجهاز دون تغييرها عالميًا، وحدد نسخ Node/npm/Angular/PrimeNG
   مستقرة ومدعومة ومتوافقة من المصادر الرسمية، مع التراخيص وlockfile وسياسة
   تثبيت قابلة للتكرار. المستخدم أكد أهمية ظهور المنتجات والمتاجر في جوجل من
   أول إطلاق: جهز Hybrid من التأسيس، SSR للصفحات العامة الديناميكية المناسبة
   وSSG للثابتة وCSR للحسابات ولوحات الإدارة. استخدم روابط /ar و/en، واختبر
   HTML العام وhydration وتبديل اللغة بلا تسريب جلسات أوCSRF أوبيانات حساب
   في HTML/cache. المنتج والمتجر وSEO التفصيلية P12؛ لا نشر أوضمان ترتيب جوجل.
   جهز مسار API اختبار حقيقية مستمرة يستطيع المستخدم تشغيلها، بHTTPS موثوق
   وSQL/FTS وMailpit مملوكة وبيانات اختبار معلومة. اقرأ الحالة الفعلية؛ Docker
   المحلية كانت Unavailable تاريخيًا، وSDK العامة غير مصححة؛ لا تصنفهما Passed.
2. S02: أنشئ frontend داخل Monorepo باستخدام Angular Standalone وstrict TypeScript
   وlazy routes ومسارات اللغة وتنظيم Core/Shared/Features. اتبع فصل أنواع HTTP input والطلبات
   والخدمات والvalidators والاختبارات في ملفات واضحة مستقلة؛ لا ملفات Requests
   أوModels ضخمة تجمع use cases مختلفة. لا تنقل طبقات Backend الأربع حرفيًا.
3. S03: PrimeNG + SCSS، هوية أبيض وأخضر قريبة من الصور، Public Layout ومكونات
   أساسية قابلة للاستخدام وResponsive وkeyboard focus. لا تعرض قائمة بوظائف
   مستقبلية أوأزرار لا تعمل، ولا شاشات إدارة أوحسابات صورية لإظهار الاكتمال.
4. S04: عربي وإنجليزي وزر لغة، RTL/LTR وlang، وترجمة مكونات PrimeNG ورسائل
   التحميل والفراغ والفشل. ngx-translate مرشح عملي إذا ثبت توافقه؛ وثق الاختيار
   الفعلي. افحص تماثل keys. نصوص التاجر الحرة لا تتحول إلى عمودين مترجمين.
5. S05: HttpClient وAPI clients/interceptors، API origin موثوقة فقط، credentials
   وHTTPS/proxy، CSRF من GET /api/v1/identity/csrf، وheaders حسب العقد. حافظ
   على Cookies Secure/HttpOnly/SameSite=Strict، دون tokens في LocalStorage
   أوbody أوAuthorization fallback، ولا إرسال header/token إلى روابط خارجية.
   لا تفترض أن Angular XSRF الافتراضي مطابق لعقد Backend. أخطاء ProblemDetails
   الحالية لا تتغير؛ تعامل مع 401/403/409/429 وRetry-After وCorrelation بأمان.
   تحقق بالمتصفح من Cookies وCSRF والقراءات العامة؛ الدخول وrefresh الفعليان
   وشاشاتهما P11، فلا تدعِ اختبارهُما كاملين ضمن P10.
6. S06: رئيسية فعلية تعرض الأنشطة وتسمح باختيار محافظة → مدينة → منطقة من
   API الحقيقية. تغيير الأب يمسح التابع غير الصالح، وحفظ تفضيل اللغة والمكان
   غير الحساس، مع تحميل وفراغ وفشل وإعادة محاولة. لا بحث وهمي؛ بحث المنتجات P12.
7. S07: أوامر التثبيت والبناء والتنسيق وLint والترجمة وAudit واختبارات المكونات
   وE2E وCI، ثم أدلة التسليم والشرح والتجربة المذكورة أدناه. استخدم أسماء
   scripts المحددة في ROADMAP أووثق تعديلًا مبررًا قابلًا للتكرار.

لا تبدأ P11 أوأي وظيفة مرحلة لاحقة أثناء حل P10. أكمل الأعمال المستقلة
المصرح بها عند تعثر بيئة، وبلّغ إجراء التجهيز المفقود مرة واحدة بدقة؛ لا تدخل
دورة إعادة فحص نفس العائق دون عمل جديد، ولا تعتبر التنفيذ الناقص مكتملًا.

## التحقق الحقيقي V1–V4

- V1: npm ci وbuild وlint وformat:check وcheck:translations وaudit:ci،
  وفاحص التخطيط وGit/diff، مع إثبات النسخ الفعلية وتراخيص الحزم.
- V2: اختبارات سلوك الترجمة والمكان التابع وحصر CSRF/errors/credentials
  والمكونات المهمة؛ لا اختبارات شكلية تردد التنفيذ أوأرقام مستهدفة بلا معنى.
- V3: Playwright بمتصفح على Angular وBackend وSQL اختبار حقيقية وHTTPS،
  باللغة العربية والإنجليزية وعرضي الموبايل والكمبيوتر. لا route mocks بدل
  API حقيقية في دليل التكامل؛ mocks متاحة لاختبار مكونات معزولة فقط.
- V4: تجربة المستخدم الشخصية تبقى Pending. المراجعة الآلية لا تحققها، ولا
  تسجلها Deferred تلقائيًا؛ المستخدم طلب تجربة كل مرحلة بنفسه كأنه يوزر.

حافظ على CI وفحوص Backend وبنائها ومعماريتها وتنظيم RequestHandlerLayoutTests؛
شغّل فحوص Backend المناسبة إذا مستها التغييرات، وعلى CI حسب triggers القائمة.
لا تغير منطق Backend أوعقود HTTP/Validation أوحزمها أوSDK أوMigrations.
أضف CI الواجهة مع الحفاظ على فحوص Backend وقواعد أسرار وسياق Docker القائمة.
سجل SHA وبيئة كل فحص وفشله وإصلاحه وإعادته؛ لا تضع نجاح CI مكان نتيجة محلية.

## تسليم يصلح للمستخدم

أنشئ في planning/frontend/phase-10:
- steps/S01.md إلى S07.md بسجل فعلي وتسليم داخلي.
- PHASE_REVIEW.md وDELIVERY_REPORT.md.
- استخدم قوالب planning/frontend/templates للمراجعة والتجربة والشرح، مع
  قالب STEP_TEMPLATE وقالب HANDOFF_TEMPLATE الأصليين للخطوات والتسليمات.
- MANUAL_REVIEW.md من قالب Frontend، وسيناريوهات P10-U01 إلى U06 من PLAN،
  بروابط فعلية وخطوات الضغط والنتائج المتوقعة وأوامر start/status/stop
  وتشخيص فشل التشغيل وإعادة التشغيل دون حذف البيانات.
- CODE_WALKTHROUGH_AR.md: شرح بالمصري للملفات وأهم الكود وأسباب الاختيار،
  مع مسار فتح الصفحة وطلب المناطق من المتصفح حتى API/Handler/SQL حيث تُستخدم،
  ودور DI وRouter وComponent وTemplate وSCSS وSignal/RxJS وinterceptor.
  لو المسار لا ينشئ Event أوTransaction جديدة قل ذلك بدل اختراع مسار.
- handoffs/P10-to-P11.md بحالة Draft، وCURRENT_STATE الواجهة بتقدم التنفيذ
  الحقيقي. إعداد ملفات التخطيط المصرح بها للنشر في PR ضمن هذه المرحلة.

المستخدم لازم يقدر يفتح رابط الموقع ويتعامل مع الواجهة، وليس مجرد تشغيل
Postman أوقراءة تقرير. اترك بيئة التجربة المملوكة متاحة له بأوامر تشغيل
مستمرة، مع تعريف مواردها وأوامر إيقافها فقط. إن تعذر توفيرها سجل البيئة Blocked
والسبب والإجراء المطلوب؛ لا تدعِ أن رابط CI مؤقت يعوضها. لا تشغيل خدمات أصلية
أوترحيل قاعدة التطبيق أوحذف volumes أوتغيير Trust store العام دون إذن مناسب،
ولا تعطيل TLS أوCSRF لتجاوز مشكلة إعداد.

لا تضع كلمات مرور أوOTP أوCookies أوtokens أوأسرار أوصور بلاغ حقيقية في Git
أوأدلة أولقطات؛ بيانات الاختبار وقنوات الوصول الآمنة محلية.

## Git وحالة النهاية

كل Commit والفرع يصفان التغيير الفعلي؛ مثال:
feat(frontend): establish bilingual Angular shell and reference-data integration [P10-S06]
راجع diff ثم stage مسارات محددة فقط. Commit/Push وDraft PR واحدة إلى main
مأذونة لهذه المرحلة، وانتظر CI على الرأس النهائي نفسه دون تخفيف gates.

حالة النهاية عند اكتمال التحقق التقني:
P10 InReview، ExecutionStatus Verified، UserApproval Pending،
ReviewStatus Pending، V4 Pending، UserJourneyStatus Pending،
EducationalWalkthrough Pending، وتسليم P11 Draft وP11 NotStarted.

لا Ready for Review أوMerge أوDone/Approved أوRelease أوRegistry push أو نشر
للإنتاج أوخدمة مدفوعة أوبدء P11. الاعتماد وإغلاق المرحلة بعد تجربتي وشرحي ومراجعتي
بإذن منفصل. في الرد النهائي قدّم رابط الموقع وخطوات تجربتي أولًا، ثم ما تم
والأدلة والقيود وPR؛ لا تجعل التقرير الطويل بديلًا عن قابلية تجربة الواجهة.
