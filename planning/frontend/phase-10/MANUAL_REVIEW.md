# جرّب حوالك ناو بنفسك

Phase: P10
ReviewedHead: cdfedf3cb99850f61468057c8b584e41d962ff08
FrontendUrl: https://127.0.0.1:4443/ar
BackendHead: b13b62ffea2aa259d14ceda8fdf36b1d10c66e50
EnvironmentStatus: Available (local HTTPS)
AgentBrowserVerification: Passed (Firefox, 12/12)
UserJourneyStatus: Pending
V4: Pending
UserApproval: Pending

الرأس أعلاه لنسخة التنفيذ. [المسودة #18](https://github.com/mohamedfathy5242420-cloud/HawalekNow/pull/18) تسجل الرأس النهائي بعد إضافة الأدلة ونتائج فحوصه.

## تشغيل وتجهيز

على جهازك شغّل Docker Desktop وانتظر Linux Engine. افتح
[preview.cmd](../../../frontend/preview.cmd) من D:\HwalekNow\frontend.
هيفتح Firefox خاص بالتجربة. انسخ [العربي](https://127.0.0.1:4443/ar) أو
[الإنجليزي](https://127.0.0.1:4443/en) لنفس النافذة. شهادة التجربة موثوقة فيها
بس. لو المتصفح العادي اعترض، ارجع لنافذة التجربة. ما تتخطاش تحذير الأمان.

الرحلة كلها زائر. مش محتاج حساب أو بريد أو Postman. الداتا من Seed المعتمدة
في قاعدة منفصلة. عشان ترجع لحالة البداية اضغط «مسح الاختيار» وافتح /ar.
مفيش تعديل في SQL من الشاشة. خليك فاتح الموقع، ومن PowerShell في جذر المستودع:

```powershell
$ps7 = "$HOME/.cache/codex-runtimes/codex-primary-runtime/dependencies/native/powershell/pwsh.exe"
& $ps7 -NoProfile -File ./frontend/dev.ps1 start
& $ps7 -NoProfile -File ./frontend/dev.ps1 status
```

توقّع Web وAPI بقيمة True، وSQL وMailpit بحالة running، وHTTPS OK.
لو فشل التشغيل راجع [التجهيز والتشخيص](../../../frontend/README.md). ما تمسحش tmp/p10 أو الحاويات.
الاختبارات الآلية بتوقف API مؤقتًا، فجرّب بعد ما تخلص.

## جرّب كأنك يوزر

| ID | الدور | الصفحة | تعمل إيه؟ | المتوقع | فحص الـagent | تجربتك أنت | ملاحظتك |
| --- | --- | --- | --- | --- | --- | --- | --- |
| P10-U01 | زائر | [الرئيسية](https://127.0.0.1:4443/ar) | افتح الرابط وانزل تحت اختيار المكان. | شعار أخضر وأربع بطاقات للملابس والأثاث وقطع الغيار والإلكترونيات. البطاقات للعرض فقط. | Playwright وSQL | Pending | |
| P10-U02 | زائر | /ar | اختار القاهرة ثم قسم المعادي ثم أي منطقة. غيّر المدينة إلى «خارج الزمام»، وبعد كده غيّر المحافظة للجيزة. | يبدأ اختيار المدينة والمنطقة مقفول. يظهر تأكيد الحفظ بعد الاختيار الكامل. خارج الزمام تظهر رسالة عدم وجود مناطق. تغيير المحافظة يمسح المدينة والمنطقة. | Playwright | Pending | |
| P10-U03 | زائر | [English](https://127.0.0.1:4443/en) | ارجع لـ /ar واختار القاهرة والمعادي ومنطقة. اضغط English ثم Ctrl+R. افتح [الجذر](https://127.0.0.1:4443/) ثم اضغط العربية. | يتبدل الاتجاه والنص. تظهر Cairo وMaadi واسم المنطقة المقابل. الجذر يفتكر اللغة، والرابط الصريح له الأولوية. | Playwright | Pending | |
| P10-U04 | زائر | اللغتان | استخدم Tab وShift+Tab. افتح القائمة بالسهم وجرب Home ثم Enter وEsc. جرّب العرض العادي ثم Ctrl+Shift+M في Firefox بعرض 375 وارتفاع 812. | تركيز ظاهر، قوائم قابلة للاختيار، بدون تمرير أفقي عام. ثلاث خانات فوق بعض على الموبايل. | Firefox بعرضين، دون هاتف فعلي | Pending | |
| P10-U05 | زائر | /en | اختار Cairo. نفّذ api-stop أدناه ثم Ctrl+R. بعد ظهور الفشل نفّذ api-start وانتظر HTTPS OK. اضغط Try again لكل جزء فشل. | الموقع يفضل مفتوح. تظهر رسائل فشل آمنة بدل البيانات، وترجع الأنشطة والمحافظة المحفوظة بعد إعادة المحاولة. | توقف حقيقي وإعادة تشغيل | Pending | |
| P10-U06 | زائر | [رابط مباشر](https://127.0.0.1:4443/en) و[مفقود](https://127.0.0.1:4443/ar/missing) | افتح كل رابط في نفس المتصفح، اعمل Reload، ثم استخدم العودة للرئيسية في الرابط المفقود. | الرابط الصحيح يعمل. المفقود يعرض 404 بلا تفاصيل داخلية، والعودة تفتح الرئيسية. | HTML وFirefox | Pending | |

أوامر U05 بالترتيب مع فاصل التجربة بينهما:

```powershell
& $ps7 -NoProfile -File ./frontend/dev.ps1 api-stop
# Reload the site and check the retry actions before the next command.
& $ps7 -NoProfile -File ./frontend/dev.ps1 api-start
```

## تأكيد المستخدم وإعادة التجربة

سجّل لكل سيناريو اللي حصل فعلاً عندك واللغة والعرض ورأس الفرع، وأي فرق عن المتوقع.
في حالة خطأ يكفي كود HTTP ووقت المحاولة ومعرّف الربط إن وجد. ما تشاركش محتوى
Cookies أو رد CSRF أو إعدادات خاصة. اعتمادك وV4 والشرح منفصلين عن تشغيل الـagent.
مفيش جلسة أو تعديل تجاري أو تعارض حفظ في الرحلة دي.

## التوقف والعودة

اقفل Firefox الخاص بالتجربة، ثم نفذ الأمر الأول. لما تحب ترجع افتح preview.cmd أو استخدم الأمرين التاليين:

```powershell
& $ps7 -NoProfile -File ./frontend/dev.ps1 stop
& $ps7 -NoProfile -File ./frontend/dev.ps1 start
& $ps7 -NoProfile -File ./frontend/dev.ps1 open
```

الإيقاف خاص بالبيئة دي، وبيحتفظ بالـvolume والقاعدة والملف الشخصي. منفذ Mailpit وSQL ممكن يتغير بعد التشغيل، وstatus بيعرض عنوان Mailpit الحالي.
