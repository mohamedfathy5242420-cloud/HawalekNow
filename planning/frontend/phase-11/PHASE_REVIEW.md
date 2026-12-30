# مراجعة P11

Phase: P11
Status: Done
InitialReviewedHead: 4b6fa370297fb0af393651100558c7c13e3b6379
ExecutionStatus: Verified
VerificationStatus: Passed
UserApproval: Approved
ReviewStatus: Approved
V4: Approved
UserJourneyStatus: Passed
EducationalWalkthrough: Pending
NextPhaseHandoff: Ready
ProductionReady: NotGranted

| الخطوة | السلوك الذي يمكن مراجعته |
| --- | --- |
| [S01](steps/S01.md) | نماذج typed وقواعد ثنائية اللغة توافق العقد ورسائل مشكلة آمنة. |
| [S02](steps/S02.md) | تسجيل العميل دون إرسال OTP، والانتقال للدخول بإقرار عام. تسجيل التاجر يرسل رمز التأكيد. الشروط والخصوصية والموافقة إلزامية للنوعين. |
| [S03](steps/S03.md) | تأكيد بريد التاجر عبر Mailpit، وإعادة الإرسال يخضعان لمهلة وحدود الخادم. |
| [S04](steps/S04.md) | دخول الأنواع الثلاثة والتحقق من نوع الحساب وPending من API. |
| [S05](steps/S05.md) | تجديد منسق وخروج وإلغاء جلسة مملوكة ووجهة رجوع محلية. |
| [S06](steps/S06.md) | إعادة كلمة المرور وإبطال الجلسات والحذف والاسترجاع برمز منفصل. |
| [S07](steps/S07.md) | البيئة المستمرة والحسابات المحلية وفحوص P10 وP11 والتسليم. |

الرأس المسجل أعلاه يخص التسليم الأول. يضم فرع P11 قاعدة 8–128 حرفًا لكلمات المرور الجديدة لجميع أنواع الحسابات، بما في ذلك أداة إنشاء المسؤول. تستخدم المعاينة Backend الفرع نفسه. يسجل العميل ويدخل بدون رمز تأكيد، ويقرأ ملفه عبر سياسة ActiveCustomer. يبقى تأكيد التاجر برمز البريد، وتبقى رموز الاسترجاع وتغيير كلمة المرور حسب العقد. فحوص الرأس الحالي مرتبطة بـ[مسودة P11](https://github.com/mohamedfathy5242420-cloud/HawalekNow/pull/19). [نتائج V1–V3 وحدودها](DELIVERY_REPORT.md) · [دليل التشغيل](../../../frontend/README.md)

جرّب المستخدم الرحلات واعتمد المرحلة في 30 ديسمبر 2026. [نتائج التجربة](MANUAL_REVIEW.md#نتائج-تجربة-المستخدم-في-30-ديسمبر-2026) و[حدود الاعتماد](CLOSURE.md). [شرح الكود المكتوب](CODE_WALKTHROUGH_AR.md) جاهز للنقاش، وتبقى جلسة الشرح Pending. [تسليم P12](handoffs/P11-to-P12.md) في حالة Ready بعد [الدمج](MERGE_RECEIPT.md)، والبدء غير مأذون ضمن هذه المرحلة.
