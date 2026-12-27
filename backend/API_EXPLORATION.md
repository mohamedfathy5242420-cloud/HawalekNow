# تجربة API وScalar وPostman — P03

P06 وفق D027: البحث العام المحلي وإعداد غير المتوفر موثقان في [SEARCH_OPERATIONS](SEARCH_OPERATIONS.md)، مع [Postman P06](postman/HawalekNow.P06.postman_collection.json) وOpenAPI/Scalar. التسليم Draft PR/InReview واعتماد المستخدم وV4 Pending؛ التجربة الشخصية والشرح Deferred وP07 NotStarted. الفقرات الأقدم أدناه تاريخية في نطاقها.

## البيانات المرجعية المنفذة حتى S03

P03 قيد التنفيذ؛ اعتماد المصدر D019 لا يساوي اعتماد المرحلة. استخدم قاعدة مراجعة معزولة ومفاتيح اختبار خارج Git، وطبّق Migrations المراجعة عليها قبل تجربة الإدارة. الاختبارات الآلية تطبقها على قواعد مملوكة عشوائية؛ لا يفترض هذا الدليل ترقية قاعدة التطبيق الحالية. تبقى الشهادة الموثوقة وSecure cookies وحماية CSRF فعالة.

استورد [Collection P03](postman/HawalekNow.P03.postman_collection.json) و[Environment الفارغة](postman/HawalekNow.P03.Local.postman_environment.json). أدخل حساب Admin اختباريًا في قيم محلية، ولا تصدّر Environment بعد ملئها. كل كتابة تطلب CSRF جديدة من الأصل المحلي باستخدام cookie jar الحالية. الأسماء التجريبية في الطلبات بيانات رحلة مراجعة، وليست Seed جغرافية معتمدة.

| العائلة تحت /api/v1 | التجربة المتاحة |
| --- | --- |
| catalog/activities وcatalog/categories | GET عامة، لغةar/en وصفحات؛ التصنيفات تحتاجactivityId وparentId للمستوى المطلوب. |
| admin/catalog/activities وadmin/catalog/categories | GET وPOST؛ PUT وDELETE تحت/{id} تحتاجانRowVersion الحالية. |
| locations/governorates وcities وareas | GET عامة؛ المدن تحتاجgovernorateId، والمناطق تحتاجgovernorateId وcityId المتطابقين. |
| admin/locations/governorates وcities وareas | GET وPOST؛ PUT وDELETE تحت/{id} معRowVersion. |

الإدارة للـAdmin المؤكد فقط: الزائر401 والمستخدم العادي403. الكتابة تحتاجHTTPS وCSRF وحد معدل مشترك للبيانات المرجعية؛ التعارض409 والمدخلات الخاطئة400. القراءة العامة تعرض الفعال ذي الأبوين الفعالين فقط، ولا تعرضRowVersion أوحقول الإدارة. حجم الصفحة1–100 وفرز SQL ثابت؛ لا استدعاء لتحميل الشجرة كاملة.

ترتيب تنظيف رحلة Locations فيCollection: حذف المنطقة ثم المدينة ثم المحافظة التي أنشأتها الرحلة، باستخدام المعرفات والنسخ الملتقطة في الذاكرة المحلية. لا تستخدم معرفات بيانات أخرى. نقل مدينة لها مناطق إلى محافظة مختلفة يرفض409؛ نقل المدينة الخالية يحافظ على المعرف وبقية الأعمدة داخل المعاملة. اختلاف أسماء أقسام صحيحة في العربية مع تساوي الاسم الإنجليزي يبقى كما في المصدر؛ المعرف هو أساس الاختيار.

الـCollection الحالية تضم27 طلبًا وتضم مسارات S01–S03 المنفذة فقط. اجتازت فحصJSON وJavaScript وحارسHTTPS-local/CSRF، ولم تنفذ رحلةCollection كاملة على التطبيق. أدلةHTTP الآلية تأتي منProgram وSQL الفعليتين؛ لا تسجل تجربة المستخدم أوV4Passed. Seed والمرادفات وgeography وCache خطوات لاحقة بالتتابع، وتحدث تعليماتها عند تنفيذها. جلسة شرح الكود والطلبات والأحداث مهمة منفصلة.

## سجل تعليمات P02 السابق

