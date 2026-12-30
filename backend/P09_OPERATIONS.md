# تشغيل وتجربة Backend — P09

الدليل ده للتطوير والاختبار وتشغيل Backend RC المقبولة تقنيًا وفق D036 على
3bcec7a. UserApproval وReviewStatus وV4 Approved بالأدلة، والتجربة الشخصية والشرح
Deferred وLearning البشرية Pending. [إغلاق P09](../planning/phase-09/CLOSURE.md)
يتابع Ready/Squash بعد البوابات وmain والتحقق؛ لا ProductionReady أوإذن نشر أو
تنفيذ Frontend أوالاستضافة. الحالة الرسمية في [CURRENT_STATE](../docs/CURRENT_STATE.md).

## المتطلبات والنسخ

SDK **10.0.405** و.NET/ASP.NET Runtime **10.0.16**، و Git و PowerShell7 و Python3
و OpenSSL و Docker Linux/amd64. أداة Postman CLI **1.99.0** مثبتة في lockfile خاصة
بالاختبار؛ CI تستخدم Node24.24.0. شروط المورد وحدود تدقيق الـ binary موجودة في
[PACKAGES](PACKAGES.md). مفيش npm dependency جديدة للتطبيق نفسه.

استخدم مسار SDK المعزولة في العملية الحالية أو الـنسخة الصحيحة المثبتة عندك.
افحص `dotnet --version` و`dotnet --list-runtimes`؛ SDK الجهاز القديمة لا تعتبر
مصححة. المهمة لم تغير PATH أو الـإعدادات العامة. Docker المحلية في الجهاز المفحوص
Unavailable؛ نتائج SQL/FTS/Mailpit و Docker الفعلية من Linux CI.

صور SDK و ASP.NET و SQL/FTS و Mailpit مثبتة بالنسخ والـ digests في
[Dockerfile](Dockerfile) و[SQL Dockerfile](../docker/sql/Dockerfile) و
[أداة الاختبار](p09/clean-room-bootstrap.py). SQL هنا EnterpriseDeveloper للتطوير
والاختبار؛ نجاح التجربة مش ترخيص أوتهيئة إنتاج. البناء يحتاج اتصالًا بمصادر الحزم
والصور ومساحة عدة GB وذاكرة كافية فوق حد SQL البالغ 2048MB في CI.

## Configuration والقيم السرية

الإعدادات الخاصة تعيش في Environment للعملية أوملف خاص 600 داخل مجلد 700 أوخزنة
أسرار مناسبة. `appsettings.json` و`appsettings.Development.json` داخل الصورة
ملفات عامة؛ متحطش فيها كلمة مرور أومفتاح. [سياق البناء](../docker/API_BUILD_CONTEXT.md)
يستبعد الإعدادات المحلية والشهادات والأسرار. الملف المتتبع للـ Postman قيمه فاضية.

