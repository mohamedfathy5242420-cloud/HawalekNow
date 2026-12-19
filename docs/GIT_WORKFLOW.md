# Git workflow في HawalekNow

إغلاق D036 الفعلي: PR17 Ready ثم Squash، وmain `b13b62ffea2aa259d14ceda8fdf36b1d10c66e50` حدثت ff-only وتحققت على نفس SHA. [الإيصال](../planning/phase-09/MERGE_RECEIPT.md) محفوظ على فرع P09 دون Commit مباشر على main أوإعادة تاريخ، وكل الفروع والـworktrees محفوظة. الأوصاف الأقدم تاريخية ولا إذن نطاق جديد.

D036 —2026-12-18: P09 S01–S07 Approved تقنيًا على `3bcec7a4a7f7f90836d6f369d98c2b6305491141`. الإغلاق وReady/Squash لـPR17 مأذونان بعد البوابات وCI رأس الإغلاق ثم main والتحقق بعد الدمج، وفق [سجل الإغلاق](../planning/phase-09/CLOSURE.md). لا ProductionReady أوإذن نشر أوFrontend أوالاستضافة. التجربة والشرح Deferred وLearning البشرية Pending؛ الأوصاف الأقدم أدناه تاريخية.


D035 —2026-12-16: بدأ تنفيذ P09-S01–S07 من main24de586ecc1ac51d88a0c33a640546e672235d16 بعد التحقق منPR16 وCI49566625164 وإيصالP08 المحفوظ. [خطة التحقق](../planning/phase-09/PLAN.md)؛ النهاية Draft PR/InReview واعتمادالمستخدم وV4 Pending والتجربةوالشرح Deferred. لاReady أوMerge أوإنتاج. فقرات منعP09 الأقدم تاريخية قبل هذا الإذن.

قبول D034 بتاريخ 2026-12-15: P08 Approved تقنيًا عند `efe261bbff0d063aaff51843ed19e97fe2d1ebfe`، وإغلاقها وReady/Squash لـPR16 مأذونان بعد البوابات وCI رأس الإغلاق. الدمج وما بعده Pending، وتسليم P09 Draft حتى بوابته وP09 NotStarted دون تنفيذ. التجربة والشرح Deferred وLearning البشرية Pending؛ القياس بأحداث الواجهة الصريحة، والبريد Mailpit للتطوير فقط والتكرار الخارجي ممكن، والاحتفاظ النهائي قرار مستقل. [سجل الإغلاق](../planning/phase-08/CLOSURE.md). الأوصاف الأقدم تاريخية.

D031 يأذن بتنفيذ P07 من main311ede1 على codex/p07-implement-favorites-reports-and-merchant-notifications، مع Commit/Push وDraft PR واحدة وCI الرأس النهائي. لا Ready أوMerge أوP08. الأذونات الأقدم تاريخية. [التصميم](../planning/phase-07/DESIGN.md).

D030 يجيز إغلاق D029 وCommit/Push على نفس فرع PR14 ثم Ready/Squash بعد CI رأس الإغلاق وفحص الحماية والمراجعات والـthreads دون bypass أو force. تحدث main باستخدام ff-only، ويسجل إيصال الدمج بعد CI بحدث push على نفس SHA، على فرع الصيانة المحفوظ فقط. لا Commit مباشر على main أو حذف فروع أو بدء P07. [سجل الإغلاق](maintenance/dotnet10-security/CLOSURE.md). الأذونات الأقدم تاريخية.

D029 —2026-12-10: صيانة أمنية مستقلة من main bd945b5 على codex/security-patch-dotnet10-dependencies-and-runtime؛ Commit/Push وDraft PR منفصلة وانتظار CI الرأس النهائي فقط. لا دمج أوReady أوحذف فروع أوتغيير حماية أوP07. إيصال P06 المنسوخ يحفظ الواقعة التاريخية والنسخ وقتها، ولا يعاد تصنيفه كتحقق للترقيع. [العمل الجاري](maintenance/dotnet10-security/README.md).

إغلاق P06 وفق D028 بتاريخ 2026-12-08: قبول تقني بشري صريح للرأس `8532bae`، مع إذن Ready وSquash لـPR13 بعد فحوص الإغلاق وCI رأسها وفحص الحماية دون تجاوز. فحوص main وتسليم P07 كـReady مشروطان ببوابة ما بعد الدمج؛ تنفيذ P07 غير مأذون. التجربة الشخصية والشرح Deferred ومراجعة Learning البشرية Pending. يُحفظ إيصال الواقعة على فرع P06، دون Commit مباشر على main أو إعادة كتابة تاريخها. [سجل الإغلاق](../planning/phase-06/CLOSURE.md). الفقرات الأقدم تاريخية.

