# تشغيل وتجربة P08

P08 Done/Approved تقنيًا وفق D034، وPR16 Merged/Closed بعد بوابات الإغلاق وCI main على SHA الدمج 24de586ecc1ac51d88a0c33a640546e672235d16. [الإيصال](../planning/phase-08/MERGE_RECEIPT.md) يحفظ الوقائع، وتسليم P09 Ready وP09 NotStarted وغير مأذونة. التجربة والشرح Deferred وLearning البشرية Pending؛ لا اعتماد إنتاج شامل. حالة كل خطوة ورأس تحققها في [ملفات المرحلة](../planning/phase-08/steps/S09.md)، والمحاولات في [السجل المنفصل](../planning/phase-08/ATTEMPTS.md).

## تجهيز البيئة

استخدم SDK10.0.405 و.NET/ASP.NET10.0.16 المعزولتين أوصور CI المثبتة. المضيف العام القديم لا يُعتبر مصححًا. لا تغير PATH أوتثبت SDK عامة ضمن هذه التجربة. Word و Seed وتراخيصها والبيانات والـ volumes والفروع و TARGET_SCHEDULE محفوظة.

التجهيز التجاري يتبع [P05](PRODUCT_OPERATIONS.md) و[P07](P07_OPERATIONS.md): حساب تاجر مؤكد ومعتمد، ومتجر وفرع ومنتج منشور له صورة و listing صالحان، وعميل مؤكد، و Admin مستقل. البريد Mailpit للتطوير فقط؛ الإنتاج غير متحقق.

كل عمليات الكتابة تحتاج HTTPS و Cookie الجلسة عند طلب الصلاحية، و X-CSRF-TOKEN صالحًا من GET `/api/v1/identity/csrf`. احتفظ بـ Cookie jar وحدّث CSRF بعد تغير المستخدم. Validation و ProblemDetails الحالية محفوظتان، دون errors لكل حقل. Scalar متاحة في Development فقط على `/scalar/v1` و OpenAPI على `/openapi/v1.json`.

## زائر مجهول ثم حساب جديد

1. افتح Cookie jar جديدة بلا جلسة. نفذ GET `/api/v1/analytics/visitor` عبر HTTPS. المتوقع 204 مع Cookie تحليلات عشوائية محمية و HttpOnly/Secure/SameSite Strict و Cache-Control:no-store. لا يرجع Anonymous ID في Body.
2. احصل على CSRF ثم أرسل POST `/api/v1/analytics/events` بالمثال التالي، واستبدل `productId` بمعرّف منتج عام. أنشئ EventId واحدًا لكل تفاعل واحتفظ به عند إعادة إرسال **نفس** التفاعل.

```json
{
  "eventId": "018f62b0-cf78-7445-8687-52c2ef10d719",
  "eventType": "ProductView",
  "targetType": "Product",
  "targetId": "productId"
}
```

المتوقع 204. لا ترسل UserId أو MerchantId أو VisitorId؛ الحقول الزائدة ترفض 400 بالشكل الآمن الحالي. قبل تجهيز Cookie صالحة، طلب الزائر يرجع 400. Cookie تالفة أومنتهية لا تُقبل كهوية؛ GET visitor ينشئ أخرى. لا IP أو fingerprinting أو بيانات جهاز في Events، وتصفية bot/crawler/spider تقريبية فقط.

3. في نفس Cookie jar سجّل عميلًا من مسارات P02 ثم أكد OTP وسجّل الدخول. التسجيل وحده لا يصدر جلسة؛ اتبع عقد الهوية الحالي. عند الدخول تحذف Cookie التحليلات. أرسل تفاعلًا جديدًا بعد تجديد CSRF.
4. المتوقع بقاء القياس المجهول القديم كما هو، وقياس جديد تحت نطاق الحساب، دون جدول ربط أوترحيل أو backfill. حتى EventId إذا أعيد استخدامه بعد الدخول يحفظ كمفتاح استقبال مختلف خاص بالفاعل؛ لا يحفظ EventId الخام للربط بين التاريخين. الواجهة المستقبلية يجب أن تتخلص من طابور أحداث الزائر القديم عند تغير الجلسة.

