# مطابقة تسليم P06 مع الطلب

Status: InReview
UserApproval: Pending
V4: Pending
P07Handoff: Draft
P07Status: NotStarted

الجدول يربط كل جزء مطلوب بفحص سلوكي فعلي، ولا يحوّل المراجعة البشرية إلى نجاح تقني. النتيجة النهائية للحل كله وCI وDocker تُثبت في [سجل التحقق](verification.json) بإيصال المصدر المحدد، بعد اكتمالها. محاولات المصدر349d5ae الفاشلة منفصلة فيattempts، ولا تُحسب نجاحًا للمصدر المصحح.

| المتطلب | التنفيذ ودليل التغطية |
| --- | --- |
| S01 النص الأصلي والإسقاط والتحديث | SearchTextTests وSearchProjectionTests: تطبيع عربي/إنجليزي، جمع النصوص والمرجعيات والمتجر، حفظ الأصل، إزالة غير المنشور، وrollback المصدر مع النية المشفرة |
| S02 SQL Full Text قابل للعكس | SearchFullTextTests: لغةNeutral0 ووجود0/1025/1033، بحث عربي/إنجليزي فعلي، accent sensitivity وتمييز الحروف، Up/Down/Up مع حفظ بيانات الإسقاط |
| S03 CONTAINSTABLE/RANK | SearchRankingLearningTests وranking-samples.json وLEARNING_CHECKPOINT: عينات عربية وإنجليزية وAND/OR/phrase، ومراجعة التعلم البشريةPending |
| S04 المرادفات والوزن والمدخل الآمن | SearchMatchingTests وSearchExpressionTests: الاسم أعلى، المرادفات النشطة فقط وإيقافها فوري، quotes/operators مقيدة وparameters، وحدود التعقيد دون اقتطاع صامت |
| S05 الموقع الدقيق | SearchPreciseTests: STDistance و999/1000/1001 متر وحد شامل، نتائج مستقلة داخل1000 فقط، ومدخلات الإحداثيات غير الصالحة مرفوضة |
| S06 المنطقة اليدوية | SearchManualAreaTests وSearchDiscoveryTests: Area فقط، لاdistanceMeters/radiusMeters فيJSON، وNearest مرفوض |
| S07 الترتيب والأهلية | SearchOrderingTests وSearchLiveEligibilityTests: السعر/المسافة/التطابق/التوافر/الحداثة وكسر التعادل، غير المتوفر آخرًا،17حالة استبعاد بفهرس متأخر؛ بيانات سنة2000 وفروعAllClosed تظل ظاهرة إن كانت مؤهلة |
| S08 أنواع النتائج | SearchDiscoveryTests: صفحاتProducts/Stores/Categories مميزة، نفس المنتج بسعري125/250 وحالتيAvailable/Limited في فرعين ومسافتين، متجر مؤهل بلا منتج وتصنيف وأسلافه |
| S09 الصفحات والأداء والتعافي | SearchPaginationTests وSearchPerformanceTests وSearchProjectionReliabilityTests وSearchRefreshConcurrencyTests:20/50 وحدود الصفحة وتكرارها،1000/3000/100 وخطط فعلية وIO، rollback بعدSQLSaveChanges ثمOutbox retry وFTS فعلي، وقراءة متزامنة مع إعادة الإسقاط |
| S10 الإعداد والصلاحيات والذرية | SearchSettingsSchema/Authorization/Concurrency/PersistenceTests وSearchUnavailablePaging/DiscoveryTests:defaulttrue وsingleton،Admin/CSRF وreason/rowVersion، كاتب واحد وAudit،rollback كامل، وإخفاء قبلpaging وتغيرHasMore والتصنيف دونreindex مع بقاء المتجر المؤهل |

حدود الوحدات والتنظيم مثبتة بـArchitecture بما فيهاRequestHandlerLayoutTests المحفوظة دون تعديل. الـHTTP والـlogging والأمان مغطاة أيضًا بالفحوص الأصلية للحل، ومنهاPipeline/ApiError؛ تسجيلات الـtest ports الجديدة ترمي عند استخدامها ولا تستبدل التنفيذ الحقيقي في اختبارات SQL/HTTP التجارية.

تحديث السعر والتوافر والحداثة وحده لا يحتاج رسالة فهرسة؛ القراءة حية. النص والأهلية وإضافة/حذفListing تُلتقط فيOutbox داخل معاملة المصدر. لاcache للبحث أوالإعداد أوالمرادفات، وNoStore فيHTTP؛ لذلك لاCache متأثرة تحتاج إبطالًا. لاAnalytics أوNotifications أوFavorites أوReports أوFrontend أوP07.

التشغيل والتجربة: [دليل التشغيل](../../backend/SEARCH_OPERATIONS.md)، [Postman](../../backend/postman/HawalekNow.P06.postman_collection.json)، وSearchApiDescriptionTests لعقودOpenAPI وScalar. فحصPostman هيكلي وmocked؛ التجربة الشخصية والشرحالتفصيليDeferred. [الأداء](PERFORMANCE.md) يوضح البيانات والقيود والمحاولة المستبعدة، و[فهرس الملفات](FILE_INDEX.md) يحدد الملفات.

الحفظ: قواعداختبارHN_P02_Test_GUID فقط علىSQL معزولة، لاMigration لقاعدة التطبيق، ولاprune أوreset أوحذفvolumes. Word وSeed وتراخيصها وSDK والحزم وفرعP05 محفوظة، وTARGET_SCHEDULE خارجالتعديلوالـstaging. بوابةP05 وCI main قبلالبدء مثبتة فيpredecessor بصورةتاريخية مستقلة عنفحوصP06.

النهاية المطلوبة InReview فيDraft PR13 واحدة،UserApproval/V4 Pending،وP07 Draft/NotStarted. لاReady أوMerge؛ إيصالCI مصدر التنفيذ يختلف عنفحص رأسوثائقالأدلةالنهائي الذي يُنتظر بعدPush.
