# محاولات P08

1. S01 محليًا: Release Build0/0 واختبارا ReportDomainEventTests ناجحان باستخدام SDK10.0.405/Runtime10.0.16 المعزولتين.
2. S01 SQL محليًا: Failed، اختباران لم يصلا إلى جسم الاختبار؛ SQLExpress الحالية لا تحتوي SQL Server Full Text فتفشل Migration P06. لا تخفيف أوتجاوز للمهاجرة ولا تعديل للخادم. سجلا tmp/p08/s01-sql.log وTRX يحفظان المحاولة. ينتظر التحقق الفعلي CI SQL/FTS المعزولة.
3. Docker محليًا Unavailable: Linux engine pipe غير موجودة؛ لم تشغل أوتنظف خدمات أوvolumes محلية.
4. فحص whitespace بعد تجهيز S02 كشف سطرًا فارغًا زائدًا بنهاية سجل S01؛ لم يمنع أمر الحفظ السابق بسبب تسلسل أوامر PowerShell. صحح السطر فورًا وأعيد git diff --check بنجاح. سيعاد فحص الفرق staged مع إيقاف صريح عند الفشل قبل الحفظ التالي.
5. S03: migrations add باستخدام Api كـstartup فشل قبل التوليد لأن Microsoft.EntityFrameworkCore.Design موجودة في Infrastructure فقط. أعيد الأمر بـInfrastructure كـstartup دون إضافة حزمة أواتصال بقاعدة التطبيق؛ السجلان الأصلي والمصحح منفصلان داخل tmp/p08.
6. S04: أول Build للاختبارات فشل بسبب استخدام Edit بدل Rename/SetActive في fixtures وعدم استيراد OutboxMessage. صححت استدعاءات الاختبار دون تغيير قواعد المجال؛ Build المصحح 0/0 واختبارا حجب البيانات ناجحان.
7. توسيع البوابات لـP08: أول تشغيل كامل توقف في fixture P05 بسبب عدم تفعيل لقطة المرحلة التاريخية عند Phase=P08. أصلح نطاق التعرف على المرحلة فقط، مع حفظ جميع assertions وحالات الرفض السابقة. المحاولة الأصلية محفوظة منفصلة في tmp/p08/s03-phase-gates.log.
