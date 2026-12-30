# تشغيل منتجات Catalog وصورها

Updated: 2026-12-02

عقود P05 التشغيلية؛ حالة التحقق في [الأدلة](../planning/phase-05/verification.json) و[التصميم](../planning/phase-05/DESIGN.md). UserApproval/V4 Pending ، والتجربة الشخصية والشرح التعليمي Deferred. الرحلات على بيانات اختبار مملوكة فقط؛ لا تطبيق Migrations على قاعدة التطبيق.

## القواعد والظهور

Catalog تملك Product وصوره ودورة حياته؛ لا وحدة Products منفصلة. الاسم حتى 200 والتفاصيل حتى 4000 إلزاميان بعد trim ؛ لا حد أدنى للتفاصيل غير عدم الفراغ. Notes حتى 2000 اختيارية. كل قيمة حقل Unicode واحد بلغة التاجر. Category اختيارية في Draft ، وإن قدمت تكون فعالة مع آبائها ومتوافقة مع نشاط Store. لا تقبل بيانات التعديل ActorId أو StoreId بديلًا أو Status أو IsHidden.

Published يحتاج Category فعالة ومتوافقة، و 1–5 صور مع رئيسية واحدة، و Listing واحدًا على الأقل بسعر وتوافر وفرع صحيح. لكل فرع سعر decimal(18,2) غير سالب دون تقريب مدخلات أعلى من منزلتين، وتوافر Available/Limited/Unavailable. SQL يفرض Unique(ProductId,BranchId) و FK مركبة مع StoreId تمنع العبور بين المتاجر. إزالة آخر صورة أو Listing من Published تعيد 409. Pending و ChangesRequested يجهزان Draft ، والمعتمد المؤهل ينشر مباشرة دون مراجعة منتج منفصلة.

القراءة العامة للمنتج وللصور المباشرة تعيد فحص Identity النشطة والمؤكدة، واعتماد MerchantAccount ، وإخفاء وتعليق Store ، والفرع والتصنيف وآبائه، و Published و Trash وإخفاء المنتج الإداري. Unavailable والفرع المغلق وآخر تحديث قديم لا يخفون المنتج تلقائيًا. لا بحث أوإشعارات P06. تعديل التاجر لا يزيل إخفاء Admin ؛ نشره لمنتج مخفي إداريًا يعيد 403. نشر Admin يزيل إخفاء المنتج فقط بعد تحقق المحتوى والأهلية، ولا يغير قيود Store أوالحساب.

## HTTP والنسخ

كل المسارات تبدأ `/api/v1`. HTTPS و Cookie و CSRF كما في [Identity](IDENTITY_OPERATIONS.md). الفاعل من Cookie والصلاحية تعاد قراءتها داخل الحالة؛ لا تكفي Controller policy. GET و PNG تحمل no-store ، والصور nosniff. [الأخطاء](API_ERRORS.md):400 مدخلات، 401 جلسة، 403 صلاحية، 404 غياب/عدم ملكية، 409 نسخة/تعارض، 503 تخزين. الصورة الخاصة غير المصرح بها قد تعيد 404 لحجب وجودها.

RowVersion هي Base64 canonical لثمانية بايتات SQL. أرسل أحدث نسخة؛ تحديث أوحذف Listing يحتاج نسختي Product و Listing ، والإضافة تحذف listingRowVersion من المدخل. عند ثبات TimeProvider يفرض UPDATE لتغيير RowVersion دون اختلاق زيادة في LastUpdatedAt. paging: page1–100000 و pageSize1–50.

