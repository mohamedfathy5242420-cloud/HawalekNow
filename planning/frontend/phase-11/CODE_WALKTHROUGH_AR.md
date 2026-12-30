# شرح كود حسابات P11

ابدأ بالتسجيل ثم افتح Network في Firefox الخاص بالمشروع. راقب الطريقة والمسار والحالة لكل طلب. استخدم حسابًا وهميًا واترك Cookies وحقول كلمة السر وOTP وCSRF داخل جلسة التجربة.

## خريطة ملفات الواجهة

جذر المسارات في الجدول هو `frontend/`. الروابط في أول عمود تفتح المصدر. ملفات TypeScript التي لها قالب HTML منفصل تستخدمه عبر `templateUrl`.

| الملفات | المسؤولية |
| --- | --- |
| [app.routes.ts](../../../frontend/src/app/app.routes.ts)، app.routes.server.ts وapp.ts وapp.html | مسارات ar وen وتحميل الحساب عند زيارته. زر اللغة يحافظ على مسار الصفحة ويترك الحقول الحساسة. الرئيسية SSR، والشروط والخصوصية SSG، والحسابات CSR مع noindex وno-store. |
| [core/ar.json](../../../frontend/src/app/core/ar.json) وen.json وstyles.scss | نصوص الحقول والحالات باللغتين، اتجاه الصفحة والتنسيق العام. |
| [account-forms.ts](../../../frontend/src/app/features/account/account-forms.ts)، validation/email.ts وidentifier.ts وpassword.ts وusername.ts | Reactive Forms لكل عملية. تحقق الشكل والطول والنوع قبل الإرسال. كلمة السر الجديدة تُقاس بنقاط Unicode والرمز نص يحتفظ بالصفر في أوله. تحقق الخادم هو المرجع. |
| [models](../../../frontend/src/app/features/account/models) | لكل جسم HTTP نوع مستقل باسمه. ملفات RegisterCustomerRequest وRegisterMerchantRequest تحمل الاسم والبريد والسر والموافقة. LoginRequest يضيف النوع بدل الموافقة ويستخدم identifier. RequestEmailCodeRequest وRequestPasswordResetRequest وRequestAccountRecoveryRequest تحمل النوع والبريد. VerifyEmailCodeRequest وRecoverAccountRequest تضيفان الرمز وResetPasswordRequest يضيف الرمز والسر الجديد. DeleteAccountRequest يحمل كلمة السر الحالية. account-type يحدد الأنواع، وSessionActor وCustomerProfile وMerchantAccount وAccountSession تصف القراءة. |
| [register.ts](../../../frontend/src/app/features/account/register.ts) وregister.html وpolicy.ts | اختيار النوع من المسار، قبول صريح وروابط النصوص المحلية. العميل ينتقل للدخول بإقرار عام، والتاجر ينتقل إلى التأكيد. |
| [confirm.ts](../../../frontend/src/app/features/account/confirm.ts) وconfirm.html وcode-wait.ts وmail-step.ts | إرسال الرمز والتحقق منه. CodeWait يحسب الستين ثانية من وقت الطلب. MailStep يسلّم البريد والنوع ووقت الإرسال مرة واحدة في الذاكرة إلى الصفحة التالية. |
| [login.ts](../../../frontend/src/app/features/account/login.ts) وlogin.html وauth-routes.ts وdestination.ts | دخول العميل بالبريد والتاجر بالبريد أو الاسم، ومسار مستقل للمسؤول. العودة بعد الدخول تقبل رابط الجلسات المحلي المطابق للغة والدور فقط. |
| [private-routes.ts](../../../frontend/src/app/features/account/private-routes.ts) وprofile.ts وprofile.html | الحارس يقرأ me ويستخدم النوع الذي أعاده الخادم. ملف العميل يقرأ بريده واسمه، ملف التاجر يعرض حالة المراجعة، وملف المسؤول يعرض تحقق الصلاحية. |
| [sessions.ts](../../../frontend/src/app/features/account/sessions.ts) وsessions.html | تعرض الواجهة الجلسات النشطة وتحدد الحالية، وتطلب تأكيدًا قبل إلغاء الأخرى. الخروج الفردي والجماعي في profile. |
| [forgot-password.ts](../../../frontend/src/app/features/account/forgot-password.ts)، reset-password.ts وreset-password.html، delete-account.ts، recover-account.ts وrecover-account.html | طلب الرمز ثم تعيين السر، أو تعطيل الحساب بعد إدخال السر والإقرار، ثم رحلة استرجاع مستقلة برمز غرضه AccountRecovery. |
| [field.ts](../../../frontend/src/app/features/account/field.ts)، mail-fields.ts وfields.scss وaccount.scss وaction-state.ts وaction-message.ts | الحقول ورسائلها المرتبطة بـARIA، حالات التحميل والخطأ وRetry-After، تنسيق الحساب المتجاوب، وتنظيف الاشتراكات والمؤقتات عند مغادرة الشاشة. |
| [identity-api.ts](../../../frontend/src/app/features/account/identity-api.ts) وprivate-reads.ts وcore/http/api-failure.ts | خدمة الطلبات typed، إعادة قراءة واحدة بعد التجديد، توحيد الحالة ووقت المحاولة التالية. عرض الخطأ يستخدم رسالة محلية دون عرض محتوى ProblemDetails الخام. |
| [core/http/api-interceptor.ts](../../../frontend/src/app/core/http/api-interceptor.ts)، src/proxy.ts وsrc/server.ts | حدود أصل الطلب، CSRF لكل تعديل، وكيل HTTPS بقائمة مسارات وطرق محددة. |
| [e2e/account.spec.ts](../../../frontend/e2e/account.spec.ts)، lifecycle.spec.ts وmailbox.ts وplaywright.config.ts | Playwright بمتصفح حقيقي وقراءة بريد المستلم العشوائي دون طباعة رمز، مع فحوص SQL والملكية والانتهاء واللغتين. ملفات spec في feature تفحص النماذج، مؤقت الإعادة، نموذج دخول الإدارة، وجهة الرجوع، التجديد وشرط ملكية التعديل. |
| [dev.ps1](../../../frontend/dev.ps1)، tools/services.ps1 وtools/check-registration.ps1 وtools/open.mjs وtools/prepare-accounts.mjs | تشغيل الموارد المملوكة، تهيئة قاعدة P11، عد صفّي التسجيل، فتح Firefox ثانٍ، وتجهيز عميل وتاجر مؤكدين. الحساب الإداري ينشأ بأمر Backend المخصص. |
| [CI](../../../.github/workflows/p10-frontend.yml)، package.json وpackage-lock.json | تختبر CI مرحلتي P10 وP11 على الخدمات الفعلية. ملف القفل يثبت تحديث اعتماد بناء CSS الوارد في دليل النسخ. |

