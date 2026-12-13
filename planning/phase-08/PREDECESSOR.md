# حقائق بدء P08

تقرأ اللقطات في [predecessor](predecessor/P07-MERGE_RECEIPT.txt) كتاريخ ثابت من فروعها، دون إعادة دمج كود أوكتابة تاريخ. baseline1001، P07 Done/Approved وفق D032 وPR15 Merged/Closed عند main3ee2bae2b692c76afd72d7f9622c6a0ec3e6ce22، وCI49089461966 Success على نفس SHA. إيصالP07 c081aee محفوظ على فرعها؛ إيصالD029 56b755b محفوظ على فرع الصيانة. D033 إذن التنفيذ الجديد؛ منع P08 في اللقطات السابقة تاريخي قبل الرسالة الحالية.

تحققت main البعيدة بـls-remote وتطابقت main المحلية بعدfetch محدود وff-only. قرئت PR15 وCI49089461966 مباشرة عبرGitHub API قبل إنشاء فرعcodex/p08-implement-analytics-audit-and-processing-reliability. لاMerge جديد أوحذف فروع. docs/TARGET_SCHEDULE.md غيرمتتبعة عندالبداية وتظل دونتعديل أوstaging. Word وSeed والتراخيص والبيانات والـvolumes محفوظة.

التحقق المحلي يستخدم tmp/security-dotnet10/sdk-10.0.405 معRuntime10.0.16؛ المضيف العام غيرمصَحح ولميتغير. Docker Linux engine غيرمتاحة، وSQLExpress المحلية لا تحتويFTS؛ محاولةS01 فاشلة منفصلة ولا تمثل نجاحًا. SQL/FTS وMailpit وDocker يتحققان عبرCI المعزولة لكلرأس. لا اعتمادإنتاجأوexactly-once؛ الاحتفاظ النهائي بالبلاغات قرارمستقل. التجربةوالشرحDeferred وLearningPending.
