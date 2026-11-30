# عمليات المنتجات — P05

Updated: 2026-11-30
ExecutionAuthorization: D023
UserApproval: Pending
V4: Pending

تحققت S01–S05 تقنيًا؛ S06 تحققت تقنيًا وP05 قيد التنفيذ وS07 تحققت تقنيًا. النشر ومسارات الصور الفعلية موجودة، وبقية دورة الحذف والإدارة تأتي في S08/S09. لا يمثل هذا إعلان تسليم المرحلة. الشرح التعليمي والتجربة الشخصية Deferred.

تملك Catalog المنتج وصوره وListing ودورة حياته. النصوص Name وDetails وNotes قيم مفردة Unicode يختار التاجر لغتها؛ لا نسخ عربية/إنجليزية منفصلة لنص التاجر. الاسم200 والتفاصيل4000 مطلوبان بعد trim، والملاحظات2000 اختيارية؛ التفاصيل لا تحتاج حدًا أدنى زائدًا عن نص غير فارغ. تفاصيل متعددة الأسطر مقبولة.

## مسارات Draft في S03

البادئة `/api/v1`. تتطلب المسارات Cookie حقيقية وVerifiedMerchantSetup؛ تحقق البريد مطلوب، ويستطيع Pending وChangesRequested وApproved تجهيز Draft وفق P04. تنفذ حالة الاستخدام تحقق الملكية والحالة الحية أيضًا. Store المعلق يمنع التعديل. كل استجابة خاصة `no-store`.

| الطريقة والمسار | المدخل | النتيجة |
| --- | --- | --- |
| POST `/merchants/stores/{storeId}/products` | name،details،notes?،categoryId? | ProductDto جديد بحالة Draft |
| GET `/merchants/products/{id}` | المعرّف | المنتج المملوك وmetadata الصور وListings ونسخها |
| PUT `/merchants/products/{id}` | rowVersion،name،details،notes?،categoryId? | تعديل Draft وإرجاع النسخة الجديدة |
| PUT `/merchants/products/{id}/listings/{branchId}` | productRowVersion،price،availability،listingRowVersion? | إنشاء Listing أوتعديل Draft القائمة |

السعر مطلوب صراحة، غير سالب وبمنزلتين عشريتين كحد أقصى ضمن decimal(18,2)؛ المفقود/null يختلف عن0. التوافر اسم من Available أوLimited أوUnavailable، دون كمية مخزون. الإضافة تحذف listingRowVersion من الطلب؛ تعديل Listing قائمة يتطلب نسختها ونسخة المنتج الحاليّتين. يعود DTO بنسختين جديدتين عند نجاح التعديل، حتى إذا كان الوقت المحقون ثابتًا. لا تقرّب خدمة الإدخال سعرًا بثلاث منازل صامتًا.

Category اختيارية في Draft؛ إن قدمت يجب أن تكون فعالة وتابعة لنشاط المتجر وكل آبائها فعالين. لا يستطيع المستخدم تغيير StoreId أوActorId أوStatus عبر حقول JSON إضافية؛ المسار وCookie وحالة الاستخدام هي مصدر الهوية والملكية، والإنشاء يبدأ Draft.

أخطاء المدخلات400، والجلسة الغائبة401، والصلاحية403، والمورد غير المملوك/الغائب404، والنسخة القديمة أوتعارض الحفظ409. أجسام الأخطاء تتبع [العقد العام](API_ERRORS.md). النشر والقراءة العامة محكومان بسياسة S04 أدناه. DTO الصور يعرض معرّف الصورة وترتيبها ورئيسيتها وأبعاد العرض؛ مفاتيح التخزين ومسارات الملفات خاصة.

## المعاملة والصلاحيات

ProductService تبدأ UoW الخارجية، وعقد IStoreContentAccess المملوك لـMerchants ينضم إليها. تستعمل Merchants قفل حالة Identity وقواعد تجهيز التاجر وملكية المتجر وحالته الحالية. لا Entity عابرة للوحدات. Category تتحقق تحت CatalogTreeLock. لا معاملة أخرى عبرMediatR أوEvent مؤجل لهذه التغييرات.

