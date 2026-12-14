# تشغيل وتجربة P08

المرحلة تحت التنفيذ والمراجعة وفق D033؛ اعتماد المستخدم وV4 Pending، والتجربة الشخصية والشرح التعليمي Deferred. لا اعتماد إنتاج أوMerge أوتنفيذ P09. حالة كل خطوة ورأس تحققها في [ملفات المرحلة](../planning/phase-08/steps/S09.md)، والمحاولات غير الناجحة في [السجل المنفصل](../planning/phase-08/ATTEMPTS.md).

## تجهيز البيئة

استخدم SDK10.0.405 و.NET/ASP.NET10.0.16 المعزولتين أوصور CI المثبتة. المضيف العام القديم لا يُعتبر مصححًا. لا تغير PATH أوتثبت SDK عامة ضمن هذه التجربة. Word وSeed وتراخيصها والبيانات والـvolumes والفروع وTARGET_SCHEDULE محفوظة.

التجهيز التجاري يتبع [P05](PRODUCT_OPERATIONS.md) و[P07](P07_OPERATIONS.md): حساب تاجر مؤكد ومعتمد، ومتجر وفرع ومنتج منشور له صورة وlisting صالحان، وعميل مؤكد، وAdmin مستقل. البريد Mailpit للتطوير فقط؛ الإنتاج غير متحقق.

كل عمليات الكتابة تحتاج HTTPS وCookie الجلسة عند طلب الصلاحية، وX-CSRF-TOKEN صالحًا من GET `/api/v1/identity/csrf`. احتفظ بـCookie jar وحدّث CSRF بعد تغير المستخدم. Validation وProblemDetails الحالية محفوظتان، دون errors لكل حقل. Scalar متاحة في Development فقط على `/scalar/v1` وOpenAPI على `/openapi/v1.json`.

## زائر مجهول ثم حساب جديد

1. افتح Cookie jar جديدة بلا جلسة. نفذ GET `/api/v1/analytics/visitor` عبر HTTPS. المتوقع204 مع Cookie تحليلات عشوائية محمية وHttpOnly/Secure/SameSite Strict وCache-Control:no-store. لا يرجع Anonymous ID فيBody.
2. احصل على CSRF ثم أرسل POST `/api/v1/analytics/events` بالمثال التالي، واستبدل `productId` بمعرّف منتج عام. أنشئ EventId واحدًا لكل تفاعل واحتفظ به عند إعادة إرسال **نفس** التفاعل.

```json
{
  "eventId": "018f62b0-cf78-7445-8687-52c2ef10d719",
  "eventType": "ProductView",
  "targetType": "Product",
  "targetId": "productId"
}
```

المتوقع204. لا ترسل UserId أوMerchantId أوVisitorId؛ الحقول الزائدة ترفض400 بالشكل الآمن الحالي. قبل تجهيز Cookie صالحة، طلب الزائر يرجع400. Cookie تالفة أومنتهية لا تُقبل كهوية؛ GET visitor ينشئ أخرى. لا IP أوfingerprinting أوبيانات جهاز فيEvents، وتصفية bot/crawler/spider تقريبية فقط.

3. في نفس Cookie jar سجّل عميلًا من مسارات P02 ثم أكد OTP وسجّل الدخول. التسجيل وحده لا يصدر جلسة؛ اتبع عقد الهوية الحالي. عند الدخول تحذف Cookie التحليلات. أرسل تفاعلًا جديدًا بعد تجديد CSRF.
4. المتوقع بقاء القياس المجهول القديم كما هو، وقياس جديد تحت نطاق الحساب، دون جدول ربط أوترحيل أوbackfill. حتى EventId إذا أعيد استخدامه بعد الدخول يحفظ كمفتاح استقبال مختلف خاص بالفاعل؛ لا يحفظ EventId الخام للربط بين التاريخين. الواجهة المستقبلية يجب أن تتخلص من طابور أحداث الزائر القديم عند تغير الجلسة.