الطلب يرجع 204 دون بيانات زوار. زيارات التاجر المسجل لهدفه تستبعد، لكن الزائر الذي يمسح Cookie أوالتاجر الذي يزور وهو غير مسجل يظهر كهوية مجهولة جديدة؛ الأرقام ليست إثباتًا لأشخاص فريدين أوشراء أواتصال مكتمل.

## تعريف الأحداث ومصدرها

| الحدث | الهدف | نقطة احتسابه |
|---|---|---|
| SearchImpression | Product | تقرير الواجهة عن ظهور المنتج فعلًا في نتائج البحث |
| ProductView | Product | تقرير الواجهة عن عرض صفحة المنتج |
| StoreView | Store | تقرير الواجهة عن عرض صفحة المتجر |
| Phone | Product أو Store | تقرير نقرة زر الاتصال في سياق الهدف |
| WhatsApp | Product أو Store | تقرير نقرة زر WhatsApp في سياق الهدف |
| ProductSave | Product | إضافة جديدة فعلية في Favorites، داخل معاملتها |
| StoreSave | Store | إضافة جديدة فعلية في Favorites، داخل معاملتها |

GET للبحث أوصفحة عامة لا يسجل قياسًا تلقائيًا، ورجوع نتيجة من السيرفر لا يثبت رؤيتها على الشاشة. تعيد العقود المالكة التحقق من أهلية الهدف ومتجره. لا Directions ضمن إحصاءات التاجر، ولا يسمح للعميل بإرسال أحداث الحفظ. إعادة PUT لمفضلة موجودة لا تزيد عدد الحفظ؛ الإزالة ثم الإضافة تزيد العدد التراكمي مرة أخرى. المفضلات الحالية هي صفوف الحالة القائمة، وتختلف عن مرات الحفظ منذ بدء الالتقاط في P08. لا تختلق هذه المرحلة أحداثًا تاريخية للمفضلات القديمة.

## نوافذ التكرار

| النوع | المفتاح | النافذة |
|---|---|---|
| ProductView و StoreView | الفاعل المستعار + نوع الهدف + الهدف + النوع | 30 دقيقة من آخر حدث محتسب |
| Phone و WhatsApp | المفتاح نفسه مع فصل نوع النقرة | 10 ثوانٍ للنقر السريع |
| SearchImpression | receipt خاصة بالفاعل و EventId لكل ظهور مستقل | إعادة إرسال نفس الظهور فقط؛ الظهور الجديد في بحث جديد لا يأخذ نافذة المشاهدة |
| ProductSave و StoreSave | تغير صف المفضلة تحت قفل الحساب | لا نافذة زمنية؛ الإزالة ثم الإضافة عملية حفظ جديدة |

الحد نصف مفتوح: قبل 30 دقيقة بمقدار tick تُستبعد المشاهدة، وعند 30 دقيقة تُقبل. التقرير المستبعد لا يمد النافذة. Counted=false يعني تقريرًا جديدًا استبعدته النافذة؛ إعادة إرسال نفس EventId لا تنشئ صفًا ثانيًا أصلًا، فلا يساوي عدد المستبعدات عدد كل طلبات HTTP المعادة. جرب نفس الزائر على نفس الهدف، ثم هوية/هدفًا/نوعًا آخر؛ المفاتيح منفصلة. لا client timestamp.

التحقق الآلي يستخدم TimeProvider و SQL فعلية عندالحدود، ويعيد Host مع Cookie jar و key ring ملفية محفوظتين. فقد key ring أوحذف Cookie يغير الهوية المجهولة؛ لا fingerprinting لاسترجاعها.

## أرقام التاجر

