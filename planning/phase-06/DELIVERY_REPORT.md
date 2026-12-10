# تقرير تنفيذ P06 — البحث والاكتشاف المحلي

Status: Done
UserApproval: Approved
ReviewStatus: Approved
V4: Approved
AcceptanceDecision: D028
ApprovalDate: 2026-12-08
ReviewedHead: 8532bae75b6d862242e280fa8fe986333e7984ce
AcceptanceBasis: ExplicitTechnicalEvidence
V4Scope: PhaseTechnicalAcceptance
HumanLearningReview: Pending
Authorization: D027
P07Status: NotStarted
P07Handoff: Ready

حالة الاعتماد الحالية في الحقول أعلاه وفق D028. الوصف التالي هو سجل التسليم قبل القبول، بما فيه هدف Draft/InReview وحقول Pending السابقة. [سجل الإغلاق الحالي](CLOSURE.md) وإيصاله يضيفان النتائج الجديدة دون نسبتها إلى رؤوس التنفيذ الأقدم.

نفذنا S01–S10 على الفرع `codex/p06-implement-local-product-search`، بداية من main المتحقق منها `86fba9366d14586dac956b280168929559603d30`. التسليم للمراجعة في Draft PR واحدة؛ قبول المستخدم و V4 لسه Pending ، و P07 Draft/NotStarted. الشرح التفصيلي والتجربة الشخصية في Scalar/Postman يفضلوا Deferred ، ومش محسوبين ضمن نجاح الاختبارات الآلية.

## اللي اتنفذ

البحث العام متاح للزائر على `/api/v1/search` بتبويبات Products و Stores و Categories ، وعلى `/api/v1/search/products` لصفحة المنتجات. البحث عربي وإنجليزي، ويستخدم المرادفات الإدارية النشطة ووزن أعلى لاسم المنتج، مع صيغة Full Text مقيدة وقيم parameters. النص الأصلي محفوظ؛ التطبيع يخص الإسقاط فقط.

البحث الدقيق يلتزم بحد شامل 1000 متر باستخدام geography و STDistance ، دون توسيع تلقائي. المنطقة اليدوية تبحث داخل Area المختارة، ولا ترجع مسافة أوتسمح بترتيب Nearest. نفس المنتج في فرعين يظهر كـ Listing ين مستقلين بسعر وتوافر ومسافة كل فرع. الصفحات افتراضيًا 20 وحدها 50 لكل تبويب، مع ترتيب ثابت عند ثبات البيانات.

غير المتوفر ييجي في آخر النتائج عند السماح بظهوره. بين بقية النتائج، الافتراضي هو التطابق ثم المسافة ثم التوافر ثم الحداثة، مع خيارات الأقرب والسعر وكسر تعادل بالمعرفات. قِدم التحديث وإغلاق الفرع مش أسباب للإخفاء. الأهلية تتفحص حية قبل التقسيم، فتمنع Draft و Trash والمخفي والمعلق وحساب التاجر غير المؤهل والمسارات المرجعية غير النشطة حتى لو الفهرس متأخر.

Search تملك الإسقاط والاستعلام والإعداد. Catalog تفضل مالكة المنتجات و Listings والتصنيفات، و Merchants تملك أهلية المتجر والفرع، و Locations تملك المناطق، و Identity تملك حالة الحساب. التواصل بعقود قراءة صريحة، دون تمرير Entities أوالوصول لتنفيذ وحدة أخرى.

## الإعداد والصلاحيات والمعاملات

`GET/PUT /api/v1/admin/search/settings` يتحكم في `showUnavailable`، وافتراضيه true. يلزم Admin مؤكد ونشط، و HTTPS و Cookie و CSRF ، ونسخة rowVersion حالية وسبب للتغيير. الإعداد والـ Audit يتحفظوا في معاملة واحدة، مع إعادة فحص صلاحية الفاعل أثناء التعديل؛ النسخة القديمة ترجع 409 والفشل يرجع الحالة والنسخة والـ Audit معًا. التصفية تسبق pagination وتغير HasMore والصفحة الثانية، من غير reindex أوتغيير بيانات Catalog.

القراءة تستخدم RepeatableRead وقفل SQL مشترك على `search-projection-v1` مقابل القفل الحصري لكاتب الإسقاط. نطاق الفروع المؤهلة يتقري مرة داخل المعاملة، ثم يُمرر كـ OPENJSON parameter للصفحات النهائية. مفيش cache للنتائج أوالإعداد أوالمرادفات، و HTTP يستخدم NoStore ، وبالتالي مفيش cache متأثرة تحتاج إبطالًا.

