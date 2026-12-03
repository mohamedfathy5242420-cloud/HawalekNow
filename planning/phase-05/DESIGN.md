# تصميم تنفيذ P05 وفق D023

Updated: 2026-12-01
ExecutionAuthorization: D023
UserApproval: Pending
V4: Pending

المرجع هو الطلب الصريح والمتطلبات المعتمدة وخطةBackend. S01–S09 تحققت تقنيًا؛ التحقق الشامل ومراجعة التسليم مكتملان تقنيًا؛ المرحلة InReview واعتماد المستخدم وV4 Pending. لا يستنتج اعتماد بشري من تحقق التنفيذ. بوابة P04 مثبتة في [الإيصال](../phase-04/MERGE_RECEIPT.md) و[الأدلة](../phase-04/merge-verification.json). تسليم P05 النهائي Draft PR واحدة InReview؛ P06 Draft دون تنفيذ أوMerge. الشرح والتجربة الشخصية Deferred.

| الخطوة | السلوك المطلوب | الدليل الذي يجب جمعه قبل الانتقال |
| --- | --- | --- |
| S01 | Catalog تملك المنتج وmetadata الصور؛ نصوص مفردة وDraft/Published وprimary | Unit للنصوص والصور، SQL round trip وrowversion وrollback وFK، Migration up/down تحفظP04 |
| S02 | Listing مستقل للفرع بسعر وتوافر3حالات؛ لا مخزون كمي | SQL unique للمنتج/الفرع وFK مركبة تمنع عبور المتجر، سباقات وتعارضات وحماية حذف المراجع |
| S03 | Commands/Handlers/Validation/Result؛ تجهيزDraftللتاجرPending | HTTP فعلي 401/403/404/409/validation وCSRF/Cookie، صلاحيات حية وrollback |
| S04 | نشر مباشر للمعتمد فقط بعد1–5صور وفرع وسعر وتوافر وتصنيف صالح | سياسة matrix بmetadata اختبار، أهلية حساب/متجر/فرع حية، لا تجاوز إخفاء/تعليق/Identity؛ تكامل قبول النشاط ذريًا |
| S05 | ملفات حقيقية آمنة فوق decoder/IFileStorage الحالية | محتوى/magic وليسContentType، أحجام/أبعاد/عدد، EXIF strip وreencode وvariants، تزوير/فساد/صور ضخمة، استمرار اختباراتLogo |
| S06 | SQL metadata وLocal Docker volume ومفاتيح مولدة خاصة | رحلةHTTP رفع/نشر/قراءة/تعديل/فشل، Commit مبهم لا يحذف ملفًا مرتبطًا، intent/reconciliation، restart/recreate/path/UID |
| S07 | تحديث مباشر لسعر وتوافر الفرع وLastUpdatedAt منTimeProvider | HTTP صلاحيات وتعارضات وتوقيت؛ مرور الزمن لا يخفي المنتج، لا بحث أوإشعاراتP06 |
| S08 | Trash30يومًا واسترجاع وHangfire purge | generation fencing للـJob القديمة، retry/idempotency، لا حذف مرجع حي، Identity delete/restore/finalpurge وAudit |
| S09 | إدارة المحتوى بالأسباب وAudit وliveAdmin وrowversion | تعديل/إخفاء/نشر/حذف/استرجاع، حفظAuditوالتغيير ذريًا، عدم تجاوز الأهلية العامة، متطلبات الإدارة المعتمدة |

حدود المعاملات: تستخدم الحالات DbContext وUoW الحالية. عقد Merchants في Application يعرض حقائق أهلية وصلاحية Store/Branch تحت أقفال الحالة، دون Entities عابرة. عقد Catalog لقبول تغيير النشاط ينفذ داخل المعاملة الخارجية القائمة التي تحفظ Store والطلب وDraft المنتجات وAudit معًا؛ لا Transaction متداخلة أوEvent مؤجل يتيح ظهورًا غير متوافق. بقاء الطلب Pending لا يغير النشاط القديم.

حدود الملفات: الملف وSQL ليسا معاملة واحدة. S06 تحفظ نوايا الحذف مع البيانات وتتحقق من المراجع بعد نتيجة Commit المبهمة داخل معاملة جديدة، بعد التخلص من معاملة التعديل ومسح ChangeTracker، قبل التعويض. يجب أن تتعرف عملية تنظيف Logo القائمة على مراجع صور Catalog أيضًا؛ إنشاء صور دون توسيع فحص المراجع قد يحذفها خطأً. لا orphan job مكررة، ولا Events/Jobs/Outbox دون مستهلك فعلي. عند تبديل primary يجب معالجة قيد SQL الفريد داخل المعاملة بترتيب صحيح، لا افتراض ترتيب EF لتحديث علامتين. لمس صف المنتج عند تعديل صوره أوListing يجب أن يفرض UPDATE حتى إذا أعاد TimeProvider الوقت نفسه، كي يتغير RowVersion؛ لا تُختلق زيادة في LastUpdatedAt لتجاوز ذلك.

التحقق النهائي يشمل الحل كاملًا وlocked Restore وRelease Build وFormat والتوثيق/Git وبوابات الرفض وDocker واستمرار الملفات وحفظ بصمات Seed/Word/التراخيص والجدول. SQL/HTTP على قواعد fixture عشوائية مملوكة فقط؛ لا Migrations لقاعدة التطبيق. CI تنسب إلى SHA تسليمها الفعلي. لا حزم أوترقية SDK بلا احتياج فعلي ومراجعة مصدر رسمي.

تحقق التسليم:791/0/0 محليًا وفيCI46617999337 علىمصدر0c722c8، معBuild0/0 وlocked restore وFormat وDocker/storage والحفظ. [التقرير](DELIVERY_REPORT.md) يفصلالنطاق؛ لرأس تحديثالوثائق تحقق مستقل قبلإنهاءالمهمة. الاعتمادات البشرية Pending وP06 Draft دونتنفيذ.