الطلب يرجع204 دون بيانات زوار. زيارات التاجر المسجل لهدفه تستبعد، لكن الزائر الذي يمسح Cookie أوالتاجر الذي يزور وهو غير مسجل يظهر كهوية مجهولة جديدة؛ الأرقام ليست إثباتًا لأشخاص فريدين أوشراء أواتصال مكتمل.

## تعريف الأحداث ومصدرها

| الحدث | الهدف | نقطة احتسابه |
|---|---|---|
| SearchImpression | Product | تقرير الواجهة عن ظهور المنتج فعلًا في نتائج البحث |
| ProductView | Product | تقرير الواجهة عن عرض صفحة المنتج |
| StoreView | Store | تقرير الواجهة عن عرض صفحة المتجر |
| Phone | Product أوStore | تقرير نقرة زر الاتصال في سياق الهدف |
| WhatsApp | Product أوStore | تقرير نقرة زر WhatsApp في سياق الهدف |
| ProductSave | Product | إضافة جديدة فعلية في Favorites، داخل معاملتها |
| StoreSave | Store | إضافة جديدة فعلية في Favorites، داخل معاملتها |

GET للبحث أوصفحة عامة لا يسجل قياسًا تلقائيًا، ورجوع نتيجة من السيرفر لا يثبت رؤيتها على الشاشة. تعيد العقود المالكة التحقق من أهلية الهدف ومتجره. لا Directions ضمن إحصاءات التاجر، ولا يسمح للعميل بإرسال أحداث الحفظ. إعادة PUT لمفضلة موجودة لا تزيد عدد الحفظ؛ الإزالة ثم الإضافة تزيد العدد التراكمي مرة أخرى. المفضلات الحالية هي صفوف الحالة القائمة، وتختلف عن مرات الحفظ منذ بدء الالتقاط في P08. لا تختلق هذه المرحلة أحداثًا تاريخية للمفضلات القديمة.

## نوافذ التكرار

| النوع | المفتاح | النافذة |
|---|---|---|
| ProductView وStoreView | الفاعل المستعار + نوع الهدف + الهدف + النوع | 30 دقيقة من آخر حدث محتسب |
| Phone وWhatsApp | المفتاح نفسه مع فصل نوع النقرة | 10 ثوانٍ للنقر السريع |
| SearchImpression | receipt خاصة بالفاعل وEventId لكل ظهور مستقل | إعادة إرسال نفس الظهور فقط؛ الظهور الجديد في بحث جديد لا يأخذ نافذة المشاهدة |
| ProductSave وStoreSave | تغير صف المفضلة تحت قفل الحساب | لا نافذة زمنية؛ الإزالة ثم الإضافة عملية حفظ جديدة |

الحد نصف مفتوح: قبل30 دقيقة بمقدارtick تُستبعد المشاهدة، وعند30 دقيقة تُقبل. التقرير المستبعد لا يمد النافذة. Counted=false يعني تقريرًا جديدًا استبعدته النافذة؛ إعادة إرسال نفسEventId لا تنشئ صفًا ثانيًا أصلًا، فلا يساوي عدد المستبعدات عدد كل طلباتHTTP المعادة. جرب نفسالزائر علىنفسالهدف، ثم هوية/هدفًا/نوعًا آخر؛ المفاتيح منفصلة. لا client timestamp.

التحقق الآلي يستخدمTimeProvider وSQL فعلية عندالحدود، ويعيدHost معCookie jar وkey ring ملفية محفوظتين. فقد key ring أوحذفCookie يغير الهوية المجهولة؛ لا fingerprinting لاسترجاعها.

## أرقام التاجر

سجل الدخول بالتاجر المالك ثم نفذ GET `/api/v1/me/analytics/stores/{storeId}` وGET `/api/v1/me/analytics/stores/{storeId}/products?page=1&pageSize=20`. الصلاحية VerifiedMerchantSetup مع إعادة فحص الحساب والملكية وحالة ملف التاجر داخل الوصول إلىSQL. المتجر الآخر404، والعميل أوAdmin403، والمجهول401. لاUserId فيالطلب يغيرالمالك ولاهوية زائر فيالرد.