| Method | المسار | المدخل/النتيجة |
| --- | --- | --- |
| POST | `/merchants/stores/{storeId}/products` | name/details/notes/categoryId ؛ يبدأ Draft |
| GET / PUT | `/merchants/products/{id}` | قراءة خاصة؛ تعديل rowVersion والنصوص والتصنيف |
| PUT | `/merchants/products/{id}/listings/{branchId}` | productRowVersion ، price ، availability ، listingRowVersion عند التحديث |
| DELETE | `/merchants/products/{id}/listings/{branchId}` | نسختا Product و Listing |
| POST | `/merchants/products/{id}/publish` | rowVersion |
| POST | `/merchants/products/{id}/images` | multipart: rowVersion و file |
| DELETE | `/merchants/products/{id}/images/{imageId}` | rowVersion |
| PUT | `/merchants/products/{id}/images/{imageId}/primary` | rowVersion |
| GET | `/merchants/products/{id}/images/{imageId}/{variant}` | display/thumbnail ؛ يشمل Trash الخاص |
| DELETE | `/merchants/products/{id}` | rowVersion ؛ Trash |
| POST | `/merchants/products/{id}/restore` | rowVersion ؛ قبل الموعد |
| GET | `/merchants/stores/{storeId}/products/trash` | page/pageSize ؛ النسخة والموعد |
| GET | `/merchants/stores/{storeId}/products` | قائمة إدارة المالك؛ Draft وPublished دون Trash، page/pageSize |
| GET | `/products/{id}` | بيانات عامة و Listings وأوقات؛ دون نسخ أو ListingId أومفاتيح ملفات |
| GET | `/products/{id}/images/{imageId}/{variant}` | PNG بعد فحص الأهلية قبل I/O وبعده |

<a id="merchant-product-list"></a>

## تجربة قائمة منتجات المالك

بحساب Merchant مؤكد ونشط وله متجر، سجّل الدخول ثم خذ `storeId` من `GET /api/v1/merchants/store`. استخدم جلسة Cookie نفسها؛ GET لا يحتاج CSRF أوbody. مثال PowerShell مع HTTPS المحلي الموثوق، ودون حفظ كلمة المرور في الملف أوعرضها:

```powershell
$baseUrl = 'https://localhost:7443'
$credentials = Get-Credential -Message 'بيانات حساب Merchant التجريبي المؤكد'
$csrf = Invoke-RestMethod "$baseUrl/api/v1/identity/csrf" -SessionVariable merchantSession
$login = @{ accountType = 'Merchant'; identifier = $credentials.UserName; password = $credentials.GetNetworkCredential().Password } | ConvertTo-Json
Invoke-RestMethod "$baseUrl/api/v1/identity/login" -Method Post -WebSession $merchantSession -ContentType 'application/json' -Headers @{ ($csrf.headerName) = $csrf.requestToken } -Body $login
$store = Invoke-RestMethod "$baseUrl/api/v1/merchants/store" -WebSession $merchantSession
Invoke-RestMethod "$baseUrl/api/v1/merchants/stores/$($store.id)/products?page=1&pageSize=20" -WebSession $merchantSession
# الصفحة التالية بنفس الحدود، إذا كانت hasMore=true:
Invoke-RestMethod "$baseUrl/api/v1/merchants/stores/$($store.id)/products?page=2&pageSize=20" -WebSession $merchantSession
```

وفي Postman: `Test Merchant login` ثم `Own store - capture route id` ثم `List own store products`. مثال طلب: `GET /api/v1/merchants/stores/01900000-0000-7000-8000-000000000001/products?page=1&pageSize=20`. مثال استجابة 200 عند وجود Draft دون صورة (المعرّفات والوقت والنسخة أمثلة):

```json
{
  "items": [{
    "id": "01900000-0000-7000-8000-000000000002",
    "storeId": "01900000-0000-7000-8000-000000000001",
    "categoryId": null,
    "name": "قميص",
    "status": "Draft",
    "createdAt": "2026-12-02T10:00:00+00:00",
    "lastUpdatedAt": "2026-12-02T10:00:00+00:00",
    "rowVersion": "AAAAAAAAB9E=",
    "primaryImage": null,
    "isHidden": false,
    "hiddenReason": null
  }],
  "page": 1,
  "pageSize": 20,
  "hasMore": false
}
```

`page` من1 إلى100000 و`pageSize` من1 إلى50، والقيم الافتراضية1/20. الترتيب تصاعدي بـCreatedAt ثمId لكسر تعادل الوقت؛ الصفحات ثابتة للشجرة غير المتغيرة، ولا تمثل snapshot عبر تعديلات متزامنة. المتجر الفارغ أوالصفحة بعد النهاية يرجعان200 وitems فارغة وhasMore=false. الصورة الأساسية metadata فقط؛ استخدم مسار الصور الخاص الحالي بمعرّفي المنتج والصورة. تفاصيل النص وListings والأسعار تقرأ من GET المنتج الحالي عند فتحه، ولا ترسل مفاتيح تخزين أوبيانات purge في القائمة.