## تتبع التسجيل والتأكيد

```mermaid
sequenceDiagram
    participant U as Firefox
    participant A as Angular
    participant P as HTTPS proxy
    participant B as ASP.NET API
    participant D as SQL
    participant W as Outbox worker
    participant M as Mailpit
    U->>A: موافقة وإرسال النموذج
    A->>P: GET identity/csrf
    P->>B: طلب token مع Cookies الحالية
    B-->>A: Cookie وrequestToken
    A->>P: POST customers/register مع CSRF
    P->>B: تمرير الجسم إلى المسار المسموح
    B->>D: معاملة الحساب والموافقة من غير OTP
    B-->>U: 204 عام ثم صفحة الدخول
    U->>A: دخول بكلمة المرور
    A->>B: POST login عبر الوكيل وCSRF
    B-->>U: جلسة في Cookies
    A->>B: GET me ثم GET customer-profile
    B->>D: قراءة الملف بسياسة ActiveCustomer
    B-->>A: بيانات العميل النشط
    Note over A,M: التسجيل والتأكيد للتاجر لهما مسار مستقل
    A->>B: POST merchants/register عبر الوكيل وCSRF
    B->>D: إنشاء تاجر Pending وتحدي التأكيد وOutbox
    B-->>U: 204 عام ثم صفحة تأكيد بريد التاجر
    W->>D: التقاط نية البريد بعد Commit
    W->>M: إرسال OTP
    U->>A: إدخال الرمز
    A->>B: POST email/verify عبر الوكيل وCSRF
    B->>D: تثبيت تأكيد البريد مع بقاء موافقة التاجر Pending
```

في `Register.submit()` يتحقق `ActionState.valid()` من النموذج ثم تختار الشاشة دالة النوع في `IdentityApi`. يطلب `apiInterceptor` رمزًا جديدًا لـCSRF لكل تعديل، ويضعه في الهيدر لطلب الأصل نفسه. `relay` يفحص الـOrigin وطريقة الطلب والمسار، وينقل Cookies المحددة وخصائصها واستجابة API دون نقل الهوية إلى SSR أو TransferState. يتحقق Authorization filter من CSRF. المتصفح يحتفظ بـAccess وRefresh كـCookies من نوع Secure وHttpOnly وSameSite=Strict.