تحفظ البيانات وAuditEntry في SaveChanges ومعاملة واحدة؛ DTO يبنى قبل Commit لتجنب إضافة قراءة SQL قد تفشل بعد نجاح الحفظ النهائي. عمليات Audit الحالية Product.CreateDraft وProduct.EditDraft وProduct.Listing.CreateDraft وProduct.Listing.EditDraft، بهدف Product ومعرّفه والفاعل والوقت دون نسخ نصوص المنتج. تعاد الأخطاء والتعارضات دون حفظ سجل نجاح مستقل عن البيانات.

SQL يفرض Unique(ProductId,BranchId) وFK(ProductId,StoreId) وFK(BranchId,StoreId). هذه حماية فعلية عند تجاوز التطبيق أيضًا. Branch المرتبطة محمية من الحذف وإعادة الإسناد؛ حذف Store يتسلسل إلى المنتجات وListings والفروع كما أثبتت S02. الصور الفعلية ونوايا حذفها تكتمل في S05/S06/S08 قبل تسليم P05.

## التشغيل والتحقق

استخدم [إعداد Identity وCookie وCSRF](IDENTITY_OPERATIONS.md) و[تشغيل Merchants والفروع](MERCHANT_OPERATIONS.md). لا تطبق Migration على قاعدة التطبيق لتشغيل الاختبارات؛ المشغل ينشئ قواعد fixture مملوكة عشوائية.

```powershell
dotnet restore backend/HawalekNow.slnx --locked-mode
dotnet build backend/HawalekNow.slnx -c Release --no-restore --disable-build-servers -m:1
./backend/test-p02.ps1 -NoBuild -Filter 'FullyQualifiedName~ProductDraft|FullyQualifiedName~ProductRequestTests|FullyQualifiedName~All_real_production_sources_follow_ownership_namespaces_layers_and_module_rules' -Diagnostics
node backend/postman/verify-p05.cjs
```

فحوص S03 ناجحة: Build0/0 وFormat verification و23 حالة مركزة. النتائج الفعلية والأخطاء وإعادتها تسجل في [أدلة المرحلة](../planning/phase-05/verification.json) و[الخطوة](../planning/phase-05/steps/S03.md). Postman ورحلات النشر والصور النهائية تضاف بعد اكتمال خطواتها؛ لا تعتبر التجربة الشخصية أوالشرح Passed.

[مجموعة P05](postman/HawalekNow.P05.postman_collection.json) و[بيئة المراجعة المحلية](postman/HawalekNow.P05.Local.postman_environment.json) تضمنتا7 طلبات أصلية في S03؛ النسخة الحالية16 طلبًا حتى S06. اضبط بيانات الدخول محليًا، وسجل دخول Merchant ثم Own store لالتقاط storeId، واختر branchId المملوك من P04 قبل طلب Listing. بعد كل نجاح تحدث المتغيرات والنسخ آليًا. تحقق JSON/JavaScript ومحاكاة CSRF/HTTPS ناجح؛ لم تنفذ تجربة Postman شخصية.

## S04 — النشر والأهلية الحالية

أضيف POST `/api/v1/merchants/products/{id}/publish` بمدخل rowVersion وCookie/CSRF. يقبل التاجر المعتمد مباشرة عند أهلية المتجر الحالية وصورة إلى5 صور مع رئيسية، وCategory فعالة مع كل الآباء ومتوافقة مع النشاط، وListing واحد على الأقل بمراجع وسعر وتوافر صحيحين. Pending يمنع نشره403، والمحتوى الناقص400، والنسخة القديمة409. لا موافقة Admin منفصلة لكل منتج.