الحالة الحالية تضيف الهوية والأمان إلى أساس P01. كل المسارات تحت /api/v1؛ OpenAPI وScalar في Development فقط. تعليمات P01 أسفل هذه الفقرة سجل تاريخي، وأعداد مساراتها ومتطلبات تشغيلها تخص وقتها. التشغيل الحالي يحتاج إعدادات [دليل الهوية](IDENTITY_OPERATIONS.md) وقاعدة HawalekNow_Development التي طُبقت عليها Migrations المراجعة، ومفاتيح مستقرة خارج Git وMailpit محلية وHTTPS بشهادة موثوقة محليًا. لا تحفظ القيم الحقيقية في Collection أو Environment متتبعة.

بعد تجهيز الإعدادات والشهادة المحلية، مثال عنوان التشغيل: https://localhost:7080. افتح /scalar/ أو /openapi/v1.json على الأصل نفسه؛ فحص الحياة وحده لا يثبت جاهزية SQL أو SMTP. تبقى Secure cookies والتحقق من الشهادة مفعّلين. اختبارات الحل تستخدم Kestrel وCA خاصة بالاختبار دون تغيير مخزن ثقة الجهاز.

## الرحلات الحالية في Scalar

1. نفذ GET identity/csrf مع cookie jar الحالية، ثم أرسل requestToken في X-CSRF-TOKEN لكل POST أوDELETE. أعد جلبه بعد تغير principal أو انتهاء access؛ هو رمز حماية طلب وليس access أوrefresh.
2. سجّل Customer في identity/customers/register بـusername وemail وpassword وacceptTerms=true. رد 204 عام. ادخل في identity/login ثم جرّب identity/me قبل تأكيد البريد. للوصول إلى identity/customer-profile، اطلب الرمز عبر identity/email/request بالنوع والبريد. اقرأ أحدث EmailConfirmation في Mailpit وأكّده عبر identity/email/verify بالنوع والبريد والرمز.
3. سجّل Merchant مستقلًا عبر identity/merchants/register. D014 يسمح باستخدام البريد والاسم نفسيهما داخل نوع آخر. أكد بريده وادخل مع accountType=Merchant. GET merchants/account يسمح بالتجهيز في Pending، وpublishing-access يعطي403 قبل Approved. لا توجد موافقة تاجر عامة في P02؛ Approved ممثلة في اختبارات فقط.
4. افتح جلستين ثم identity/password/request. استعمل رمز PasswordReset في identity/password/reset معnewPassword. النجاح يلغي كل الجلسات السابقة؛ تؤكد401 ذلك. ادخل بكلمة المرور الجديدة. رمز EmailConfirmation لا يعمل هنا.
5. احذف حساب اختبار Customer أوMerchant عبر DELETE identity/account بكلمة المرور الحالية وCSRF. كل الجلسات تصبح ملغاة؛ me401. اطلب identity/recovery/request ثم استعمل AccountRecovery في recovery/verify قبل30 يومًا. النجاح لا يدخل المستخدم؛ me تبقى401 حتى login جديد. Admin يحصل403 عند self-delete. لا endpoint لتقديم الساعة أوpurge يدوي في الإنتاج؛ الموعد والسباقات تختبر بساعة قابلة للتحكم داخل الاختبارات.
6. GET identity/sessions يعرض حتى50 جلسة نشطة والحالية أولًا. GET أوDELETE sessions/{sessionId} يقبل المملوكة فقط؛ الغريبة404 حتى Admin. logout يخرج الحالية، وlogout-all يلغي الكل. احترم Retry-After عند429؛ حدود الطلب في الذاكرة لكل peer، وعدادات المحاولات الخاصة بالحساب فيSQL.

## Postman الحالي — مراجعة المستخدم Pending

استورد [Collection P02](postman/HawalekNow.P02.postman_collection.json) و[Environment P02](postman/HawalekNow.P02.Local.postman_environment.json) محليًا. توجد28 طلبًا موزعة على الرحلات. baseUrl مثال HTTPS محلي، وكل قيم username/email/password/newPassword ورموز الأغراض وsessionId فارغة. املأ نسختك المحلية فقط ولا تصدرها بعد تعبئتها. لا حاجة إلى Bearer token؛ يستخدم Postman cookie jar الخاصة بالأصل.

