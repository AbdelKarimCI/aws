# تاريخ المستودع

هذا المستند يلخص مراحل تحديث `Facturation.Aws`.

## 2018-10-31 | HEAD

### الانتقال الى AWS (S3، SQS، SNS، DynamoDB، CloudSearch)
- استبدال التكاملات الخاصة بـ Azure بحزمة AWSSDK v3 (تخزين المرفقات على S3، طوابير SQS، رسائل SNS و CloudWatch Events، كتابة السجلات في DynamoDB، فهرسة CloudSearch، و Secrets Manager).
- اضافة `AwsServiceCollectionExtensions` وواجهات `IAwsInitializable` لتهيئة الخدمات، مع طبقات تخزين/رسائل جديدة (`S3AttachmentStorage`، `SqsQueueDispatcher`، `SnsTopicPublisher`، `CloudWatchEventsPublisher`).
- تحديث QueueWorker لمعالجة رسائل SQS مع حذف آمن للرسائل ونشر الاحداث، وتحديث API لاستخدام Cognito و Redis (ElastiCache) وسجلات CloudWatch واعتماد DynamoDB للتدقيق.
- تهيئة ملفات الإعداد (`appsettings.json`) لتشمل مفاتيح AWS ومراجعة README/architecture لضبط نموذج AWS.
