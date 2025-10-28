# تاريخ المستودع

هذا المستند يلخص مراحل تحديث `Facturation.Aws`.

## 2025-11-04 | HEAD

### تحديث .NET 8 + GitHub Actions
- ترقية مشاريع Domain/Data/Infrastructure/Api/Worker إلى .NET 8 مع EF Core 8 وحزم Microsoft.Extensions 8.0.
- تحديث حزم AWSSDK 3.7، اعتماد ContentType.ApplicationJson في CloudSearchIndexer واستخدام DoesS3BucketExistV2Async للتحقق من وجود الحاوية في S3.
- واجهة API انتقلت إلى نموذج الاستضافة المصغّر (`WebApplication.CreateBuilder`) مع MapControllers وإعداد محدث لمصادقة Cognito OpenID Connect.
- إعادة بناء ملفات Docker بالصور .NET 8 (SDK/ASP.NET/runtime) مع `dotnet publish --no-restore`.
- استبدال CodePipeline/CodeBuild بوظائف GitHub Actions (`ci.yml`, `docker.yml`) لبناء/اختبار .NET 8 ودفع الصور إلى ECR.
- إضافة قوالب بنية تحتية جديدة: CloudFormation (`deploy/cloudformation/facturation-infra.yml`) ووحدة Terraform تعرّف ECR/S3/SQS/SNS/DynamoDB/Secrets Manager ودور IAM لـ OIDC.
- تحديث الوثائق (`README.md`, `deploy/README.md`) وإزالة ملفات `buildspec` و `codepipeline.yml` القديمة.

## 2018-10-31

### الانتقال الى AWS (S3، SQS، SNS، DynamoDB، CloudSearch)
- استبدال التكاملات الخاصة بـ Azure بحزمة AWSSDK v3 (تخزين المرفقات على S3، طوابير SQS، رسائل SNS و CloudWatch Events، كتابة السجلات في DynamoDB، فهرسة CloudSearch، و Secrets Manager).
- اضافة `AwsServiceCollectionExtensions` وواجهات `IAwsInitializable` لتهيئة الخدمات، مع طبقات تخزين/رسائل جديدة (`S3AttachmentStorage`، `SqsQueueDispatcher`، `SnsTopicPublisher`، `CloudWatchEventsPublisher`).
- تحديث QueueWorker لمعالجة رسائل SQS مع حذف آمن للرسائل ونشر الاحداث، وتحديث API لاستخدام Cognito و Redis (ElastiCache) وسجلات CloudWatch واعتماد DynamoDB للتدقيق.
- تهيئة ملفات الإعداد (`appsettings.json`) لتشمل مفاتيح AWS ومراجعة README/architecture لضبط نموذج AWS.