| متغير Environment | الغرض والاستمرار |
| --- | --- |
| `ConnectionStrings__Application` | قاعدة محددة جديدة مملوكة للاختبار. احتفظ بالهدف الصحيح؛ الاختبارات لا تستخدم قاعدة التطبيق الأصلية |
| `Identity__IdentifierKey` | HMAC من 32bytes بصيغة Base64؛ ثابت مع قاعدة البيانات وحجز المعرفات. إعادة توليده مع قاعدة موجودة لا تصلح |
| `Identity__OtpKey` | مفتاح OTP مستقل من 32bytes Base64؛ تغييره يؤثر على الأكواد المعلقة |
| `Jwt__SigningKey` | مفتاح توقيع 32bytes Base64؛ تغييره يؤثر على الجلسات القائمة |
| `Jwt__Issuer` و`Jwt__Audience` | قيم غير فارغة ثابتة لنفس سياق الجلسات |
| `Outbox__EncryptionKey` | مفتاح 32bytes Base64 لحمولات v1؛ تغييره يمنع قراءة الرسائل القديمة |
| `Security__KeyRingPath` | مجلد Data Protection مستمر ومحمي؛ اسم التطبيق HawalekNow ثابت |
| `FileStorage__Root` | جذر مستقل للصور و manifests وعلامة المالك. خارج webroot؛ لا تضع marker جديدة فوق ملفات أجنبية |
| `Background__Enabled` | true لتشغيل Hangfire/Outbox/Search في تجربة Development؛ false يعطل العامل ولا يثبت تسليم بريد |
| `Email__SmtpHost` و`Email__SmtpPort` | Mailpit في Development على loopback فقط، مثل 127.0.0.1 ومنفذ الاختبار المملوك. لا SMTP إنتاج |
| `Identity__AdminSeed__Username` و`Identity__AdminSeed__Email` و`Identity__AdminSeed__Password` | إدخال خاص لأمر Admin الأول؛ كلمة مرور 8–128 حرفًا حسب القواعد. لا قيمة سرية افتراضية |
| `ASPNETCORE_ENVIRONMENT` و`DOTNET_ENVIRONMENT` | Development للتجربة؛ Scalar/OpenAPI غير معينتين في Production |
| `ASPNETCORE_URLS` | عنوان HTTPS وميناء جديد مملوك للتجربة |
| `ASPNETCORE_Kestrel__Certificates__Default__Path` و`ASPNETCORE_Kestrel__Certificates__Default__Password` | شهادة الاختبار وكلمتها في مساحة خاصة؛ العميل يتحقق من CA |
| `AllowedHosts` | إعداد المضيف؛ القيمة الأساسية* تحتاج مراجعة خطة الاستضافة قبل أي نشر |

ولّد مفاتيح اختبار جديدة لقاعدة اختبار جديدة فقط. استعادة قاعدة موجودة تحتاج
مفاتيحها المحفوظة، مش مفاتيح جديدة. لا تطبع القيم أوتضعها في أوامر محفوظة في Git
أوسجل أو Collection. راجع [الهوية](IDENTITY_OPERATIONS.md) و
[مواد الاستعادة](../planning/phase-09/DATABASE_REVIEW.md).

## Bootstrap المجربة من Clone جديدة

من جذر revision ملتزمة، على Linux وبالمتطلبات السابقة:

```bash
python3 backend/p09/run-clean-room.py --output /tmp/p09-clean-room-result.json
```

الإخراج لازم يكون جديدًا. السكربت يعمل Clone مستقلة مطابقة للرأس، ويرفض bin/obj
و node_modules والإعدادات المحلية قبل التجهيز. ينفذ forced locked restore وتدقيق
المشاريع السبعة و Release build و npm install بلا hooks، ثم يبني الصور بلا cache.
كل الموارد بأسماء عشوائية و owner labels، ومجلدات و volumes جديدة وأسرار اختبار
مولدة. التعليمات الداخلية كاملة في [دليل الأدوات](p09/README.md).

تجربة الأذونات تقيد ملفات appsettings العامة إلى 600 في الـ Clone وتبني مقارنة
بالتغليف السابق. UID1654 لازم يفشل في قراءتها سابقًا وينجح مع التغليف المصحح 644.
شجرة publish العامة مجلداتها 755 وملفاتها 644؛ التخزين والمفاتيح الخاصة 700/600.
لا تبديل إلى root أو chmod777. الـ API read-only مع /tmp مؤقت و/data مستمرة.

داخل الصورة الجديدة: migrations33 على قاعدة عشوائية جديدة، ثم أوامر reference
و Admin seed الصريحة، ثم Kestrel HTTPS، وكل 88 بند Postman، وفحص Runtime و UID
والصلاحيات، وإعادة تشغيل SQL وإعادة إنشاء API وفحص الجلسة والمرفق و CSRF، ثم
تنظيف محدد محروس. البريد يظل 127.0.0.1 داخل namespace مشتركة مع Mailpit؛ الوصول من
المضيف عبرثلاث وصلات TCP على loopback لشبكة داخلية مملوكة. لا نشر منافذ Docker.

لرحلة HTTPS مستقلة بعد Release build وتثبيت أداة الاختبار:

```bash
npm ci --prefix backend/p09 --ignore-scripts --no-fund
npm audit --prefix backend/p09 --audit-level=low
python3 backend/p09/run-isolated.py --output /tmp/p09-journey-result.json
```

السكربتان تنظفان بيئتهما عند النهاية. نتيجتهما walkthrough تقنية آلية؛ جلسة
المستخدم الشخصية تحتاج بيئة Development اختبار مستقلة تظل متاحة له وتوثيق
تجربته الفعلية. لا تعتبر تشغيل CI تجربة شخصية أوجلسة شرح.

## تشغيل API يدويًا في بيئة اختبار مملوكة

بعد تجهيز SQL/FTS و Mailpit جديدتين وأسرار العملية والشهادة ومجلدات البيانات الخاصة:

```powershell
dotnet restore backend/HawalekNow.slnx --locked-mode --force --no-http-cache -p:HawalekNowAuditGate=true
dotnet build backend/HawalekNow.slnx --configuration Release --no-restore --disable-build-servers -m:1
dotnet tool restore
dotnet tool run dotnet-ef database update --project backend/src/HawalekNow.Infrastructure --configuration Release --no-build
dotnet run --project backend/src/HawalekNow.Api --configuration Release --no-build --no-launch-profile -- --seed-reference-data
dotnet run --project backend/src/HawalekNow.Api --configuration Release --no-build --no-launch-profile -- --seed-admin
dotnet run --project backend/src/HawalekNow.Api --configuration Release --no-build --no-launch-profile
```

أمر migration ده مش إذن لتطبيقه على قاعدة أصلية: تحقق من هدف
ConnectionStrings__Application وملكيته أولًا. أوامر seed تنتهي قبل HTTP، ولا تطبق
migrations بنفسها، ولا تغير Admin موجودة عند إعادة التشغيل. البيانات المرجعية
والمصدر والتراخيص محفوظة؛ لا ادعاء اكتمال كل مناطق مصر. failure في CLI تعيد exit1
مع رسالة ثابتة و stage/category وأكواد رقمية محدودة، بلا message أو stack أو Data.

افتح `/scalar/v1` و`/openapi/v1.json` على HTTPS في Development. استخدم CA موثوقة
لبيئة الاختبار؛ `--ssl-extra-ca-certs` مستخدمة في التشغيل الآلي. لا تعطّل التحقق
من الشهادة ولا تثق في forwarded headers غير مضبوطة. تفاصيل الخدمات المحلية في
[Docker](../docker/README.md)؛ أسماء ومنافذ و volumes التشغيل الافتراضي قد تكون
مستخدمة، فالتجربة المعزولة تستخدم موارد جديدة كما في السكربت.

## العقود والصلاحيات

المسارات تحت `/api/v1` ثابتة؛ مفيش تفاوض نسخة من header. OpenAPI مولدة من الـ API
الفعلية، وتصف Cookie الجلسة والسياسة على العملية نفسها. login يضبط Cookie
`__Host-HawalekNow.Access` و Refresh؛ Secure و HttpOnly و SameSite=Strict و Path=/، دون
Domain. احتفظ بـ Cookie jar؛ مفيش Bearer-header fallback أو tokens في body.

| الاستخدام | الحماية/العقد |
| --- | --- |
| health/live و search والخيارات العامة | عامة؛ liveness أساسية فقط، مش readiness لـ SQL أو الـبريد |
| identity/me و sessions | جلسة حالية؛ حالة الحساب من SQL يعاد فحصها |
| me/favorites و reports/products أو pickup-points | ActiveCustomer، بدون شرط تأكيد البريد؛ التاجر لا يحصل على بيانات المبلغ أو الـمرفق |
| merchants/account وتجهيز المتجر | VerifiedMerchantSetup؛ Pending المؤكد يجهز، والنشر يحتاج ApprovedMerchant وأهلية المحتوى |
| admin/reports و admin/operations وإدارة المرجعيات | AdminOnly؛ CSRF للكتابات، و RowVersion/reason حيث يطلب العقد |
| analytics/visitor و analytics/events | زائر محمي أوحساب فعلي؛ لا actor يرسله العميل |