GET `/api/v1/products/{id}` عام وno-store، ويعيد الاسم والتفاصيل والملاحظات والتصنيف وStoreId والصور metadata وListings والسعر والتوافر وآخر تحديث. يستبعد مفاتيح التخزين وRowVersion وListingId الخاصة بالتعديل. كل قراءة تعيد فحص حالة Identity والبريد واعتماد MerchantAccount وحالتي إخفاء/تعليق Store والفرع الحالي والتصنيف؛ لا يكفي Status=Published. المتجر المخفي يمكن لمالكه إصلاح المحتوى المسموح به دون جعله عامًا. الفرع المغلق وUnavailable لا يسببان الإخفاء افتراضيًا.

PUT بيانات المنتج يقبل Published مع الحفاظ على محتواه وتصنيفه الإلزامي. DELETE `/api/v1/merchants/products/{id}/listings/{branchId}` يحتاج productRowVersion وlistingRowVersion، ويرفض حذف آخر Listing من Published409. حماية آخر صورة فيDomain قائمة، وتختبر عبر HTTP مع الملفات الفعلية في S06. S07 توسّع مسار Listing نفسه إلى تحديث Published مباشرة؛ قيد Draft المذكور في سجل S03/S04 تاريخي. يبقى التحقق الحي والنسختان إلزاميين، ولا يغير تحديث السعر حالة النشر.

IProductService/ProductService أصبحا اسمي عقد/خدمة المنتج بعد توسع نطاق Draft. IStoreContentAccess في Merchants تعرض أهلية عامة ومعرّفات الفروع الحالية دون Entities عابرة. Catalog تملك IProductActivityChanges: قبول تغيير النشاط يستدعيها داخل معاملة ActivityChangeService الموجودة، وتحوّل غير المتوافق من Published إلىDraft وتضيف Product.ActivityChange.Draft Audit، ثم تحفظ Store والطلب والمنتجات وAudit معًا في Save/Commit واحدة. العقد لا يحفظ أويبدأ Transaction منفردة. Pending والرفض يبقيان المنتجات والنشاط القديم كما هما.

نجح Build0/0 و62 حالة مركزة، تشمل مصفوفة سياسة النشر وHTTP وrollback بعد حفظ جميع التغييرات فعليًا، وسباق RowVersion يراجع المعاملة الخارجية، وتزامن نشر/تعديل حقيقي مع قبول النشاط. هذه اختبارات metadata للصور؛ الرحلة الفعلية بعد S05/S06. أضيفت4 طلبات في S04؛ النسخة الحالية16 طلبًا حتى S06؛ تدقيق JSON/JS ومحاكاة CSRF/HTTPS فقط، والتجربة الشخصية Deferred. ارفع صورة فعلية عبر S06 قبل النشر؛ المنتج بلا صور يعيد400.

## S05 — معالجة صور المنتج فوق تخزين P04

تستخدم المعالجة Magick.NET15.1.0 المثبتة فيP04؛ لا حزمة أوترقية SDK جديدة. يدعم المحتوى الفعلي PNG/JPEG فقط، وتحدد magic bytes الـdecoder؛ لا يعتمد على اسم الملف أوContent-Type. APNG والإطارات المتعددة والتلف والمحتوى غير المسموح به والمدخلات فوق الحدود مرفوضة. AutoOrient يسبق Strip وإعادة ترميز PNG بعمق8 وsRGB؛ لا تحتفظ الملفات الناتجة بـEXIF/GPS والتعليقات الأصلية.

| الغرض | حد المدخل | الأبعاد الداخلة | الناتج |
| --- | --- | --- | --- |
| Logo | 2MiB | كل بعد حتى2048 | PNG كما فيP04، حتى8MiB |
| Product | 8MiB | كل بعد حتى4096 | display داخل1600×1600 وthumbnail داخل320×320، دون تكبير؛ كل PNG حتى8MiB |

