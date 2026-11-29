# عمليات المنتجات — P05

Updated: 2026-11-29
ExecutionAuthorization: D023
UserApproval: Pending
V4: Pending

تحققت S01–S03 تقنيًا، مع23 حالة منتج و69 حالة تأسيس/أخطاء/Logging بعد إصلاح حاوية الاختبار وقائمة OpenAPI. P05 قيد التنفيذ. ما يلي عقد التنفيذ الموجود، وليس إعلان تسليم P05. النشر والصور الفعلية والحذف والإدارة تأتي في خطواتها قبل تسليم المرحلة. الشرح التعليمي والتجربة الشخصية Deferred.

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

أخطاء المدخلات400، والجلسة الغائبة401، والصلاحية403، والمورد غير المملوك/الغائب404، والنسخة القديمة أوتعارض الحفظ409. أجسام الأخطاء تتبع [العقد العام](API_ERRORS.md). لا يضاف endpoint عام للمنتج قبل سياسة S04. DTO الصور يعرض معرّف الصورة وترتيبها ورئيسيتها وأبعاد العرض؛ مفاتيح التخزين ومسارات الملفات خاصة.

## المعاملة والصلاحيات

ProductDraftService تبدأ UoW الخارجية، وعقد IStoreContentAccess المملوك لـMerchants ينضم إليها. تستعمل Merchants قفل حالة Identity وقواعد تجهيز التاجر وملكية المتجر وحالته الحالية. لا Entity عابرة للوحدات. Category تتحقق تحت CatalogTreeLock. لا معاملة أخرى عبرMediatR أوEvent مؤجل لهذه التغييرات.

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

[مجموعة P05](postman/HawalekNow.P05.postman_collection.json) و[بيئة المراجعة المحلية](postman/HawalekNow.P05.Local.postman_environment.json) تشملان7 طلبات حتى S03. اضبط بيانات الدخول محليًا، وسجل دخول Merchant ثم Own store لالتقاط storeId، واختر branchId المملوك من P04 قبل طلب Listing. بعد كل نجاح تحدث المتغيرات والنسخ آليًا. تحقق JSON/JavaScript ومحاكاة CSRF/HTTPS ناجح؛ لم تنفذ تجربة Postman شخصية.

## S04 — النشر والأهلية الحالية

أضيف POST `/api/v1/merchants/products/{id}/publish` بمدخل rowVersion وCookie/CSRF. يقبل التاجر المعتمد مباشرة عند أهلية المتجر الحالية وصورة إلى5 صور مع رئيسية، وCategory فعالة مع كل الآباء ومتوافقة مع النشاط، وListing واحد على الأقل بمراجع وسعر وتوافر صحيحين. Pending يمنع نشره403، والمحتوى الناقص400، والنسخة القديمة409. لا موافقة Admin منفصلة لكل منتج.

GET `/api/v1/products/{id}` عام وno-store، ويعيد الاسم والتفاصيل والملاحظات والتصنيف وStoreId والصور metadata وListings والسعر والتوافر وآخر تحديث. يستبعد مفاتيح التخزين وRowVersion وListingId الخاصة بالتعديل. كل قراءة تعيد فحص حالة Identity والبريد واعتماد MerchantAccount وحالتي إخفاء/تعليق Store والفرع الحالي والتصنيف؛ لا يكفي Status=Published. المتجر المخفي يمكن لمالكه إصلاح المحتوى المسموح به دون جعله عامًا. الفرع المغلق وUnavailable لا يسببان الإخفاء افتراضيًا.

PUT بيانات المنتج يقبل Published مع الحفاظ على محتواه وتصنيفه الإلزامي. DELETE `/api/v1/merchants/products/{id}/listings/{branchId}` يحتاج productRowVersion وlistingRowVersion، ويرفض حذف آخر Listing من Published409. حماية آخر صورة فيDomain قائمة، وتختبر عبر HTTP مع الملفات الفعلية في S06. تعديل سعر/توافر Published المباشر يأتي في S07؛ مسار Listing في S03/S04 ما زال لتجهيز Draft.