اختر طلبات الرحلة المقصودة بالترتيب وفق الخطوات أعلاه. Collection تجلب CSRF قبل كل mutation وتضع header في الطلب الحالي فقط. تختلف فروع Customer/Merchant/Admin وتتطلب رموزًا جديدة، لذلك تشغيل كل28 طلبًا آليًا دون إعداد الفروع والرموز ليس تجربة صحيحة. بعد reset عدّل قيمة password المحلية إلى الجديدة قبل login أوdelete. استعمل sessionId مملوكة من القائمة عند read/revoke، وامسح jar لسيناريو الزائر.

فُحص JSON وسلامة JavaScript وقيم الأسرار الفارغة، وجُرّبت تهيئة CSRF بمثال محلي. لم تُنفذ Collection كاملة في Postman أوNewman ولم تُسجّل مراجعة المستخدم كأنها حدثت. رحلات Program الفعلية تُثبت باختبارات HTTP/SQL/HTTPS/SMTP المستقلة. نجاح Agent لا يحول V4 أوUserApproval إلىPassed. الـCollection التاريخية P01 باقية مع تحديث فحص المسارات لتقبل API الحالية.

## سجل P01 التاريخي
# OpenAPI وScalar وAPI v1 وHealth — P01-S07

## الفكرة خطوة بخطوة

1. **OpenAPI** ملف JSON بيوصف HTTP API: المسارات، الطرق، المدخلات، أكواد الرد وأنواع المحتوى. بيتولد من Controllers والـmetadata الفعلية؛ مش قائمة وظائف مستقبلية.
2. **Scalar** واجهة بتقرأ الملف وتعرضه وتسمح بتجربة الطلب. ظهور HTML وحده مش دليل نجاح؛ لازم تشوف اسم API والمسار والعقود بعد تحميل JSON.
3. **Postman** عميل مستقل. Collection بتحفظ الطلبات والـassertions، وEnvironment بتحفظ baseUrl وقيم محلية غير حساسة. نجاح تشغيلها الآلي مش اعتماد بشري لـV4.
4. **api/v1** بادئة ثابتة لكل Controller من ApiV1RouteConvention في Program. Controller يكتب Route نسبي زي health، فيبقى api/v1/health. المسارات المطلقة / و~/ في Controller أو Action مرفوضة عند بناء model عشان متتجاوزش البادئة. لا مكتبة Versioning ولا تفاوض بالـheaders/query ولا أكثر من إصدار؛ v1 اسم مستند OpenAPI مستقل عن ده.
5. **Liveness** معناها التطبيق قادر يعالج طلب ويرد. HealthCheckService بيشغل بس checks عليها tag=live. مفيش checks تبعيات مسجلة في الإنتاج حاليًا؛ الوصول للـaction والرد هو فحص الحياة الأساسي الموثق من Microsoft. **Readiness** محتاجة شرط حقيقي للجاهزية، فمش موجودة هنا؛ لا ادعاء جاهزية SQL أو البريد أو الاستخدام التجاري.

## العقود المنفذة

| الطلب | البيئات | HTTP وContent-Type والـbody |
| --- | --- | --- |
| GET /api/v1/health/live | Development وProduction | 200 text/plain؛ Healthy. عند Unhealthy يرجع 503 text/plain؛ Unhealthy. Degraded في خدمة الصحة يعامل كـ200 وفق السلوك الأساسي |
| GET /openapi/v1.json | Development فقط | 200 application/json؛ OpenAPI 3.1 مع مسار فحص الحياة فقط |
| GET /scalar ثم /scalar/ | Development فقط | واجهة HTML وأصول JavaScript محلية من حزمة Scalar؛ تحميل JSON فعليًا مطلوب |
| GET /health/live أو /api/health/live أو /api/v2/health/live أو /api/v1/missing | كلاهما | 404 application/problem+json؛ code=resource.not_found |
| GET /api/v1/health/ready | كلاهما | 404؛ لا endpoint Readiness حاليًا |
| POST /api/v1/health/live | كلاهما | 405 application/problem+json؛ Allow يتضمن GET |
| /scalar وأصولها و/openapi/v1.json | Production | 404 application/problem+json؛ مفيش حماية auth مفترضة أو خيار يفتح توثيقًا عامًا |