يرسل RegistrationController الأمر عبر `ISender` إلى RegisterCustomerHandler أو RegisterMerchantHandler. يحفظ AccountRegistration المستخدم وقبول الشروط. في فرع التاجر ينشئ ملف Pending، ويضيف EmailConfirmationService التحدي ونية `identity.email-otp.v1` داخل المعاملة نفسها. رد التسجيل 204 عام ولا يصدر جلسة. تسجيل العميل يوجّه إلى الدخول، ولا يستدعي أي طلب تأكيد. شاشة Confirm في Angular ترسل Merchant فقط. يستهلك VerifyEmailCodeHandler الرمز الصحيح ويحدّث إثبات البريد. تبقى مكونات طلب رمز تغيير كلمة المرور واسترجاع الحساب مشتركة للأنواع التي يدعمها العقد.

الحارس `signedIn` يعتمد على `GET me` ويوجّه حسب النوع، ويرد إلى الدخول عند 401. في `Profile` يطلب العميل ملفه من `GET customer-profile` بمجرد وجود جلسة Customer. يعرض Angular استجابة API كما هي من دون تعديل `emailConfirmed`. يحصر Backend سياسة ActiveCustomer في جلسة عميل نشط وملفه المملوك. تستخدم المفضلة والبلاغات السياسة نفسها، وتقبل Analytics أحداث العميل النشط غير المؤكد. مسار الحساب يعيد تشغيل الحارس عند الضغط على «حسابي» والصفحة مفتوحة، عبر `onSameUrlNavigation` و`runGuardsAndResolvers`، فيتحول إلى الدخول بعد حذف الحساب. حالة التاجر غير المؤكد تعرض رابط تأكيد، وبعده يقرأ العميل البرمجي حالة Pending من API.

عند التسجيل وإعادة التعيين، يطبق [password.ts](../../../frontend/src/app/features/account/validation/password.ts) قاعدة [PasswordRules.cs](../../../backend/src/HawalekNow.Domain/Modules/Identity/PasswordRules.cs). تعد `Array.from` و`EnumerateRunes()` نقاط ترميز Unicode نفسها. الرمز التعبيري المفرد يحسب نقطة واحدة، ويحسب الحرف وعلامة التشكيل المنفصلة نقطتين. المجال 8–128، والمسافات البيضاء فقط مرفوضة بمجموعة `White_Space` المطابقة لـ.NET، وتبقى قائمة الكلمات الشائعة المحظورة. التلميحات مترجمة في القاموسين. نموذج الدخول يرسل كلمة المرور الأصلية حتى 512 وحدة UTF-16 ويترك مطابقتها لـAPI، لذلك تعمل كلمات المرور القديمة وكلمات الثمانية أحرف.

## الدخول والجلسات والعمليات اللاحقة

| العملية | من الصفحة إلى SQL | المعاملة والنتيجة |
| --- | --- | --- |
| دخول وتجديد | Login أو PrivateReads → IdentityApi وHttpClient → SessionsController → LoginHandler أو RefreshSessionHandler → AccountSessions | قفل حالة المستخدم وحفظ جلسة واعتماد التجديد داخل SQL. الدور وحالة البريد يعادان من SQL عبر me. التجديد يستهلك الاعتماد السابق داخل نفس المعاملة. لا بريد أو Outbox لهذه العملية. |
| عرض الحساب والجلسات | signedIn وProfile وSessions → AccountQueriesController → MyCustomerIdentityHandler أو MySessionsHandler → IdentityAccountQueries. مسارا me وadmin/session يستعملان IAccountSessions مباشرة. MerchantAccountController يقرأ IMerchantAccounts مباشرة. | قراءات حسب المستخدم من سياق المصادقة. لا معاملة كتابة أو Job عند عرض البيانات. |
| الخروج والإلغاء | Profile أو Sessions → IdentityApi.owned → AccountSecurityController → LogoutHandler أو LogoutAllHandler أو RevokeSessionHandler → AccountSessionManagement | يتحقق العميل من أن الجلسة المعروضة ما زالت الحالية. الخلفية تختار المالك من السياق أو اعتماد refresh للخروج المفرد. كتابة الإلغاء في معاملة. الطلب التالي من جلسة ملغاة يرفض. لا بريد أو Job. |
| طلب إعادة كلمة السر وتعيينها | ForgotPassword وResetPassword → AccountSecurityController → RequestPasswordResetHandler أو ResetPasswordHandler → PasswordRecovery | طلب الرمز يكتب تحديًا ونية بريد مؤهل داخل معاملة. التعيين يحفظ كلمة السر الجديدة ويستهلك الرمز ويلغي الجلسات السابقة قبل Commit واحد. |
| الحذف | DeleteAccount → DELETE identity/account → AccountLifecycleController → DeleteAccountHandler → AccountLifecycle | يتحقق من كلمة السر، يوقف الحساب، يلغي الجلسات والرموز، ويكتب حدث التدقيق Requested وموعدًا ثابتًا ونية `identity.deletion-schedule.v1` في معاملة واحدة. |
| طلب استرجاع وإتمامه | RecoverAccount → AccountLifecycleController → RequestAccountRecoveryHandler أو RecoverAccountHandler → AccountLifecycle | طلب الرمز المؤهل يكتب نية البريد. التحقق قبل 30 يومًا يعيد Active ويُبطل الرموز ويسجل Recovered في نفس المعاملة. الدخول التالي يصدر جلسة جديدة. |

