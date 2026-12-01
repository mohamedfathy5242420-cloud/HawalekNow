# تشغيل منتجات Catalog وصورها

Updated: 2026-12-01

عقود P05 التشغيلية؛ حالة التحقق في [الأدلة](../planning/phase-05/verification.json) و[التصميم](../planning/phase-05/DESIGN.md). UserApproval/V4 Pending، والتجربة الشخصية والشرح التعليمي Deferred. الرحلات على بيانات اختبار مملوكة فقط؛ لا تطبيق Migrations على قاعدة التطبيق.

## القواعد والظهور

Catalog تملك Product وصوره ودورة حياته؛ لا وحدة Products منفصلة. الاسم حتى200 والتفاصيل حتى4000 إلزاميان بعدtrim؛ لا حد أدنى للتفاصيل غير عدم الفراغ. Notes حتى2000 اختيارية. كل قيمة حقل Unicode واحد بلغة التاجر. Category اختيارية فيDraft، وإن قدمت تكون فعالة مع آبائها ومتوافقة مع نشاط Store. لا تقبل بيانات التعديل ActorId أوStoreId بديلًا أوStatus أوIsHidden.

Published يحتاج Category فعالة ومتوافقة، و1–5 صور مع رئيسية واحدة، وListing واحدًا على الأقل بسعر وتوافر وفرع صحيح. لكل فرع سعرdecimal(18,2) غير سالب دون تقريب مدخلات أعلى من منزلتين، وتوافر Available/Limited/Unavailable. SQL يفرض Unique(ProductId,BranchId) وFK مركبة معStoreId تمنع العبور بين المتاجر. إزالة آخر صورة أوListing منPublished تعيد409. Pending وChangesRequested يجهزانDraft، والمعتمد المؤهل ينشر مباشرة دون مراجعة منتج منفصلة.

القراءة العامة للمنتج وللصور المباشرة تعيد فحص Identity النشطة والمؤكدة، واعتماد MerchantAccount، وإخفاء وتعليق Store، والفرع والتصنيف وآبائه، وPublished وTrash وإخفاء المنتج الإداري. Unavailable والفرع المغلق وآخر تحديث قديم لا يخفون المنتج تلقائيًا. لا بحث أوإشعاراتP06. تعديل التاجر لا يزيل إخفاء Admin؛ نشره لمنتج مخفي إداريًا يعيد403. نشر Admin يزيل إخفاء المنتج فقط بعد تحقق المحتوى والأهلية، ولا يغير قيود Store أوالحساب.

## HTTP والنسخ

كل المسارات تبدأ `/api/v1`. HTTPS وCookie وCSRF كما في [Identity](IDENTITY_OPERATIONS.md). الفاعل منCookie والصلاحية تعاد قراءتها داخل الحالة؛ لا تكفيController policy. GET وPNG تحملno-store، والصورnosniff. [الأخطاء](API_ERRORS.md):400 مدخلات،401 جلسة،403 صلاحية،404 غياب/عدم ملكية،409 نسخة/تعارض،503 تخزين. الصورة الخاصة غير المصرح بها قد تعيد404 لحجب وجودها.

RowVersion هيBase64 canonical لثمانية بايتاتSQL. أرسل أحدث نسخة؛ تحديث أوحذفListing يحتاج نسختيProduct وListing، والإضافة تحذفlistingRowVersion من المدخل. عند ثباتTimeProvider يفرضUPDATE لتغييرRowVersion دون اختلاق زيادة فيLastUpdatedAt. paging: page1–100000 وpageSize1–50.

