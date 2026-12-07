# تشغيل وتجربة بحث P06

تنفيذ P06 مأذون بـD027؛ التسليم InReview فيDraft PR، واعتماد المستخدم وV4 Pending، وP07 Draft/NotStarted. الشرح التفصيلي والتجربة الشخصية بـScalar/Postman Deferred؛ الفحوص الآلية لا تمثلهما.

ابدأ من [إعدادAPI المحلي](README.md) و[CI](CI.md). لا تطبقMigrations على قاعدة التطبيق الأصلية دون إذن مستقل. الاختبارات تنشئ قواعد عشوائية جديدةHN_P02_Test_GUID على SQL اختبار مستقل وDatabase=master، وتتحقق منملكيتها قبلحذف قاعدةالاختبار فقط. لاreset أوprune أوحذفvolumes.

لإعادة التحقق جهّز SQL من [الصورة المثبتة](../docker/sql/Dockerfile) مع FTS وMailpit منفصلين، بأسماء ومنافذ وvolume جديدة. احتفظ بكلمة مرور عشوائية في ملف محلي مستبعد منGit، دونطباعتها. السكربت التالي لا يبدأ أو يوقف أو يرحّل أي قاعدة موجودة؛ يقرأ إعدادًا محليًا بالشكل `{ "connection": "<isolated SQL;Database=master>", "smtpPort": 6457, "httpPort": 6458 }` أو متغيراتHAWALEKNOW_TEST_* كمافيCI. منافذ المثال منجلسةP06 وليست ضمانًا لخدمات فعالة مستقبلًا.

```powershell
./backend/test-search.ps1 -SettingsFile ./tmp/p06/services.private.json
# بعد البناء، تحقق Search فقط على نفس موارد الاختبار
./backend/test-search.ps1 -SettingsFile ./tmp/p06/services.private.json -NoBuild -Filter 'FullyQualifiedName~Search'
dotnet format backend/HawalekNow.slnx --verify-no-changes --no-restore
./planning/verify-roadmap.ps1
./planning/verify-git-workflow.ps1
./planning/test-phase-gates.ps1
```

لتجربة HTTP، استخدم قاعدة مراجعة جديدة تملكها ومحددة بالاسم؛ رحّلها صراحة بأداةEF بعدمراجعةConnectionString حسبدليلREADME، ثمشغّلAPI علىHTTPS موثوق وBackground:Enabled=true. لا تشغّلAPI علىقواعدfixture التي ينهيهاالاختبار. حضّرMerchant مؤكدًا وApproved وStore/Branch مؤهلين مع geography SRID4326 ومسارمنطقةنشط عبرP04، ومنتجPublished بصورةصحيحة وListing بسعروتوافر عبرP05. لاseed تجاري جديد فيP06 ولاحسابAdmin إنتاجي افتراضي.

فيDevelopment افتح `/scalar/v1` و`/openapi/v1.json`؛ OpenAPI يصفالأنواعوالنطاقوالـCSRF والإعداد. استورد [P06 collection](postman/HawalekNow.P06.postman_collection.json) و[environment](postman/HawalekNow.P06.Local.postman_environment.json). شغّلCookie jar وتحقق الشهادة، واضبط الإحداثيات قربفرعك وAreaId الحقيقي وكلماتالمنتجات وبياناتAdmin الاختبار المحلية؛ كلماتالمرور الافتراضية فارغة. collection تجيبCSRF حديثًا قبلأيmutation ولا ترسلها للبحثGET.

| الطلب | المتوقع مع بيانات صالحة |
| --- | --- |
| `GET /api/v1/search?text=تيشرت&latitude=0&longitude=0` | Products/Stores/Categories مميزة داخل1000متر فقط؛20نتيجةلكلtab، النطاقPrecise |
| `GET /api/v1/search/products?text=cotton&latitude=0&longitude=0&sort=PriceAscending` | Listing لكلفرع بسعروتوافرومسافةمستقلة؛ غيرالمتوفر فيالنهاية |
| `GET /api/v1/search?text=cotton&areaId=<guid>&kind=Products` | المنطقةالمختارةفقط، بلاdistanceMeters أوradiusMeters |
| نفسArea مع`sort=Nearest` أو`pageSize=51` | 400ProblemDetails آمنة |
| `GET /api/v1/admin/search/settings` | Adminمؤكدونشط فقط؛ showUnavailable=true افتراضيًا وrowVersion |
| `PUT /api/v1/admin/search/settings` | HTTPS/Cookie/CSRF وJSONبـshowUnavailable وrowVersion وreason؛200 معversionجديدة،409للقديمة،401/403لغيرالمصرح |

مثالPUT: `{ "showUnavailable": false, "rowVersion": "<from GET>", "reason": "مراجعة ظهور غير المتوفر" }`. كرّرالبحث وصفحتهالثانية قبلوبعد؛الإخفاء يسبقpagination ويغيرHasMore بلاreindex. أعدtrue بالـversionالجديدة لاستعادةالوضعالافتراضي. الإعداد يخصنتائجالبحث، ولايغيّرCatalog availability أوتفاصيلالمنتجالمباشرة.

العبارات آمنة ومقيدة:1–160حرفًا،حد12كلمة و40حرفًاللكلمة. العلاماتوالتشكيل تطبع للبحث فقط،والنصالأصلي محفوظ. المرادفاتالإداريةالنشطة تطبق مباشرة؛ اسم المنتج أعلىوزنًا. لا تُرسلSQL أوصيغةCONTAINS خام. كلماتغيرمطابقة أوخارجالنطاق تعيدصفحاتفارغة دونتوسيع.

تحديثالمصادر يحفظنيةSearch.Refresh.v1 مشفرة فينفسSaveChanges. Outboxيعيدالمحاولةحتى10، ومهمةsearch-reconcile-v1 كل5دقائق وعندالبدء علىqueue=search مع5إعادات. Projectionتحدثذريًا تحتexclusive applock وFTSيلحقلاحقًا؛خلالالتأخر تفحصالأهليةالحية وتمنعDraft/Trash/Hide/الحساباتغيرالمؤهلة. قدتتأخرالإضافاتأوالنصوصالجديدة حتىالمعالجةوالـpopulation. عندالفشل راجعstate/attempts وfailurecode الآمنة فيOutbox دونطباعةprotectedpayload أوالأسرار أوإحداثياتالمستخدم؛لاendpointعام لإعادةالبناء ولاHangfireDashboardمفتوح.

لاcache لنتائجالبحث أوالإعداد أوالمرادفات وHTTP NoStore؛ لذلك لاRedis أوإبطالcache مطلوب. [الأداء](../planning/phase-06/PERFORMANCE.md) يشرحfull refresh وحدودالذاكرةوالأقفالوالبياناتالمقاسة. لاSLA إنتاجي. [Learning checkpoint](../planning/phase-06/LEARNING_CHECKPOINT.md) يحتويأمثلةRANKفعلية؛الجلسةالبشريةمنفصلة.