سجل الدخول بالتاجر المالك ثم نفذ GET `/api/v1/me/analytics/stores/{storeId}` و GET `/api/v1/me/analytics/stores/{storeId}/products?page=1&pageSize=20`. الصلاحية VerifiedMerchantSetup مع إعادة فحص الحساب والملكية وحالة ملف التاجر داخل الوصول إلى SQL. المتجر الآخر 404، والعميل أو Admin403، والمجهول 401. لا UserId في الطلب يغير المالك ولاهوية زائر في الرد.

Counts ترجع SearchImpressions و ProductViews و StoreViews و PhoneClicks و WhatsAppClicks و ProductSaves و StoreSaves للأحداث المحتسبة، و SuppressedReports للتقارير الجديدة المستبعدة بالنافذة. الملخص يشمل نقرات منتجات المتجر والمتجر نفسه؛ صف المنتج يشمل تفاعلات ذلك المنتج فقط. لا Directions. CurrentProductFavorites و CurrentStoreFavorites منحالة Favorites الحالية؛ قدتوجد مفضلةقديمة دونحدثحفظ P08.

مثال متوقع: نفس الزائر يرسل ProductView بمعرّفين خلالدقيقة ⇒ProductViews=1 و SuppressedReports=1. إعادة إرسال نفس EventId لا تزيد أيعدد. إزالة مفضلة ثمالحفظ مرتين ⇒ProductSaves تزيد 1 و CurrentFavorites تزيد 1 فقط. بعدإزالةالحفظ، العددالتراكمي يبقى والحالي ينقص. صفحتاالمنتجات تشملا Draft/Hidden/Trash المملوكة دونأسبابإداريةخاصة، معحد 50 وترتيب createdAt نزولًا ثم Id. المحذوفنهائيًا يغيب من الصفحة وتبقىأحداثه ضمنإجماليالمتجر.

الأرقام مباشرة من SQL بعد Commit، دون cache أوعامل يومي. AsOf وقتإكمالالقراءة، ولايعني snapshot واحدة لكل الجداول؛ تغيرمتزامن بين عبارات SQL قد يظهر في الردالتالي. الرد No-store، ولايعرض IDs للأحداث أوالأشخاص أوتقارير فردية. تحقق S07 على رأسها مسجل فيملف الخطوة؛ التجربة الشخصية تظل Deferred.

## الأحداث والمعاملات والبريد

ReportValidated حقيقة مجال داخل Reports تصدر عند الانتقال الصحيح إلى Resolved. المعالج يستدعي عقد Notifications قبل Save، فيحفظ القرار و Audit والنية المشفرة وسجل الإشعار داخل نفس SQL transaction. الحدث لا يعرف MediatR أو SQL أو Hangfire. اعتراض Search القائم يحتفظ بنيته المختلفة دون تكرار إشعار البلاغ.

Outbox هي الموجودة منذ P02؛ أنواع الرسائل و ProtectedPayload.v1 باقية. رسائل البلاغ الجديدة تستخدم معرف نية ثابتًا، والقديمة تقرأ من ledger بمعرفها القديم. Commit حقيقية مع فقد الرد لا تعني إعادة قرار الأعمال؛ أعد قراءة الحالة والنسخة. لا تنشئ نظامًا موازيًا أوتعدّ enqueue بعد Save ضمانًا للذرية.

العامل يعالج دفعات 25، و lease دقيقتين، ومهلة معالجة 90 ثانية، وحتى 10 محاولات في الدورة. فشل حمولة غير صالحة يصبح Failed بكود message.invalid، والفشل العابر يستخدم delivery.failed، واستنفاد المحاولات بعد crash يستخدم delivery.exhausted. لا تحفظ استثناءات خام. انتهاء lease عند المحاولة العاشرة لا ينشئ محاولة حادية عشرة، و ACK من lease قديمة لا يعدّل رسالة تملكها محاولة جديدة.