Counts ترجع SearchImpressions وProductViews وStoreViews وPhoneClicks وWhatsAppClicks وProductSaves وStoreSaves للأحداث المحتسبة، وSuppressedReports للتقارير الجديدة المستبعدة بالنافذة. الملخص يشمل نقرات منتجات المتجر والمتجر نفسه؛ صف المنتج يشمل تفاعلات ذلك المنتج فقط. لاDirections. CurrentProductFavorites وCurrentStoreFavorites منحالةFavorites الحالية؛ قدتوجد مفضلةقديمة دونحدثحفظP08.

مثال متوقع: نفسالزائر يرسلProductView بمعرّفين خلالدقيقة ⇒ProductViews=1 وSuppressedReports=1. إعادة إرسال نفسEventId لا تزيد أيعدد. إزالة مفضلة ثمالحفظ مرتين ⇒ProductSaves تزيد1 وCurrentFavorites تزيد1 فقط. بعدإزالةالحفظ، العددالتراكمي يبقى والحالي ينقص. صفحتاالمنتجات تشملاDraft/Hidden/Trash المملوكة دونأسبابإداريةخاصة، معحد50 وترتيبcreatedAt نزولًا ثمId. المحذوفنهائيًا يغيب منالصفحة وتبقىأحداثه ضمنإجماليالمتجر.

الأرقام مباشرة منSQL بعدCommit، دونcache أوعامل يومي. AsOf وقتإكمالالقراءة، ولايعنيsnapshot واحدة لكلالجداول؛ تغيرمتزامن بينعباراتSQL قد يظهر فيالردالتالي. الردNo-store، ولايعرضIDs للأحداث أوالأشخاص أوتقارير فردية. تحققS07 علىرأسها مسجل فيملفالخطوة؛ التجربةالشخصية تظلDeferred.

## الأحداث والمعاملات والبريد

ReportValidated حقيقة مجال داخل Reports تصدر عند الانتقال الصحيح إلىResolved. المعالج يستدعي عقدNotifications قبلSave، فيحفظ القرار وAudit والنية المشفرة وسجل الإشعار داخل نفس SQL transaction. الحدث لا يعرف MediatR أوSQL أوHangfire. اعتراض Search القائم يحتفظ بنيته المختلفة دون تكرار إشعار البلاغ.

Outbox هي الموجودة منذ P02؛ أنواع الرسائل وProtectedPayload.v1 باقية. رسائل البلاغ الجديدة تستخدم معرف نية ثابتًا، والقديمة تقرأ منledger بمعرفها القديم. Commit حقيقية مع فقد الرد لا تعني إعادة قرار الأعمال؛ أعد قراءة الحالة والنسخة. لا تنشئ نظامًا موازيًا أوتعدّ enqueue بعدSave ضمانًا للذرية.

العامل يعالج دفعات25، وlease دقيقتين، ومهلة معالجة90 ثانية، وحتى10 محاولات في الدورة. فشل حمولة غير صالحة يصبحFailed بكود message.invalid، والفشل العابر يستخدم delivery.failed، واستنفاد المحاولات بعدcrash يستخدم delivery.exhausted. لا تحفظ استثناءات خام. انتهاء lease عند المحاولة العاشرة لا ينشئ محاولة حادية عشرة، وACK من lease قديمة لا يعدّل رسالة تملكها محاولة جديدة.

خدمة التعافي تشترط Failed ونسخة صحيحة وسببًا ومعاملة مأذونة وpreflight حاليًا منhandler، وبحد3 دورات تعافٍ. OTP منتهية أومقفولة أوحساب ملغى أوإشعار مقموع/مقبول لا يُعاد اعتباره صالحًا. تغيير حالة الرسالة وAudit يتراجعان معًا. لا تستخدم UPDATE يدويًا كبديل ولا تفتح Hangfire Dashboard للعامة.

## مؤشرات الإدارة والتعافي