البحث العام له quota120/min لكل peer. سياسة Logging الحالية محفوظة: لا محتوى طلبات أوإحداثيات أوأسرار، والنتائج لا تكشف مفاتيح تخزين أوحقول إدارة أو score داخلي.

## التحديث والفشل

تغيير النص أوأهلية المصدر وإضافة أوحذف Listing يحفظ نية `Search.Refresh.v1` مشفرة في نفس SaveChanges ومعاملة المصدر. السعر والتوافر والحداثة تُقرأ حية، وتعديلها وحده لا يطلب إعادة بناء الفهرس. Handler مستقلة تعيد الإسقاط بصورة idempotent ، مع Outbox حتى 10 محاولات، ومصالحة عند البدء وكل 5 دقائق على queue=search مع 5 محاولات Hangfire. مفيش Domain Events عامة قبل P08 أوادعاء exactly-once.

FTS يلحق تحديث الإسقاط بصورة غير متزامنة؛ الإضافات والنصوص الجديدة ممكن تتأخر، لكن الأهلية الحية تمنع إظهار المحتوى غير المؤهل. إعادة البناء كاملة لها حدود ذاكرة وأقفال وتكلفة، موثقة في [التصميم](DESIGN.md) و[الأداء](PERFORMANCE.md). صفحات offset ممكن تتحرك مع تغيّر البيانات بين الطلبات. مفيش SLA إنتاجي مستنتج من البيانات الاصطناعية.

## الملفات والحزم والترحيلات

مفيش حزم جديدة أوتغيير SDK أو Word أو Seed أوتراخيصها. CI تبني صورة SQL/FTS المثبتة سابقًا بدل صورة SQL بدون FTS. مفيش Redis أو Elasticsearch أو Frontend أو Google Maps أو Analytics أو Notifications أو Favorites أو Reports أوتنفيذ P07.

ثلاث Migrations فقط، اتطبقت كاملة على قواعد اختبار معزولة. اختبارات FTS والإعداد أثبتت Up/Down/Up مع حفظ بيانات الإسقاط عند الرجوع عن FTS:

1. `20261207155059_P06SearchProjection`: جدول search.Documents ومفتاح نوع/مصدر فريد.
2. `20261207160026_P06FullText`: Catalog وفهرس NameText/SearchText ، بلغة Neutral0 وحساسية accents و STOPLISTOFF. DDL خارج user transaction مع guards لإعادة التنفيذ.
3. `20261207174414_P06UnavailableSearchSetting`: singleton في search.Settings ، وافتراضي true و rowversion و checkconstraint.

تجربة covering index زادت القراءات فاتشالت قبل التسليم، مع حفظ أدلتها؛ مفيش Migration تجريبية مسلمة. [فهرس الملفات](FILE_INDEX.md) يحدد الكود والعقود والـ Fixtures والأدلة، و[جدول المطابقة](COMPLETION_AUDIT.md) يربط كل جزء من الطلب بتغطيته.

## التجربة والتحقق

[دليل التشغيل](../../backend/SEARCH_OPERATIONS.md) فيه متطلبات قاعدة مراجعة جديدة وأمثلة عربية وإنجليزية ونتائج متوقعة. [Postman P06](../../backend/postman/HawalekNow.P06.postman_collection.json) و[environment](../../backend/postman/HawalekNow.P06.Local.postman_environment.json) بأسرار فارغة، و OpenAPI و Scalar متاحان في Development. فحص Postman هيكلي و mocked ؛ مش تجربة المستخدم الشخصية. [Learning checkpoint](LEARNING_CHECKPOINT.md) فيه أمثلة RANK فعلية، ومراجعته البشرية Pending.

المصدر الأول 349d5ae فشل محليًا وفي CI في 48 حالة:45 لتسجيلات DI الناقصة في تجهيزات Pipeline/ApiError القديمة، و 3 كشفت نيات فهرسة غير لازمة لتغيير السعر والتوافر. الإصلاح أضاف test ports ترمي عند استخدامها، وقيّد observer بالتغييرات المؤثرة في الفهرس، دون تخفيف assertions. اختبار ذرية جديد كان يغيّر الحداثة فقط؛ تغيّر تجهيزه لتعديل اسم مفهرس، مع الحفاظ على فحص النية المشفرة والـ rollback وإضافة فحص رجوع الاسم. تفاصيل المحاولات والإصلاح في [سجل التحقق](verification.json).