خدمة التعافي تشترط Failed ونسخة صحيحة وسببًا ومعاملة مأذونة و preflight حاليًا من handler، وبحد 3 دورات تعافٍ. OTP منتهية أومقفولة أوحساب ملغى أوإشعار مقموع/مقبول لا يُعاد اعتباره صالحًا. تغيير حالة الرسالة و Audit يتراجعان معًا. لا تستخدم UPDATE يدويًا كبديل ولا تفتح Hangfire Dashboard للعامة.

## مؤشرات الإدارة والتعافي

بحساب Admin مؤكد ونشط، نفذ GET `/api/v1/admin/operations`. المتوقع 200 مع أعداد الحسابات حسب النوع والحالة والتأكيد، والبلاغات والرسائل حسب الحالة، وعدادات Hangfire فقط. Jobs.Initialized=false تعني أن schema غير موجودة؛ القراءة لا تنشئها أوترقيها. لو العامل قائم تظهر أعداد Enqueued/Processing/Failed/Scheduled/Succeeded/Servers دون args أو تفاصيل أخطاء أوأسماء خوادم. AsOf وقت إكمال القراءات المباشرة، وليس snapshot موحدة لكل الجداول. لا cache أو Dashboard عامة.

GET `/api/v1/admin/operations/outbox?state=Failed&page=1&pageSize=20` يعرض metadata آمنة و RowVersion. الحد 50، و State واحدة من Pending/Processing/Sent/Suppressed/Failed بالحروف نفسها؛ numeric/unknown400. الأنواع غيرالمسجلة unsupported والأخطاء غير المسموحة delivery.unknown. لا SubjectId أو ProtectedPayload أو OTP أومرفق أو بيانات مبلّغ في الرد. SupportsRecovery تعني أن نوع الرسالة يدعم التعافي فقط؛ لا تضمن أهلية هذه الرسالة الآن. الأنواع المفعلة هي OTP وإشعار البلاغ و Search.Refresh، وتظل كلها خاضعة للفحص الحالي. metadata منفصلة عنإنشاء handler، فلا تنشأاعتماداته أثناء GET أوعندرفضنوعغيرمدعوم.

راجع المشكلة وأهلية الرسالة، واحصل على CSRF حديث ثمأرسل POST `/api/v1/admin/operations/outbox/{messageId}/retry`:

```json
{
  "rowVersion": "base64 from the metadata page",
  "reason": "Reviewed transient SMTP failure after correcting local service availability"
}
```

المتوقع 204 فقط عند Failed مؤهلة ونسخة حالية وباقي ميزانية التعافي. تصير Pending مع Attempts=0 و RecoveryAttempts تزيد 1 و Audit واحد بالفاعل والهدف والسبب و Failed→Pending والقيم المعتمدة. لا إرسال فيطلب Retry نفسه؛ العامل سيعيد التحقق قبل التنفيذ. احفظ السبب تشغيليًا دون أسرار. نفس النسخة بعدنجاحها 409، والسبب الفارغ/نسخة غيرصالحة 400، وغياب CSRF400. العميل أوالتاجر 403، والمجهول 401؛ سحبصلاحية Admin يمنع الطلب حتى مع جلسةقديمة.

لتجربة Dead-letter استخدم بيئةاختبار معزولة وعطّل SMTP الخاص بها ثمشغّل العامل؛ الفشل العابر يحاولحتى 10، أوحمولةغيرصالحةتصبح Failed بكود message.invalid. أصلح العطل ثمراجعالصفحة. لا يمكنإعادة OTP منتهية/ملغاة/مقفولة أوإشعارمقبول، حتىلوكانت Failed. اختبارات SQL الآلية تثبت rollback بعد Save حقيقية ومنافسةنسختين وقبولواحدةفقط. لا تعدّلبيانات التطبيق الأصلية لافتعالالفشل.

قبول SMTP ومعاملة SQL منفصلان. فقد إقرار البريد أوفشل حفظ علامة قبوله قد يكرر البريد الخارجي، كما تثبت اختبارات Mailpit؛ لا exactly-once أو ضمان وصول صندوق المستلم. نجاح قرار HTTP لا يعني تسليم البريد. لا مبلّغ أوملاحظة خاصة أوسبب إدارة أومرفق في محتوى إشعار التاجر.