المسار: API versioning يضيف `/api/v1`، وVerifiedMerchantSetup يقرأ الهوية من الجلسة؛ Controller يأخذ `sub` الموثوق ثم يرسل GetOwnProductsQuery عبر MediatR. Validator يحمي الحدود، وHandler يستدعي IProductService. Infrastructure تعيد فحص Identity وحالة Merchant عبر عقد Merchants، وتختار Store بواسطة StoreId وMerchantAccountId في SQL، ثم تقرأ منتجات نفس المتجر دون DeletedAt بإسقاط محدود وAsNoTracking. لا معاملات كتابة أوAudit أوتغيير للنشر. Pending وChangesRequested وApproved يقرأون؛ Rejected/Suspended وحساب Identity غير المؤكد أوالمحذوف ممنوعون. إخفاء أوتعليق Store لا يلغي قراءة المالك الحالية، ولا يفتح الظهور العام. متجر آخر أوغير موجود404، زائر401، عميل403، وحدود غير صالحة400 بصيغةProblemDetails مع correlationId المطابق للـheader. إبطال الجلسة الحالي عند تعليق حساب Merchant أوحذفه يعيد401؛ رفض الصلاحية مع جلسة فعالة يعيد403، والخدمة المباشرة تعيد Forbidden. ملخصات Draft وPublished المخفية تبقى مرئية للمالك؛ Trash لها قائمتها المستقلة.

## Admin

Admin نشط ومؤكد فقط، وسبب غير فارغ حتى 1000 حرف دون NUL لكل تعديل. عقد Merchants يقفل Admin ومالك Store داخل المعاملة ويعيد حقائق بدائية، دون Entities عابرة أوانتحال هوية التاجر. مثل P04 ، حساب مالك غير نشط أوغير مؤكد يمنع التعديل 409 ؛ القراءة الخاصة للمراجعة متاحة، والنشر العام يظل ممنوعًا. يمكن تجهيز Draft نيابة عن Pending وإصلاح محتوى Store مخفية أومعلقة دون فتح ظهورها.

| Method | المسار | المدخل/النتيجة |
| --- | --- | --- |
| GET / POST | `/admin/stores/{storeId}/products` | قائمة مع trash اختياري؛ إنشاء`{details:{name,details,notes,categoryId},reason}` |
| GET / PUT | `/admin/products/{id}` | قراءة الإخفاء و Trash ؛ تعديل`{details:{rowVersion,name,details,notes,categoryId},reason}` |
| PUT | `/admin/products/{id}/listings/{branchId}` | `{details:{productRowVersion,price,availability,listingRowVersion?},reason}` |
| DELETE | `/admin/products/{id}/listings/{branchId}` | `{details:{productRowVersion,listingRowVersion},reason}` |
| POST | `/admin/products/{id}/images` | multipart: rowVersion ، reason ، file |
| DELETE | `/admin/products/{id}/images/{imageId}` | `{rowVersion,reason}` |
| PUT | `/admin/products/{id}/images/{imageId}/primary` | `{rowVersion,reason}` |
| GET | `/admin/products/{id}/images/{imageId}/{variant}` | صلاحية Admin تعاد بعد I/O |
| POST | `/admin/products/{id}/hide` | `{rowVersion,reason}`؛ مستقل عن Status و Store |
| POST | `/admin/products/{id}/publish` | `{rowVersion,reason}`؛ تحقق ثم إزالة إخفاء Product فقط |
| DELETE | `/admin/products/{id}` | `{rowVersion,reason}`؛ Trash30 يومًا |
| POST | `/admin/products/{id}/restore` | `{rowVersion,reason}`؛ يبقي الإخفاء |
| GET | `/admin/products/{id}/audit` | page/pageSize ؛ متاح بعد purge أيضًا |

## قراءة عامة لواجهة الاكتشاف (P12)

أضيفت ثلاث قراءات بقرار المالك أثناء P12، دون Migration أو حزمة جديدة:

- كل نتيجة في `GET search/products` و`GET search` تحمل `imageId` للصورة الأساسية، وتعرض من `GET products/{id}/images/{imageId}/thumbnail`.
- `GET stores/{id}/products?page=1&pageSize=20` (حتى 50): منتجات المتجر العامة، الأحدث أولًا، مع سعر وتوافر كل فرع. المتجر غير العام يعيد 404.
- `GET products` و`GET stores` (حتى 1000 في الصفحة وضمن حصة البحث): معرّفات الصفحات العامة لخريطة الموقع فقط، ومع المنتج وقت آخر تحديث.

