# من فتح الرئيسية لحد اختيار المعادي

Phase: P10
ReviewedHead: 2606e23f3256e389d33d934eb24c7e1fb9be3ef8
EducationalWalkthrough: Pending

## قبل فتح الملفات

شغّل [البيئة](../../../frontend/README.md) وافتح [العربي](https://127.0.0.1:4443/ar)
في Firefox الخاص بالمشروع. إحنا زوّار. هنعرض الأنشطة ونختار مكان. لو اخترت القاهرة
وبعدين قسم المعادي هتلاقي خمس مناطق بأسماء المصدر نفسه. جرب كمان «خارج الزمام»
عشان تشوف الفرق بين قائمة فاضية وفشل الاتصال.

## شجرة الملفات

```text
frontend/
├── package.json, package-lock.json, .npmrc, .node-version, VERSIONS.md
├── angular.json, tsconfig*.json, eslint.config.mjs, .prettier*, .git*
├── preview.cmd, dev.ps1, README.md
├── tools/                 تشغيل الموارد والشهادة والمتصفح وفحوص الحدود والترجمة
├── public/                الشعار والرسم
├── src/
│   ├── index.html, styles.scss, main.ts, main.server.ts, server.ts, proxy.ts
│   └── app/
│       ├── app.ts, app.html, app.config.ts, app.routes.ts, app.routes.server.ts
│       ├── core/           اللغة والرسائل ونوع الخيار
│       │   └── http/      المسارات والعميل والاعتراض والأخطاء وعقد CSRF
│       ├── shared/        حقول القوائم والرسائل و404
│       └── features/home/ العرض والحالة والتفضيل والأنشطة
└── playwright.config.ts, e2e/
```

ملفات ‎*.spec.ts جوه src جنب الجزء اللي بتختبره. ملفات e2e بتتعامل مع المتصفح
والـAPI كرحلة. برا frontend عندنا [خريطة الشاشات](../../../docs/frontend/SCREEN_MAP.md)
و[خطة الواجهة](../ROADMAP.md) و[حالة التنفيذ](../CURRENT_STATE.md). ملفات P11–P17
المحفوظة مع الخطة مرجع للتخطيط فقط. [فاحص الخطة](../verify-plan.ps1) بيتأكد من
ترتيب الخطوات والروابط، و[سجل المراجعة](PHASE_REVIEW.md) بيربط كل خطوة بتسليمها.

## خريطة الكود

المسارات دي جوه [frontend](../../../frontend/). كل جزء ليه سؤال.

| السؤال | الملفات ودورها |
| --- | --- |
| بنشغّل إيه؟ | [package.json](../../../frontend/package.json) فيه أوامر npm والإصدارات المباشرة. [القفل](../../../frontend/package-lock.json) بيثبت الشجرة. [.node-version](../../../frontend/.node-version) و[.npmrc](../../../frontend/.npmrc) و[النسخ](../../../frontend/VERSIONS.md) بيحددوا بيئة التثبيت. |
| مين بيبني؟ | [angular.json](../../../frontend/angular.json) بيحدد مداخل المتصفح والخادم والثيمات وملفات public. [TypeScript](../../../frontend/tsconfig.json) و[spec](../../../frontend/tsconfig.spec.json) و[E2E](../../../frontend/tsconfig.e2e.json) بيفصلوا أنواع التطبيق والاختبارات مع strict. |
| إزاي بتبدأ التجربة؟ | [preview.cmd](../../../frontend/preview.cmd) بينادي [dev.ps1](../../../frontend/dev.ps1). [activate](../../../frontend/tools/activate.ps1) بيضبط المسارات للعملية، و[services](../../../frontend/tools/services.ps1) بيتحقق من الملكية ويجهز SQL وMailpit وKestrel. [certificate](../../../frontend/tools/certificate.ps1) بيولّد شهادة محلية، [probe](../../../frontend/tools/probe.mjs) بيفحص HTTPS، [browser](../../../frontend/tools/browser.mjs) و[open](../../../frontend/tools/open.mjs) بيفتحوا Firefox المعزول. |
| الصفحة بتيجي منين؟ | [index.html](../../../frontend/src/index.html) هو المستند الأساسي. [server.ts](../../../frontend/src/server.ts) بيفصل الملفات والصفحات عن [proxy.ts](../../../frontend/src/proxy.ts). [main.server](../../../frontend/src/main.server.ts) بيزود إعدادات السيرفر فوق [الإعداد المشترك](../../../frontend/src/app/app.config.ts). [main](../../../frontend/src/main.ts) بيبدأ Angular في المتصفح. |
| إيه اللي ظاهر دايمًا؟ | [App](../../../frontend/src/app/app.ts) و[القالب](../../../frontend/src/app/app.html) فيهم الانتقال للمحتوى والهوية واللغة والـRouterOutlet. [styles.scss](../../../frontend/src/styles.scss) للخط والتركيز والاتجاه. [الشعار](../../../frontend/public/pin.svg) و[رسم الحي](../../../frontend/public/neighbourhood.svg) محليين. [404](../../../frontend/src/app/shared/not-found.ts) فيها رجوع للرئيسية. |
| مين بيختار اللغة؟ | [المسارات](../../../frontend/src/app/app.routes.ts) و[سياسة العرض](../../../frontend/src/app/app.routes.server.ts) بيعتمدوا على [اللغتين](../../../frontend/src/app/core/language.ts). [Locale](../../../frontend/src/app/core/locale.ts) بيختار [ar](../../../frontend/src/app/core/ar.json) أو [en](../../../frontend/src/app/core/en.json) وبيحدّث PrimeNG. |
| مين ماسك الاختيار؟ | [Home](../../../frontend/src/app/features/home/home.ts) بيوفر [HomeState](../../../frontend/src/app/features/home/home-state.ts) لنسخة الصفحة، و[القالب](../../../frontend/src/app/features/home/home.html) بيقرأها. [Choice](../../../frontend/src/app/shared/choice.ts) فيه FormControl وp-select. [Option](../../../frontend/src/app/core/option.ts) عقد العرض. [Preferences](../../../frontend/src/app/features/home/preferences.ts) بتخزن معرفات فقط. |
| لو مفيش نتيجة؟ | [OptionList](../../../frontend/src/app/features/home/option-list.ts) بيدير البيانات والتحميل والخطأ والإلغاء. [ListStatus](../../../frontend/src/app/features/home/list-status.ts) بيختار الرسالة ويحسب وقت الانتظار. [Feedback](../../../frontend/src/app/shared/feedback.ts) بيرسمها وبيطلع retry. [SCSS](../../../frontend/src/app/features/home/home.scss) للشبكة، و[ActivityIcon](../../../frontend/src/app/features/home/activity-icon.ts) بيختار رسمة من الاسم أو متجر عام لأي اسم جديد. |
| الطلب بيتأمّن فين؟ | [ReferenceApi](../../../frontend/src/app/core/http/reference-api.ts) بيبني المعاملات. [المسارات](../../../frontend/src/app/core/http/api-paths.ts) و[interceptor](../../../frontend/src/app/core/http/api-interceptor.ts) بيحددوا الوجهة والسلوك. [CsrfResponse](../../../frontend/src/app/core/http/csrf-response.ts) لشكل الرد و[ApiFailure](../../../frontend/src/app/core/http/api-failure.ts) للأخطاء الآمنة. |

## نفهم الكود من الملف

1. افتح server.ts. طلب الجذر بيرجع 302 للعربي افتراضيًا أو للإنجليزي لو تفضيل
   hn-lang يساوي en. المسار الصريح هو المرجع. قبل ما محرك Angular يرسم الصفحة
   بنعمل Request جديد من عنوان ثابت والمسار بس. الـCookie والـquery string ما بيروحوش
   لعملية الرسم. الرد no-store. /ar و/en بيتبنوا عند الطلب (SSR)، و/ar/404 و/en/404
   اتولدوا وقت البناء (SSG). الطلب المجهول حالته 404. مساحات الحساب والإدارة محجوزة
   للـCSR من غير شاشات أو صلاحيات جديدة. تفاصيل المنتجات والمتاجر لمرحلة تانية.
2. بص على app.config.ts. الـDI معناه إن Angular بيحضّر الاعتمادات زي HttpClient
   والخدمات ويوصلها للجزء اللي طالبها بـinject. في السيرفر كل تطبيق ليه حالة لغة
   منفصلة. الـRouter بيحمّل Home عند الحاجة وبيشغّل resolver يضبط اللغة قبل تشغيلها.
   Locale بتغير lang وdir وtitle ورسائل PrimeNG. الـSignal زي lang() قيمة بتتقري
   من القالب، وcomputed بتعيد حساب النص لما اللغة تتغير. تغيير اللغة مش ترجمة تلقائية
   لأي كلام كتبه تاجر.
3. HomeState بتطلب الأنشطة والمحافظات. الـHTTP transfer cache التلقائي مقفول.
   initial بتنقل بس مصفوفات id وname للقراءتين العامتين بمفتاح فيه اللغة، وتمسح
   القيمة المنقولة بعد استهلاكها. مفيش حساب أو CSRF أو موقع الزائر في المستند.
   hydration بتربط Angular بالعناصر اللي الخادم رسمها، وafterNextRender بيسمح
   بقراءة التفضيل المحلي بعد أول رسم في المتصفح. عشان كده مش لازم تشوف طلب الأنشطة
   الأول في Network كـXHR. تقدر تشوف أسماء الأنشطة في Response لطلب المستند.
4. في home.html، ‎@for بتكرر نفس المكوّن للمحافظة والحي والمنطقة. Choice بيعرض
   الاسم ويرجع المعرف، وeffect بيحدّث FormControl من غير إطلاق تغيير مستخدم جديد.
   لما تختار محافظة، choose بيمسح الحي والمنطقة ويلغي اشتراك طلباتهم قبل طلب
   الأحياء. ده يمنع رد قديم يوصل متأخر فيكتب فوق اختيارك. الـSCSS بيحوّل الحقول
   لعمود واحد تحت 690px. بطاقات الأنشطة عرض فقط.
5. Preferences بتحفظ hn-place لو التخزين متاح. الاستعادة بتختبر وجود كل ID في
   الرد الصحيح قبل ما تطلب أولاده. فشل الشبكة بيسيب الاختيار محفوظ. نجاح القراءة
   بقائمة تخلو من الاختيار بيمسح الجزء غير الصالح. «مسح الاختيار» محلي بالكامل.

### البحث في القوائم بعد ملاحظات U02

الاسم في الواجهة «الحي» وDistrict. فضلنا محتفظين بـcity في العقد والتخزين عشان الاختيار القديم يفضل شغال.
داخل Choice، كل p-select ليه FilterService محلية. [مقارنة الأسماء](../../../frontend/src/app/shared/place-search.ts)
بتشيل المسافات والتشكيل والتطويل من طرفي المقارنة وبتوحّد أشكال الحروف والأرقام للبحث فقط.
مثلًا البحث عن «مصرالجديدة» يلاقي «قسم مصر الجديدة». البحث بيشتغل على كل صفحات القائمة بعد تجميعها.
العدّاد بيتحسب من النتائج الظاهرة وإجمالي الخيارات، والإغلاق بيمسح كلمات البحث.
الكتابة مش بتبعت طلبات، والاختيار الصريح بس هو اللي بيغيّر المعرف.
راجع [اختبارات الأسماء](../../../frontend/src/app/shared/place-search.spec.ts)
و[رحلة البحث في المتصفح](../../../frontend/e2e/location-search.spec.ts).

قبل الترتيب، ReferenceApi بتمرّر أسماء المواقع العربية بس لـ[منسّق الاسم](../../../frontend/src/app/core/place-label.ts).
المنسّق بيقابل الكلمة الملتصقة بمدخل مطابق في [دليل المسافات](../../../frontend/src/app/core/place-spacing.ar.json).
«شجرةمريم» بتظهر «شجرة مريم» في القائمة والاختيار المحفوظ. أي كلمة جديدة مش في الدليل بتفضل زي ما هي.
الخيارات والمعرّفات بتيجي من الـAPI. الدليل ما بيضيفش مناطق ولا بيعدّل SQL.
راجع [اختبار المسافات](../../../frontend/src/app/core/place-label.spec.ts)
و[اختبار حدود التنسيق](../../../frontend/src/app/core/http/reference-api.spec.ts).

## سير الريكويست

### لما تختار قسم المعادي

- من U02، اختار القاهرة. حقل الحي بياخد خياراته من cities. لما تختار المعادي
  بيتنادى HomeState.choose ثم reload للمنطقة ثم ReferenceApi.areas. الطلب GET
  على `/api/v1/locations/areas` ومعاه governorateId وcityId وlanguage وpage وpageSize.
  بنطلب 100 في الصفحة، وRxJS expand بيتبع hasMore وreduce بيجمع النتيجة قبل الترتيب
  بالاسم. المعرف هو اللي بيفرق بين الأسماء المتشابهة.
- الـinterceptor بيرفض العناوين المطلقة والخارجية والرؤوس الحساسة اللي يحاول
  المستدعي يضيفها، ويضبط correlation وcredentials ويرفض redirects. المتصفح
  بيكلم نفس الأصل، والـproxy بيمرر القراءة لخادم HTTPS ثابت من غير Cookies للقراءات العامة.
  طلبات SSR بتروح للـAPI مباشرة من قائمة مسموحة بدون credentials.
- [Program](../../../backend/src/HawalekNow.Api/Program.cs) بيسجل الخدمات والـmiddleware.
  [LocationOptionsController.Areas](../../../backend/src/HawalekNow.Api/Modules/Locations/LocationControllers.cs)
  بيستقبل المعرفين ويمرر [LocationOptionsQuery](../../../backend/src/HawalekNow.Application/Modules/Locations/Features/Locations/LocationOptions/LocationOptionsQuery.cs)
  من خلال ISender في MediatR. [LocationOptionsHandler](../../../backend/src/HawalekNow.Application/Modules/Locations/Features/Locations/LocationOptions/LocationOptionsHandler.cs)
  بيمررهم لـ[ILocationQueries](../../../backend/src/HawalekNow.Application/Modules/Locations/Abstractions/ILocationQueries.cs).
- [CachedLocationQueries](../../../backend/src/HawalekNow.Infrastructure/Modules/Locations/CachedLocationQueries.cs)
  بيكوّن مفتاح فيه النوع واللغة والأبوين والصفحة والحجم. لو [الذاكرة](../../../backend/src/HawalekNow.Infrastructure/Shared/Caching/ReferenceOptionsCache.cs)
  فيها نتيجة صالحة، الطلب يقدر يرجع من غير SQL جديدة. لو مفيش، [LocationQueries.OptionsAsync](../../../backend/src/HawalekNow.Infrastructure/Modules/Locations/LocationQueries.cs)
  بيتحقق من المدخلات وبيفتح **معاملة قراءة**. [LocationStateLock](../../../backend/src/HawalekNow.Infrastructure/Modules/Locations/LocationStateLock.cs)
  بياخد Shared application lock مالكه المعاملة، عشان فحص الأب وقراءة أولاده يشوفوا
  شجرة متسقة. بيتأكد إن المحافظة نشطة والمدينة نشطة وتابعة لها. لو الأب مش متاح
  بيرجع صفحة فاضية وتنتهي المعاملة عند التخلص منها. القراءة العادية AsNoTracking
  بتفلتر Areas بالمدينة والتفعيل، وترتب بالمعرف، وتاخد عنصر زيادة لمعرفة hasMore،
  وتختار NameAr أو NameEn، ثم CommitAsync. الـResult بيتحوّل لصفحة JSON فيها
  items وpage وpageSize وhasMore. الـSignal بتغيّر خيارات القائمة.
- الأنشطة مسار مختلف عبر [ListActivitiesHandler](../../../backend/src/HawalekNow.Application/Modules/Catalog/Features/ReferenceData/ListActivities/ListActivitiesHandler.cs).
  [ActivitiesAsync](../../../backend/src/HawalekNow.Infrastructure/Modules/Catalog/CatalogQueries.cs)
  بتقرأ الأنشطة النشطة من غير فتح معاملة صريحة في الدالة دي.

### لو الاتصال فشل، وإيه اللي بيتكتب؟

في U05 لما الخدمة تتوقف الوكيل يرجع 503، وقراءة SSR تقدر تفشل قبل وصول HTTP.
ApiFailure بيختار رسالة محلية، ويتجاهل النص التشخيصي، ويقبل معرّف ربط محدود.
401 و403 و409 و429 ليهم رسائل مختلفة. Retry-After بيحدد وقت الانتظار. إعادة
المحاولة بتبدأ قراءة بس. مفيش RowVersion أو تعديل تجاري أو refresh في الرحلة.

التجهيز الأول بس بيشغّل [ReferenceDataSeeder](../../../backend/src/HawalekNow.Infrastructure/Modules/Locations/ReferenceDataSeeder.cs)
في قاعدة P10 بعد الـmigrations. الاستيراد جوه معاملة واحدة بتقفل Catalog ثم Locations
وبتعمل Commit بعد حفظ المراجع، وبعده إبطال الذاكرة. اختيارك في المتصفح ما بيعملش
Domain Event أو Audit كتابة أو Outbox أو Job أو Email أو تتبع Analytics.
Background مقفول في المشغل ده. SQL/FTS وMailpit موجودين للتجربة. مفيش بحث أو إرسال بريد هنا.

أساس التعديل بيطلب GET [csrf](../../../backend/src/HawalekNow.Api/Modules/Identity/CsrfController.cs)
قبل كل mutation، ويتأكد من headerName ويرسل requestToken في X-CSRF-TOKEN لنفس الطلب.
الـCookie نفسها HttpOnly وSecure وSameSite Strict. مفيش Bearer أو حفظ token أو إعادة
إرسال عمياء. الوكيل الحالي بيعرض القراءات الخمس فقط. اختبار التعديل معزول. الدخول
والتجديد وتوسيع المسارات ليهم يحتاجوا إذن P11.

## نجرب ونراقب ونختبر

افتح Network في Firefox وفلتر locations في U02. تابع status واسم المسار
وX-Correlation-ID فقط. ما تنسخش Cookies أو رد CSRF أو HAR. في U05 أوقف الـAPI
وارجعها زي [دليل التجربة](MANUAL_REVIEW.md). في U06 جرب Tab ثم Enter على زر التخطي.

- [اختبار اللغة](../../../frontend/src/app/core/locale.spec.ts) و[تماثل المفاتيح](../../../frontend/tools/translations.mjs)
  بيفحصوا النصوص والاتجاه. [Choice](../../../frontend/src/app/shared/choice.spec.ts)
  و[Feedback](../../../frontend/src/app/shared/feedback.spec.ts) بيختبروا تعطيل الاختيار وإعادة المحاولة.
- [HomeState](../../../frontend/src/app/features/home/home-state.spec.ts) بيختبر الإلغاء والاختيار القديم،
  و[اختبارات HTTP](../../../frontend/src/app/core/http/api-interceptor.spec.ts) بتعزل الردود
  للتحقق من حدود العنوان والتعديل والأخطاء والصفحات. ده مش دليل تكامل لوحده.
- [Playwright](../../../frontend/playwright.config.ts) و[التجهيز](../../../frontend/tools/setup-browser.mjs)
  بيشغّلوا [العرض](../../../frontend/e2e/rendering.spec.ts) و[اللغة](../../../frontend/e2e/language.spec.ts)
  و[الكيبورد](../../../frontend/e2e/layout.spec.ts) و[الـAPI](../../../frontend/e2e/api.spec.ts)
  و[اختيار المكان وتعطل الخدمة](../../../frontend/e2e/home.spec.ts) على الخوادم الحقيقية.
- [CI](../../../.github/workflows/p10-frontend.yml) بتعيد التشغيل من القفل.
  [فحص الحدود](../../../frontend/tools/boundaries.mjs) و[ESLint](../../../frontend/eslint.config.mjs)
  و[Prettier](../../../frontend/.prettierrc.json) بيحموا التنظيم والتنسيق.
  [.gitignore](../../../frontend/.gitignore) و[استبعادات التنسيق](../../../frontend/.prettierignore)
  للنتائج المولدة، و[.gitattributes](../../../frontend/.gitattributes) لتوحيد نهايات السطور.

## جلسة الأسئلة

الدليل مكتوب. لسه ما عملناش جلسة الشرح. نبدأ بفتح الصفحة وقراءة HTML، ثم نتابع
اختيار الحي، وبعدها نجرب الفشل. نقف بعد كل جزء لأسئلتك قبل الانتقال للي بعده.