قبل كل POST/PUT/PATCH/DELETE احصل على GET `/api/v1/identity/csrf` بنفس Cookie jar
والـ principal الحالية، وأرسل requestToken في `X-CSRF-TOKEN`. جدده بعد تبديل الهوية.
ده يشمل login والتسجيل وال refresh؛ السماح بمسار refresh دون Access policy لا يغني
عن Refresh cookie صالحة و CSRF. نموذج طلب login، بقيم خاصة تملأ من بيئتك:

```http
POST /api/v1/identity/login
Content-Type: application/json
X-CSRF-TOKEN: <current requestToken>
X-Correlation-ID: p09-demo-01

{"accountType":"Customer","identifier":"<test email>","password":"<private test password>"}
```

المتوقع 204 و Cookies في jar. التسجيل لا يصدر جلسة؛ أكمل OTP من Mailpit الخاصة
بالتجربة ثم login. Customer و Merchant حسابان منفصلان، و Admin لها bootstrap صريحة.
التطبيق لا يثق في role أو owner من body.

مثال بحث بالمنطقة: GET `/api/v1/search?areaId=<id>&text=Journeyphone&kind=All&page=1&pageSize=20`.
للموقع الدقيق استخدم latitude/longitude بدل areaId؛ النطاق 1000 م شامل للحد ولا يتوسع
تلقائيًا. لا Distance أو Nearest معمنطقة فقط. الأسعار والتوافر لكل فرع؛ pageSize
افتراضي 20 وأقصى 50 لكل tab. شرح البحث كامل في [SEARCH_OPERATIONS](SEARCH_OPERATIONS.md).

كتابات المتجر/المنتج وقرار البلاغ تستخدم rowVersion من آخر GET أوكتابة ناجحة؛ احصل
على الحالة الجديدة عند 409 وراجع القرار قبل إعادة الإرسال. بلاغ المنتج multipart:
reason إلزامية، note اختيارية≤2000، وصورة JPEG/PNG واحدة≤2MiB/2048px. المرفق يعاد
ترميزه ويظل خاصًا، و Admin تحمل PNG عبر`admin/reports/{id}/attachment` فقط.
إيصال العميل لا يعرض الملاحظة أو الـمبلغ أو storage keys. القرار يدوي ولاإخفاء تلقائي؛
notification للتاجر لا تحمل هوية المبلغ. التفاصيل في [P07](P07_OPERATIONS.md).

إضافة Favorite مكررة idempotent204. إنشاء بلاغ ثانٍ عننفس الهدف ينتج إيصال 200 جديدًا
حسب العقد الحالي؛ قرار المراجعة النهائي المكرر يرجع 409. لا تضف dedup Business من العميل.

## Correlation والأخطاء و Rate Limits

`X-Correlation-ID` اختيارية:1–64 من ASCII الحروف والأرقام و`_` و`-`. القيمة غير
الصالحة أو الـمتعددة تستبدل بمعرف مولد، وترجع في الـ header والـ ProblemDetails.
هي metadata غير موثوقة، وليست هوية أوصلاحية. مثال خطأ 400 فعلي الشكل:

```json
{"type":"about:blank","title":"The request is invalid.","status":400,"code":"request.invalid","correlationId":"p09-demo-01"}
```

العقد مغلق على type/title/status/code/correlationId؛ مفيش errors أو detail أو instance
أو stack/SQL/request path. نفس العقد للـ Validation الحالية. الأكواد الأساسية:
400 request.invalid؛401 request.unauthorized؛403 request.forbidden؛404 resource.not_found؛
405 request.method_not_allowed مع Allow؛409 resource.conflict؛415 request.unsupported_media_type؛
503 service.unavailable؛500 server.error. رد 429 الحالي request.failed مع Retry-After
عندما توجد ميزانية زمنية. احترم الانتظار؛ لا تغير IP أوتعطل quota لتجاوز الفشل.