القوائم تطبق شروط صفحة المنتج أو المتجر نفسها وقت الطلب، فلا تعيد رابطًا يعطي 404 لمنتج مخفي أو Draft أو تصنيف أو تاجر غير فعال.

## الصور والتخزين والمعاملة

IFileStorage و LocalFileStorage و Magick.NET15.1.0 القائمة توسعت دون حزمة أو SDK جديد. فقط PNG/JPEG بحسب المحتوى و magic ؛ رفض التزوير والتلف و APNG/الإطارات المتعددة والمحتوى غير المسموح. Product حتى 8MiB وكل بعد 4096 ، و Logo يبقى 2MiB وحتى 2048. AutoOrient ثم Strip و sRGB و PNG depth8 تزيل EXIF/GPS والتعليقات. display داخل 1600×1600 و thumbnail داخل 320×320 دون تكبير؛ كل ناتج حتى 8MiB. غلاف multipart حتى 8MiB+8192 والملف نفسه 8MiB. لا حفظ للخام أوالاسم أوالمسار المرسل.

مفاتيح مولدة خاصة، ومتغيران لكل أصل، و SQL لل metadata. FileStorage:Root و Docker volume من P04 ، و 0700 للمجلد و 0600 للملفات و manifest ملكية وبصمة. CreateNew لا يستبدل ملفًا أو manifest لآخر عند التنافس. Native policy تسمح PNG/JPEG فقط، وتحظر delegate/filter/@path مع Disk0 و Threads1 ، وذاكرة 64MiB للوجو و 128MiB للمنتج. Area4097² هامش داخلي مثبت؛ المدخل الفعلي 4096. المفاتيح والملفات غير المملوكة والأذونات غير السليمة تفشل مغلقة.

SQL والملفات ليست معاملة واحدة. الرفع يقفل المفاتيح ويكتب المتغيرين ثم metadata و Audit. عند الفشل تتخلص الخدمة من المعاملة وتمسح tracker ، وتفحص المراجع الملتزمة حديثًا في Catalog و Logo قبل التعويض. Commit مبهمة لا تبرر حذف صورة ارتبطت فعليًا. عدم اليقين أوالكتابة غير المكتملة يحتفظان بالبقايا للمصالحة دون حذف أعمى. الإزالة تحفظ نوايا حذف مشفرة مع SQL ؛ المستهلك يفحص المراجع تحت قفل الملف بعد Commit. المراجع العابرة لعمودي المتغيرات و Logo و Draft و Trash تحمي الملف. يعاد استخدام مصالحة Logo الحالية؛ لا orphan job مكررة.

حالة الاستخدام تبدأ DbContext/UoW القائمة. Merchants تنضم بالقفل والتحقق الحي، و CatalogTreeLock يحمي التصنيفات؛ MediatR لا تنشئ Atomic transaction تلقائيًا. Save/Commit تحفظ البيانات والنسخ و Audit والنوايا اللازمة معًا، و DTO يبنى قبل Commit. تغيير primary وإزالة الصورة ثم ترقية البديلة لهما ترتيب SQL صريح داخل المعاملة لحفظ الفهرس الفريد؛ كلاهما يتراجع عند الفشل.

Audit يحفظ الفاعل والعملية والمعرّف والسبب والوقت وحالات الانتقال حيث تنطبق، دون نسخ نصوص المنتج أوالصور أوالأسرار. عمليات المالك Product.*، والتعديل الإداري Product.Admin.* بأسباب إلزامية، و Product.Purge و Product.AccountPurge يبقيان بعد حذف البيانات. لا سجل نجاح مستقل ينجو من rollback. قبول تغيير النشاط يستدعي IProductActivityChanges داخل معاملة ActivityChangeService الخارجية؛ النشاط وقرار الطلب وتحويل Published غير المتوافق إلى Draft و Audit تحفظ معًا. Pending والرفض يبقيان النشاط القديم والمنتجات عليه.

## Trash و Identity و Hangfire

