# تسليم تخطيطي لخطة Frontend

Status: Draft
BackendAcceptance: D036/Approved
TargetStatus: NotStarted
ExecutionAuthorization: NotGranted
UserApproval: Pending

دي مدخلات تخطيط بعد مراجعة Backend، وليست إذن إنشاء أو تنفيذ الواجهة.
استخدم [OpenAPI ودليل التشغيل](../../../backend/P09_OPERATIONS.md) و
[مطابقة المتطلبات](../REQUIREMENTS_TRACEABILITY.md). Angular وResponsive وRTL/LTR
والترجمة وصفحات الشروط والخصوصية وتجربة Maps تحتاج خطة ومراجعة وإذن مستقلين.

العميل يحتاج Cookie jar/credentials مع HTTPS وCSRF مرتبطة بالـprincipal، لا
Bearer tokens في body. يدير RowVersion والتعارض والصفحات وRetry-After، ويرسل
Analytics الصريحة؛ GET وحدها لا تسجلها. لا يرسل actor أو owner أوsave events
من نفسه. راعِ Pending وأهلية النشر والخصوصية وحالات unavailable في Favorites.

المراجعة الشخصية والشرح Deferred، والاحتفاظ النهائي وإنتاج البريد والاستضافة
Pending. لا تستنتج اكتمال تجربة المستخدم من نجاح الرحلات الآلية.
