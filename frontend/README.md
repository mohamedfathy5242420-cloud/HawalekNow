# تشغيل حوالك ناو على جهاز التطوير

## على الجهاز المجهز

شغّل Docker Desktop في وضع Linux وانتظر جاهزيته، ثم افتح [preview.cmd](preview.cmd)
من File Explorer. يبدأ الموارد الخاصة بهذا المجلد ويفتح Firefox معزولًا على
[الرئيسية](https://127.0.0.1:4443/). لو اخترت الإنجليزية سابقًا سيعيد الجذر فتحها.
[العربي](https://127.0.0.1:4443/ar) و[الإنجليزي](https://127.0.0.1:4443/en)
رابطان مباشران. استخدم نفس Firefox حتى يثق بالشهادة. لا تتخطَّ أي تحذير شهادة.
قد تظهر النافذة باسم Nightly وتحتاج لحظات في أول تشغيل. انتظر ظهور «حوالك ناو».
لإعادة فتح النافذة أغلق Firefox الخاص بالمشروع أولًا إن كان الملف الشخصي مستخدمًا.

للتحكم من PowerShell على هذا الجهاز، من D:\HwalekNow، استخدم المفسر المتاح محليًا:

```powershell
$ps7 = "$HOME/.cache/codex-runtimes/codex-primary-runtime/dependencies/native/powershell/pwsh.exe"
& $ps7 -NoProfile -File ./frontend/dev.ps1 status
& $ps7 -NoProfile -File ./frontend/dev.ps1 start
& $ps7 -NoProfile -File ./frontend/dev.ps1 open
& $ps7 -NoProfile -File ./frontend/dev.ps1 second
& $ps7 -NoProfile -File ./frontend/dev.ps1 accounts
& $ps7 -NoProfile -File ./frontend/dev.ps1 api-stop
& $ps7 -NoProfile -File ./frontend/dev.ps1 api-start
& $ps7 -NoProfile -File ./frontend/dev.ps1 stop
```

كل سطر أمر مستقل. اختر الإجراء المناسب فقط. في جلسة PowerShell 7.4+ يكفي
`& ./frontend/dev.ps1 start` وهكذا لباقي الإجراءات. لا تشغّل نسختين من المشغل في الوقت نفسه.

| الأمر | الأثر |
| --- | --- |
| start | يبدأ SQL وMailpit وAPI وخادم Angular إن لم تكن تعمل، ويفحص HTTPS والأنشطة وجاهزية البريد |
| status | يعرض العمليات والحاويات وعنوان Mailpit المحلي المتغير ويختبر الخدمات العاملة |
| open | يفتح بروفايل التجربة في Firefox المملوك فقط |
| second | يفتح Firefox بملف شخصي ثانٍ داخل مجلد التجربة لاختبار إلغاء جلسة أخرى |
| accounts | يجهز عميلًا وتاجرًا مؤكد البريد محليًا إن لم يوجد ملفهما، ويحافظ عليه إن وجد |
| api-stop وapi-start | يوقف API وحدها ويعيدها لتجربة الفشل مع بقاء الموقع والبيانات |
| web-stop وweb-start | يعيد تشغيل خادم SSR عند تحديث البناء |
| stop | يوقف الويب وAPI ثم حاويتي P10 المتحقق من ملكيتهما. أغلق نافذة التجربة بنفسك |

## استنساخ جديد

يلزم PowerShell 7.4+ وDocker Linux amd64 وGit و[النسخ المقفلة](VERSIONS.md)
و.NET SDK 10.0.405 مع runtime 10.0.16. لا تعتمد على SDK النظام 10.0.401.
المسارات الاحتياطية الموجودة على هذا الجهاز داخل tmp. سكربت
[activate](tools/activate.ps1) يعدّل بيئة الجلسة فقط. على جهاز جديد وفّر النسخ نفسها
في PATH للجلسة أو فك حزمة SDK الرسمية المعزولة في tmp/security-dotnet10/sdk-10.0.405.
على Windows x64 يمكن تجهيز Node المعزولة من الجذر كالتالي:

```powershell
$ErrorActionPreference = 'Stop'
$PSNativeCommandUseErrorActionPreference = $true
New-Item -ItemType Directory -Force tmp/p10 | Out-Null
$zip = 'node-v24.24.0-win-x64.zip'
Invoke-WebRequest "https://nodejs.org/dist/v24.24.0/$zip" -OutFile "tmp/p10/$zip"
if ((Get-FileHash "tmp/p10/$zip").Hash -ne '97cde0e6f2bfc44422cdb37ea507ca06f257b8bd70852ee532d44684e46561fc') { throw 'Unexpected archive' }
tar -xf "tmp/p10/$zip" -C tmp/p10
```

التجهيز المشترك في PowerShell 7 من جذر المستودع على الفرع المراجع:

```powershell
$ErrorActionPreference = 'Stop'
$PSNativeCommandUseErrorActionPreference = $true
. ./frontend/tools/activate.ps1
node --version
npm --version
dotnet --version
docker info --format '{{.OSType}}'
dotnet tool restore
dotnet restore backend/HawalekNow.slnx --locked-mode
dotnet build backend/HawalekNow.slnx -c Release --no-restore --disable-build-servers -m:1
npm --prefix frontend ci
& ./frontend/node_modules/.bin/playwright install firefox
npm --prefix frontend run build
& ./frontend/dev.ps1 start
& ./frontend/dev.ps1 open
```

على Linux يلزم توفر مكتبات Firefox النظامية في المضيف. CI تجهزها في runner مؤقتة.
أول تشغيل قد يستغرق دقائق لبناء [صورة SQL](../docker/sql/Dockerfile) وتنفيذ 33 ترحيلًا
وزرع مراجع D019 في قاعدة **جديدة**. لا تمرر اتصالًا أو مفاتيح خاصة بك.
الخادم المحلي يشغّل ناتج البناء ولا يراقب التعديل. بعد تغيير الكود
استخدم web-stop ثم build ثم web-start. تحقق من الفرع بـ git rev-parse HEAD.

## تجربة الحسابات P11

لو انتقلت من P10 وأنت مشغّل المعاينة القديمة، أوقف web وAPI المملوكتين أولًا
ثم ابنِ وشغّل النسخة الجديدة. شغّل `& ./frontend/dev.ps1 accounts` بعد start.
قد يستغرق وصول رسالة التاجر بضع دقائق. افتح محليًا فقط داخل `tmp/p10/private`
ملف `p11-review.json` للعميل والتاجر وملف `p11-admin.json` للمسؤول الذي يجهزه
بدء API. لا ترسل محتوياتهما أو رموز البريد. الملف الأول لا يعيد ضبط كلمات المرور
بعد تغييرها. استخدم حسابًا جديدًا منفصلًا للتغيير والحذف.

فتح ملف العميل غير المؤكد يتطلب عقد ActiveCustomer من Backend الصيانة.
على جهاز التطوير الحالي يختار المشغل بناء Release من
`tmp/customer-registration-maintenance` عند `a79c48f29926a7bcb1faa538b70e0511486b8642`.
بعد تجهيز البناء نفّذ `api-stop` ثم `api-start` مرة واحدة لتبديل الـAPI القائمة.
يبقى الاتصال على نفس قاعدة وتجهيزات P11. في بيئة بلا worktree الصيانة يلزم أن يحتوي
Backend الذي يُبنى من المستودع على عقد ActiveCustomer قبل تشغيل رحلات P11 الجديدة.

افتح [الحساب](https://127.0.0.1:4443/ar/account) أو [الإدارة](https://127.0.0.1:4443/ar/admin/login)
في Firefox الخاص. انسخ عنوان Mailpit من status بعد كل إعادة تشغيل للحاوية.
اتبع [دليل الحسابات](../planning/frontend/phase-11/MANUAL_REVIEW.md) و[شرح مسار الطلب](../planning/frontend/phase-11/CODE_WALKTHROUGH_AR.md).

## سلامة البيئة واستمرارها

- تحت tmp/p10/private يوجد معرّف عشوائي للملكية وإعداد خاص ومفاتيح دائمة وملفات TLS وسجلات محلية وبروفايل المتصفح. لا ترفعه ولا ترسل لقطات له. الاحتفاظ بالحاويات والملفات معًا ضروري.
- أسماء الحاويتين hn-p10-sql وhn-p10-mail والـvolume hn-p10-data ملحقة بنفس المعرف. قاعدة HN_P11 منفصلة عن HN_P10 وتحمل معرف الملكية. المنافذ على loopback فقط. اتصال SQL المحلي مشفر بشهادة SQL الذاتية وفق إعداد اختبارات المستودع. HTTPS إلى Kestrel على 5743 وإلى الويب على 4443 يتحقق من CA الخاصة. لا تغيير في Windows Root.
- Firefox داخل tmp/p10/browsers يثق بـCA التجربة فقط كإضافة إلى جذوره العادية. المفتاح الموقِّع مؤقت. شهادة الموقع صالحة 90 يومًا. عند انتهاء المدة، أغلق Firefox وأوقف التجربة، ثم في PowerShell 7 شغّل `& ./frontend/tools/certificate.ps1 (Resolve-Path ./tmp/p10/private).Path` وأعد start وopen. لا تستبدل ملفات الهوية أو SQL.
- الـAPI في Development. Background مفعّل لقاعدة P11 مع Hangfire وOutbox. البريد يذهب إلى Mailpit على الجهاز فقط. كل من يستطيع فتح منفذه محليًا يمكنه قراءة الرسائل. استخدم بيانات وهمية. يثبت status الجاهزية، وتثبت رحلة التسجيل تسليم البريد.

## إذا حصل عطل

| العرض | الإجراء |
| --- | --- |
| Docker غير متاح | انتظر Linux Engine ثم status وstart. SQL Express على هذا الجهاز لا تحتوي FTS |
| المنفذ مشغول أو marker غير صحيح | توقف وافحص حالة العمليات والملكية. لا تقتل خدمة أخرى أو تحذف volume أو ملف الإعداد |
| طلبات فاشلة | راجع status وapi-start، انتظر HTTPS OK ثم حاول تاني. افحص ملفات الخطأ محليًا فقط |
| توقفت Mailpit وحدها أو تغير منفذها والـAPI تعمل | نفّذ api-stop ثم start من نفس الفرع لربط API بمنفذ SMTP الحالي. افتح عنوان Mailpit الذي تطبعه status |
| المتصفح يعرض خطأ شهادة | افتح من preview.cmd بدل المتصفح العام. تأكد من الساعة وصلاحية الشهادة ونسخة Firefox المحلية. لا تعطل TLS |
| فشل restore أو npm | راجع النسخ واتصال مصادر NuGet وnpm، ثم أعد الأمر المقفل. لا force أو legacy-peer-deps |
| بطء أول تشغيل | اترك التهيئة تنتهي وافحص status. عامل بناء واحد يقلل استهلاك الذاكرة. لا تبدأ تهيئة ثانية فوق الأولى |

## إعادة التحقق

بعد التفعيل والتثبيت والبناء وتشغيل البيئة، أغلق تجربة المستخدم قبل E2E لأن الاختبار يوقف API المملوكة مؤقتًا ويعيدها.

```powershell
npm --prefix frontend run lint
npm --prefix frontend run format:check
npm --prefix frontend run check:translations
npm --prefix frontend run audit:ci
npm --prefix frontend run test:ci
npm --prefix frontend run e2e -- --grep '@p10'
npm --prefix frontend run e2e -- --grep '@p11'
npm --prefix frontend run e2e
& ./planning/frontend/verify-plan.ps1
```

اختر أمر e2e واحدًا. الأخير يشمل المرحلتين. اترك نافذة 15 دقيقة بين جولات
الحسابات إذا استُهلكت حدود الطلبات. يشمل الفحص انتظار انتهاء رمز حقيقي واختبار 429.
تحتفظ الاختبارات بأدلة الفشل في مجلد خاص فقط. لا ترفع ملفاته.
[تجربة P10 السابقة](../planning/frontend/phase-10/MANUAL_REVIEW.md) و[شرحها](../planning/frontend/phase-10/CODE_WALKTHROUGH_AR.md).
