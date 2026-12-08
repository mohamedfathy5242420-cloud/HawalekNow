# P06-S03 — نتائج CONTAINSTABLE وRANK

Updated: 2026-12-07
TechnicalVerification: Passed
EducationalWalkthrough: Deferred
HumanLearningReview: Pending
V4: Pending

## التجربة الفعلية

شغّل SearchRankingLearningTests على SQL Server17.0.5015.4 داخل Docker مع FTS المثبتة، وفهرس Neutral0 وAS=ON وSTOPLIST=OFF. العينة أربعة مستندات اصطناعية: ArabicCotton باسم ونص «تيشرت قطن»، وMixedCotton باسم «تيشرت» ونص «تيشرت cotton»، وEnglishCotton باسم ونص «cotton»، وUnrelated باسمspare ونص«قطعة غيار». لا بيانات مستخدمين في العينة.

| الاستعلام | النتائج ورتبها الفعلية |
| --- | --- |
| `"تيشرت"` | ArabicCotton16، MixedCotton16 |
| `"cotton"` | EnglishCotton32، MixedCotton16 |
| `"تيشرت" AND "cotton"` | MixedCotton16 |
| `"تيشرت" OR "cotton"` | EnglishCotton32، ArabicCotton16، MixedCotton16 |
| `"تيشرت قطن"` | ArabicCotton32 |

[البيانات المقاسة](ranking-samples.json) مستخرجة منTRX التشغيل المحلي الفعلي؛ هذه رتب S03 الخام قبل أوزان اسم المنتج فيS04. وقت التشغيل2ثانية للاختبار نفسه، ولا يعتبر ذلك قياس أداء للبحث العام أوالإنتاج.

## معنى النتيجة

CONTAINSTABLE يعيد مفتاح المستند ورتبة نسبية بين0 و1000. الرتبة ليست احتمالًا أودرجة جودة مطلقة؛ لا تعني32 أن النتيجة صحيحة بنسبة32٪، ولا تقارن32 لاستعلام مختلف مباشرةً مع16 لاستعلام آخر. تتأثر بتكرار المصطلحات وتوزيعها وبنية الاستعلام وبيانات الفهرس. يلزم ترتيب إضافي ثابت عند التعادل.

AND اشترط وجود الكلمتين فأبقىMixedCotton وحده. OR قبل أي كلمة فأعاد الثلاثة. علامات العبارة طلبت الكلمات متجاورة بالترتيب فأعادتArabicCotton وحده. محركneutral يتعامل مع النص الحر المختلط؛ لا ندّعي stemming أوفهمًا دلاليًا للعربية أوالإنجليزية، وتربط المرادفات الإدارية الصيغ المتفق عليها.

اختبارS02 أظهر أن display_term فيsys.dm_fts_parser تمثيل داخلي مطبع، وقد يختلف بصريًا عن تهجئة العربية الأصلية. قورنت اللغتان0 و1025 وحالتا الحساسية، ثم اختيرAS=ON مع تطبيعنا الصريح. تحقق الاختبار من الاسترجاع الحقيقي ومن عدم خلط حروف عربية مختلفة، بدل افتراض استعادة النص الأصلي منparser.

## المراجع والمراجعة البشرية

المراجع الرسمية: [CONTAINSTABLE](https://learn.microsoft.com/en-us/sql/relational-databases/system-functions/containstable-transact-sql)، [إنشاء الفهرس](https://learn.microsoft.com/en-us/sql/t-sql/statements/create-fulltext-index-transact-sql)، [محلل الكلمات](https://learn.microsoft.com/en-us/sql/relational-databases/system-dynamic-management-views/sys-dm-fts-parser-transact-sql)، [FTS علىLinux](https://learn.microsoft.com/en-us/sql/linux/install-upgrade/setup-full-text-search).

التحقق التقني يسمح باستكمالP06 وفقD012/D027. جلسة الشرح التعليمي التفصيلي ومراجعة المستخدم للنتائج وتجربته الشخصية لم تنفذ؛ Pending/Deferred ولاPassed مفترض.