## Audit المسموح

السجل الصريح يحتفظ بالعملية والفاعل والهدف والسبب والوقت، والـ interceptor يُثريه بالقيم قبل وبعد دون نسخه مرتين. المراجع وأهلية المحتوى والأسعار والتوافر واتصالات المتجر العامة وموقع الفرع ومواعيده لها قوائم سماح محددة في وحداتها. وجود اللوجو قيمة منطقية؛ لا مفاتيح ملفات. Identity تلتقط نوع الحساب وحالته وتأكيده فقط، و Reports تلتقط Status فقط. لا password أو OTP أو Token أو ProtectedPayload أومبلّغ أو note أومرفق خاص، ولا تسلسل Entity/Request كاملًا.

قارئات Audit القائمة للإدارة ترجع PreviousValues و CurrentValues للمنتجات والتاجر والمتجر/الفرع. السجلات القديمة تظل صالحة بقيم إضافية null. لا API لتعديل Audit. فشل SQL أوتعارض RowVersion يرجع التغيير وسجله معًا. أسباب مراجعة البلاغ الخاصة لا تضيفها هذه المرحلة إلى DTO تشغيلي عام.

## إعادة تنفيذ اختبارات SQL المعزولة

استخدم اتصال اختبار إلى Database=master على خادم SQL/FTS معزول. Fixture تنشئ قواعد عشوائية مملوكة لها، ولا ترحّل قاعدة التطبيق الأصلية. لا in-memory fallback. مثال تشغيل من جذر المستودع بعد Restore/Build:

```powershell
& ./tmp/security-dotnet10/sdk-10.0.405/dotnet.exe test backend/HawalekNow.slnx --configuration Release --no-build --no-restore --filter 'FullyQualifiedName~OutboxAtomicityTests|FullyQualifiedName~OutboxRecoveryTests|FullyQualifiedName~ReportNotificationTests|FullyQualifiedName~AuditInterceptorTests|FullyQualifiedName~AnalyticsCaptureTests'
```

النتائج المتوقعة تشمل rollback بعد Save حقيقية، وحفظ نية واحدة بعد فقد إقرار Commit وإعادة المحاولة المتزامنة، واستئناف lease بعد restart، واستنفاد poison budget، ورفض OTP منتهية، وحجب البيانات، ومرات حفظ فعلية فقط. هذا تشغيل متأثر ولا يساوي اختبارات الحل الكاملة. فحوص Docker والتخزين تنسب إلىرأس وبيئة تشغيلها؛ غياب engine محلية لا يسجل Passed.

## Correlation والسجلات المنظمة

أرسل `X-Correlation-ID: p08-local-review` بمعرّف آمن من 1 إلى 64 حرف ASCII أو رقم أو`_` أو`-`، دون أسرار أو بيانات أشخاص. المدخل غيرالصالح يستبدل بمعرّف مولد؛ القيمة الفعلية ترجع في Header و ProblemDetails. نية Outbox الجديدة تحفظ المعرّف داخل نفس المعاملة، ويستخدمه العامل في Scope مختلفة مع MessageId ثابت و Attempt لكل محاولة. النوايا المنشأة من change interceptor تتبعه أيضًا.

تجربة المسار الفعلي: جهّز بلاغًا UnderReview باتباع P07 ثم راجعه كـ Admin إلى Resolved مع rowVersion و reason و CSRF و header أعلاه. قرار HTTP200 لا يعني إرسال البريد. من قراءة metadata للإدارة خذ id الرسالة، وابحث في Console JSON عن CorrelationId أو MessageId. اختبارات CI تستخدم Hangfire حقيقية و Mailpit، وتُفشل النقل مرة قبل SMTP ثمتعيده بعد تقدم TimeProvider؛ المتوقع Retry بالمحاولة 1 ثم Completed بالمحاولة 2، وعلامة قبول SMTP في SQL وبريد واحد فيتلكالحالة المحددة. اختبار SMTP lost-ACK مستقل يثبت أنالتكرار الخارجي يظل ممكنًا.

