# مراجع بداية P07

Authorization: D031
BaseMain: 311ede1190fcb5d3517bcf98a8697f64408a928b
HistoricalBaselineTests: 890

قرئت الإيصالات قبل مغادرة فرع الصيانة. P06 Done/Approved وفق D028؛ PR13 مدمجة وCI main وقتها نجحت. D029 Done/Approved وفق D030، و[PR14](https://github.com/mohamedfathy5242420-cloud/HawalekNow/pull/14) Merged/Closed عند main أعلاه، مع [CI push](https://github.com/mohamedfathy5242420-cloud/HawalekNow/actions/runs/48963084180) ناجحة على SHA نفسها. [التحقق المباشر الجديد](predecessor-recheck.json) فحص هذه الوقائع قبل إنشاء الفرع، ولا يعيد تشغيل الاختبارات التاريخية.

إيصال D029 الأصلي محفوظ عند Commit56b755b6facc6ed99cf9a241bdf233d8c3ccd184 على فرع الصيانة. نسخة النص الخام في [الإيصال المحفوظ](predecessor/D029-MERGE_RECEIPT.txt)، و[بيانات الدمج](predecessor/D029-merge-verification.json) تحفظ حدود Windows وDocker والنسخ وقت الإغلاق. المراجع النسبية داخل النص الخام تخص موقعه الأصلي. [لقطة الحالة قبل P07](predecessor/base-state.txt) من main هي سجل قبل كتابة الإيصال على فرع الصيانة وليست الحالة الجارية لـP07.

لم يعاد دمج فروع P05 أوP06 أوالصيانة، ولم يعاد كتابة تاريخها. اختبارات P07 الجديدة وأدلتها مستقلة. المضيف العام لم يعالج؛ تستخدم SDK10.0.405 وRuntime10.0.16 من المسار المعزول أوCI. التجربة الشخصية والشرح التعليمي Deferred ومراجعة Learning البشرية Pending.