Updated: 2026-11-10
OwnerStep: P00-S04
Status: Approved

## القواعد

main هو الفرع المستقر. وفق D012 تجمع المرحلة المأذونة في فرع `codex/` وDraft PR يشرحان نطاقها. يبدأ الفرع من main المحدث بعد بوابة المرحلة السابقة؛ تنفذ الخطوات الداخلية بالتتابع بعد نجاح تحقق السابقة. تحتفظ P01 بالفرع codex/p01-s07-document-and-version-api وPR #8 الموجودين لحفظ المراجعة والتاريخ. أمثلة Step والفروع القديمة أدناه سجل لطريقة التنفيذ السابقة.

رسائل Commit بأسلوب Conventional Commits: `type(scope): meaningful change [Pxx-Syy]`. مثال: `chore(repo): configure git workflow and pull request template [P00-S04]`. كل Commit يشرح التغيير الفعلي؛ معرف الخطوة وحده أو update/fixes/finish-step غير كافٍ. الأنواع المعتادة docs وchore وfeat وfix وtest.

PR واحد للمرحلة إلى main يجمع مخرجات الخطوات وأدلة V1–V4 والقرارات والقيود، ويربط PHASE_REVIEW وملفات الخطوات وHandoff ويستخدم [القالب](../.github/pull_request_template.md). أكثر من Commit مسموح داخل نفس PR عند وجود تغييرات مميزة؛ تبقى معرفات الخطوات في رسائلها.

راجع Diff قبل كل Commit وPush والدمج، بما يشمل الملفات الجديدة والأسرار والملفات الثنائية. استخدم `git add -- <paths>` لقائمة مختارة بدل الإضافة بالجملة. لا تستخدم force push على main، ولا تعِد كتابة تاريخ موجود. إذا ظهر تاريخ بعيد غير متوقع، توقف عن الرفع وافحصه ثم حافظ عليه بدمج مدروس؛ لا تستبدله بتاريخ محلي.

سجل المرحلة InProgress عند البدء، ثم InReview عند جاهزية مراجعتها. تميز الخطوة ExecutionStatus وVerificationStatus عن UserApproval وV4؛ InternalReady مسموح للتسليم داخل المرحلة بعد التحقق. لا تسجل Done أو تسليم المرحلة التالية Ready قبل اعتماد المستخدم المطلوب. سجل الفحوص الفعلية وسبب N/A والفشل والعائق؛ وجود PR أو نجاح Push أو CI لا يعني اعتماد المرحلة. لا دمج أو تغيير Branch Protection أو تكاملات في إذن تنفيذ P01 الحالي.

## إغلاق P05 المأذون D026

قبول المستخدم تقني صريح بتاريخ2026-12-02 يشمل التنظيم وقائمة منتجات المالك. يسمح Commit/Push لنفس فرع PR12 ثم Ready وSquash بعد فحوص الإغلاق وCI الرأس نفسه وفحص الحماية دون تجاوز. main تحدث ff-only؛ تسليم P06 Ready مشروط بفحوص ما بعد الدمج وCI main، ولا إذن تنفيذ P06 أوملفاتها. التجربة الشخصية والشرح Deferred وليسا Passed. يحفظ فرع P05 وWord وSeed والحزم وSDK والبيانات والـvolumes والجدول. يسجل إيصال الدمج الفعلي على فرع P05 المحفوظ بعد تحقق البوابة، دون Commit مباشر على main أوإعادة كتابة تاريخها. [سجل الإغلاق](../planning/phase-05/CLOSURE.md)؛ الأذونات الأقدم تاريخية.

## استكمال قائمة المالك وتسليم التنظيم D025

أذن المستخدم بتاريخ2026-12-02 بإضافة قائمة منتجات متجر المالك فيP05 مع حفظ تنظيمD024، وفصل التنظيم والإضافة فيcommits قابلة للبناء قدر الإمكان، ثمCommit/Push وتحديث نفسDraft PR12 وانتظارCI على الرأس النهائي. القائمة لا تغير القراءة العامة أوالنشر أوالموافقة؛ لا بحث عام أوP06. تظلP05 InReview وUserApproval/V4 Pending وتسليمP06 Draft؛ لاReady أوMerge أوتسجيل اعتماد. [دليل المتابعة](../planning/phase-05/merchant-product-list-verification.json) مستقل عنCI التسليم السابقة. يبقىTARGET_SCHEDULE دون تعديل أوstaging.