الـ Console تصدر JSON لكلحدث، مع schemas مغلقة. مثال آمن لخصائص حدث نهائي:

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

النتائج محدودة إلى Completed/Suppressed/Retry/DeadLetter/LeaseLost/Canceled/Failed؛ أكوادالفشل none/message.invalid/delivery.failed/delivery.exhausted. LeaseLost تعني أن ACK القديمة لم تعدل المالكالجديد، وليست إعلان نجاح. Canceled تحفظ lease حتىالتعافي وتعيد نفسالإلغاء. Failed قد تعني أنحفظ النتيجة نفسه فشل؛ راجع الحالة من SQL الآمنة. المدة من Stopwatch وليست محتوى الطلب أووقته المرسل.

لا Kind أو SubjectId أو ProtectedPayload أو Email أو OTP أو Token أو reason أو request/response serialization أو exception فيسجلات العامل. الحقول الإضافية والمصادر والأنواع والقيم غير المسموحة ترفض من sink. PipelineStarted/Measured/Completed تحتفظ بسلوك PerformanceBehavior والإلغاء والأخطاء؛ Logger كل Host مستقلة ولايتغير Log.Logger العام.

الرسائل القديمة ذات CorrelationId=null تستخدم fallback آمنة عند المعالجة، ولايعاد ملء تاريخها أو ادعاء معرفة طلبها الأصلي. MessageId يظل وسيلة ربط محاولاتها. Retry الإدارية تحافظ على Correlation النية الأصلية؛ استخدم MessageId لربط قرار التشغيل و Audit بالمعالجة. لا منصة logs أو sink خارجية جديدة.

## OpenAPI و Scalar و Postman

عند Development افتح `/scalar/v1` أو`/openapi/v1.json`. تظهر 7 مسارات P08 للتحليلات والزائر وأرقام المالك وتشغيلالإدارة والتعافي، مع CSRF و Correlation و ProblemDetails الحالية. لاوثائق عامة في Production وفقالبوابة القائمة.

استورد [Collection P08](postman/HawalekNow.P08.postman_collection.json) و[بيئة Local](postman/HawalekNow.P08.Local.postman_environment.json). الـ 27 طلبًا أمثلة مقصودة وليست تجربة شخصية منفذة. املأ المعرفات والحسابات الاختبارية الفارغة، واحتفظ بـ cookie jar، وشغّل المجلدات بالتسلسل المقصود. سكربت عام يرفض host غير localhost/127.0.0.1 أو HTTP أو Correlation غيرآمنة، ويحصل على CSRF جديدة قبل الكتابة. لا Secrets مشحونة أو console logging للرموز.

طلب New view ينشئ EventId جديدة، و Replay يستعمل نفس المعرّف؛ distinct inside-window يستخدم معرفًا جديدًا ليختبر SuppressedReports. طلب at/after30minutes يتطلب الانتظار فعليًا؛ لا timestamp عميل للتحايل. التسجيل ثم OTP ثم Login في نفس jar يثبت فصل التاريخ عندالتجربة، والحفظالمتكرر وإزالته وإعادته يوضحالفارق بينالتراكمي والحالي. مجلد Merchant يحتاج مالكالهدف؛ ومجلد Admin يتطلب Admin مستقلة. لا Retry تلقائية لأولصف؛ افحص الرسالة ثماملأ messageId/messageRowVersion عمدًا.

`node backend/postman/verify-p08.cjs` يتحقق من الشكل والسكربتات والحراسة و CSRF المحاكية والـ IDs وال Secrets الفارغة فقط. الاختبارات الفعلية للـ HTTP و SQL و Hangfire و SMTP منفصلة ومنسوبة لرؤوس CI. الشرح التعليمي والتجربة الشخصية و Learning البشرية ليست Passed.
