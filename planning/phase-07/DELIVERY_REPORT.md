# تقرير تسليم P07

Status: Done
ExecutionAuthorization: D031
UserApproval: Approved
ReviewStatus: Approved
V4: Approved
DeliverySourceHead: fcb63d88daf8eaa89d82bc5b969904ad576336d4
PR: https://github.com/mohamedfathy5242420-cloud/HawalekNow/pull/15
P08Handoff: Ready
P08Status: NotStarted
EducationalWalkthrough: Deferred
UserPersonalTrial: Deferred
HumanLearningReview: Pending

اتنفذت P07 كاملة من S01 إلى S06، واعتمدها المستخدم قبولًا تقنيًا صريحًا وفق D032 على الرأس `5e3adfb3203368379a61f22e9f6c10629fddc329`. اعتماد المستخدم وV4 Approved، وإغلاق PR15 وReady/Squash مأذونان بعد بواباتهما؛ P08 غير مأذونة للتنفيذ. [فهرس الملفات](FILES.md) و[مراجعة المرحلة](PHASE_REVIEW.md) و[دليل التجربة](../../backend/P07_OPERATIONS.md) و[الأدلة](verification.json).

## اللي اتنفذ

| الخطوة | السلوك |
|---|---|
| S01 مفضلة المنتجات | حفظ وإلغاء متكرران للعميل المؤكد والنشط، والمالك من الجلسة. مفتاح مركب وقفل حساب المالك يحميان التزامن. قراءة بصفحات محدودة؛ الهدف الذي يفقد أهليته يبقى مرجعًا خاصًا دون اسم. |
| S02 مفضلة المتاجر | قائمة متاجر مستقلة، مع حماية الملكية والتزامن وحدود الصفحات نفسها. الأهلية من Merchants. الإخفاء أو الحذف يحتفظان بمرجع غير متاح دون بيانات الهدف، ويظل الإلغاء ممكنًا. |
| S03 بلاغ المنتج | سبب منتج إلزامي، وملاحظة حتى 2000 حرف، وصورة واحدة اختيارية حتى 2MiB و2048px. هوية المبلّغ محفوظة خصوصيًا؛ الإيصال لا يكشفها أو الملاحظة أو مفتاح الصورة. لا إخفاء تلقائي. |
| S04 بلاغ نقطة الاستلام | أسباب الموقع الستة، والتحقق من PickupPoint وStoreId والمالك عبر نموذج MerchantBranch وعقد Merchants الحاليين. الفرع العادي والهدف غير المؤهل مرفوضان. لا نموذج مكان مكرر. |
| S05 مراجعة البلاغ للـAdmin | مراجعة Admin مؤكدة ونشطة، مع RowVersion وسبب القرار وAudit ذري. Open تنتقل إلى UnderReview أو Dismissed؛ UnderReview إلى Resolved أو Dismissed. المرفق للإدارة فقط؛ لا إعادة فتح لحالة نهائية أو إجراء محتوى تلقائي. |
| S06 إشعار التاجر | Resolved تحفظ القرار وAudit وOutbox المشفرة وسجل الإشعار في معاملة واحدة. مفتاح ReportId وقفل المعاملة يمنعان تكرار النية. Hangfire يعيد المحاولة؛ SMTP الحالي يرسل مرجع الهدف والبلاغ فقط. القبول الخارجي مستقل وقد يتكرر البريد عند فقد الإقرار. |

## المسارات والصلاحيات

كل المسارات تحت `/api/v1`. العميل Customer المؤكد والنشط يقرأ `GET me/favorites/products` و`stores`، ويحفظ أو يلغي بـ`PUT/DELETE me/favorites/products/{id}` و`stores/{id}`. المالك من الجلسة. الصفحات 1..100000 وحجمها 1..50. العنصر غير المتاح يبقى مرجعًا خاصًا مع `available:false` و`name:null`؛ الإلغاء يظل متاحًا.

العميل نفسه ينشئ `POST reports/products/{id}` و`reports/pickup-points/{id}` بصيغة multipart: سبب إلزامي، ملاحظة اختيارية، وصورة واحدة اختيارية. المرفق خاص وخارج webroot. لا تعرض الاستجابة هوية المبلّغ أو الملاحظة أو المفتاح.