نتائج المصدر المصحح والأوامر و exit codes وأعداد الفحوص وإيصالات Docker و CI تسجل في verification.json بعد اكتمالها. الأدلة التاريخية لـ P05 محفوظة منفصلة في predecessor ؛ مش فحوص جديدة لـ P06.

## Git والحفظ

فرع P05 وإيصاله محفوظان عند `6de8c6e0511d5dda15c013daa3888b93a09f83e9`، ومفيش إعادة دمج أوكتابة تاريخ. قواعد الاختبار عشوائية باسم HN_P02_Test_GUID وتتحقق من الملكية قبل تنظيفها؛ قاعدة التطبيق الأصلية لم تُرحّل، والـ volumes محفوظة دون reset أو prune أوحذف جماعي. `TARGET_SCHEDULE.md` دون تعديل أو staging.

إيصال CI مصدر التنفيذ يُربط برأسه المحدد. رأس تحديث وثائق الأدلة يتفحص مستقلًا بعد Push ويظهر في Checks ووصف Draft PR والتقرير النهائي، دون نسبة CI قديمة إلى رأس جديد. النهاية المطلوبة تفضل InReview في Draft PR ، و UserApproval/V4 Pending و P07 Draft/NotStarted ؛ لا Ready أو Merge.

أدلة التسليم الجديدة: 890 اختبارًا في CI (55 Architecture + 561 Integration + 274 Unit)، دون فشل أو تخط أو fixture failure. locked restore و Release Build0/0 و Format ، وبوابات 240 حالةرفض (180 أصلية+30 إغلاق P05+30P06)، و Postman39+9 و Docker context/runtime/storage نجحت.


DeliverySourceHead: 6802ccc3f947ac8f66521cc501c0c619f2270078
PR: https://github.com/mohamedfathy5242420-cloud/HawalekNow/pull/13
SourceCI: https://github.com/mohamedfathy5242420-cloud/HawalekNow/actions/runs/47910836700

الدليل أعلاه يخص مصدر التنفيذ 6802ccc ؛ رأس تحديث وثائق الأدلة يُفحص مستقلًا بعد Push ويظهر في Checks ووصف Draft PR والتقرير النهائي، دوننسبة CI قديمةإلىرأسجديد.

نجح الفحص الشامل المحلي أيضًا قبل حفظ وثائق الأدلة: 890/890 (55 Architecture +561 Integration +274 Unit)، بصفر فشل أوتخط أوfixture failure، على نفس مصدر6802ccc. إيصال CI مستقل ومحدد بالرأس ورقم التشغيل، والنتيجتان محفوظتان فيtest-summary.json.


قبول D028 هو الاعتماد التقني البشري الحالي؛ عبارات Pending ومنع الدمج في وصف التسليم الأقدم تاريخية. فحوص الإغلاق والدمج وما بعده قيد التحقق، وتسليم P07 Draft حتى البوابة. التجربة الشخصية والشرح Deferred ومراجعة Learning البشرية Pending.


اكتملت بوابة الإغلاق المحلية الجديدة:890 اختبارًا كاملًا بلا فشل أوتخط أوfixture failures، وBuild0/0 وFormat وDocker والتخزين والحفظ. المرحلة Done/Approved وفق D028؛ Ready/Squash وفحوص main التالية لم تُسجل قبل وقوعها، وتسليم P07 Draft حتى البوابة.


الحالة الفعلية بعد الدمج وفق D028: PR13 Merged/Closed بـSquash عند `bd945b583a31a46baaaf9b3e182812df5b546605`، وmain المحلية والبعيدة متطابقتان بعد ff-only. نجحت فحوص ما بعد الدمج وCI main و890 اختبارًا كاملًا دون فشل أو تخطٍ أو أخطاء fixtures، وBuild exit0 دون أخطاء وFormat وDocker والتخزين. تحذيرات NuGetAudit الحالية غير معالجة ومسجلة بعددها ومصادرها، ولم تعطل أو تُسجّل صفرًا. [الإيصال](MERGE_RECEIPT.md) مرجع الواقعة؛ عبارات Pending/Draft السابقة تخص لقطات قبل الدمج. تسليم P07 Ready والمرحلة NotStarted وغير مأذونة للتنفيذ؛ لا اعتماد أمني أو إنتاجي جديد. التجربة الشخصية والشرح Deferred ومراجعة Learning البشرية Pending.