## إذن تنفيذ P05 الحالي D023

نجحت بوابة P04 عندmain01dc8f631add967852cc134cb0113967845a75e3 وفق D022؛ [الإيصال](../planning/phase-04/MERGE_RECEIPT.md). الفرع codex/p05-implement-products-listings-and-image-storage يبدأ منها لتنفيذ S01–S09 بالتتابع بعد التحقق التقني، ثم تسليم Draft/InReview مع UserApproval/V4 Pending وتسليم P06 Draft. لا دمج P05 أوP06 أوFrontend أوGoogle Maps. التجربة والشرح Deferred؛ الأذونات الأقدم تاريخية.

## إذن D022 الحالي لإغلاق P04 وتنفيذ P05 المشروط

قبول تقني صريح بتاريخ 2026-11-28 يجيز Commit/Push وReady وSquash لـPR #11 بعد نجاح فحوص الإغلاق وCI على رأسه وفحص الحماية، مع حفظ الفرع. يبدأ تنفيذ P05-S01 إلى S09 بعد الدمج والتحقق بعده وCI main وتسليم Ready فقط. تسلم P05 Draft/InReview واعتماد المستخدم وV4 Pending وP06 Draft؛ لا دمجها أوبدء P06. التجربة الشخصية والشرح Deferred. الأذونات الأقدم أدناه محفوظة كتاريخ.

## إذن تنفيذ P04 الحالي

D021 يثبتنجاحبوابةP03 وفقD020 عندmain63b189618a9c856151920da7669a4e2c9af86461. الفرع codex/p04-implement-merchants-stores-and-branches وDraft PR واحدة؛ الخطواتS01–S07بالتتابعبعدتحققالسابقة. تسليمP04InReview/UserApproval/V4Pending وتسليمP05Draft. لاReady أوMerge لـP04 ولاP05. [إيصالP03](../planning/phase-03/MERGE_RECEIPT.md) يحفظSHAوفحوصماقبلوبعدالدمج.

## إذن إغلاق P03 وتنفيذ P04 الحالي

D020 بتاريخ 2026-11-25 يجيز Commit/Push وReady وSquash لـPR #10 بعد نجاح الفحوص وCI على رأس الإغلاق وفحص الحماية دون تجاوز. يحتفظ بفرع P03 محليًا وبعيدًا. بدء P04 من main المتحقق منها مشروط بالدمج وفحوص ما بعده وCI main وتسليم Ready. P04 تسلم كاملة Draft/InReview مع UserApproval/V4 Pending وتسليم P05 Draft؛ لا دمج P04 أو بدء P05. التجربة الشخصية والشرح Deferred وليستا Passed. الأذونات الأقدم أدناه تاريخية في نطاقها.

## إذن إغلاق P02 الحالي

D017 بتاريخ 2026-11-21 يجيز Commit/Push وReady وSquash لـPR #9 بعد نجاح الفحوص وCI على رأس الإغلاق وفحص الحماية دون تجاوزها. بدء P03 مشروط بالدمج والتحقق بعده وتسليم Ready. P03 تسلم في Draft PR منفصلة دون دمجها أو بدء P04. الجدول والفروع وموارد المشاريع الأخرى محفوظة.

## إذن تنفيذ P02 السابق — تاريخي

وفق D015 وطلب المستخدم في 2026-11-10 يبدأ P02 من main b7a502051ac52f06b57c541e24f4bdde270a3392 بعد تحقق D013 ودمج PR #8 وتسليم Ready. الفرع codex/p02-implement-identity-and-account-security وDraft PR واحدة؛ Commits معبرة لكل تغيير، والتنفيذ S01–S09 بالتتابع بعد التحقق التقني. P02 تسلم InReview مع UserApproval/V4 Pending وP03 Handoff Draft؛ لا دمج أو P03 أو تغيير Branch Protection. ملف الجدول دون تعديل أو staging، والفروع والتاريخ وموارد المشاريع الأخرى محفوظة.

## إذن إغلاق P01 السابق — تاريخي