Admin مؤكدة ونشطة فقط تستخدم `GET admin/reports` و`/{id}` و`/{id}/attachment`، و`PUT admin/reports/{id}/review`. القرار يحتاج RowVersion وسببًا. الصورة ترجع PNG مع no-store وnosniff. العميل والتاجر ممنوعان، بما فيهم صاحب البلاغ. DTO لا تكشف هوية المبلّغ أو مفاتيح التخزين أو فاعل/سبب قرار الإدارة؛ الملاحظة والمرفق متاحان للإدارة فقط. المصادقة وCSRF وRate Limiting الحالية مطبقة. عقد Validation وProblemDetails محفوظ دون إضافة errors لكل حقل.

## المعاملات وAudit وOutbox والـJobs

Favorites تملك المفضلة، وReports تملك البلاغ ومرفقه ومراجعته، وNotifications تملك نية الإشعار وتسليمه. Catalog وMerchants تملكان المحتوى وأهليته، وIdentity تملك الحساب والتأكيد والصلاحيات. التواصل بعقود صريحة دون Entities أو Infrastructure عابرة للوحدات أو Admin Module.

كتابة المفضلة تحت قفل حساب المالك. قرار الإدارة يحميه RowVersion، ويحفظ الفاعل والسبب والوقت والحالة قبل وبعد مع Audit ذري. عند Resolved تحفظ المعاملة نفسها القرار وAudit وOutbox المشفرة وسجل الإشعار. ReportId وقفل المعاملة يمنعان نية ثانية للبلاغ نفسه. إنشاء البلاغ أو عدده أو Resolved لا يخفي أو يعلّق المحتوى تلقائيًا.

OutboxPump وHangfire القائمان يستأنفان النيات بعد الفشل وإعادة التشغيل. قبل الإرسال يعاد التحقق من حساب التاجر وبريده؛ الحساب المحذوف أو غير المؤكد أو غير النشط يقمع الإرسال. الرسالة تحمل مرجع الهدف والبلاغ فقط. قبول SMTP يُحفظ بعد إقراره في معاملة لاحقة، ويمنع replay بعد حفظ العلامة. فقد الإقرار أو rollback العلامة قد يكرر البريد؛ لا exactly-once أو ضمان لصندوق المستلم. اختبار lost ACK الحقيقي يتوقع رسالتين دون تكرار القرار أو Audit أو النية.

الصور تمر عبر decoder الحالي وإعادة ترميز PNG وإزالة metadata. قفل الملف وفحص مراجع جميع الوحدات يمنعان حذف ملف حي حتى مع فقد إقرار Commit. reconciliation القائمة تنظف اليتيم بعد 24 ساعة. البلاغات ومرفقاتها تبقى محفوظة بعد حذف الهدف؛ سياسة الاحتفاظ النهائية قرار مستقل.

## الملفات والحزم وMigrations

الحزم الجديدة: **0**. حُفظت SDK 10.0.405 وRuntime 10.0.16 وحزم D029 وMediatR 12.5.0 والـlockfiles. آلية SMTP التقنية الحالية صارت مشتركة مع الحفاظ على API وسلوك Identity. Word وSeed وتراخيصها وفروع P05 وP06 والصيانة محفوظة؛ `docs/TARGET_SCHEDULE.md` دون تعديل أو staging. المضيف العام لم يُرقّع ولم يتغير PATH.

- `20261212151121_P07ProductFavorites.cs`
- `20261212153223_P07StoreFavorites.cs`
- `20261212155153_P07PrivateReports.cs`
- `20261212161304_P07ManualReportReview.cs`
- `20261212163114_P07ReportNotificationOutbox.cs`

Migrations اتطبقت على قواعد SQL اختبار عشوائية مملوكة لـSqlDatabase داخل CI فقط. قاعدة التطبيق الأصلية لم تُرحّل. S04 أعادت استخدام نموذج الفروع وKind القائمين دون Migration جديدة.

## نتائج الفحوص وحدودها