هذه حدود تقنية، وعدد أصول الصور1–5 تملكه Catalog؛ كل أصل له متغيران بمفتاحين داخليين مولدين. لا يخزن الخام أوالاسم أوالمسار المرسل. قبل فك البكسلات تفحص الأبعاد بـping، ثم يتحقق القياس ثانية بعد القراءة. Native width/height يبقيان4096 وذاكرة64MiB أثناءLogo و128MiB أثناءProduct وDisk0 وThreads1، وdelegates/filters والـcoders الأخرى محظورة. زيد حدArea فقط إلى4097² لهامشcacheداخلي مثبت بفحص مستقل؛ يبقى المدخل4096 فعليًا. القفل يشمل buffering وnative processing حتى لا تخصص الطلبات المنتظرة8MiB لكل واحد، ويُحرر حتى إذا فشل تهيئة/إعادة ضبطnative.

IFileStorage.WriteProductImagesAsync يعيد StoredProductImages عبر LocalFileStorage نفسها وmanifest الملكية/البصمة/الصلاحيات نفسها. لا جذر تخزين ثانٍ أوصيغة ملف ملكية جديدة. كتابة display ثمthumbnail ليست Atomic؛ عند فشل الثانية قد تبقى الأولى كمرشح مملوك للتعويض، ولا يُحذف الملف السابق لمجرد الاصطدام. S06 تضيف ربطSQL والتعويض تحت أقفال وفحص المراجع ونوايا الحذف قبل تمكينuploadHTTP.

تشمل اختباراتS05 صورة4096مربعة فعلية، وعدم التكبير، ومدخلًا عشوائيًا بين2و8MiB يقبلهProduct ويرفضهLogo، وEXIF/GPS/اتجاهJPEG، والملفات المزيفة والتالفة وSVG/GIF/APNG والبيانات اللاحقة لـPNG والأبعاد/الحجم الزائدين، ومفاتيح path غير المسموحة، وفشل الزوج جزئيًا واستمرارقراءته عبرinstance جديدة. تبقى رحلةرفعHTTPوالـDockerومرجعSQLواستمرارالحاويات والتعويض لخطوةS06. التجربةالشخصيةوالشرحDeferred.

## S06 — ربط الملفات ببيانات SQL

| الطريقة والمسار بعد `/api/v1` | المدخل أو النتيجة |
| --- | --- |
| POST `/merchants/products/{id}/images` | multipart: rowVersion وfile؛ يعيد ProductDto ونسخة جديدة |
| PUT `/merchants/products/{id}/images/{imageId}/primary` | JSON rowVersion؛ يختار الرئيسية |
| DELETE `/merchants/products/{id}/images/{imageId}` | JSON rowVersion؛ يرفض آخر صورة في Published409 |
| GET `/merchants/products/{id}/images/{imageId}/{variant}` | قراءة خاصة للمالك؛ variant إما display أوthumbnail |
| GET `/products/{id}/images/{imageId}/{variant}` | قراءة عامة تعيد فحص أهلية المنتج والمتجر والحساب والتصنيف |

لا يقبل مسار الملفات اسمًا أو مفتاحًا من المستخدم. اسم multipart وContent-Type غير موثوقين؛ المحتوى وحده يحدد PNG/JPEG الصالح. حد الملف8MiB مع8192 بايت إضافية لغلاف الطلب. المسارات الخاصة تحتاج Cookie وسياسة VerifiedMerchantSetup، والتغييرات CSRF وحد معدل Mutations. Pending يستطيع الرفع والقراءة الخاصة؛ لا نشر أو قراءة عامة قبل Approved. الاستجابات PNG ثابتة وno-store وnosniff؛ مفاتيح التخزين غير موجودة في DTO أوURL. تعاد أهلية الصورة بعد قراءة الملف أيضًا لحماية التغيير المتزامن في الإخفاء.

ProductImageService تشترك مع ProductService في فحص الملكية وDTO، وتستعمل UoW الحالية. تولّد مفتاحين، وتقفلهما بترتيب ثابت، وتكتب المتغيرين، ثم تحفظ metadata وLastUpdatedAt وAudit في معاملة SQL واحدة. اللمس يفرض UPDATE حتى عند ساعة ثابتة. SQL والملفات ليستا Atomic؛ الفشل يعوّض المفتاحين بعد التخلص من المعاملة فقط. Commit المبهم لا يبرر حذف ملف: قفل المفتاح وإعادة قراءة كل المراجع الملتزمة يقرران الحذف، وأي فشل في القرار يحتفظ بالملف للمصالحة.