وفق D013 بتاريخ 2026-11-10 أذن المستخدم Commit/Push على فرع PR #8 الموجود ثم Ready for Review وSquash Merge بعد إعادة نجاح فحوص الإغلاق وCI على الرأس الفعلي وفحص الحماية وقابلية الدمج. هذا يستبدل منع الدمج في إذن التنفيذ السابق أعلاه لـP01 فقط؛ لا تغيير حماية أو force push أو حذف فرع. main يحدث بأمان مع فحوص بعد الدمج وCI main. P02 NotStarted وتسليمها Ready؛ لا إذن تنفيذها. التجارب الشخصية والتعليمية Deferred بقرار القبول وليست Passed. ملف TARGET_SCHEDULE.md بلا تعديل أو staging.

## مثال التنفيذ

من جذر الريبو، بعد مراجعة الحالة والاعتمادات:

```powershell
git status --short --branch
git remote -v
git ls-remote --symref origin
git fetch origin
git switch main
git pull --ff-only origin main
git switch -c chore/p00-s04-setup-git-workflow
# نفذ الخطوة ثم راجع قائمة الملفات والفرق
git diff --check
git diff
git add -- docs/GIT_WORKFLOW.md .github/pull_request_template.md .gitignore
git diff --cached --check
git diff --cached
git commit -m "chore(repo): configure git workflow and pull request template [P00-S04]"
git show --stat HEAD
git log --oneline origin/main..HEAD
git diff origin/main...HEAD
git push -u origin chore/p00-s04-setup-git-workflow
```

في هذا الجهاز Git احتاج `-c safe.directory=D:/HwalekNow` لكل أمر بسبب اختلاف الملكية؛ لم نغير إعداد safe.directory العام. افتح PR من GitHub واختر base: main وcompare: فرع الخطوة. راجع Files changed والـCommits. منع الدمج في تنفيذ S04 الأول كان حتى مراجعة المستخدم؛ بتاريخ 2026-10-04 اعتمد المستخدم المخرج وأذن بإغلاق P00 وSquash Merge لـPR #1. يجمع Squash تغييرات الـPR في Commit واحد على main؛ يحتفظ بفرع العمل، ولا يبدأ P01 بهذا الدمج. لا توجد CI مؤكدة حاليًا؛ GitHub Actions ستنشأ في خطوتها بالخطة.

## مراجعة ملفات البداية

قبل أول Commit فُحصت قائمة الملفات والتوثيق وWord XML وهوية origin؛ المحلي بلا Commits والبعيد بلا refs عند `git ls-remote origin` (exit 0). baseline تضم 16 ملفًا محددًا بالاسم، وفحص الفرق المتجه للـCommit نجح قبل إنشائه. رُفعت على main بالـCommit `efcb6a5`، وبعدها أنشئ فرع S04. لم يُحذف أي ملف مستخدم.

| الملفات | القرار والسبب |
| --- | --- |
| Hawalek_Now_Approved_Requirements_AR.docx | تتبع؛ المرجع المعتمد للمتطلبات |
| Hawalek_Now_Backend_Master_Execution_Plan_AR.docx | تتبع؛ مصدر 76 خطوة والفاحص يحتاجه؛ لم يعدل |
| docs والحالة والقرارات والنطاق؛ ROADMAP والقوالب وS01–S03 وتسليماتها والفاحص | تتبع؛ سجل التنفيذ الحالي ومدخل الاستكمال |
| planning/phase-00/handoffs/P00-S03-REVIEW-REPORT.md | تتبع؛ تقرير طلبه المستخدم وسجل مراجعة تاريخي موضح بتنبيه؛ ليس تقريرًا مؤقتًا، والنسخ المضمنة فيه تاريخية |
| Mazen_Source/ بما فيها ZIP والصور وPDF وOffice | استبعاد محلي؛ مواد بحث خام ومكررة وليست مدخل build؛ المرجع الموحد المعتمد كافٍ للتنفيذ؛ لا نشر للمرفقات الخام دون مراجعة منفصلة |
| Hawalek_Now_Project_Questions_AR_Answered.docx | استبعاد محلي؛ مرحلة مناقشة سابقة يلخصها المرجع المعتمد وسجل القرارات، لتجنب مراجع متنافسة |
| extract_project_materials.py | استبعاد محلي؛ أداة استخراج لمرة واحدة مرتبطة بمسار الجهاز وبمواد المصدر المستبعدة، وليست أداة تشغيل المشروع |
| project_materials_extracted.json | استبعاد محلي؛ مخرج مشتق يمكن إعادة توليده وليس مرجعًا معتمدًا |
| tmp/temp/artifacts وLogs وTestResults وcoverage | استبعاد؛ مخرجات مؤقتة أو مولدة؛ أدلة التحقق الدائمة تُلخص في ملفات الخطوة والتسليم |