Health بيرجع الحالة فقط، وCache-Control: no-store. لا أسماء checks أو Connection Strings أو SQL/server/runtime versions أو بيانات استثناء أو timings. 503 ليه body صريح، فـStatusCodePages مش بيحوله لـProblemDetails أو 500. فشل خدمة الصحة باستثناء غير متوقع يمر بمعالج S05 ويرجع 500 application/problem+json آمن. الـ503 والـ500 مختبرين بحقن أعطال داخل مشروع الاختبارات، بلا مسار أعطال عام.

كل رد فيه X-Correlation-ID. قيمة واحدة بطول 1–64 من ASCII A-Z/a-z/0-9/-/_ بترجع كما هي؛ غير كده Guid N جديد. المعرف metadata غير موثوق، مش هوية أو صلاحية. ProblemDetails فيه type/title/status/code/correlationId فقط، بنفس المعرف في header والـbody؛ لا detail/instance/path/exception. [سياسة S05](API_ERRORS.md) وتصحيح Success(null) و204 زي ما هم.

مستند OpenAPI بيوصف GET الحقيقي بأكواد 200 و503 كنص و500 كـProblemDetails الآمنة، ومدخل/مخرج Correlation. 404 لمسار مجهول و405 لطريقة تانية موضحين فوق وفي وصف المستند؛ مش عمليات وهمية. مفيش Hello/Product/CRUD أو probes اختبارات في مستند الإنتاج.

## التشغيل المحلي

من جذر المستودع؛ التطبيق لا يحتاج تشغيل SQL/Mailpit للخطوة دي ولا يغيرهما:

```powershell
dotnet restore backend/HawalekNow.slnx --locked-mode
dotnet build backend/HawalekNow.slnx --no-restore --disable-build-servers -m:1
dotnet run --project backend/src/HawalekNow.Api --no-build --no-restore --no-launch-profile -- --environment Development --urls http://127.0.0.1:5080
```

