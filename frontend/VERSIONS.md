# بيئة P10 وP11

اختيار Windows وLinux في 20 ديسمبر 2026. النسخ المباشرة مثبتة في
[package.json](package.json) والشجرة وبصمات الحزم في [package-lock.json](package-lock.json).
نعيد التثبيت بـ npm ci، ونرفض تعارض peer أو engine أو advisory متوسطة فأعلى
أو فشل مصدر التدقيق. تغيير major أو رخصة يستدعي مراجعة جديدة.

| الأداة | الإصدار | الترخيص وسبب الاختيار |
| --- | --- | --- |
| Node وnpm المرفقة | 24.24.0 و11.21.3 | [Node LTS](https://nodejs.org/en/about/previous-releases) MIT مع إشعارات المكونات و[npm](https://github.com/npm/cli/blob/latest/LICENSE) Artistic-2.0 |
| Angular وcompiler | 21.2.28 | MIT، [LTS](https://angular.dev/reference/releases) و[توافق](https://angular.dev/reference/versions) مع Node 24 وTypeScript 5.9.3 وRxJS 7.8.2 (الأخيران Apache-2.0) |
| CLI وbuild وSSR وCDK | 21.2.34 وCDK 21.2.14 | MIT، تطابق major مع Angular |
| PrimeNG وPrimeUIX Themes | 21.1.10 و2.0.3 | MIT في [سلسلة 21](https://registry.npmjs.org/primeng/21.1.10) و[Themes 2](https://registry.npmjs.org/@primeuix/themes/2.0.3). تشترط PrimeNG 21 نظائر Angular وCDK من 21 |
| Cairo Variable | 5.3.1 | OFL-1.1. تُخدم الأصول محليًا |
| Playwright Test وFirefox الخاص به | 1.66.1 | Apache-2.0 للأداة. Firefox يخضع لشروط موزيلا وMPL-2.0 ومكونات أخرى. تنزيل اختباري منفصل |
| tslib و@types/node | 2.9.1 و24.10.1 | 0BSD وMIT |
| ESLint وangular-eslint وtypescript-eslint وPrettier وjsdom وVitest | الإصدارات الدقيقة في devDependencies | MIT، Vitest 4 يطابق peer للباني |

فُحصت حزم 22 قبل كتابة التطبيق. استبعدنا PrimeNG 22 وThemes 3 بسبب
[تغيير الترخيص](https://primeui.dev/nextchapter) والحاجة إلى مفتاح وتقييم أهلية.
لا نفترض أهلية Community أو دعمًا تجاريًا. راجع صيانة السلسلة المفتوحة والتدقيق
قبل كل ترقية، واحتفظ بإشعارات التوزيع في ناتج البناء.

## مراجعة الاعتمادات الانتقالية

كشف أول تدقيق لـ21 عن 19 نتيجة بعد احتساب الآثار المتسلسلة. ثبتنا في overrides
الإصلاحات في semver 7.8.6 بدل 7.7.4 فقط، وcss-what 8.1.0 وglob 15.0.9
وminimatch 11.0.31 وtar 8.2.3 (رُفعتا في 30 ديسمبر 2026 بعد نشرتين جديدتين). بعضها يغيّر major داخل أدوات البناء؛ يجب إعادة
فحص تثبيت المنصتين والبناء وتنسيق CSS وlint والاختبارات عند تحديث الشجرة.
لا تجاهل للـpeer dependencies. تُزال القيود عند دعم الحزم الأم للنسخ المصححة.

في 23 ديسمبر 2026 كشف التدقيق في P11 خمس نتائج عالية في شجرة بناء CSS.
حزمة beasties 0.4.1 كانت تستدعي domutils 3.2.2 عبر css-select وhtmlparser2.
توضح [النشرة](https://github.com/advisories/GHSA-42h4-gpjh-8xhf) أن الإصلاح يبدأ
من 4.1.0 وأن سلسلة 3 لا تتضمنه. قيدنا طلب 0.4.1 وحده إلى
[beasties 0.5.7](https://registry.npmjs.org/beasties/0.5.7) بنفس Apache-2.0.
يطلب هذا الإصدار Node 20.19 فأحدث ويدعم css-select 7 وhtmlparser2 12،
وبذلك تستخدم الشجرتان domutils 4.1.2 بترخيص BSD-2-Clause.
لم تتغير نسخ Angular أو PrimeNG أو أدوات Backend. عند تحديث الباني راجع
إزالة هذا القيد مع إعادة بناء SSR وSSG والتحقق من التنسيق والرحلات.

## حدود العرض والتشغيل

وفق [Angular Hybrid](https://angular.dev/guide/ssr) تكون الرئيسية /ar و/en ديناميكية
عامة SSR مع hydration. نولّد صفحة خطأ ثابتة لكل لغة بـSSG، ونعيد حالة 404 للمسار
المجهول. مساحة الحساب والتاجر والإدارة CSR بلا صفحات صورية. لا بيانات مستخدم
أو تحديد موقع دقيق في الخادم. لا يجري إرسال Cookies أو CSRF إلى SSR أو التخزين المنقول.
المنتجات والمتاجر ووسوم الفهرسة التفصيلية P12. لا ضمان للترتيب أو نشر.

بيئة التطوير منفصلة في tmp/p10. SQL Server 17.0.5015.4 مع FTS (EnterpriseDeveloper
للاختبار فقط) وMailpit v1.31.6 من صور المستودع. تحصر
[سياسة شهادات Firefox](https://mozilla.github.io/policy-templates/#certificates--install)
الثقة في متصفح Playwright داخل هذا المشروع. لا تعديل لشهادة النظام.

## اللغة

تُستخدم [مسافات الأسماء العربية](src/app/core/place-spacing.ar.json) لتنسيق الكلمات
الملتصقة في أسماء المواقع الواردة من API فقط. المصدر
[Open Admin Data — Egypt](https://github.com/open-admin-data/egypt-administrative-divisions/tree/76b47b22872288c0d8b0c757975980e6986945e8)
حقوقه © 2026 jakkrapongt بموجب [CC BY 4.0](https://creativecommons.org/licenses/by/4.0/).
التغيير مسافات فقط. راجع [النسبة والبصمات](../backend/src/HawalekNow.Infrastructure/Modules/Locations/SeedData/SOURCE.md)
و[الترخيص](../backend/src/HawalekNow.Infrastructure/Modules/Locations/SeedData/LICENSE.txt).

قواميس JSON محلية typed مع Signal داخل خدمة Angular لكل تطبيق. لا طلب ملف لغة
أثناء الإماهة، ويقرأ PrimeNG نفس العبارات. يكفي ذلك لعدد الرسائل الحالي من دون
تحميل مكتبة إضافية. ngx-translate 18.2.0 مرشح متوافق مع peer Angular 18+
عند الحاجة إلى تحميل مجزأ أو رسائل مركبة. البيانات المرجعية تُطلب بلغتها من
الخادم، وتظل أي نصوص تاجر حرة كما هي. يستعمل الجذر Cookie لغة غير حساسة فقط.