كل حذف يحدد DeletedAt و PurgeAt بعد 30 يومًا وجيلًا جديدًا. الاسترجاع قبل الموعد فقط؛ عنده 409 أو 404 إذا سبق purge. يبقى Published إن ظل المحتوى صالحًا وإلا Draft ، مع بقاء إخفاء Product وقيود Store/Identity مستقلة. تعديل Trash ممنوع والصور مراجع حية طوال المهلة. استرجاع حساب Identity عبر OTP القائمة لا يسترجع منتجًا في Trash تلقائيًا.

نية`Catalog.ScheduleProductPurge.v1` المشفرة تحفظ مع الحذف و Audit. Outbox تنشئ ProductPurgeJob في Hangfire SQL ثم تسجل jobId في SQL التطبيق؛ ليستا Commit واحدة. فقد إقرار الإنشاء قد يكرر Job ؛ الجيل والموعد بعد قفل المالك يجعلان التكرار آمنًا. حفظ jobId يغير RowVersion دون وقت محتوى جديد؛ اقرأ المنتج أو Trash ثانية قبل restore. Queue storage الحالية و AutomaticRetry10 ؛ لا recurring orphan job جديدة، و DTO لا تعرض jobId أو generation.

ProductPurgeJob تقفل المالك عبر IStoreContentMaintenance حتى لو حذف حسابه؛ العقد للصيانة وليس إذن تحرير. تعيد فحص الجيل والموعد ثم تحفظ إزالة Product وعلاقاته و Audit ونوايا`Storage.DeleteImage.v1` معًا. Job قديمة لا تمس منتجًا استُرجع أوأعيد حذفه بجيل أحدث. الملفات تحذف بعد Commit وفحص المراجع؛ retry والتكرار لا يكرران الآثار.

الحذف النهائي لحساب التاجر يستدعي IProductAccountFiles من Merchants قبل cascade داخل معاملة Identity الخارجية: تجمع صور Draft/Published/Trash وتضيف نواياها و Product.AccountPurge Audit دون Save/Commit داخلي. فشل الحفظ يتراجع عن Identity و Store والمنتجات والنوايا و Audit معًا. الحسابات الأخرى ومراجع صورها و Audit وحجز المعرّفات محفوظة وفق السياسة.

## Migrations والتحقق والتجربة

Migrations P05: `20261129074908_P05ProductModel`، `20261129080616_P05ProductListings`، `20261130102106_P05ProductTrash`، `20261130112122_P05ProductModeration`. اختبارات up/down على مخططات تاريخية فعلية تحفظ البيانات والعلاقات والنسخ؛ قراءة مخطط قديم لا تستخدم EF mapping لأعمدة أحدث. لا Migration تطبيق.

```powershell
dotnet restore backend/HawalekNow.slnx --locked-mode
dotnet build backend/HawalekNow.slnx -c Release --no-restore --disable-build-servers -m:1
./backend/test-p02.ps1 -NoBuild -MaxParallelThreads 4 -Diagnostics
dotnet format backend/HawalekNow.slnx --verify-no-changes --no-restore
./planning/verify-roadmap.ps1
./planning/test-p05-gates.ps1
node backend/postman/verify-p05.cjs
```

[تشغيل المتاجر](MERCHANT_OPERATIONS.md) و[Docker](../docker/README.md) لإعداد HTTPS والخدمات والتخزين. المشغل ينشئ قواعد SQL عشوائية مملوكة فقط ويحظر bootstrap بغير master. نتائج المحاولات وحدودها محفوظة؛ CI تنسب إلى SHA فعلية، ولا تعتبر المخرجات الناقصة أوالإيقاف أوفشل العزل نجاحًا.

[مجموعة Postman](postman/HawalekNow.P05.postman_collection.json) و[البيئة المحلية](postman/HawalekNow.P05.Local.postman_environment.json) تعرضان 39 طلبًا مع CSRF جديدة لكل mutation ، وبيانات دخول فارغة، و HTTPS محلي موثوق، وملف يختاره المستخدم. جهز Store و Branch و Category ، ثم Draft و Listing وصورًا وانشر. للإدارة بدّل الجلسة واختر إنشاءً نيابيًا أوإصلاحًا أوإخفاء/نشر أو Trash/restore ، واقرأ النسخ بعد الجدولة والتعديل. طلبا إضافة Listing جديدة وتحديث الموجودة منفصلان. لا تشغل كل قرارات الحذف عميانيًا. التحقق بنيوي ومحاكاة فقط؛ التجربة الشخصية والشرح Deferred.
