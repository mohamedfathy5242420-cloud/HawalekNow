# ملفات إغلاق P09

قبول D036 يخص3bcec7a. التغييرات وثائق وفاحصات وسياق تحقق CI فقط؛ لا تغيير C# أو
Business أوالحزم أوSDK أوMigrations أوHTTP/Validation/ProblemDetails. أضيف
workflow_dispatch للتحقق المعزول على main، وfetch-depth0 لوظيفة فحوص الوثائق كي
تتحقق من ثبات المصدر المراجع بعد Squash، وأذونات Git text للقطات والأدلة المنقحة.

الفاحص القديم محفوظ كـverify-p09-review مع فحوصه149 دون تخفيف، ويقرأ اللقطات
التاريخية عند الإغلاق. verify-p09 يوجّه قبول D036 إلى فاحص الإغلاق الجديد؛52
حالة رفض واختبار post-merge صناعي داخل tmp يفحصان الربط والحدود، وليسا دليل
تنفيذ runtime أودمج. أدلة CI الفعلية مرتبطة برؤوسها وattempts الخاصة بها.

قائمة المسارات المحضرة قبل Commit؛ CLOSURE_FILES نفسها جزء من هذا الفهرس.

- `.gitattributes`
- `.github/workflows/p01-baseline.yml`
- `.github/workflows/p09-step-verification.yml`
- `README.md`
- `backend/P09_OPERATIONS.md`
- `backend/README.md`
- `docs/CURRENT_STATE.md`
- `docs/DECISIONS.md`
- `docs/GIT_WORKFLOW.md`
- `planning/ROADMAP.md`
- `planning/phase-09/BACKEND_HANDOVER.md`
- `planning/phase-09/CLOSURE.md`
- `planning/phase-09/CLOSURE_ATTEMPTS.md`
- `planning/phase-09/DELIVERY_REPORT.md`
- `planning/phase-09/KNOWN_ISSUES.md`
- `planning/phase-09/PLAN.md`
- `planning/phase-09/RC_REVIEW.md`
- `planning/phase-09/closure-verification.json`
- `planning/phase-09/evidence/acceptance-preflight.json`
- `planning/phase-09/evidence/closure-local-checks.json`
- `planning/phase-09/evidence/closure-reviewed-full.json`
- `planning/phase-09/evidence/closure-reviewed-performance/0x0FB172E060563BC8.sqlplan`
- `planning/phase-09/evidence/closure-reviewed-performance/0x1CC99AC0766324FF.sqlplan`
- `planning/phase-09/evidence/closure-reviewed-performance/0x22A465D81B7C41EB.sqlplan`
- `planning/phase-09/evidence/closure-reviewed-performance/0x3B1C3BC89F4631FB.sqlplan`
- `planning/phase-09/evidence/closure-reviewed-performance/0x3F44C0F7F4573774.sqlplan`
- `planning/phase-09/evidence/closure-reviewed-performance/0x8C42CC2CB0198D3C.sqlplan`
- `planning/phase-09/evidence/closure-reviewed-performance/0x8F611C180946A74F.sqlplan`
- `planning/phase-09/evidence/closure-reviewed-performance/0xB9913EB617D3CA64.sqlplan`
- `planning/phase-09/evidence/closure-reviewed-performance/0xBA1796568927B625.sqlplan`
- `planning/phase-09/evidence/closure-reviewed-performance/0xC38F058F28B8BE8F.sqlplan`
- `planning/phase-09/evidence/closure-reviewed-performance/0xCE1099C8AD3FF1C3.sqlplan`
- `planning/phase-09/evidence/closure-reviewed-performance/0xEED7E5715892D849.sqlplan`
- `planning/phase-09/evidence/closure-reviewed-replay.json`
- `planning/phase-09/evidence/closure-reviewed-runtime-attempt2.json`
- `planning/phase-09/evidence/reviewed-final-full.json`
- `planning/phase-09/evidence/reviewed-final-pr.json`
- `planning/phase-09/evidence/reviewed-final-runtime.json`
- `planning/phase-09/handoffs/S01-to-S02.md`
- `planning/phase-09/handoffs/S02-to-S03.md`
- `planning/phase-09/handoffs/S03-to-S04.md`
- `planning/phase-09/handoffs/S04-to-S05.md`
- `planning/phase-09/handoffs/S05-to-S06.md`
- `planning/phase-09/handoffs/S06-to-S07.md`
- `planning/phase-09/handoffs/S07-to-Frontend.md`
- `planning/phase-09/handoffs/S07-to-Hosting.md`
- `planning/phase-09/reviewed/README.md.txt`
- `planning/phase-09/reviewed/backend/P09_OPERATIONS.md.txt`
- `planning/phase-09/reviewed/backend/README.md.txt`
- `planning/phase-09/reviewed/docs/CURRENT_STATE.md.txt`
- `planning/phase-09/reviewed/docs/GIT_WORKFLOW.md.txt`
- `planning/phase-09/reviewed/manifest.json`
- `planning/phase-09/reviewed/planning/ROADMAP.md.txt`
- `planning/phase-09/reviewed/planning/phase-09/DELIVERY_REPORT.md.txt`
- `planning/phase-09/reviewed/planning/phase-09/KNOWN_ISSUES.md.txt`
- `planning/phase-09/reviewed/planning/phase-09/PLAN.md.txt`
- `planning/phase-09/reviewed/planning/phase-09/RC_REVIEW.md.txt`
- `planning/phase-09/reviewed/planning/phase-09/handoffs/S01-to-S02.md.txt`
- `planning/phase-09/reviewed/planning/phase-09/handoffs/S02-to-S03.md.txt`
- `planning/phase-09/reviewed/planning/phase-09/handoffs/S03-to-S04.md.txt`
- `planning/phase-09/reviewed/planning/phase-09/handoffs/S04-to-S05.md.txt`
- `planning/phase-09/reviewed/planning/phase-09/handoffs/S05-to-S06.md.txt`
- `planning/phase-09/reviewed/planning/phase-09/handoffs/S06-to-S07.md.txt`
- `planning/phase-09/reviewed/planning/phase-09/handoffs/S07-to-Frontend.md.txt`
- `planning/phase-09/reviewed/planning/phase-09/handoffs/S07-to-Hosting.md.txt`
- `planning/phase-09/reviewed/planning/phase-09/steps/S01.md.txt`
- `planning/phase-09/reviewed/planning/phase-09/steps/S02.md.txt`
- `planning/phase-09/reviewed/planning/phase-09/steps/S03.md.txt`
- `planning/phase-09/reviewed/planning/phase-09/steps/S04.md.txt`
- `planning/phase-09/reviewed/planning/phase-09/steps/S05.md.txt`
- `planning/phase-09/reviewed/planning/phase-09/steps/S06.md.txt`
- `planning/phase-09/reviewed/planning/phase-09/steps/S07.md.txt`
- `planning/phase-09/reviewed/planning/phase-09/verification.json.txt`
- `planning/phase-09/steps/S01.md`
- `planning/phase-09/steps/S02.md`
- `planning/phase-09/steps/S03.md`
- `planning/phase-09/steps/S04.md`
- `planning/phase-09/steps/S05.md`
- `planning/phase-09/steps/S06.md`
- `planning/phase-09/steps/S07.md`
- `planning/phase-09/verification.json`
- `planning/test-p09-closure-gates.ps1`
- `planning/test-p09-gates.ps1`
- `planning/test-phase-gates.ps1`
- `planning/verify-p09-closure.ps1`
- `planning/verify-p09-review.ps1`
- `planning/verify-p09.ps1`
- `planning/phase-09/CLOSURE_FILES.md`