| Method | المسار | المدخل/النتيجة |
| --- | --- | --- |
| POST | `/merchants/stores/{storeId}/products` | name/details/notes/categoryId؛ يبدأDraft |
| GET / PUT | `/merchants/products/{id}` | قراءة خاصة؛ تعديلrowVersion والنصوص والتصنيف |
| PUT | `/merchants/products/{id}/listings/{branchId}` | productRowVersion، price، availability، listingRowVersion عند التحديث |
| DELETE | `/merchants/products/{id}/listings/{branchId}` | نسختاProduct وListing |
| POST | `/merchants/products/{id}/publish` | rowVersion |
| POST | `/merchants/products/{id}/images` | multipart: rowVersion وfile |
| DELETE | `/merchants/products/{id}/images/{imageId}` | rowVersion |
| PUT | `/merchants/products/{id}/images/{imageId}/primary` | rowVersion |
| GET | `/merchants/products/{id}/images/{imageId}/{variant}` | display/thumbnail؛ يشملTrash الخاص |
| DELETE | `/merchants/products/{id}` | rowVersion؛ Trash |
| POST | `/merchants/products/{id}/restore` | rowVersion؛ قبل الموعد |
| GET | `/merchants/stores/{storeId}/products/trash` | page/pageSize؛ النسخة والموعد |
| GET | `/products/{id}` | بيانات عامة وListings وأوقات؛ دون نسخ أوListingId أومفاتيح ملفات |
| GET | `/products/{id}/images/{imageId}/{variant}` | PNG بعد فحص الأهلية قبلI/O وبعده |

## Admin

Admin نشط ومؤكد فقط، وسبب غير فارغ حتى1000 حرف دونNUL لكل تعديل. عقد Merchants يقفل Admin ومالك Store داخل المعاملة ويعيد حقائق بدائية، دونEntities عابرة أوانتحال هوية التاجر. مثلP04، حساب مالك غير نشط أوغير مؤكد يمنع التعديل409؛ القراءة الخاصة للمراجعة متاحة، والنشر العام يظل ممنوعًا. يمكن تجهيزDraft نيابة عنPending وإصلاح محتوى Store مخفية أومعلقة دون فتح ظهورها.

| Method | المسار | المدخل/النتيجة |
| --- | --- | --- |
| GET / POST | `/admin/stores/{storeId}/products` | قائمة معtrash اختياري؛ إنشاء`{details:{name,details,notes,categoryId},reason}` |
| GET / PUT | `/admin/products/{id}` | قراءة الإخفاء وTrash؛ تعديل`{details:{rowVersion,name,details,notes,categoryId},reason}` |
| PUT | `/admin/products/{id}/listings/{branchId}` | `{details:{productRowVersion,price,availability,listingRowVersion?},reason}` |
| DELETE | `/admin/products/{id}/listings/{branchId}` | `{details:{productRowVersion,listingRowVersion},reason}` |
| POST | `/admin/products/{id}/images` | multipart: rowVersion، reason، file |
| DELETE | `/admin/products/{id}/images/{imageId}` | `{rowVersion,reason}` |
| PUT | `/admin/products/{id}/images/{imageId}/primary` | `{rowVersion,reason}` |
| GET | `/admin/products/{id}/images/{imageId}/{variant}` | صلاحيةAdmin تعاد بعدI/O |
| POST | `/admin/products/{id}/hide` | `{rowVersion,reason}`؛ مستقل عنStatus وStore |
| POST | `/admin/products/{id}/publish` | `{rowVersion,reason}`؛ تحقق ثم إزالة إخفاءProduct فقط |
| DELETE | `/admin/products/{id}` | `{rowVersion,reason}`؛ Trash30 يومًا |
| POST | `/admin/products/{id}/restore` | `{rowVersion,reason}`؛ يبقي الإخفاء |
| GET | `/admin/products/{id}/audit` | page/pageSize؛ متاح بعدpurge أيضًا |

## الصور والتخزين والمعاملة