السجلات و Audit تسمح ب metadata وقيم معتمدة فقط؛ لا Cookies أو OTP أو payload محمية
أوبيانات مبلغ. Audit تحفظ مع الفعل داخل معاملته، و Correlation تنتقل إلى Outbox وفق
[P08_OPERATIONS](P08_OPERATIONS.md). جمع السجلات ومراقبة مضيف الإنتاج خطة منفصلة.

## Analytics والبريد والتعافي التشغيلي

GET وحدها لا تسجل مشاهدة. الواجهة ترسل الحدث الصريح إلى POST analytics/events بعد
تهيئة visitor cookie والحصول على CSRF، أوتستخدم الجلسة الحالية:

```json
{"eventId":"<new GUID per interaction>","eventType":"ProductView","targetType":"Product","targetId":"<public product GUID>"}
```

احفظ EventId عند retry لنفس التفاعل. لا ترسل actor أو ProductSave/StoreSave من العميل؛
الحفظ يولد من معاملة Favorite. نشاط الزائر السابق لا يندمج بحسابه بعد الدخول،
والتاجر يرى مجاميع فقط. الفلترة تقريبية والأرقام مش دليل مبيعات. راجع نوافذ
30 دقيقة للمشاهدة و 10 ثوانٍ للنقر وسلوك Impression في [P08](P08_OPERATIONS.md).

Hangfire/Outbox تحتاج SQL متاحة و Background__Enabled=true. Mailpit للتطوير فقط
وبـ loopback؛ نجاح HTTP أو enqueue مش ضمان إرسال. قبول SMTP وتسجيل SQL منفصلان،
والتكرار الخارجي ممكن. إنتاج البريد وربط المزود وإعداد أسراره غير متحققين.

Admin تراجع GET `/api/v1/admin/operations` و`/api/v1/admin/operations/outbox`،
ثم retry فقط لرسالة Failed مؤهلة وبـ CSRF و rowVersion و reason آمنة. الـ API تعيد
فحص نوع الرسالة والعمر والقبول والميزانية؛ لا تعديل SQL مباشر لتجاوز الرفض.
الخطوات والأمثلة والتزامن في [تعافي P08](P08_OPERATIONS.md).

## التوقف والاستعادة والنسخ

لبيئتك المملوكة: أوقف API/العامل أولًا لإيقاف الكتابة، ثم SQL توقفًا منظمًا.
احتفظ بالـ volumes والمفاتيح؛ إعادة الإنشاء بنفس config/image والبيانات المستمرة
مختلفة عن تهيئة جديدة. سكربت clean-room يثبت SQL restart و API recreate فعلًا.
عند تنظيف اختبار، تحقق من owner label والاسم والمسار أو marker قبل أي إزالة؛ مفيش
prune أوحذف جماعي أوتغيير لخدمات و volumes أصلية.

SQL backup وحدها مش استعادة نظام كامل. احتفظ بنسخة متسقة من:

- SQL، وصور التخزين و manifests وعلامة المالك بنفس النسخة.
- Data Protection key ring واسم التطبيق ومواد الحماية؛ DPAPI على Windows تحتاج
  سياق الحساب/الجهاز الحامي أيضًا.
- Identity__IdentifierKey و Identity__OtpKey و Outbox__EncryptionKey و Jwt__SigningKey
  وسياق issuer/audience عبر قناة سرية مستقلة، دون إدراج القيم في الـأدلة.
- إعدادات التخزين و SQL و TLS؛ التشفير والتغليف و off-site backup وسياسة الاستضافة
  لم تُثبت في بيئة إنتاج.

تجربة الاستعادة المجربة: إيقاف مصدر الاختبار، COPY_ONLY/CHECKSUM و VERIFYONLY،
restore إلىقاعدة جديدة وملفات فعلية مستقلة دون WITH REPLACE، ثم CHECKDB ومقارنة كل
الجداول، واستعادة الملفات/key ring وقراءة الجلسة و PNG و visitor وتسليم Outbox.
خطأ مفتاح Outbox يرفض فك التشفير. rollback كامل إلى 0 مجرب على قاعدة فارغة؛ الرجوع عن
Analytics ممتلئة ليس lossless لأن Down تحذف الجداول. [المراجعة والأدلة](../planning/phase-09/DATABASE_REVIEW.md).