افتح [Scalar](http://127.0.0.1:5080/scalar/) و[OpenAPI JSON](http://127.0.0.1:5080/openapi/v1.json) و[فحص الحياة](http://127.0.0.1:5080/api/v1/health/live). إعداد Development صريح؛ no-launch-profile وحده مش بيختار البيئة. Scalar تستخدم JS محليًا وDisableDefaultFonts يمنع خطوط CDN الافتراضية؛ لا Proxy خارجي للطلبات.

لتجربة Production شغل instance منفصلة على منفذ آخر بنفس build:

```powershell
dotnet run --project backend/src/HawalekNow.Api --no-build --no-restore --no-launch-profile -- --environment Production --urls http://127.0.0.1:5081
```

دي تجربة محلية للبوابة وليست نشر Production. لا تغيير SDK أو Docker أو البيانات. أوقف العملية اللي شغلتها بـCtrl+C بعد التجربة؛ لا توقف الخدمات القائمة.

## تجربتك اليدوية في Scalar — Pending

1. افتح Scalar في Development. اتأكد من عنوان HawalekNow API وعملية GET /api/v1/health/live والعقود 200/503/500 وأنواع المحتوى، وعدم وجود probes أو وظائف تجارية.
2. افتح Test Request للعملية، ضع X-Correlation-ID بقيمة scalar-s07-review وابعت الطلب للعنوان المحلي. المتوقع 200 وHealthy وtext/plain ونفس المعرف في response header.
3. افتح JSON وشوف paths فيها فحص الحياة فقط. في Production افتح /scalar و/openapi/v1.json؛ المتوقع 404 آمن مع Correlation، وفحص الحياة يفضل 200.
4. راجع معنى Liveness وحدوده وعدم وجود Readiness. ابعت نتيجة تجربتك وأي ملاحظات؛ تفضل UserScalarReview Pending حتى تحصل فعلًا.

## تجربتك اليدوية في Postman — Pending

الملفان: [Collection](postman/HawalekNow.P01-S07.postman_collection.json) و[Environment](postman/HawalekNow.Local.postman_environment.json). مفيش كلمات مرور أو Tokens أو بيانات مستخدم؛ القيم baseUrl=http://127.0.0.1:5080 وcorrelationId=postman-s07-local وdocsStatus=200 فقط.

1. افتح Postman المثبت، واستورد الملفين كـCollection وEnvironment محليين. لا تثبيت تلقائي لأدوات أو Upload لبيانات أخرى. في الإصدارات اللي بتدعم ملفات المشروع افتح مجلد postman المحلي حسب الواجهة المتاحة.
2. اختار HawalekNow local Development وشغل Collection Runner مرة واحدة: 10 طلبات. اتأكد إن كل الـassertions ناجحة؛ تشمل حياة التطبيق، المعرف المرسل والمولد واستبدال غير الصالح، مسار مفقود وProblemDetails، البادئة الغلط وv2 وغياب Readiness و405، وOpenAPI وScalar.
3. لاختبار Production غيّر نسخة محلية من Environment إلى baseUrl=http://127.0.0.1:5081 وdocsStatus=404، وشغل نفس الطلبات. الـHealth يبقى 200 والتوثيق يبقى 404؛ لا تحفظ القيمة دي فوق Environment التطوير المتتبع.
4. اختبار Scalar داخل Postman بيتحقق من HTML والإعداد فقط؛ تحميل الواجهة فعليًا يتراجع في المتصفح. لا تحاول توليد 503 بإيقاف SQL/البريد؛ مش تبعيات للفحص ده. لا endpoint أعطال عام.
5. ابعت عدد الطلبات/الـassertions الناجحة وأي failure. UserPostmanReview وV4 Pending حتى تراجعها بنفسك؛ نجاح تنفيذ Agent لا يساوي اعتمادك.

## التحقق والحدود

ApiFoundationTests تستخدم WebApplicationFactory<Program> وتسجيل ومكونات الإنتاج الفعلية. تغيير البيئة وحقن check فاشل أو service بترمي استثناء أو إضافة Controller اختبار مخفي هما فقط تعديلات الاختبار؛ مفيش نسخة بديلة من Program. الـprobes لا تسجل في الإنتاج، وإضافة probe المخفي تختبر فعليًا وجوده في HTTP وغيابه من JSON. التصحيح للـLogger هو ownership مع preserveStaticLogger: true في Program؛ الفلتر والسياسة لا يتغيران ولا يستخدم التطبيق Log.Logger static. اختبارات S05 وعزل السجلات والتوازي والسرية وnull بلا تعديل، والاختبارات المعمارية بلا تخفيف.

نتائج التنفيذ الفعلية والفشل والإصلاح والمراجعة في [S07](../planning/phase-01/steps/S07.md)، والحزم والمصادر في [PACKAGES](PACKAGES.md). وفق D012 تظل S07 InReview وVerified تقنيًا، وتسليم S08 InternalReady ضمن إذن تنفيذ P01؛ تجربتك Scalar/Postman وV4 تنتقل إلى [مراجعة P01](../planning/phase-01/PHASE_REVIEW.md) وتبقى Pending. لا دمج أو P02 قبل اعتمادك وإذنك. الشرح التفصيلي وتجربة التعلم في مهمة لاحقة مخصصة.
# مرادفات P03-S05

المسارات الفعلية تحت `/api/v1/admin/search/synonym-groups`: GET بصفحات `page/pageSize`، POST، PUT وDELETE على `/{id}`. كلها AdminOnly؛ الكتابة تستخدم HTTPS وCSRF والمعدل المرجعي المشترك. PUT يحتاج RowVersion، وDELETE يحمل `{ "rowVersion": "..." }`. لا مسار بحث أو مرادفات عام حاليًا.

POST/PUT يحملان NameAr وNameEn وIsActive وTerms؛ المصطلحات أصلية للعرض ومطَبعة FormKC/فراغات/حالة أحرف للمقارنة فقط. الحدود: الاسم100، المصطلح80، من1 إلى100 مصطلح؛ لا حذف للتشكيل أوتوحيد أحرف عربية أوالشرطات. المفتاح فريد عالميًا حتى للمجموعة المعطلة، ولا نقل صامت بين مجموعتين. التعديل يستبدل مجموعة مصطلحاتها ذريًا ويحرك RowVersion حتى إذا لم تتغير الأسماء. GET إدارية تشمل المعطل، مرتبة بمعرف المجموعة ومفتاح المصطلح. لا تفترض ترتيب إدخال المصطلحات.

Collection P03 تحتوي31 طلبًا مع Search. اختبرها على قاعدة مراجعة معزولة وبحساب Admin أُنشئ وفق دليل Identity المحلي؛ الأسرار المحفوظة فارغة. لا يعد تحليل JSON/scripts تنفيذًا للرحلة أو اعتمادًا يدويًا.
