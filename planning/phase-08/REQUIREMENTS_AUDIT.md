# مطابقة طلب P08 بالأدلة

Authorization: D033
Status: InReview
UserApproval: Pending
ReviewStatus: Pending
V4: Pending
DeliverySourceHead: 26c7fca5291c48185774a0d0cb732b42e673ee13

المطابقة دي مراجعة لمحتوى الطلب الأصلي، مش بديل عن التنفيذ أوعن نتائج الاختبارات. [CI المصدر الكاملة](evidence/source-full-ci.json) فيها 1077 اختبارًا ناجحًا بلا filter أوفشل أوتخطٍ. [دليل كل خطوة](steps/S09.md) يربط بوابتها برأسها؛ نتيجة آخر Commit للتسليم لازم تُراجع مستقلة في [PR16 Checks](https://github.com/mohamedfathy5242420-cloud/HawalekNow/pull/16/checks)، ولاينسب هذا الجدول CI قديمة لرأس جديد.

| المتطلب | التنفيذ والدليل الفعلي |
|---|---|
| البداية من main/P07 المدمجة وحفظ الإيصالات والفروع | [PREDECESSOR](PREDECESSOR.md) ولقطات PR15/main3ee2bae و CI49089461966. D033 إذن التنفيذ، وليس اعتماد P08. لا merge/rebase/reset أو إعادةتاريخ للفروع السابقة. |
| التصميم قبل التنفيذ، ملكية الوحدات والعقود والأنواع الثلاثة للأحداث | [DESIGN](DESIGN.md)، عقود Application.Modules.*.Contracts، و ModuleBoundaryTests/RequestHandlerLayoutTests داخل 55Architecture ناجحة. لا Admin Module أو Entities عابرة. |
| S01 إصدار الحدث وتوقيته وعزل المعالج والفشل وإعادة المحاولة والتعايش | ReportDomainEventTests و ReportNotificationTests، و ReportValidated/ReportValidatedHandler فيملفين منفصلين. معالج فعلي يستهلك عقد Notifications داخل معاملة المراجعة؛ Search interceptor له أثر مختلف. [S01](evidence/S01-ci.json). |
| S02 ذرية التغيير والنية و rollback والتزامن وفقد Commit ACK | OutboxAtomicityTests تنفذ Save/Commit SQL حقيقية ثمتحاكي فقدالإقرار وتعيدالنية نفسها بالتزامن. OutboxWriter تشترط معاملةالمالك، و ReportNotification ledger و Outbox معقرارالمراجعة. [S02](evidence/S02-ci.json). |
| S03 leases/restart/crash/poison/max attempts/فحص الصلاحية والتعافي | OutboxRecoveryTests و OtpOutboxTests و ReportNotificationTests، معأقفالو fencing و timeout وأقصى 10 محاولات و 3 دوراتتعافٍ. expiry/generation/consumption/account/SMTP ledger تعادقراءتها. [S03](evidence/S03-ci.json) و[S08](evidence/S08-ci.json). |
| S04 Audit ذري ومُثري بلا تكرار، قبل/بعد بقائمة سماح وحجب بيانات حساسة | AuditRedactionTests و AuditInterceptorTests: SQL rollback بعد Save، competing rowVersions، coexistence مع search outbox والقارئ الفعلي. مصادرالوحدات صريحة؛ Reports.Status فقط، ولا password/token/OTP/payload/reporter/note/image key. [S04](evidence/S04-ci.json). |
| S05 الأنواع المعتمدة وهوية موثوقة بلادمج تاريخ أو fingerprinting | AnalyticsInputTests و AnalyticsCaptureTests: HTTP زائر ثم register/OTP/login حقيقيين، cookie deletion، actor-scoped receipts، رفضحقولالهوية و save/Directions، أهلية الهدفالحية والـ self exclusion. لا IP/device fields فيجدول Events أو DTO التاجر. [S05](evidence/S05-ci.json). |
| حفظالمفضلة من التغييرالفعلي فقط وبنفسالمعاملة | AnalyticsCaptureTests تختبر repeat/concurrent PUT، remove/add، وفشلبعد Save SQL يرجع favorite/event معًا. FavoriteService تستدعي IAnalyticsFavoriteCapture عندالإضافة فقط؛ لا client save event. |
| عدمادعاء الرؤية من GET/search، عقدواجهة مستقبلي وحدودالقياس | AnalyticsCaptureTests تثبت أن GET العامة لا تنشئ event. عقد analytics/events ودليلالتشغيل و OpenAPI يعرّفون التقريرالصريح والحدود، ومفيش Frontend منفذة. |
| S06 نوافذ 30 دقيقة والنقرالسريع، حدود TimeProvider والتزامن و restart | AnalyticsWindowTests و AnalyticsDeduplicationTests:12 حالة SQL قبل/عند/بعدالحد،12receipt متزامنة، HTTP host restart مع cookie/key ring محفوظتين، وإعادةنفس receipt بعدالنافذة. SQL applock والجدول والفهرسالمفلتر، بلا اعتمادعلىذاكرةالعملية. [S06](evidence/S06-ci.json). |
| S07 أرقام مباشرة وملكيةوصلاحية حالية وخصوصية ودقة وصفحات | MerchantAnalyticsTests: dataset منمسجل/زائر وأرقامحفظحالي/تراكمي، متجرآخر،52 منتجًا وصفحاتثابتة،3 حالاتسحبصلاحيةبعد جلسة. المعاملة تمسكقفل Identity وتقرأملكية Merchants ثمحقائق Catalog وعدادات Favorites فقط. [S07](evidence/S07-ci.json). |
| S08 حسابات/بلاغات/رسائل/Jobs فقط للإدارة، دونأسرار أو Dashboard | AdminOperationsTests: counters/roles/live revocation، unknown kind/error sanitization، GET لاينشئ Hangfire schema، actual Hangfire stats، صفحات 53 رسالة، ومنع Dashboard. metadata منشورة مستقلة عنإنشاء handlers. [S08](evidence/S08-ci.json). |
| أي إجراء تشغيلي يحتاج حماية وتزامن و Audit | AdminOperationsTests تختبر CSRF400، reason/version، رفض identity fields، Admin مختلفتين على نفس النسخة ونجاحواحدة، rollback بعد Save SQL، و OTP expired/locked/consumed/rotated/deleted/corrupt وإشعارمقبول. قدرة SupportsRecovery ليست تصريحًا بالأهلية الحالية. |
| S09 HTTP→عملفعلي→رسالة→عامل وفشل/redaction | OutboxTraceTests تستخدم HTTP review و Domain Event و Outbox و Hangfire و Mailpit فعليًا:Retry ثم Completed لنفس Correlation/MessageId، بريدقبولواحد لهذهالحالة، و poison fallback و change interceptor وإلغاءنفسالاستثناء و LeaseLost. OutboxLoggingTests و PipelineTests و LoggerIsolationTests تحافظعلى schemas وعزل Log.Logger. [S09](evidence/S09-ci.json). |
| توافق P02–P07 وعدمإضعافالاختبارات | unfiltered1077 تشملكل المشاريع/الاختباراتالحالية، و Architecture55 الأصلية لم تتغير. ApiFoundation exact-set أبقت 108 مساراتوأضافت 7 فقط؛ foundation fixtures تسجل ports الجديدة دون تغيير assertions. |
| Restore/audit/build/format/solution/architecture/project gates/diff | [verification](verification.json):7 مشاريع، fresh forced locked/no-http-cache و direct/transitive0findings/source problems؛ Build و Format و 55/370/652. SourceCI فحص البواباتالتاريخية، والتسليم يضيف 49 حالة رفض P08 وتُعادعلى رأسه. |
| Docker/runtime/storage ونسبةكل دليللرأسه | [source-docker-job](evidence/source-docker-job.json): صور SQL/API و runtime10.0.16 و non-root/read-only و process/container restart وإعادةإنشاء ورفض UID آخر. [Docker المحلية](evidence/local-docker-unavailable.json) Unavailable وليست Passed. |
| SDK10.0.405/runtime10.0.16 معزولتان، لا تغييرعالمي أوحزمغيرلازمة | CI تتحققمن النسخ الفعلية، والمسارالمحلي tmp/security-dotnet10 معزول. الحزم و lockfiles و global.json و 24 ملفًا حرجةمطابقةللـ base. |
| قواعداختبارمعزولة فقط وحفظ Word/Seed/licenses/branches/data/volumes/schedule | SqlDatabase تشترط Database=master وتملكاسمًا عشوائيًا وتتحققمن الملكية قبل cleanup. [فحص الملفات](evidence/source-preservation.json) يحفظ 24artifact و 24 مصدرًا حرجًا؛ TARGET_SCHEDULE untracked/unstaged. لم تُرحّل قاعدة التطبيق. |
| عدمحسابفشل/Unavailable/no-match كنجاح | [ATTEMPTS](ATTEMPTS.md) وملفات attempts تحفظالمحاولات منفصلة. بوابة P08 ترفضفشل/skip/no-match و source mismatch، والبوابةالأمنية ترفض source failure والتدقيقالناقص. |
| OpenAPI/Scalar/Postman ودليل بأمثلة ونتائج | P08ApiDescriptionTests و ApiFoundationTests، و[Postman27](../../backend/postman/HawalekNow.P08.postman_collection.json) و verify-p08.cjs، و[الدليل](../../backend/P08_OPERATIONS.md). سكربتات Postman محاكاةهيكلية فقط؛ HTTP/SQL الفعلية من الاختبارات، والتجربة الشخصية Deferred. |
| التقرير والفهرس و Git/PR/CI النهائية والحالةالمطلوبة | [التقرير](DELIVERY_REPORT.md) و[الفهرس](FILES.md) و[المراجعة](PHASE_REVIEW.md). PR16 واحدة Draft/Open، المصدر 26c7fca موثق؛ بعد Push التسليم تنتظر CI رأسه وتُثبتروابطه فيوصف PR ورد التسليم. P08 InReview، UserApproval/ReviewStatus/V4 Pending، و[P09 Draft/NotStarted](handoffs/S09-to-P09.md). |
| حدودالبريد والاحتفاظ والتكلفة والواجهة والتعلم | Mailpit للتطوير، الإنتاجغير متحقق واحتمالالتكرار الخارجي قائم. لا exactly-once أو SMTP rollback مع SQL. الاحتفاظ النهائي لم يتغير، ولا Frontend/Maps/Redis/ES/منصة logs خارجية أو تكاملات مدفوعة أو P09. الشرح والتجربة Deferred و Learning البشرية Pending. |

نتائج التسليم النهائية لا تُستنتج من الجدول: تُفحص من الرأسالفعلي وحالة PR/CI بعد آخر Commit. التوثيق يحفظنطاقكل دليل، ويتركالاعتمادالبشري خارجالتحقق الآلي.


هذه مطابقة التسليم التاريخية قبل D034؛ الحالة والقبول التقني الحاليان في [سجل الإغلاق](CLOSURE.md) و[المراجعة](PHASE_REVIEW.md)، وتظل أدلة هذا الجدول منسوبة لرؤوسها الأصلية.