IStoredImageReferences عقد Shared؛ Merchants تفحص LogoKey، وCatalog تفحص DisplayKey وThumbnailKey لكل الصور، بما فيها Draft والمحتوى غير العام. لا Entities عابرة بين الوحدات. StoredImageCleanup هي نواة الفحص المشتركة؛ LogoCleanup والرسالة Merchants.DeleteLogo.v1 والوظيفة الدورية merchant-logo-reconciliation-v1 محفوظة للتوافق. الرسالة الجديدة Storage.DeleteImage.v1 تشفّر المفتاح وتنفذ الفحص نفسه بعد Commit؛ لا orphan job ثانية. مستهلكا الحذف يحلان التخزين عند معالجة نوع رسالتهما فقط حتى لا يعطّل غياب volume رسائل OTP.

إزالة الصورة تحفظ نيّتي حذف وAudit مع إزالة metadata؛ الملفات تبقى إلى تنفيذ Outbox. اختيار الرئيسية يخفض القديمة في SQL قبل ترقية الجديدة داخل المعاملة نفسها، وإزالة الرئيسية تزيل صفها قبل الترقية، لحفظ filtered unique index دون افتراض ترتيب EF. rollback يعيد كليهما والسجل والنوايا.

LocalFileStorage تنشر الملفات بإنشاء حصري CreateNew وflush؛ لا استبدال بمسار أو نقل متسابق. تفحص أي مسار قائم، بما فيه مجلد. لا تنشر SQL المفتاح قبل اكتمال الملف وmanifest. الكتابة المنقطعة أو البقايا مجهولة الملكية تبقى دون حذف تخميني. فشل CI46248713902 ونتائج إصلاحه موثقة في S05؛ نتائج S06:69 حالة محلية ناجحة وBuild0/0 وFormat، وDocker على072c81d نجح في استبعاد الملفات وبدء التطبيق واستمرار الصور الثلاث وUID denial مع حفظ volume. CI هذا الرأس تتابع مستقلة.
## S07 — السعر والتوافر وآخر تحديث

PUT `/api/v1/merchants/products/{id}/listings/{branchId}` يقبل Draft وPublished عبر Commands/Validation والخدمة نفسيهما. السعر والتوافر مستقلان لكل فرع، والنشر القائم يبقى Published دون موافقة جديدة. التحقق من الملكية والحساب والمتجر الحاليين داخل UoW؛ المتجر المعلق يمنع التعديل، ويمكن إصلاح محتوى متجر مخفي دون إظهاره للعامة. لا يتغير عقد نسختي Product وListing أو حالات400/403/404/409.

LastUpdatedAt على المنتج والـListing المعدلة يأتي من TimeProvider، مع UTC وUPDATE إجباري حتى إذا أعاد الوقت نفسه، كي تتغير RowVersion دون زمن مصطنع. لا تغيير للفرع الآخر. Audit جديدة Product.Listing.Create أوProduct.Listing.Edit للمحتوى المنشور؛ أسماء CreateDraft/EditDraft محفوظة لتجهيز Draft. البيانات والتوقيت وAudit في Save/Commit واحدة؛ لا Outbox أوإشعار أوبحث جديد.

لا صلاحية عمرية للسعر أوالتوافر؛ البيانات القديمة وUnavailable تظلان عامتين افتراضيًا إذا استوفتا أهلية العرض الحالية. تنظيف الصور يفحص المراجع ولا يحذف ملفًا لأنه قديم فحسب. تحقق S07 ناجح:52 حالة (1 Architecture و33 Integration و18 Unit) وBuild0/0 وFormat verification من أول تشغيل. Postman18 طلبًا مع تحديث Published وقراءة LastUpdatedAt، وتبقى التجربة الشخصية والشرح Deferred.
## S08 — Trash والاسترجاع والحذف النهائي