لإعادة drill على SQL Linux جديدة مملوكة للتشغيل و HAWALEKNOW_TEST_SQL بقاعدة master
فقط، بعد restore/build، نفذ:

```powershell
dotnet test backend/HawalekNow.slnx --configuration Release --no-build --no-restore --filter FullyQualifiedName~DatabaseRecoveryTests --logger 'console;verbosity=normal'
```

ال fixture تنشئ أسماء عشوائية محروسة وتختبر المسار `/var/opt/mssql/data`؛ لا تمرر
اتصال قاعدة التطبيق أوخادمًا غير مملوك للتجربة. اختبار المصدر لا يحذف قاعدة أصلية.

## Troubleshooting والتحقق

| العرض | الفحص والإجراء |
| --- | --- |
| Docker CLI موجودة دون Server | الحالة Unavailable؛ جهّز Engine Linux المناسبة بنفسك أوشغّل CI. لا تسجلها Passed |
| SDK/Runtime غير صحيحة | افحص النسخ داخل العملية والمعزولة والصورة الفعلية؛ لا تعتمد على SDK النظام القديمة |
| audit source فاشلة أو finding | الفحص لا يثبت graph نظيفة. أصلح المصدر/المشكلة؛ لا تخفف gate أوتغير lockfile عشوائيًا |
| seed configuration/FileAccess | افحص public artifacts644/directories755 و UID1654. private data/key ring700/600 وصاحبها الصحيح؛ لا root fallback |
| failure CLI محدود | stage/category و HResult/SQL codes لا تحتوي قيمًا. راجع config والهدف والأذونات من الـقناةالخاصة؛ لا تنشر الاستثناء الخام |
| 401/403 | راجع Cookie jar و HTTPS والحساب ونوعه وتأكيده وحالته الحالية والملكية |
| 400 بعد تبديل الحساب | جدّد CSRF بنفس jar والـ principal، ثم راجع شكل الطلب؛ لا تتوقع errors fields |
| 409 | اقرأ الحالة و RowVersion الحالية وراجع أهلية الفعل؛ لا force overwrite أو retry أعمى |
| البحث لم يرصد منتجًا حديثًا | تحقق أهلية النشر والفرع والصورة والتصنيف، ثم Outbox/worker و FTS؛ projection شبه لحظية |
| SMTP بلا وصول | Development فقط و loopback ومنفذ Mailpit والعامل. راجع metadata الآمنة والـ retry؛ قبول SMTP لا يثبت وصول صندوق نهائي |
| restore لا تقرأ ملفًا/visitor/حمولة | راجع نسخة الملفات والـ marker والمفاتيح والسياق والأذونات؛ لا تستبدل المفاتيح بقيم جديدة |

فحوص التوثيق المتكررة:

```bash
node backend/p09/build-collection.cjs --check
python3 backend/p09/verify-docs.py --output /tmp/p09-docs-check.json
```

بعد جاهزية HTTPS المملوكة وشهادة CA الخاصة، ينفذ الـ harness
`verify-api-docs.cjs` على OpenAPI/Scalar والأخطاء الفعلية، ثم 88 بند Postman. الفحص
الثابت لا يدعي تشغيل runtime أوصحةالروابط الخارجية. CI تحفظ counts/versions/statuses
فقط؛ raw reports و Cookies و OTP لا ترفع.

الأداء baseline اصطناعية محدودة موثقة في [S04](../planning/phase-09/PERFORMANCE_REVIEW.md)،
ومفيش SLA أوإثبات سعة إنتاج. سياسة الاحتفاظ النهائية بالبلاغات قرار مستقل Pending؛
ولا Frontend أو Google Maps أوخدمات مدفوعة أوأسرار إنتاج أوحمل على خدمة حقيقية ضمن P09.
توصية RC واعتماد المستخدم وخطة الاستضافة يتراجعوا منفصلين في S07.
