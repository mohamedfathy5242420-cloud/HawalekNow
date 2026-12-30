# مراجعة P10 التقنية

Phase: P10
Status: Done
ReviewedHead: 2606e23f3256e389d33d934eb24c7e1fb9be3ef8
ExecutionStatus: Verified
VerificationStatus: Passed
UserApproval: Approved
ReviewStatus: Approved
V4: Approved
UserJourneyStatus: Passed
EducationalWalkthrough: Pending
NextPhaseHandoff: Ready
ProductionReady: NotGranted

## السلوك المسلم وحدوده

[خريطة الشاشات](../../../docs/frontend/SCREEN_MAP.md) و[خطة P10](PLAN.md) تحددان النطاق.
تقدر تفتح الموقع كزائر، تشوف الأنشطة وتحدد محافظة وحي ومنطقة، وتبدّل اللغة وتحدّث
الصفحة. الاختيارات تُحفظ على الجهاز وتُراجع مقابل البيانات النشطة. تغيير الأب يلغي
الطلبات القديمة والاختيارات التابعة. الخدمة تعرض الفراغ والفشل وإعادة المحاولة.

- [S01](steps/S01.md) و[S02](steps/S02.md) للأدوات وHTTPS وAngular Standalone وSSR وSSG وCSR.
- [S03](steps/S03.md) و[S04](steps/S04.md) للهوية وPrimeNG وSCSS واتجاه الصفحة والترجمة.
- [S05](steps/S05.md) و[S06](steps/S06.md) لقراءات عامة حقيقية، GET csrf ومكان تابع.
- [S07](steps/S07.md) للتشغيل المتكرر والفحوص والتسليم في [مسودة واحدة](https://github.com/mohamedfathy5242420-cloud/HawalekNow/pull/18).

الصفحة العامة قابلة للقراءة في HTML قبل JavaScript. لا صفحات منتج أو متجر أو بحث
أو دخول أو لوحة إدارة هنا. عقد التعديل مختبر بمعزل فقط. إعدادات العناوين والثقة خاصة
بالتجربة المحلية ولا تعني تجهيز إنتاج أو فهرسة فعلية.

## تعديل المراجعة في 21 ديسمبر 2026

أضيف البحث في القوائم الثلاث وتغيّر اسم الحقل إلى الحي وDistrict. راجع [نتيجة إعادة الفحص](DELIVERY_REPORT.md#u02).

## التحقق V1–V4 عند التسليم الأول قبل تعديل U02

| الطبقة | الأمر أو الرحلة | SHA والبيئة | النتيجة الفعلية والدليل |
| --- | --- | --- | --- |
| V1 Static | ci وls وbuild وlint وformat:check وcheck:translations وaudit:ci وفحوص الخطة وGit | 0637639 لمصدر الواجهة على Windows وcdfedf3 في Ubuntu | بناء strict مع SSR وملفين مولّدين للخطأ، 34 مفتاحًا، لا تنبيهات تدقيق متبقية. |
| V2 Automated | test:ci وArchitecture وUnit | نفس مصدر الواجهة محليًا وعلى CI، وBackend من b13b62f | 19 اختبار واجهة. محليًا 55 للمعمارية و370 للوحدات. |
| V3 Integration | e2e -- --grep '@p10' | Windows وUbuntu، API من b13b62f، تفاصيل الرؤوس في التقرير | 12 حالة على Firefox باللغتين والعرضين. اتصال HTTPS وCookie وبيانات SQL وإيقاف وإعادة API فعلية. |
| V4 Manual Business | [U01–U06](MANUAL_REVIEW.md) | نسخة المستخدم عند التجربة | Pending |

[تقرير التسليم](DELIVERY_REPORT.md) يفصل خطأ إعداد CI ثم تعذر إعادة التشغيل على Linux وإصلاحه،
والرؤوس الأولية وبيئة كل فحص. ReviewedHead آخر تعديل تنفيذي. يثبت وصف المسودة الرأس
النهائي المتضمن لمستندات التسليم ونتائج GitHub الخاصة به، دون نسب فحص قديم لرأس جديد.

## التجربة والشرح

ابدأ من [دليل التشغيل](../../../frontend/README.md) وافتح [الموقع](https://127.0.0.1:4443/ar)
داخل متصفح التجربة، ثم [خطوات المستخدم](MANUAL_REVIEW.md) و[شرح الملفات والطلبات](CODE_WALKTHROUGH_AR.md).
أكد المستخدم U01 ثم أعاد تجربة U02 بعد التعديل وأكمل U03–U06. في 21 ديسمبر 2026 اعتمد
المرحلة بعد مراجعتها وتجربتها بنفسه وأذن بإغلاقها ودمجها. بدأ الشرح بجزء التشغيل،
وتظل الجلسة الكاملة Pending. راجع [حدود الاعتماد وفحوص الإغلاق](CLOSURE.md).
يبقى [تسليم P11](handoffs/P10-to-P11.md) Ready بعد نجاح بوابة ما بعد الدمج.

نجح الدمج والتحقق على main وأصبح تسليم P11 جاهزًا وفق [الإيصال](MERGE_RECEIPT.md).