DELETE `/api/v1/merchants/products/{id}` وPOST `/api/v1/merchants/products/{id}/restore` يستقبلان `rowVersion` الحالية، مع Cookie وCSRF والتحقق الحي من الملكية وحالة الحساب والمتجر. GET `/api/v1/merchants/stores/{storeId}/products/trash?page=1&pageSize=20` يعيد صفحة محدودة حتى50 منتجًا، مع الصور والمعرّفات والإصدارات وDeletedAt/PurgeAt فقط. لا يعرض generation أوHangfire jobId أومفاتيح الملفات. تعديل منتج Trash مرفوض حتى استرجاعه؛ القراءة الخاصة للصور تبقى مسموحة لصاحبه المؤهل، والقراءة العامة للمنتج وللصورتين تعيد404.

كل حذف يحدد موعدًا ثابتًا بعد30 يومًا وجيل حذف جديدًا. الاسترجاع مسموح قبل الموعد فقط؛ عند الموعد يعيد409 (أو404 إذا سبق الحذف النهائي). تعاد Published إذا بقي المحتوى صالحًا، وإلا Draft، دون تجاوز إخفاء المتجر أوأهلية الحساب والتصنيف. صور Trash تبقى مراجع حية يحميها التنظيف. عند إنشاء Job قد تتغير RowVersion التشغيلية دون LastUpdatedAt جديد؛ اقرأ Trash أوالمنتج الخاص مجددًا قبل الاسترجاع. استرجاع حساب Identity المحذوف يبقى عبر OTP القائمة، ولا يعيد تلقائيًا منتجًا وضعه صاحبه في Trash.

معاملة Catalog تحفظ حالة الحذف وAudit `Product.Delete` ونية `Catalog.ScheduleProductPurge.v1` المشفرة معًا. مستهلك Outbox ينشئ Job على Hangfire SQL الحالية، ثم يسجل معرفها داخل معاملة التطبيق. نتيجتا Commit منفصلتان؛ فقد إقرار Hangfire قد يكرر Job، لذلك تتحقق `ProductPurgeJob` تحت قفل حالة مالك المتجر من الجيل الحالي والموعد بعد الانتظار. الاسترجاع أوإعادة الحذف يجعلان Job القديمة بلا أثر. Queue هي `storage` الحالية وAutomaticRetry10؛ لا recurring orphan job جديدة.

الحذف النهائي يحفظ إزالة Product وعلاقاته وAudit `Product.Purge` ونوايا `Storage.DeleteImage.v1` معًا، دون حذف ملفات قبل Commit. مستهلك الملفات يفحص مراجع Catalog وLogo الحالية تحت قفل الملف؛ المرجع الحي يمنع الحذف حتى لو كانت النية قديمة أوتكررت. المصالحة الحالية تعالج البقايا بأمان.

عند حذف حساب التاجر نهائيًا، تستدعي Merchants عقد Catalog `IProductAccountFiles` قبل cascade داخل معاملة Identity الخارجية نفسها: تجمع صور Draft وPublished وTrash، وتضيف نواياها وAudit `Product.AccountPurge` دون Save/Commit داخلي. فشل الحفظ يراجع حذف Identity والمتاجر والمنتجات والنوايا وAudit معًا. Audit وحجز معرّفات الحساب يبقيان وفق سياسة Identity؛ المنتجات الأخرى وصورها لا تتأثر. عقد Merchants التشغيلي `IStoreContentMaintenance` يقفل المالك حتى إن كان حسابه محذوفًا، ولا يمنحه صلاحية تعديل أوظهور.

Migration `20261130102106_P05ProductTrash` تضيف حقول دورة الحذف وقيد SQL متكاملًا وفهرس PurgeAt؛ اختبارات up/down على قواعد fixture فقط. لا تطبيق Migration على قاعدة التطبيق. مجموعة Postman الحالية21 طلبًا مع تحديث النسخة من Trash قبل restore؛ التحقق بنيوي ومحاكاة فقط، والتجربة الشخصية والشرح Deferred.