IProductService/ProductService أصبحا اسمي عقد/خدمة المنتج بعد توسع نطاق Draft. IStoreContentAccess في Merchants تعرض أهلية عامة ومعرّفات الفروع الحالية دون Entities عابرة. Catalog تملك IProductActivityChanges: قبول تغيير النشاط يستدعيها داخل معاملة ActivityChangeService الموجودة، وتحوّل غير المتوافق من Published إلىDraft وتضيف Product.ActivityChange.Draft Audit، ثم تحفظ Store والطلب والمنتجات وAudit معًا في Save/Commit واحدة. العقد لا يحفظ أويبدأ Transaction منفردة. Pending والرفض يبقيان المنتجات والنشاط القديم كما هما.

نجح Build0/0 و62 حالة مركزة، تشمل مصفوفة سياسة النشر وHTTP وrollback بعد حفظ جميع التغييرات فعليًا، وسباق RowVersion يراجع المعاملة الخارجية، وتزامن نشر/تعديل حقيقي مع قبول النشاط. هذه اختبارات metadata للصور؛ الرحلة الفعلية بعد S05/S06. مجموعة Postman تشمل11 طلبًا حتى S04؛ تدقيق JSON/JS ومحاكاة CSRF/HTTPS فقط، والتجربة الشخصية Deferred. الصور غير المرفوعة في رحلة Postman ستمنع النشر400 حتى تجهز S06.

## S05 — معالجة صور المنتج فوق تخزين P04

تستخدم المعالجة Magick.NET15.1.0 المثبتة فيP04؛ لا حزمة أوترقية SDK جديدة. يدعم المحتوى الفعلي PNG/JPEG فقط، وتحدد magic bytes الـdecoder؛ لا يعتمد على اسم الملف أوContent-Type. APNG والإطارات المتعددة والتلف والمحتوى غير المسموح به والمدخلات فوق الحدود مرفوضة. AutoOrient يسبق Strip وإعادة ترميز PNG بعمق8 وsRGB؛ لا تحتفظ الملفات الناتجة بـEXIF/GPS والتعليقات الأصلية.

| الغرض | حد المدخل | الأبعاد الداخلة | الناتج |
| --- | --- | --- | --- |
| Logo | 2MiB | كل بعد حتى2048 | PNG كما فيP04، حتى8MiB |
| Product | 8MiB | كل بعد حتى4096 | display داخل1600×1600 وthumbnail داخل320×320، دون تكبير؛ كل PNG حتى8MiB |

هذه حدود تقنية، وعدد أصول الصور1–5 تملكه Catalog؛ كل أصل له متغيران بمفتاحين داخليين مولدين. لا يخزن الخام أوالاسم أوالمسار المرسل. قبل فك البكسلات تفحص الأبعاد بـping، ثم يتحقق القياس ثانية بعد القراءة. Native width/height يبقيان4096 وذاكرة64MiB أثناءLogo و128MiB أثناءProduct وDisk0 وThreads1، وdelegates/filters والـcoders الأخرى محظورة. زيد حدArea فقط إلى4097² لهامشcacheداخلي مثبت بفحص مستقل؛ يبقى المدخل4096 فعليًا. القفل يشمل buffering وnative processing حتى لا تخصص الطلبات المنتظرة8MiB لكل واحد، ويُحرر حتى إذا فشل تهيئة/إعادة ضبطnative.

IFileStorage.WriteProductImagesAsync يعيد StoredProductImages عبر LocalFileStorage نفسها وmanifest الملكية/البصمة/الصلاحيات نفسها. لا جذر تخزين ثانٍ أوصيغة ملف ملكية جديدة. كتابة display ثمthumbnail ليست Atomic؛ عند فشل الثانية قد تبقى الأولى كمرشح مملوك للتعويض، ولا يُحذف الملف السابق لمجرد الاصطدام. S06 تضيف ربطSQL والتعويض تحت أقفال وفحص المراجع ونوايا الحذف قبل تمكينuploadHTTP.

تشمل اختباراتS05 صورة4096مربعة فعلية، وعدم التكبير، ومدخلًا عشوائيًا بين2و8MiB يقبلهProduct ويرفضهLogo، وEXIF/GPS/اتجاهJPEG، والملفات المزيفة والتالفة وSVG/GIF/APNG والبيانات اللاحقة لـPNG والأبعاد/الحجم الزائدين، ومفاتيح path غير المسموحة، وفشل الزوج جزئيًا واستمرارقراءته عبرinstance جديدة. تبقى رحلةرفعHTTPوالـDockerومرجعSQLواستمرارالحاويات والتعويض لخطوةS06. التجربةالشخصيةوالشرحDeferred.