IFileStorage وLocalFileStorage وMagick.NET15.1.0 القائمة توسعت دون حزمة أوSDK جديد. فقطPNG/JPEG بحسب المحتوى وmagic؛ رفض التزوير والتلف وAPNG/الإطارات المتعددة والمحتوى غير المسموح. Product حتى8MiB وكل بعد4096، وLogo يبقى2MiB وحتى2048. AutoOrient ثمStrip وsRGB وPNG depth8 تزيلEXIF/GPS والتعليقات. display داخل1600×1600 وthumbnail داخل320×320 دون تكبير؛ كل ناتج حتى8MiB. غلافmultipart حتى8MiB+8192 والملف نفسه8MiB. لا حفظ للخام أوالاسم أوالمسار المرسل.

مفاتيح مولدة خاصة، ومتغيران لكل أصل، وSQL للmetadata. FileStorage:Root وDocker volume منP04، و0700 للمجلد و0600 للملفات وmanifest ملكية وبصمة. CreateNew لا يستبدل ملفًا أوmanifest لآخر عند التنافس. Native policy تسمحPNG/JPEG فقط، وتحظرdelegate/filter/@path معDisk0 وThreads1، وذاكرة64MiB للوجو و128MiB للمنتج. Area4097² هامش داخلي مثبت؛ المدخل الفعلي4096. المفاتيح والملفات غير المملوكة والأذونات غير السليمة تفشل مغلقة.

SQL والملفات ليست معاملة واحدة. الرفع يقفل المفاتيح ويكتب المتغيرين ثمmetadata وAudit. عند الفشل تتخلص الخدمة من المعاملة وتمسحtracker، وتفحص المراجع الملتزمة حديثًا فيCatalog وLogo قبل التعويض. Commit مبهمة لا تبرر حذف صورة ارتبطت فعليًا. عدم اليقين أوالكتابة غير المكتملة يحتفظان بالبقايا للمصالحة دون حذف أعمى. الإزالة تحفظ نوايا حذف مشفرة معSQL؛ المستهلك يفحص المراجع تحت قفل الملف بعدCommit. المراجع العابرة لعمودي المتغيرات وLogo وDraft وTrash تحمي الملف. يعاد استخدام مصالحةLogo الحالية؛ لاorphan job مكررة.

حالة الاستخدام تبدأDbContext/UoW القائمة. Merchants تنضم بالقفل والتحقق الحي، وCatalogTreeLock يحمي التصنيفات؛ MediatR لا تنشئAtomic transaction تلقائيًا. Save/Commit تحفظ البيانات والنسخ وAudit والنوايا اللازمة معًا، وDTO يبنى قبلCommit. تغييرprimary وإزالة الصورة ثم ترقية البديلة لهما ترتيبSQL صريح داخل المعاملة لحفظ الفهرس الفريد؛ كلاهما يتراجع عند الفشل.

Audit يحفظ الفاعل والعملية والمعرّف والسبب والوقت وحالات الانتقال حيث تنطبق، دون نسخ نصوص المنتج أوالصور أوالأسرار. عمليات المالكProduct.*، والتعديل الإداريProduct.Admin.* بأسباب إلزامية، وProduct.Purge وProduct.AccountPurge يبقيان بعد حذف البيانات. لا سجل نجاح مستقل ينجو منrollback. قبول تغيير النشاط يستدعيIProductActivityChanges داخل معاملةActivityChangeService الخارجية؛ النشاط وقرار الطلب وتحويلPublished غير المتوافق إلىDraft وAudit تحفظ معًا. Pending والرفض يبقيان النشاط القديم والمنتجات عليه.

## Trash وIdentity وHangfire

كل حذف يحددDeletedAt وPurgeAt بعد30 يومًا وجيلًا جديدًا. الاسترجاع قبل الموعد فقط؛ عنده409 أو404 إذا سبقpurge. يبقىPublished إن ظل المحتوى صالحًا وإلاDraft، مع بقاء إخفاءProduct وقيودStore/Identity مستقلة. تعديلTrash ممنوع والصور مراجع حية طوال المهلة. استرجاع حسابIdentity عبرOTP القائمة لا يسترجع منتجًا فيTrash تلقائيًا.