في `PrivateReads.get()` يبدأ التجديد عند 401 فقط. الطلبات في التبويب تشترك في Promise، وWeb Locks في Firefox ينسّق التبويبات. داخل القفل يُقرأ me مرة ثانية قبل محاولة التدوير. مؤشر واحد مشترك بقيمة `1` في localStorage يدل على تدوير غير محسوم. لا يحتوي المؤشر بيانات اعتماد. بعد ضياع النتيجة، إذا ظل me يرفض، يطلب الحارس تسجيل دخول جديد بدل إرسال Refresh محتملة الاستهلاك. نجاح الدخول أو التجديد يمسح المؤشر. تحصل كل كتابة مقصودة من المستخدم على CSRF جديد. القراءة وحدها تُعاد آليًا مرة واحدة.

## ما يحدث بعد Commit

- [OutboxPump](../../../backend/src/HawalekNow.Infrastructure/Shared/Messaging/OutboxPump.cs) يعمل عند بدء الخدمة وكل دقيقة عبر Hangfire في قاعدة الاختبار. يلتقط الصفوف بمدة حجز. [EmailOtpHandler](../../../backend/src/HawalekNow.Infrastructure/Modules/Identity/EmailOtpHandler.cs) يراجع نسخة التحدي وحالته وموعده قبل إرسال SMTP المحلي إلى Mailpit. الإرسال خارج معاملة الطلب. HTTP 204 لا يثبت وصول البريد. إذا استلم SMTP البريد وفُقد التأكيد قد تتكرر الرسالة نفسها.
- [DeletionScheduleHandler](../../../backend/src/HawalekNow.Infrastructure/Modules/Identity/DeletionScheduleHandler.cs) يراجع الحالة والنسخة ثم يجدول [AccountPurgeJob](../../../backend/src/HawalekNow.Infrastructure/Modules/Identity/AccountPurgeJob.cs) في Hangfire بمعاملة منفصلة. الاسترجاع يلغي أثر تنفيذ مهمة قديمة عبر شرط الحالة والنسخة. المهمة تستعمل معاملة SQL عند المحو وتحفظ حجوزات المعرّفات وحدث Purged. نهاية أهلية الاسترجاع تعتمد على وقت الخادم حتى لو تأخر العامل.
- [AccountSearchChanges](../../../backend/src/HawalekNow.Infrastructure/Modules/Identity/AccountSearchChanges.cs) يضيف `Search.Refresh.v1` عند تغير حالة وصول حساب تاجر أو حذفه فعليًا. [ChangeOutboxInterceptor](../../../backend/src/HawalekNow.Infrastructure/Shared/Messaging/ChangeOutboxInterceptor.cs) يضيف النية قبل الحفظ كي ترتبط بمعاملة تغيير الحساب. [SearchRefreshHandler](../../../backend/src/HawalekNow.Infrastructure/Modules/Search/SearchRefreshHandler.cs) يحدّث إسقاط البحث لاحقًا. مسار البحث نفسه خارج P11.
- لا تبعث Angular رسائل بريد أو أحداث نطاق. تستخدم رسالة OTP القائمة للثلاثة أغراض، وأحداث الحذف المحفوظة في SQL، وجدولة المحو وإعادة إسقاط البحث وقت تغير أهلية التاجر. جلسة الشرح مع المستخدم Pending.

[عقود الهوية والتشغيل](../../../backend/IDENTITY_OPERATIONS.md) · [خطوات التجربة](MANUAL_REVIEW.md)
