# تقرير تسليم P08

Status: Done
Authorization: D033
AcceptanceDecision: D034
ApprovalDate: 2026-12-15
ReviewedHead: efe261bbff0d063aaff51843ed19e97fe2d1ebfe
UserApproval: Approved
ReviewStatus: Approved
V4: Approved
DeliverySourceHead: 26c7fca5291c48185774a0d0cb732b42e673ee13

P08 S01–S09 **Done/Approved تقنيًا وفق D034**، و[PR16](https://github.com/mohamedfathy5242420-cloud/HawalekNow/pull/16) **Merged/Closed** بـSquash عند 24de586ecc1ac51d88a0c33a640546e672235d16. نجحت [CI رأس الإغلاق](https://github.com/mohamedfathy5242420-cloud/HawalekNow/actions/runs/49560970155) و[CI main](https://github.com/mohamedfathy5242420-cloud/HawalekNow/actions/runs/49566625164) على رأسيهما الفعليين، كل منهما 1077 اختبارًا بلا فشل أوتخطٍ مع التدقيق والبناء وFormat وDocker والبوابات. [الإيصال الفعلي](MERGE_RECEIPT.md) يحفظ main المتطابقة والفروع والحدود؛ تسليم P09 Ready وP09 NotStarted وغير مأذونة. التجربة والشرح Deferred وLearning البشرية Pending. التفاصيل والأدلة الأقدم التالية محفوظة برؤوسها الأصلية.

## اللي اتنفذ

| الخطوة | النتيجة |
|---|---|
| S01 | ReportValidated حدث مجال فعلي بعد مراجعة صحيحة إلى Resolved. معالجه يستدعي عقد Notifications ببيانات محدودة داخل معاملة المراجعة، من غير SQL أو MediatR أو Hangfire في Domain. |
| S02 | نفس Outbox القائمة تحفظ نية الإشعار المشفرة و ledger والقرار و Audit في معاملة واحدة. نية البلاغ الجديدة ثابتة بـ ReportId، والقديمة متوافقة. SQL فعلية اختبرت rollback وفقد Commit ACK وإعادة المحاولة المتزامنة. |
| S03 | Worker بمحاولات محدودة، lease و fencing، timeout وتعافي بعد crash، ورسائل سامة و Dead-letter. لا محاولة حادية عشرة بعد crash في العاشرة؛ التعافي اليدوي المؤهل بحد 3 دورات. |
| S04 | Audit Service و Interceptor يثريان السجل الصريح بقيم مسموحة قبل وبعد، من غير تكراره. الفاعل والهدف والسبب والوقت محفوظون مع التغيير، والخصوصية بقوائم سماح داخل الوحدات المالكة. |
| S05 | التقاط SearchImpression و ProductView و StoreView و Phone/WhatsApp للمسجل والزائر، وحفظ المنتجات والمتاجر من التغير الفعلي للمفضلة. الهوية والملكية من السياق الموثوق والعقود. |
| S06 | منع التكرار في SQL عبر الـ restart والتزامن، مع TimeProvider واختبارات قبل الحد وعنده وبعده. المشاهدات 30 دقيقة والنقرات 10 ثوانٍ؛ الظهور والحفظ لهما قواعد مستقلة. |
| S07 | إجماليات وصفحات منتجات للتاجر المالك فقط، مباشرة من SQL الملتزمة بلا تجميع يومي أو cache. لا بيانات زائر أو تفاصيل نشاط فردي في الرد. |
| S08 | مؤشرات حسابات وبلاغات ورسائل و Jobs للإدارة، و metadata آمنة وصفحات Outbox، وإعادة محاولة محمية بـ Admin حالية و CSRF ونسخة وسبب و Audit ذري. GET لا ينشئ اعتمادات العامل أو Hangfire schema. |
| S09 | JSON logs منظمة و schemas مغلقة، و Correlation محفوظة مع النية ومتبعة في العامل. المسار HTTP→حدث مجال→Outbox→Hangfire→Mailpit اختُبر فعليًا مع فشل ثم Retry، وإلغاء و poison و LeaseLost وحجب الأسرار. |

Analytics تملك القياس والتجميع، و Catalog/Merchants/Favorites/Identity/Reports تحتفظ بملكية بياناتها. التواصل بعقود صريحة وحقائق بدائية، من غير Entities أو تنفيذ وحدة عابر أو Admin Module. تفاصيل الحدود والمعاملات في [التصميم](DESIGN.md)، والتنظيم في [فهرس الملفات](FILES.md). كل طلب ومعالج و validator ومدخل HTTP منفصل باسمه؛ اختبارات RequestHandlerLayoutTests والمعمارية الأصلية لم تتخفف.

## المسارات والصلاحيات

كل المسارات تحت`/api/v1`، والكتابة تحتاج HTTPS و CSRF حديثة. Validation و ProblemDetails بنفس العقد الآمن، من غير errors لكل حقل.

| المسار | الصلاحية والسلوك |
|---|---|
| GET `analytics/visitor` | يجهز Cookie زائر عشوائية محمية و HttpOnly/Secure/SameSite Strict عبر HTTPS، بلا ID في Body. |
| POST `analytics/events` | زائر بـ Cookie صالحة أو جلسة حالية؛ يقبل eventId/eventType/targetType/targetId فقط. لا UserId/MerchantId/visitorId/timestamp أو save event عميل. |
| GET `me/analytics/stores/{storeId}` | VerifiedMerchantSetup، مع إعادة فحص الحساب والملكية داخل الوصول للبيانات. |
| GET `me/analytics/stores/{storeId}/products` | صفحة المالك، حجم 20 وأقصى 50؛ تشمل draft/hidden/trash المملوكة، والمحذوف نهائيًا يغيب من الصفحة. |
| GET `admin/operations` | Admin مؤكدة ونشطة حاليًا؛ أعداد حسابات وبلاغات ورسائل و Jobs فقط. |
| GET `admin/operations/outbox` | Admin حالية؛ حالات محددة وصفحات بحد 50، بلا SubjectId/Payload أو OTP أو بيانات بلاغ خاصة أو job args/exception. |
| POST `admin/operations/outbox/{id}/retry` | Admin حالية و rowVersion8bytes وسبب و CSRF و quota، Failed مؤهلة من handler تدعم التعافي. stale/ineligible409؛ تغيير الحالة و Audit معًا. |

غير المالك 404، والدور غير المسموح 403، والمجهول 401 عند طلب الصلاحية. غياب CSRF400، والصلاحية الحالية تتراجع حتى مع جلسة قديمة. Hangfire Dashboard غير معروضة. Scalar و OpenAPI في Development فقط، و Postman الجديدة فيها 27 طلبًا بحراسة local HTTPS و Correlation و CSRF وأسرار افتراضية فارغة.

## تعريف الأرقام والهوية

ظهور البحث تقرير صريح من الواجهة المستقبلية عن ظهور المنتج فعليًا؛ رجوع GET أو search لا يثبت الرؤية ولا يسجلها تلقائيًا. ProductView/StoreView تقارير عرض صفحة، و Phone/WhatsApp نقرات أزرار، وليست شراءً أواتصالًا مكتملًا. لا Directions. زيارات التاجر المسجل لهدفه تستبعد، وتصفية bots تقريبية فقط.

الزائر له Cookie عشوائية محمية لمدة 90 يومًا، بلا IP أو fingerprinting. الحساب من الجلسة معفحصه الحالي. عند Login تحذف Cookie ويتغير نطاق القياس، وتظل الصفوف المجهولة كماهي بلا جدول ربط أودمج لاحق. حتى receipt إعادة الإرسال خاصة بنطاق الفاعل، فلايحفظ EventId خام يصل التاريخين. مسح Cookie أوفقد key ring يخلقهوية مجهولة جديدة؛ الأرقام ليست عدد أشخاص فريدين.

| النوع | منع التكرار ومعنى الرقم |
|---|---|
| ProductView/StoreView | الفاعل المستعار+نوع الهدف+الهدف+النوع،30 دقيقة منآخر حدث محتسب. قبلالحد يستبعد، وعنده وبعده يحتسب. المستبعد لايمد النافذة. |
| Phone/WhatsApp | المفتاح نفسه معفصل نوع النقرة،10 ثوانٍ للنقر السريع. |
| SearchImpression | لكلظهور مستقل EventId جديدة؛ إعادةنفس المعرّف لا تزيد العدد، بلاخفض ظهور بحث جديد بنافذة مشاهدة. |
| ProductSave/StoreSave | مصدرهما إضافة صف مفضلة فعلية داخل معاملتها. تكرار PUT بلا تغيير لايزيد؛ الإزالة ثم الإضافة تزيدالحفظ التراكمي مرة جديدة. |

Counted=false هو تقرير جديد استبعدته النافذة. إعادة نفس EventId لا تنشئصفًا ثانيًا أصلًا، فلايساوي SuppressedReports كل طلبات HTTP المعادة. مراتالحفظ تراكمية منذبدء P08، و CurrentFavorites حالة حالية قدتشملمفضلات أقدم بلا حدث P08 مختلق. ملخص المتجر يجمع نقرات منتجاته والمتجر؛ صف المنتج لهذا المنتج فقط. إجماليات المتجر تحتفظ بأحداث منتج حُذف نهائيًا. AsOf وقتإكمالالقراءات، وليس snapshot شاملة؛ تغيرمتزامن بين عبارات SQL قد يظهر في الردالتالي، من غيرتأخيرعامل أوتجميع يومي.

## المعاملات والتشغيل والخصوصية

حدث المجال حقيقة داخل عملية الأعمال، و Outbox نية معالجة مؤجلة، و Analytics قياس تفاعل؛ لايحل أيمنهم محل Audit. حدث البلاغ يستهلك قبل Save داخل UoW المراجعة، ولايرسل البريد داخل المعاملة. اعتراض Search يحتفظ بأثره المختلف، من غيرمضاعفة الإشعار. لايُقبل enqueue بعد Save كبديل للذرية.

العامل يعالج دفعات 25، و lease دقيقتين ومهلة 90 ثانية وحتى 10 محاولات. ACK قديمة لا تغير المالك الجديد. الفشل الآمن message.invalid أو delivery.failed أو delivery.exhausted؛ أكواد غريبة فيصفحة التشغيل تصبح delivery.unknown، وأنواع غير معروفة unsupported. التعافي يحل handler المطلوبة وقت Retry فقط، بقدرة معلنة SupportsRecovery وفحص أهلية حالي. OTP المنتهية أوالمقفولة أوالمستهلكة أوالمستبدلة والحساب الملغى والإشعار المقبول أوالمقموع لا يعاد اعتباره صالحًا.

Audit يسجل المعنى والفاعل والهدف والسبب والوقت وقيمًا معتمدة فقط: محتوى عام وحالة وأسعار وتوافر ومواعيد وموقع عام، و HasLogo بدل المفاتيح، وحالة الحساب وتأكيده، و Status للبلاغ فقط. لا password/OTP/token/key/payload أو reporter/note/مرفق خاص أو Entity/Request serialization. SQL rollback وتعارض RowVersion يرجعان السجل والتغيير معًا، والإثراء لا ينسخ السجل الصريح.

سجلات Pipeline و PerformanceBehavior حافظت علىسلوكها وعزل Loggers، وسجلات العامل تقتصر على MessageId و Attempt و Correlation و Outcome/FailureCode/مدة محدودة. لا Kind أو SubjectId أو Payload أو Email أو reason أو exception. الرسائل القديمة بلا Correlation تستخدم fallback آمنة دون backfill أو ادعاء معرفة طلبها التاريخي. تعافي الإدارة يحافظ على Correlation النية الأصلية، و MessageId يربط Audit التشغيل بمعالجتها.

## الحزم و Migrations والحفظ

الحزم و lockfiles و SDK لم تتغير. التحقق يستخدم SDK10.0.405 و.NET/ASP.NET10.0.16 المعزولتين أوصور CI المثبتة؛ المضيف العام القديم لم يتغير ولايعتبرمصححًا.

| Migration | التغيير |
|---|---|
| `20261213135907_P08OutboxRecoveryBudget` | عدد دورات التعافي،0 للبيانات القديمة. |
| `20261213141218_P08ApprovedAuditValues` | قيم Audit JSON nullable قبل وبعد. |
| `20261213143633_P08AnalyticsCapture` | جدول events والقيود والفهارس للالتقاط. |
| `20261214080023_P08CountedWindowIndex` | إعادةفهرسة مفلترة للمحتسبات فقط، بلا تغيير بيانات. |
| `20261214094249_P08OutboxCorrelation` | CorrelationId nullable64 للنية الجديدة، بلا backfill. |

اتجربت علىقواعد SQL/FTS عشوائية معزولة مملوكة للاختبارات، وقاعدة التطبيق الأصلية لم تُرحّل. أنواع Outbox وحمولات v1 المشفرة والبيانات القديمة محفوظة. فحص الحفظ أثبت ثبات 24 ملف SDK/حزم/CI و 24 ملف Word/Seed/تراخيص من base. TARGET_SCHEDULE.md ظلت untracked و unstaged دونتعديل من العمل. لم يحدث reset/prune أوحذفجماعي أوتغييرالفروع والخدمات والبيانات والـ volumes الأصلية. موارد CI المملوكة لكل تشغيل فقط لها cleanup محروس.

## فحوص الحزم والبناء والمعمارية

[CI المصدر](https://github.com/mohamedfathy5242420-cloud/HawalekNow/actions/runs/49260927949) على`26c7fca5291c48185774a0d0cb732b42e673ee13` نجحت في forced locked Restore حديث بلا HTTP cache، وتدقيق direct/transitive لـ 7 مشاريع:0findings و 0source problems، معاختباراتبوابة التدقيق 2 قبول و 10 رفض. Release Build و Format ومعمارية 55 و RequestHandlerLayoutTests ناجحة.

## فحوص SQL والحل الكامل

**1077 Passed،0 Failed،0 Skipped**: Unit370 و Architecture55 و Integration652، بالأمر الكامل بلا filter. ده يشمل اختبارات P02–P07 ومعاملات SQL فعلية و rollback بعد Save و Commit ACK مفقود وتزامن وتعافي وخصوصية. [S09 المتأثرة](evidence/S09-ci.json) على نفس الرأس:32/55/127 ناجحة؛ لا يستبدل تشغيلها اختبارات الحل الكاملة. [مطابقة كل الطلب للأدلة](REQUIREMENTS_AUDIT.md) و[المحاولات وتصحيحاتها](ATTEMPTS.md) يفصلان الفشل عنالنجاح.

## فحوص Docker والتشغيل والتخزين

[Job151554423201](https://github.com/mohamedfathy5242420-cloud/HawalekNow/actions/runs/49260927949) نجحت على نفس المصدر: صور API/SQLFTS، runtime10.0.16 الفعلية، non-root/read-only، liveness و Correlation و 404 آمنة وبوابة وثائق Production. اللوجو و display/thumbnail محفوظة بعد process restart و Docker restart وإعادة إنشاء الحاوية، ومستخدم Linux آخر مرفوض، والـ volume المملوكة محفوظة. [السطور الفعلية](evidence/source-docker-job.json).

Docker المحلية Unavailable في فحص قراءة فقط بتاريخ 2026-12-14 بسبب غياب pipe للـ Linux engine، و SQLExpress المحلية بلا FTS أفشلت محاولة S01. لم تسجلا Passed، ولم نشغّل أو ننظف خدمات الجهاز. نجاح CI منفصل ومحدد برأسه.

## فحوص التوثيق و Git والتسليم

خريطة 76 خطوة وروابطها وقواعد Git وبوابات المراحل و git whitespace نجحت على رأس المصدر، مع حفظ حالات الرفض القديمة. بوابة P08 النهائية اتوسعت من 22 إلى 49 حالة رفض؛ مثبتة محليًا وتُعاد على رأس التسليم بعد Commit، من غير ادعاء أن CI المصدر اختبرتها قبل إضافتها. PostmanP08 فيها 27 طلبًا، وفحصها هيكلي/محاكاة سكربتات؛ مش تجربة شخصية على Postman.

سجل [verification.json](verification.json) يحفظ رأس الكود و CI الخاصة به. آخر Commit للتوثيق والبوابات و CI الخاصة به يتسجلان في [Checks](https://github.com/mohamedfathy5242420-cloud/HawalekNow/pull/16/checks) ووصف PR16 ورد التسليم؛ لازم يتراجعان بعد آخر Push. مفيش نسبة لنتيجة قديمة لرأس جديد، ومفيش Ready أو Merge. [مراجعة المرحلة](PHASE_REVIEW.md) تحافظ على UserApproval/ReviewStatus/V4 Pending، وتسليم P09 Draft و P09 NotStarted.

## طريقة التجربة والحدود المتبقية

[دليل التشغيل](../../backend/P08_OPERATIONS.md) فيه الإعداد والمعرفات الاختبارية والخطوات والنتائج المتوقعة: زائر ثم تسجيل/OTP/Login بلا دمج، إعادة نفس ID ونافذتا 30 دقيقة/10 ثوانٍ، الحفظ الحالي والتراكمي، أرقام المالك وصلاحيات الإدارة، rollback وإعادة العامل و Dead-letter و Correlation. OpenAPI/Scalar و[Postman](../../backend/postman/HawalekNow.P08.postman_collection.json) محدثة.

Mailpit للتطوير فقط؛ إنتاج البريد غير متحقق، و SMTP و SQL مش معاملة واحدة، فالتكرار الخارجي ممكن ولا exactly-once أو ضمان inbox. لا Frontend/Maps/Redis/Elasticsearch أو تكاملات مدفوعة أو كود P09. سياسة الاحتفاظ النهائية بالبلاغات قرار مستقل لم يتغير. الشرح التعليمي والتجربة الشخصية مهمتان منفصلتان Deferred، و Learning البشرية Pending؛ مش Passed.


## القبول التقني والإغلاق D034

اعتمد المستخدم P08 S01–S09 تقنيًا بتاريخ 2026-12-15 عند efe261bbff0d063aaff51843ed19e97fe2d1ebfe. النص السابق يحفظ مخرجات التسليم والأدلة وحدودها التاريخية؛ [المراجعة قبل القبول](REVIEW_BEFORE_D034.md) و[تقرير التسليم السابق](DELIVERY_BEFORE_D034.md) محفوظان. القبول لا يعني تجربة أو شرحًا أو اعتماد إنتاج. [الإغلاق](CLOSURE.md) يفصل بواباته الجديدة عن الدمج وفحوص ما بعده Pending؛ P09 Draft/NotStarted وغير مأذونة.


تم الدمج والتحقق بعده فعليًا؛ [MERGE_RECEIPT](MERGE_RECEIPT.md) و[merge-verification](merge-verification.json) هما مرجع الوقائع اللاحقة، دون نسبة أدلة قديمة لرأس جديد.
