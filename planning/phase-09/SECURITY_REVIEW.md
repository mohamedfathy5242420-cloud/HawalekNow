# P09-S01 — مراجعة أمن Backend

Status: InProgress
Authorization: D035
UserApproval: Pending
V4: Pending

هذه مراجعة محدودة للمصدر والاختبارات وحزم Backend. لا تمثل اختبار اختراق مستقلًا أوشهادة أمان شاملة أوإثبات ضبط بيئة إنتاج.

| السطح | المصدر المراجع وما يحميه | الدليل الآلي المطلوب |
| --- | --- | --- |
| الأسرار والإعدادات | appsettings الأساسية بلا connection strings أوkeys؛ Identity/JWT/Outbox تطلب مفاتيح خارجGit؛ bootstrap لا يطبع الاستثناءات أوالقيم؛ .gitignore و.dockerignore تستبعدان الإعدادات المحلية | forced locked restore/audit؛ Git rules؛ فحص أنماط المفاتيح في الملفات النصية المتتبعة مع عدم عرض القيم؛ configuration tests |
| Cookies والجلسات | IdentityAuthentication وBrowserSecurity: أسماء __Host، Secure/HttpOnly/SameSiteStrict، Path=/ وبلاDomain؛ لاBearer fallback؛ صلاحية الجلسة والحساب منSQL الحالية | BrowserSecurityTests وSessionTests وAuthorizationTests وAccountSecurityTests |
| CSRF وHTTPS | BrowserAntiforgeryFilter علىالكتابات؛ token مرتبطةبالcookie والprincipal؛ لاوثوق فيForwarded headers غيرالمضبوطة | BrowserSecurityTests: missing/invalid/stolen/stale tokens وHTTP وspoofed peers، قبلbusiness work |
| Rate Limits | سياساتIdentity وMerchant/Reference/Search علىpeer الفعلية، queue0 ورد429 آمن وRetry-After؛ نوافذOTP ومحاولاتها مستقلة | BrowserSecurityTests وEmailOtpTests وProductReportTests/PickupPointReportTests؛ لاDDoS أوتوزيع across nodes مثبت |
| الصلاحيات والملكية | AccountPolicies/IdentityAuthentication وعقودIdentity/Merchants تعيدفحصالحالة والملكية عندSQL؛ لاAdmin module أوهويةعميل منالطلب | AuthorizationTests وProductAdministrationSecurityTests وMerchantAnalyticsTests وAdminOperationsTests |
| الرفع والتخزين | LogoImageDecoder: signature وJPEG/PNG فقط، حدودbytes/dimensions/pixel cache، منعdelegates/filters/APNG وstrip؛ LocalFileStorage: keys مغلقة وmanifest/hash وmarkerملكية وصلاحيات ورفضlinks، خارجwebroot | LocalFileStorageTests وProductImageStorageTests وProductImageHttpTests وProductReportTests |
| الوصول المباشر | لاUseStaticFiles؛ الصورالعامة تمرعبرأهليةالمحتوى؛ المرفقالخاص عبرAdminReportsController وReportReviewService فقط معNoStore وnosniff | ReportReviewTests: أدوار401/403، PNG بعدAdmin، واختبارP09 لمساراتraw public object key/StoreFiles/report غيرالمعينة مع ملفحقيقي موجود |
| خصوصيةالبلاغات | ردالإيصال محدود؛ مراجعةAdmin فقط؛ notification payload لايشملالمبلغ أوnote أوattachment؛ لاauto hide | ProductReportTests وPickupPointReportTests وReportReviewTests وReportNotificationTests |
| خصوصيةالزائر | visitor cookie محمية، الأحداثلا تقبلactor منclient، مفاتيحpseudonymous منفصلةحسبالهوية، login يحذفcookie؛ DTO merchant مجمعةفقط | AnalyticsCaptureTests وAnalyticsDeduplicationTests وMerchantAnalyticsTests |
| الإدارة والتعافي | AdminOperationsController معAdminOnly وCSRF وRowVersion/reason؛ metadata لاprotectedpayload؛ recovery preflight وميزانية محدودة وAudit فينفسالمعاملة | AdminOperationsTests وOutboxRecoveryTests وOutboxAtomicityTests |
| Logging/Correlation/errors | SafePipelineLogFilter يقبلschemas مغلقةبلاexceptions/requests، CorrelationContext ASCII محدودة، ProblemDetails محكومةبلاrequest/SQL/internal details | ApiErrorTests وPipelineTracingTests وOutboxTracingTests وLoggerIsolationTests |
| Audit | allowlists للقيم قبل/بعد، لاPII البلاغ أوkeys/tokens، لاAPI تعديل، حفظمعالفعل نفسه | AuditInterceptorTests وReportReviewTests وOutboxRecoveryTests |

## الفحوص والحدود الحالية

محليًا: SDK10.0.405 و.NET/ASP.NET10.0.16 معزولتان. نجح forced locked restore وNuGetAudit حديث مباشر/انتقالي للمشاريع7/7 دون findings (بمافيهاLow) أوsource problems. نجحReleaseBuild معanalyzers بلاwarnings/errors. بقيةالأعدادورؤوسCI تسجلعنداكتمالها؛ لايستبدلStatic scan تشغيلabuse tests الفعلية.

المراجعة لم تثبتحتىالآنعيبإنتاجي يستلزم تغييرBusiness أوHTTP أوالحزم أوMigrations. أضيفت تغطية لمحاولةالوصولالمباشر لمرفقخاص موجودفعليًا. أيةنتيجةفشل تسجلوتصلح قبلبوابةS01؛ لاادعاءخلوكلالمساراتمنالعيوب.

الفحص النصي للأسرار محدود بأنماطprivate keys وGitHub/AWS المعروفةفيالملفاتالمتتبعة؛ لايثبتخلوكلتاريخGit أوكلأشكالالأسرار. لاطباعةقيم، ولافحصملفاتأسرارالمستخدم. لم يتمفحصمحيطشبكةإنتاج أوreverse proxy أوTLS certificate أوhost allowlist أوإدارةkeys النهائية؛ هذهتعتمدعلىخطةالاستضافة. AllowedHosts=* إعدادتطوير يحتاجضبطًا فيبيئةالاستضافة. تعددinstances والRateLimits الموزعة غيرمثبتين.

Key ring علىLinux تحتاجحمايةنظامالملفات وتشفيراتالنسخالاحتياطية وفقخطةالاستضافة؛ SQL backup وحدهالاتكفي. Mailpit تطويرفقط وإنتاجالبريدغيرمتحقق والتكرارالخارجي ممكن. سياسةالاحتفاظبالبلاغات قرارمستقلPending. القياسبأحداثواجهةصريحة وGET لاتلتقطقياسًا. التجربةوالشرحالبشريانDeferred وUserApproval/V4 Pending.
