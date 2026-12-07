# تقرير تنفيذ P06

Status: InProgress
UserApproval: Pending
ReviewStatus: Pending
V4: Pending
Authorization: D027
P07Status: NotStarted
P07Handoff: Draft

البحثالعام متاحللزائر على `/api/v1/search` بتبويباتProducts/Stores/Categories وعلى `/api/v1/search/products` لصفحةالمنتجات. النصالعربي والإنجليزي والمرادفاتالإدارية يدخلونصيغةFTSمقيدة وparameters؛ الاسمأعلىوزنًا. المنتج فيفرعين يرجعListingين بسعروتوافرومسافةمختلفة. radiusثابت1000متر شامل، وAreaيدوية دونمسافةأوNearest. غيرالمتوفرآخرالنتائج عندالسماحبه،والتحديثالقديم وإغلاقالفرعلايخفيانمحتوىمؤهلًا.

## الملفات والحزم والترحيلات

[فهرس الملفات](FILE_INDEX.md) يربطالكودوالعقودوالـFixturesوالأدلة. لا حزمNuGet جديدة أوتحديثSDK أوWord أوSeed أوتراخيصها. تستخدم SQL FTS بنفسصورةSQLالمثبتة سابقًا؛ CIأصبح يبنيها بدلصورةبدونFTS. لااعتمادRedis أوElasticsearch.

ثلاثMigrations فقط:

1. `20261207155059_P06SearchProjection`: جدولsearch.Documents ومفتاحنوع/مصدر فريد.
2. `20261207160026_P06FullText`: CatalogوفهرسNameText/SearchText باللغةNeutral0 وaccent-sensitive وSTOPLISTOFF؛ DDLخارجusertransaction بguardsقابلةلإعادةالتنفيذ.
3. `20261207174414_P06UnavailableSearchSetting`: singletonsearch.Settings وdefaulttrue وrowversion وcheckconstraint.

اختبرتUp/Down/Up علىقواعداختبارعشوائية فقط. لمترحل قاعدةالتطبيقالأصلية. تجربةcovering index استبعدت قبلالتسليم؛لاMigration لها.

## الصلاحيات والمعاملات والتحديث

PublicGET بلاجلسة،معquota120/min لكلpeer وسياسةloggingالحالية دونrequestbody أوإحداثيات أوأسرار. DTOلايعرضمفاتيحتخزينأوحقولإدارةأوscore. SettingsGET/PUT AdminOnly مؤكدونشط، HTTPS/Cookie/CSRF وmutationquota مشتركة؛rowVersion وreason إلزاميان. التعديلوالـAudit بمعاملةواحدة وإعادةفحصصلاحيةالفاعل؛409عندتعارضالإصدار وrollbackكاملعندفشلالحفظ.

Search.Refresh.v1 نيةOutboxمشفرة فيSaveChangesالمصدر نفسه. Handlerمستقلة تعيدالإسقاطidempotent؛Outboxحتى10محاولات،ومصالحةكل5دقائق وعندالبدءعلىqueue=search مع5إعاداتHangfire. لاDomainEventsعامّة قبلP08 ولاexactly-once. القراءةRepeatableRead وتشاركقفلsearch-projection-v1 معالمقابلexclusiveللكاتب؛الـscopeيلتقطمرةثمOPENJSONparameter،لاcacheدائمة. SettingsتصفّيقبلpaginationولاreindexأوتغييرCatalogمطلوب.

## طريقة التجربة والنتائج

[دليل التشغيل](../../backend/SEARCH_OPERATIONS.md) و[PostmanP06](../../backend/postman/HawalekNow.P06.postman_collection.json) و[environmentفارغةالأسرار](../../backend/postman/HawalekNow.P06.Local.postman_environment.json)، وScalar/OpenAPIفيDevelopment. تجهيزالمنتجاتوالفروععبرP04/P05 علىقاعدةمراجعةجديدة، ثمArabic/English وAreaوالحدودوإعدادالأدمن. الفحوصالآليةوالـmockلايعوضانالتجربةالشخصية.

[PERFORMANCE](PERFORMANCE.md): broadListingreads106165→90، precise p50/p95=142.51/189.87ms وArea107.25/233.32ms. selective medianزاد88.27→117.61ms؛لاادعاءتحسنشاملأوSLA. حدودfullrefresh والذاكرةوالأقفالوالـoffset موثقة. [سجل الفحوص](verification.json) يحملالنتائجالفعليةالجديدة والـCIعنداكتماله.

## Git والمراجعة

Branch: codex/p06-implement-local-product-search
BaseMain: 86fba9366d14586dac956b280168929559603d30

فرعP05وإيصالهمحفوظان عند6de8c6e0511d5dda15c013daa3888b93a09f83e9؛لاremergeأوrewrite. مستندTARGET_SCHEDULEغيرمعدلوغيرstaged،والـvolumes محفوظة. رابطDraft PR ورأسالمصدرالمتحقق وروابطCI تضافبعدالتحققمنGitHub؛لاPassedلماإتعملش.

الحالةالمطلوبة P06 InReview فيDraft PR،UserApproval/V4 Pending،وتسليمP07Draft وNotStarted. الشرحوالتجربةالشخصيةDeferred؛لاموافقةمفترضة أوReady أوMerge.

إصلاح التحقق الشامل: تجهيزات Pipeline/ApiError تسجل منفذي Search كـthrow-on-use test doubles داخل Fixtures، دون تغيير assertions. تعديلات السعر والتوافر والحداثة وحدها تقرأ حية ولا تنتج Search rebuild intent؛ تغيير النصوص/أهلية المنتج وإضافة/حذفListing ما زال يلتقط ذرّيًا. سجل الفشل وإعادة التحقق فيverification.json.
