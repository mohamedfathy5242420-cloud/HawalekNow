# تشغيل وتجربة بحث P06

تنفيذ P06 مأذون بـ D027 ؛ التسليم InReview في Draft PR ، واعتماد المستخدم و V4 Pending ، و P07 Draft/NotStarted. الشرح التفصيلي والتجربة الشخصية بـ Scalar/Postman Deferred ؛ الفحوص الآلية لا تمثلهما.

ابدأ من [إعداد API المحلي](README.md) و[CI](CI.md). لا تطبق Migrations على قاعدة التطبيق الأصلية دون إذن مستقل. الاختبارات تنشئ قواعد عشوائية جديدة HN_P02_Test_GUID على SQL اختبار مستقل و Database=master ، وتتحقق منملكيتها قبلحذف قاعدةالاختبار فقط. لا reset أو prune أوحذف volumes.

لإعادة التحقق جهّز SQL من [الصورة المثبتة](../docker/sql/Dockerfile) مع FTS و Mailpit منفصلين، بأسماء ومنافذ و volume جديدة. احتفظ بكلمة مرور عشوائية في ملف محلي مستبعد من Git ، دونطباعتها. السكربت التالي لا يبدأ أو يوقف أو يرحّل أي قاعدة موجودة؛ يقرأ إعدادًا محليًا بالشكل `{ "connection": "<isolated SQL;Database=master>", "smtpPort": 6457, "httpPort": 6458 }` أو متغيرات HAWALEKNOW_TEST_* كمافي CI. منافذ المثال منجلسة P06 وليست ضمانًا لخدمات فعالة مستقبلًا.

```powershell
./backend/test-search.ps1 -SettingsFile ./tmp/p06/services.private.json
# بعد البناء، تحقق Search فقط على نفس موارد الاختبار
./backend/test-search.ps1 -SettingsFile ./tmp/p06/services.private.json -NoBuild -Filter 'FullyQualifiedName~Search'
dotnet format backend/HawalekNow.slnx --verify-no-changes --no-restore
./planning/verify-roadmap.ps1
./planning/verify-git-workflow.ps1
./planning/test-phase-gates.ps1
```

لتجربة HTTP ، استخدم قاعدة مراجعة جديدة تملكها ومحددة بالاسم؛ رحّلها صراحة بأداة EF بعدمراجعة ConnectionString حسبدليل README ، ثمشغّل API على HTTPS موثوق و Background:Enabled=true. لا تشغّل API علىقواعد fixture التي ينهيهاالاختبار. حضّر Merchant مؤكدًا و Approved و Store/Branch مؤهلين مع geography SRID4326 ومسارمنطقةنشط عبر P04 ، ومنتج Published بصورةصحيحة و Listing بسعروتوافر عبر P05. لا seed تجاري جديد في P06 ولاحساب Admin إنتاجي افتراضي.

في Development افتح `/scalar/v1` و`/openapi/v1.json`؛ OpenAPI يصفالأنواعوالنطاقوالـ CSRF والإعداد. استورد [P06 collection](postman/HawalekNow.P06.postman_collection.json) و[environment](postman/HawalekNow.P06.Local.postman_environment.json). شغّل Cookie jar وتحقق الشهادة، واضبط الإحداثيات قربفرعك و AreaId الحقيقي وكلماتالمنتجات وبيانات Admin الاختبار المحلية؛ كلماتالمرور الافتراضية فارغة. collection تجيب CSRF حديثًا قبلأي mutation ولا ترسلها للبحث GET.

| الطلب | المتوقع مع بيانات صالحة |
| --- | --- |
| `GET /api/v1/search?text=تيشرت&latitude=0&longitude=0` | Products/Stores/Categories مميزة داخل 1000 متر فقط؛ 20 نتيجةلكل tab ، النطاق Precise |
| `GET /api/v1/search/products?text=cotton&latitude=0&longitude=0&sort=PriceAscending` | Listing لكلفرع بسعروتوافرومسافةمستقلة؛ غيرالمتوفر فيالنهاية |
| `GET /api/v1/search?text=cotton&areaId=<guid>&kind=Products` | المنطقةالمختارةفقط، بلا distanceMeters أو radiusMeters |
| نفس Area مع`sort=Nearest` أو`pageSize=51` | 400ProblemDetails آمنة |
| `GET /api/v1/admin/search/settings` | Admin مؤكدونشط فقط؛ showUnavailable=true افتراضيًا و rowVersion |
| `PUT /api/v1/admin/search/settings` | HTTPS/Cookie/CSRF و JSON بـ showUnavailable و rowVersion و reason ؛ 200 مع version جديدة، 409 للقديمة، 401/403 لغيرالمصرح |

مثال PUT: `{ "showUnavailable": false, "rowVersion": "<from GET>", "reason": "مراجعة ظهور غير المتوفر" }`. كرّرالبحث وصفحتهالثانية قبلوبعد؛الإخفاء يسبق pagination ويغير HasMore بلا reindex. أعد true بالـ version الجديدة لاستعادةالوضعالافتراضي. الإعداد يخصنتائجالبحث، ولايغيّر Catalog availability أوتفاصيلالمنتجالمباشرة.

العبارات آمنة ومقيدة:1–160 حرفًا،حد 12 كلمة و 40 حرفًاللكلمة. العلاماتوالتشكيل تطبع للبحث فقط،والنصالأصلي محفوظ. المرادفاتالإداريةالنشطة تطبق مباشرة؛ اسم المنتج أعلىوزنًا. لا تُرسل SQL أوصيغة CONTAINS خام. كلماتغيرمطابقة أوخارجالنطاق تعيدصفحاتفارغة دونتوسيع.

تحديثالمصادر يحفظنية Search.Refresh.v1 مشفرة فينفس SaveChanges. Outbox يعيدالمحاولةحتى 10 ، ومهمة search-reconcile-v1 كل 5 دقائق وعندالبدء على queue=search مع 5 إعادات. Projection تحدثذريًا تحت exclusive applock و FTS يلحقلاحقًا؛خلالالتأخر تفحصالأهليةالحية وتمنع Draft/Trash/Hide/الحساباتغيرالمؤهلة. قدتتأخرالإضافاتأوالنصوصالجديدة حتىالمعالجةوالـ population. عندالفشل راجع state/attempts و failurecode الآمنة في Outbox دونطباعة protectedpayload أوالأسرار أوإحداثياتالمستخدم؛لا endpoint عام لإعادةالبناء ولا HangfireDashboard مفتوح.

لا cache لنتائجالبحث أوالإعداد أوالمرادفات و HTTP NoStore ؛ لذلك لا Redis أوإبطال cache مطلوب. [الأداء](../planning/phase-06/PERFORMANCE.md) يشرح full refresh وحدودالذاكرةوالأقفالوالبياناتالمقاسة. لا SLA إنتاجي. [Learning checkpoint](../planning/phase-06/LEARNING_CHECKPOINT.md) يحتويأمثلة RANK فعلية؛الجلسةالبشريةمنفصلة.
