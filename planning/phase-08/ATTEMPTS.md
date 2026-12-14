# محاولات P08

1. S01 محليًا: Release Build0/0 واختبارا ReportDomainEventTests ناجحان باستخدام SDK10.0.405/Runtime10.0.16 المعزولتين.
2. S01 SQL محليًا: Failed، اختباران لم يصلا إلى جسم الاختبار؛ SQLExpress الحالية لا تحتوي SQL Server Full Text فتفشل Migration P06. لا تخفيف أوتجاوز للمهاجرة ولا تعديل للخادم. سجلا tmp/p08/s01-sql.log وTRX يحفظان المحاولة. ينتظر التحقق الفعلي CI SQL/FTS المعزولة.
3. Docker محليًا Unavailable: Linux engine pipe غير موجودة؛ لم تشغل أوتنظف خدمات أوvolumes محلية.
4. فحص whitespace بعد تجهيز S02 كشف سطرًا فارغًا زائدًا بنهاية سجل S01؛ لم يمنع أمر الحفظ السابق بسبب تسلسل أوامر PowerShell. صحح السطر فورًا وأعيد git diff --check بنجاح. سيعاد فحص الفرق staged مع إيقاف صريح عند الفشل قبل الحفظ التالي.
5. S03: migrations add باستخدام Api كـstartup فشل قبل التوليد لأن Microsoft.EntityFrameworkCore.Design موجودة في Infrastructure فقط. أعيد الأمر بـInfrastructure كـstartup دون إضافة حزمة أواتصال بقاعدة التطبيق؛ السجلان الأصلي والمصحح منفصلان داخل tmp/p08.
6. S04: أول Build للاختبارات فشل بسبب استخدام Edit بدل Rename/SetActive في fixtures وعدم استيراد OutboxMessage. صححت استدعاءات الاختبار دون تغيير قواعد المجال؛ Build المصحح 0/0 واختبارا حجب البيانات ناجحان.
7. توسيع البوابات لـP08: أول تشغيل كامل توقف في fixture P05 بسبب عدم تفعيل لقطة المرحلة التاريخية عند Phase=P08. أصلح نطاق التعرف على المرحلة فقط، مع حفظ جميع assertions وحالات الرفض السابقة. المحاولة الأصلية محفوظة منفصلة في tmp/p08/s03-phase-gates.log.
8. بعد توسعة fixture P05، استمر فحص البوابات التاريخية حتى D029 ثم فشل لأن fixture الصيانة كانت تعرّف Phase=P07 فقط. وسّع التعرف على السياق إلى P07/P08 لاستخدام لقطة ما قبل P07 نفسها؛ لم تتغير assertions أوالأدلة المجمدة أوالحزم. المحاولة محفوظة في s04-phase-gates.log، ولا تسجل Passed.
9. أثناء مراجعة fixture P07 ظهر أن استبدال التعرف على Phase وسّع بالخطأ literal في حالة رفض واحدة، فتوقفت الحالة برسالة mutation did not apply. أعيد literal Phase:P07 الأصلي مع إبقاء دعم P08 في شرط اختيار اللقطة فقط؛ لا حذف أوتخفيف لحالة الرفض. سجل المحاولة منفصل s05-p07-gates.log.
10. تجهيز Commit S05 توقف قبل الحفظ لأن مسار Migration المكتوب حمل timestamp غير مطابق للملف المولد. أعيدت قراءة الاسم الفعلي ثم تجهيز المسارات؛ لم يحدث Commit أوPush جزئي أوتعديل تاريخ.
11. S05 CI49123208286 علىbe01d24: Failed في Format فقط؛ Unit21 وArchitecture55 وIntegration24 نجحت دون فشل أوتخطٍ. أربع WHITESPACE في CookieOptions داخلVisitorIdentity أصلحت بتنسيق الخصائص على أسطر مستقلة. الدليل محفوظ في attempts/S05-before-privacy-ci.json ولا يسجل Passed. رأس التصحيح يقوي أيضًا عزل EventId ويختبر تسجيل/OTP/Login فعليين، ويتطلب CI جديدة قبل S06.