- [CI الحل الكامل](https://github.com/mohamedfathy5242420-cloud/HawalekNow/actions/runs/48999131496) على `fcb63d88daf8eaa89d82bc5b969904ad576336d4`: **1001 Passed**، منها 55 Architecture و343 Unit و603 Integration؛ صفر failed/skipped. RequestHandlerLayoutTests محفوظة دون تخفيف.
- forced locked Restore وNuGetAudit لكل 7 مشاريع مباشرة وانتقالية: صفر findings، بما فيها low. بوابة التدقيق قبلت حالتين ورفضت 10. Release Build بلا warnings/errors وFormat ناجحان.
- فاحصا التوثيق وGit وبوابات المراحل نجحت على رأس التنفيذ: 302 حالة رفض تاريخية محفوظة و23 خاصة بـP07. حزمة المراجعة أضافت 16 حالة لحماية أدلة الحل الكامل وحالة Draft والمراجعات البشرية؛ نجحت محليًا 39 حالة P07، بإجمالي 341 مع التاريخية، وتتحقق مجددًا في CI الأخيرة. Postman: ‏39+9+21، وDocker smoke: ‏8 حالات رفض، وwhitespace ناجحة.
- [دليل Docker](evidence/code-docker.json): image/context وSeed وpublish وstartup non-root/read-only وRuntime 10.0.16 نجحت. التخزين بصلاحيات 0700/0600، ورفض UID65534، وحفظ volume والملفات بعد إعادة تشغيل العملية والحاوية وإعادة إنشائها نجحت على CI. مرفق البلاغ نفسه اختُبر في SQL/التخزين مع إعادة إنشاء LocalFileStorage وتعويض الفشل وفقد إقرار Commit وحماية المرجع الحي.
- محليًا: SDK/Runtime المعزولتان، Restore/Audit/Build/Format، و55 Architecture و69 Unit متأثرة و73 اختبار تأسيس، وبوابات التوثيق وGit. الحل الكامل وDocker مثبتان من CI. Docker المحلي **Unavailable** ولا يُحسب Passed.

الأرقام أعلاه لقطة لرأس التنفيذ `fcb63d88daf8eaa89d82bc5b969904ad576336d4`. نجحت [CI الرأس المراجع](https://github.com/mohamedfathy5242420-cloud/HawalekNow/actions/runs/49001587388) عند `5e3adfb3203368379a61f22e9f6c10629fddc329` بعد التوثيق، بالأعداد نفسها؛ [اللقطة الدائمة](evidence/reviewed-head-ci.json). الإغلاق الحالي له فحوص جديدة ورأس مستقل وفق [السجل](CLOSURE.md). [المحاولات الفاشلة](ATTEMPTS.md) مستقلة ولا يعاد تصنيفها نجاحًا.

## طريقة التجربة والمتبقي

استورد Postman واضبط حساب Customer مؤكدًا وAdmin وهدفًا عامًا على قاعدة اختبار مستقلة. احفظ وألغ مرتين؛ أنشئ بلاغًا بصورة اختيارية؛ ادخل كـAdmin واقرأ RowVersion ثم انقل إلى UnderReview ثم Resolved بالنسخة الجديدة. إعادة فتح الحالة النهائية ترجع 409. الصورة للإدارة فقط، والتاجر لا يرى هوية المبلّغ. [الدليل](../../backend/P07_OPERATIONS.md) يشرح الحقول والأسباب والتجهيز والنتائج المتوقعة.

القناة المثبتة SMTP/Mailpit للتطوير وloopback. ربط Brevo الإنتاجي وتسليم البريد لمستلمين حقيقيين غير متحققين. الاحتفاظ النهائي بعد حذف الهدف يحتاج قرارًا مستقلًا. اعتماد P07 وV4 Approved تقنيًا وفق D032، وLearning البشرية Pending؛ التجربة الشخصية والشرح Deferred في مهمتين منفصلتين. [تسليم P08](handoffs/S06-to-P08.md) Draft وP08 NotStarted.

القبول الحالي: D032 بتاريخ 2026-12-13 قبول تقني صريح على `5e3adfb3203368379a61f22e9f6c10629fddc329`، مع UserApproval/ReviewStatus/V4 Approved. عبارات Pending ومنع Ready/Merge في نص التسليم الأقدم تاريخية؛ إذن الإغلاق الحالي مشروط ببواباته في [سجل الإغلاق](CLOSURE.md). التجربة الشخصية والشرح Deferred وLearning البشرية Pending، وليست أعمالًا منفذة. P08 غير مأذونة للتنفيذ.

أُغلقت المرحلة توثيقيًا بعد نجاح [فحوص الإغلاق الجديدة](evidence/preclose-ci.json) على الرأس المراجع: 1001/0/0. Commit وثائق الإغلاق نفسه ينتظر CI مستقلة قبل Ready/Squash؛ الدمج وما بعده Pending وتسليم P08 Draft.

النتيجة الحالية بعد الواقعة: PR15 Merged/Closed عند `3ee2bae2b692c76afd72d7f9622c6a0ec3e6ce22` و[CI main](https://github.com/mohamedfathy5242420-cloud/HawalekNow/actions/runs/49089461966) ناجحة؛ [الإيصال](MERGE_RECEIPT.md). P07 Done/Approved وتسليم P08 Ready، دون تنفيذها. فقرات انتظار الدمج أعلاه تاريخية.