نية`Catalog.ScheduleProductPurge.v1` المشفرة تحفظ مع الحذف وAudit. Outbox تنشئProductPurgeJob فيHangfire SQL ثم تسجلjobId فيSQL التطبيق؛ ليستاCommit واحدة. فقد إقرار الإنشاء قد يكررJob؛ الجيل والموعد بعد قفل المالك يجعلان التكرار آمنًا. حفظjobId يغيرRowVersion دون وقت محتوى جديد؛ اقرأ المنتج أوTrash ثانية قبلrestore. Queue storage الحالية وAutomaticRetry10؛ لاrecurring orphan job جديدة، وDTO لا تعرضjobId أوgeneration.

ProductPurgeJob تقفل المالك عبرIStoreContentMaintenance حتى لو حذف حسابه؛ العقد للصيانة وليس إذن تحرير. تعيد فحص الجيل والموعد ثم تحفظ إزالةProduct وعلاقاته وAudit ونوايا`Storage.DeleteImage.v1` معًا. Job قديمة لا تمس منتجًا استُرجع أوأعيد حذفه بجيل أحدث. الملفات تحذف بعدCommit وفحص المراجع؛ retry والتكرار لا يكرران الآثار.

الحذف النهائي لحساب التاجر يستدعيIProductAccountFiles منMerchants قبلcascade داخل معاملةIdentity الخارجية: تجمع صورDraft/Published/Trash وتضيف نواياها وProduct.AccountPurge Audit دونSave/Commit داخلي. فشل الحفظ يتراجع عنIdentity وStore والمنتجات والنوايا وAudit معًا. الحسابات الأخرى ومراجع صورها وAudit وحجز المعرّفات محفوظة وفق السياسة.

## Migrations والتحقق والتجربة

Migrations P05: `20261129074908_P05ProductModel`، `20261129080616_P05ProductListings`، `20261130102106_P05ProductTrash`، `20261130112122_P05ProductModeration`. اختباراتup/down على مخططات تاريخية فعلية تحفظ البيانات والعلاقات والنسخ؛ قراءة مخطط قديم لا تستخدمEF mapping لأعمدة أحدث. لاMigration تطبيق.

```powershell
dotnet restore backend/HawalekNow.slnx --locked-mode
dotnet build backend/HawalekNow.slnx -c Release --no-restore --disable-build-servers -m:1
./backend/test-p02.ps1 -NoBuild -MaxParallelThreads 4 -Diagnostics
dotnet format backend/HawalekNow.slnx --verify-no-changes --no-restore
./planning/verify-roadmap.ps1
./planning/test-p05-gates.ps1
node backend/postman/verify-p05.cjs
```

[تشغيل المتاجر](MERCHANT_OPERATIONS.md) و[Docker](../docker/README.md) لإعدادHTTPS والخدمات والتخزين. المشغل ينشئ قواعدSQL عشوائية مملوكة فقط ويحظرbootstrap بغيرmaster. نتائج المحاولات وحدودها محفوظة؛ CI تنسب إلىSHA فعلية، ولا تعتبر المخرجات الناقصة أوالإيقاف أوفشل العزل نجاحًا.

[مجموعة Postman](postman/HawalekNow.P05.postman_collection.json) و[البيئة المحلية](postman/HawalekNow.P05.Local.postman_environment.json) تعرضان38 طلبًا معCSRF جديدة لكلmutation، وبيانات دخول فارغة، وHTTPS محلي موثوق، وملف يختاره المستخدم. جهزStore وBranch وCategory، ثمDraft وListing وصورًا وانشر. للإدارة بدّل الجلسة واختر إنشاءً نيابيًا أوإصلاحًا أوإخفاء/نشر أوTrash/restore، واقرأ النسخ بعد الجدولة والتعديل. طلبا إضافةListing جديدة وتحديث الموجودة منفصلان. لا تشغل كل قرارات الحذف عميانيًا. التحقق بنيوي ومحاكاة فقط؛ التجربة الشخصية والشرح Deferred.
