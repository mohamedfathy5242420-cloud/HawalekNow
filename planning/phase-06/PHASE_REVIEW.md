# مراجعة P06 — البحث والاكتشاف المحلي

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
UserScalarReview: Deferred
UserPostmanReview: Deferred
EducationalWalkthrough: Deferred
P07Status: NotStarted
P07Handoff: Ready

حالة الاعتماد الحالية في الحقول أعلاه وفق D028. النص التالي يحفظ سجل التسليم قبل هذا القبول؛ عبارات Pending ومنع Ready/Merge فيه تصف الوضع السابق. [سجل الإغلاق الحالي](CLOSURE.md) يفصل نتائج الإغلاق والدمج الجديدة عن أدلة التنفيذ.

نفذت S01–S10 بالتتابع بعد فحوصها التقنية: تطبيع وإسقاط مستقل، Full Text فعلي وعربي/إنجليزي، مرادفات آمنة وأوزان الاسم، نطاق geography شامل 1000 متر بلا توسع ومنطقةيدوية بلا مسافة، ترتيب وتوافر ثابتان، تبويباتمميزة و Listing مستقل لكلفرع، pagination20/50 وقياسات وخطط، وإعداد Admin محفوظ و Audit ذري.

## الأدلة والنطاق

[التصميم](DESIGN.md)، [خطوات التنفيذ](steps/S01.md)، [Learning checkpoint](LEARNING_CHECKPOINT.md)، [قياسات الأداء](PERFORMANCE.md)، [سجل الفحوص والمحاولات](verification.json)، [دليل التشغيل](../../backend/SEARCH_OPERATIONS.md)، [التقرير](DELIVERY_REPORT.md)، [فهرس الملفات](FILE_INDEX.md).

Search تملكالإسقاط والاستعلام والإعداد فقط؛ الوحداتالأصلية تملكبياناتها وعقودالقراءة. الأهليةتفحصحية قبل paging حتىمعفهرسمتأخر. لا Analytics أو Notifications أو Favorites أو Reports أو P07 أو Frontend أو Redis/Elasticsearch.

## التحقق والمراجعة

الفحوص الجديدة الفعلية مسجلةبالأمر و exitcode والعدد في verification.json. نتائج P05 في predecessor تاريخية منفصلة، وإعادةفحص GitHub قبلإنشاءالفرع مسجلة. لايعدأي Pending أو Unavailable أوتشغيلصفر matchingtests نجاحًا. الفشل والإصلاح وتجربةالفهرسالمستبعدة مسجلون.

## القيود والتجربة البشرية

FTS غيرمتزامن و full refresh لهحدودأداءوذاكرة وأقفال موثقة. لا SLA أوقياسإنتاجي. النموذجالمقاس 1000 منتج/3000Listing/100 فرع، ولايغطيأشجارمرادفاتوتصنيفاتكبيرة. pagesoffset قدتتحركمعالتغييرات بينالطلبات. لا cache يحتاجإبطالًا؛ NoStore والإعداد والمرادفات تقرأمن SQL لكلطلب.

الشرحالتعليميالتفصيلي والتجربةالشخصية بـ Scalar/Postman مهمتانمنفصلتان Deferred ، ومراجعة Learning البشرية Pending. اعتماد P06 و V4 Pending. المخرج Draft PR واحدة فقط؛ لا Ready أو Merge أوبدء P07.

أدلة التسليم الجديدة: 890 اختبارًا في CI (55 Architecture + 561 Integration + 274 Unit)، دون فشل أو تخط أو fixture failure. locked restore و Release Build0/0 و Format ، وبوابات 240 حالةرفض (180 أصلية+30 إغلاق P05+30P06)، و Postman39+9 و Docker context/runtime/storage نجحت.


DeliverySourceHead: 6802ccc3f947ac8f66521cc501c0c619f2270078
PR: https://github.com/mohamedfathy5242420-cloud/HawalekNow/pull/13
SourceCI: https://github.com/mohamedfathy5242420-cloud/HawalekNow/actions/runs/47910836700

الدليل أعلاه يخص مصدر التنفيذ 6802ccc ؛ رأس تحديث وثائق الأدلة يُفحص مستقلًا بعد Push ويظهر في Checks ووصف Draft PR والتقرير النهائي، دوننسبة CI قديمةإلىرأسجديد.

نجح الفحص الشامل المحلي أيضًا قبل حفظ وثائق الأدلة: 890/890 (55 Architecture +561 Integration +274 Unit)، بصفر فشل أوتخط أوfixture failure، على نفس مصدر6802ccc. إيصال CI مستقل ومحدد بالرأس ورقم التشغيل، والنتيجتان محفوظتان فيtest-summary.json.


قبول D028 هو الاعتماد التقني البشري الحالي؛ عبارات Pending ومنع الدمج في وصف التسليم الأقدم تاريخية. فحوص الإغلاق والدمج وما بعده قيد التحقق، وتسليم P07 Draft حتى البوابة. التجربة الشخصية والشرح Deferred ومراجعة Learning البشرية Pending.


اكتملت بوابة الإغلاق المحلية الجديدة:890 اختبارًا كاملًا بلا فشل أوتخط أوfixture failures، وBuild0/0 وFormat وDocker والتخزين والحفظ. المرحلة Done/Approved وفق D028؛ Ready/Squash وفحوص main التالية لم تُسجل قبل وقوعها، وتسليم P07 Draft حتى البوابة.


الحالة الفعلية بعد الدمج وفق D028: PR13 Merged/Closed بـSquash عند `bd945b583a31a46baaaf9b3e182812df5b546605`، وmain المحلية والبعيدة متطابقتان بعد ff-only. نجحت فحوص ما بعد الدمج وCI main و890 اختبارًا كاملًا دون فشل أو تخطٍ أو أخطاء fixtures، وBuild exit0 دون أخطاء وFormat وDocker والتخزين. تحذيرات NuGetAudit الحالية غير معالجة ومسجلة بعددها ومصادرها، ولم تعطل أو تُسجّل صفرًا. [الإيصال](MERGE_RECEIPT.md) مرجع الواقعة؛ عبارات Pending/Draft السابقة تخص لقطات قبل الدمج. تسليم P07 Ready والمرحلة NotStarted وغير مأذونة للتنفيذ؛ لا اعتماد أمني أو إنتاجي جديد. التجربة الشخصية والشرح Deferred ومراجعة Learning البشرية Pending.