بحساب Admin مؤكد ونشط، نفذ GET `/api/v1/admin/operations`. المتوقع200 مع أعداد الحسابات حسب النوع والحالة والتأكيد، والبلاغات والرسائل حسب الحالة، وعدادات Hangfire فقط. Jobs.Initialized=false تعني أن schema غير موجودة؛ القراءة لا تنشئها أوترقيها. لو العامل قائم تظهر أعداد Enqueued/Processing/Failed/Scheduled/Succeeded/Servers دون args أوتفاصيل أخطاء أوأسماء خوادم. AsOf وقت إكمال القراءات المباشرة، وليس snapshot موحدة لكل الجداول. لا cache أوDashboard عامة.

GET `/api/v1/admin/operations/outbox?state=Failed&page=1&pageSize=20` يعرض metadata آمنة وRowVersion. الحد50، وState واحدة منPending/Processing/Sent/Suppressed/Failed بالحروف نفسها؛ numeric/unknown400. الأنواع غيرالمسجلة unsupported والأخطاء غيرالمسموحة delivery.unknown. لاSubjectId أوProtectedPayload أوOTP أومرفق أوبيانات مبلّغ فيالرد. SupportsRecovery تعني أن نوع الرسالة يدعم التعافي فقط؛ لا تضمن أهلية هذه الرسالة الآن. الأنواع المفعلة هيOTP وإشعار البلاغ وSearch.Refresh، وتظل كلها خاضعة للفحص الحالي. metadata منفصلة عنإنشاءhandler، فلا تنشأاعتماداته أثناءGET أوعندرفضنوعغيرمدعوم.

راجع المشكلة وأهلية الرسالة، واحصل علىCSRF حديث ثمأرسل POST `/api/v1/admin/operations/outbox/{messageId}/retry`:

```json
{
  "rowVersion": "base64 from the metadata page",
  "reason": "Reviewed transient SMTP failure after correcting local service availability"
}
```

المتوقع204 فقط عندFailed مؤهلة ونسخة حالية وباقي ميزانية التعافي. تصيرPending معAttempts=0 وRecoveryAttempts تزيد1 وAudit واحد بالفاعل والهدف والسبب وFailed→Pending والقيم المعتمدة. لا إرسال فيطلبRetry نفسه؛ العامل سيعيد التحقق قبل التنفيذ. احفظ السبب تشغيليًا دون أسرار. نفسالنسخة بعدنجاحها409، والسبب الفارغ/نسخة غيرصالحة400، وغيابCSRF400. العميل أوالتاجر403، والمجهول401؛ سحبصلاحية Admin يمنع الطلب حتىمعجلسةقديمة.

لتجربةDead-letter استخدم بيئةاختبار معزولة وعطّل SMTP الخاص بها ثمشغّل العامل؛ الفشل العابر يحاولحتى10، أوحمولةغيرصالحةتصبحFailed بكودmessage.invalid. أصلح العطل ثمراجعالصفحة. لا يمكنإعادةOTP منتهية/ملغاة/مقفولة أوإشعارمقبول، حتىلوكانتFailed. اختباراتSQL الآلية تثبتrollback بعدSave حقيقية ومنافسةنسختين وقبولواحدةفقط. لا تعدّلبياناتالتطبيق الأصلية لافتعالالفشل.

قبول SMTP ومعاملة SQL منفصلان. فقد إقرار البريد أوفشل حفظ علامة قبوله قد يكرر البريد الخارجي، كما تثبت اختبارات Mailpit؛ لا exactly-once أوضمان وصول صندوق المستلم. نجاح قرار HTTP لا يعني تسليم البريد. لا مبلّغ أوملاحظة خاصة أوسبب إدارة أومرفق في محتوى إشعار التاجر.

## Audit المسموح