## الاستبعادات وحماية الملفات اللازمة

[.gitignore](../.gitignore) يستبعد bin/obj وnode_modules وdist وذاكرة Angular وبيانات Docker المحلية وإعدادات IDE وملفات التطوير المحلية والأسرار. Dockerfile وcompose وmigrations وملفات الحل والمشاريع وlockfiles غير مستبعدة. `.env.example` و`.env.*.example` مسموح تتبعها بمحتوى placeholders فقط. ملفات appsettings الأساسية ليست مستبعدة؛ راجع محتواها قبل الإضافة واجعل الأسرار في إعداد محلي أو secret store. ملف .gitignore لا يزيل ملفًا سبق تتبعه؛ راجع `git ls-files` أيضًا.

يشغل [فحص قواعد Git](../planning/verify-git-workflow.ps1) عينات لمسارات ممنوعة ومسموحة باستخدام `git check-ignore --no-index` دون إنشاء ملفات أسرار أو build. حجب امتداد شهادة أو بيانات محلية استبعاد احترازي؛ إن احتاج المشروع شهادة عامة أو إعداد IDE مشترك، تُراجع إضافته المحددة أولًا.

## تنفيذ P06 وفق D027

فرع codex/p06-implement-local-product-search منmain86fba9366d14586dac956b280168929559603d30 المتحقق منها، مع حفظP05 وإيصالها علىفرعها. Commit/Push وDraft PR واحدة مأذونة؛ انتظارCI الرأس النهائي. P06 InReview وUserApproval/V4 Pending وتسليمP07 Draft/NotStarted. لاReady أوMerge أوP07؛ الجدول دونتعديل أوstaging.

## تسليم P07 وفق D031

[Draft PR #15](https://github.com/mohamedfathy5242420-cloud/HawalekNow/pull/15) واحدة على `codex/p07-implement-favorites-reports-and-merchant-notifications`. رأس التنفيذ `fcb63d88daf8eaa89d82bc5b969904ad576336d4` وCI الكاملة ناجحة. CI آخر commit تُنتظر قبل التسليم. UserApproval/V4 Pending وتسليم P08 Draft/NotStarted. الفروع والجدول محفوظة؛ لا Ready أو Merge أو force أو prune أو تغيير حماية.

## إغلاق P07 المأذون D032

قبول D032 بتاريخ 2026-12-13: P07 Approved تقنيًا عند `5e3adfb3203368379a61f22e9f6c10629fddc329`؛ إغلاقها وReady/Squash لـPR15 مأذونان بعد فحوص الإغلاق وCI رأسها. تسليم P08 Draft حتى نجاح بوابة ما بعد الدمج، وP08 NotStarted دون تنفيذ. التجربة والشرح Deferred وLearning البشرية Pending؛ البريد Mailpit للتطوير فقط، لا exactly-once، والاحتفاظ النهائي قرار مستقل. الإيصال الفعلي يسجل على فرع P07 المحفوظ دون Commit مباشر على main. الفقرات الأقدم تاريخية. [سجل الإغلاق](../planning/phase-07/CLOSURE.md).

## إغلاق P08 المأذون D034

قبول المستخدم التقني الصريح بتاريخ 2026-12-15 يخص الرأس `efe261bbff0d063aaff51843ed19e97fe2d1ebfe` وS01–S09. يسمح بوثائق وفاحصات الإغلاق فقط على نفس فرع PR16، ثم Ready وSquash بعد نجاح بوابات الإغلاق وCI رأس Commit الإغلاق، وفحص الحماية والمراجعات والـthreads والتعارضات وقابلية الدمج مباشرة. لا bypass أو force push أو تغيير حماية أو حذف فروع.

تحدث main بـfast-forward فقط إلى SHA الـSquash؛ فحوص ما بعد الدمج وCI بحدث push على نفس SHA تسبق تسليم P09 Ready. يسجل إيصال الواقعة بعد التحقق على فرع P08 المحفوظ، دون Commit مباشر على main أو إعادة كتابة التاريخ لنقله. تبقى P09 NotStarted وغير مأذونة ولا تنشأ ملفات تنفيذها. التجربة والشرح Deferred وLearning البشرية Pending، والقياس والبريد والاحتفاظ والإنتاج يحتفظون بحدود D034. [سجل الإغلاق](../planning/phase-08/CLOSURE.md).
