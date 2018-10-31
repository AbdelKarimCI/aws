# Repository history

Timeline of the Facturation AWS.

## 2018-10-31 | HEAD

### AWS migration (S3, SQS, SNS, DynamoDB, CloudSearch)
- Replaced Azure stack with AWSSDK v3 integrations: S3 attachment storage, SQS dispatcher, SNS/CloudWatch Events publishers, DynamoDB audit writer, CloudSearch indexer, Secrets Manager provider.
- Added `AwsServiceCollectionExtensions` for DI registration plus `IAwsInitializable` bootstrap pipeline.
- Updated QueueWorker to poll Amazon SQS, decode base64 payloads, manage per-message deletion and publish SNS/CloudWatch Events notifications.
- ASP.NET Core API now uses Amazon Cognito OIDC, Distributed Redis cache (ElastiCache), AWS secrets resolution, CloudWatch friendly logging, DynamoDB audit trail.
- New AWS-focused configuration (`appsettings.json`), README, architecture notes, and Helm values.