السجل الصريح يحتفظ بالعملية والفاعل والهدف والسبب والوقت، والـinterceptor يُثريه بالقيم قبل وبعد دون نسخه مرتين. المراجع وأهلية المحتوى والأسعار والتوافر واتصالات المتجر العامة وموقع الفرع ومواعيده لها قوائم سماح محددة في وحداتها. وجود اللوجو قيمة منطقية؛ لا مفاتيح ملفات. Identity تلتقط نوع الحساب وحالته وتأكيده فقط، وReports تلتقط Status فقط. لا password أوOTP أوToken أوProtectedPayload أومبلّغ أوnote أومرفق خاص، ولا تسلسلEntity/Request كاملًا.

قارئات Audit القائمة للإدارة ترجع PreviousValues وCurrentValues للمنتجات والتاجر والمتجر/الفرع. السجلات القديمة تظل صالحة بقيم إضافية null. لا API لتعديل Audit. فشل SQL أوتعارض RowVersion يرجع التغيير وسجله معًا. أسباب مراجعة البلاغ الخاصة لا تضيفها هذه المرحلة إلىDTO تشغيلي عام.

## إعادة تنفيذ اختبارات SQL المعزولة

استخدم اتصال اختبار إلىDatabase=master على خادم SQL/FTS معزول. Fixture تنشئ قواعد عشوائية مملوكة لها، ولا ترحّل قاعدة التطبيق الأصلية. لا in-memory fallback. مثال تشغيل من جذر المستودع بعدRestore/Build:

```powershell
& ./tmp/security-dotnet10/sdk-10.0.405/dotnet.exe test backend/HawalekNow.slnx --configuration Release --no-build --no-restore --filter 'FullyQualifiedName~OutboxAtomicityTests|FullyQualifiedName~OutboxRecoveryTests|FullyQualifiedName~ReportNotificationTests|FullyQualifiedName~AuditInterceptorTests|FullyQualifiedName~AnalyticsCaptureTests'
```

النتائج المتوقعة تشمل rollback بعدSave حقيقية، وحفظ نية واحدة بعد فقد إقرارCommit وإعادة المحاولة المتزامنة، واستئنافlease بعدrestart، واستنفاد poison budget، ورفضOTP منتهية، وحجب البيانات، ومرات حفظ فعلية فقط. هذا تشغيل متأثر ولا يساوي اختبارات الحل الكاملة. فحوص Docker والتخزين تنسب إلىرأس وبيئة تشغيلها؛ غياب engine محلية لا يسجلPassed.

## Correlation والسجلات المنظمة

أرسل `X-Correlation-ID: p08-local-review` بمعرّف آمن من1 إلى64 حرف ASCII أو رقم أو`_` أو`-`، دون أسرار أوبيانات أشخاص. المدخل غيرالصالح يستبدل بمعرّف مولد؛ القيمة الفعلية ترجع فيHeader وProblemDetails. نية Outbox الجديدة تحفظ المعرّف داخل نفس المعاملة، ويستخدمه العامل فيScope مختلفة معMessageId ثابت وAttempt لكل محاولة. النوايا المنشأة منchange interceptor تتبعه أيضًا.

تجربة المسار الفعلي: جهّز بلاغًا UnderReview باتباعP07 ثم راجعه كـAdmin إلىResolved معrowVersion وreason وCSRF وheader أعلاه. قرارHTTP200 لا يعني إرسال البريد. منقراءةmetadata للإدارة خذid الرسالة، وابحث فيConsole JSON عنCorrelationId أوMessageId. اختباراتCI تستخدم Hangfire حقيقية وMailpit، وتُفشل النقل مرة قبلSMTP ثمتعيده بعدتقدمTimeProvider؛ المتوقع Retry بالمحاولة1 ثمCompleted بالمحاولة2، وعلامة قبولSMTP فيSQL وبريد واحد فيتلكالحالة المحددة. اختبارSMTP lost-ACK مستقل يثبت أنالتكرار الخارجي يظل ممكنًا.

الـConsole تصدر JSON لكلحدث، مع schemas مغلقة. مثال آمن لخصائص حدث نهائي:

```json
{
  "SourceContext": "HawalekNow.Infrastructure.Shared.Messaging.OutboxPump",
  "CorrelationId": "p08-local-review",
  "MessageId": "018f62b0-cf78-7445-8687-52c2ef10d719",
  "Attempt": 1,
  "Outcome": "Retry",
  "FailureCode": "delivery.failed",
  "ElapsedMilliseconds": 12.5
}
```

النتائج محدودة إلىCompleted/Suppressed/Retry/DeadLetter/LeaseLost/Canceled/Failed؛ أكوادالفشل none/message.invalid/delivery.failed/delivery.exhausted. LeaseLost تعني أنACK القديمة لم تعدل المالكالجديد، وليست إعلان نجاح. Canceled تحفظ lease حتىالتعافي وتعيد نفسالإلغاء. Failed قد تعني أنحفظ النتيجة نفسه فشل؛ راجع الحالة منSQL الآمنة. المدة منStopwatch وليست محتوى الطلب أووقته المرسل.

لاKind أوSubjectId أوProtectedPayload أوEmail أوOTP أوToken أوreason أوrequest/response serialization أوexception فيسجلاتالعامل. الحقول الإضافية والمصادر والأنواع والقيم غيرالمسموحة ترفض منsink. PipelineStarted/Measured/Completed تحتفظ بسلوكPerformanceBehavior والإلغاء والأخطاء؛ Logger كلHost مستقلة ولايتغيرLog.Logger العام.

الرسائل القديمة ذاتCorrelationId=null تستخدمfallback آمنة عند المعالجة، ولايعاد ملء تاريخها أوادعاء معرفة طلبها الأصلي. MessageId يظل وسيلة ربط محاولاتها. Retry الإدارية تحافظ علىCorrelation النية الأصلية؛ استخدمMessageId لربط قرار التشغيل وAudit بالمعالجة. لا منصة logs أوsink خارجية جديدة.

## OpenAPI وScalar وPostman

عندDevelopment افتح `/scalar/v1` أو`/openapi/v1.json`. تظهر7مساراتP08 للتحليلات والزائر وأرقامالمالك وتشغيلالإدارة والتعافي، معCSRF وCorrelation وProblemDetails الحالية. لاوثائق عامة فيProduction وفقالبوابة القائمة.

استورد [Collection P08](postman/HawalekNow.P08.postman_collection.json) و[بيئة Local](postman/HawalekNow.P08.Local.postman_environment.json). الـ27 طلبًا أمثلة مقصودة وليست تجربة شخصية منفذة. املأ المعرفات والحسابات الاختبارية الفارغة، واحتفظ بـcookie jar، وشغّل المجلدات بالتسلسل المقصود. سكربت عام يرفضhost غيرlocalhost/127.0.0.1 أوHTTP أوCorrelation غيرآمنة، ويحصل علىCSRF جديدة قبل الكتابة. لاSecrets مشحونة أوconsole logging للرموز.

طلبNew view ينشئEventId جديدة، وReplay يستعمل نفسالمعرفة؛ distinct inside-window يستخدم معرفًا جديدًا ليختبرSuppressedReports. طلبat/after30minutes يتطلب الانتظار فعليًا؛ لاtimestamp عميل للتحايل. التسجيل ثمOTP ثمLogin فينفسjar يثبت فصل التاريخ عندالتجربة، والحفظالمتكرر وإزالته وإعادته يوضحالفارق بينالتراكمي والحالي. مجلدMerchant يحتاج مالكالهدف؛ ومجلدAdmin يتطلبAdmin مستقلة. لاRetry تلقائية لأولصف؛ افحص الرسالة ثماملأmessageId/messageRowVersion عمدًا.

`node backend/postman/verify-p08.cjs` يتحقق منالشكل والسكربتات والحراسة وCSRF المحاكية والـIDs والSecrets الفارغة فقط. الاختبارات الفعلية للـHTTP وSQL وHangfire وSMTP منفصلة ومنسوبة لرؤوسCI. الشرح التعليمي والتجربة الشخصية وLearning البشرية ليستPassed.
