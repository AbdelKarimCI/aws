# Repository history

Timeline of the Facturation AWS.

## 2025-11-04 | HEAD

### .NET 8 + GitHub Actions refresh
- Upgraded Domain/Data/Infrastructure/API/Worker projects to .NET 8, EF Core 8 and Microsoft.Extensions 8.0 packages.
- Bumped AWS SDK dependencies to 3.7, switched CloudSearch uploads to `ContentType.ApplicationJson`, and S3 bootstrap to `DoesS3BucketExistV2Async`.
- API now uses the minimal hosting model (`WebApplication.CreateBuilder`), endpoint routing (`MapControllers`) and refreshed Cognito OpenID Connect configuration.
- Dockerfiles rebuilt on .NET 8 SDK/ASP.NET/runtime images with `dotnet publish --no-restore`.
- Replaced CodePipeline/CodeBuild with GitHub Actions workflows (`ci.yml`, `docker.yml`) handling build/test and multi-arch image pushes to ECR.
- Added new CloudFormation template (`deploy/cloudformation/facturation-infra.yml`) and Terraform module provisioning ECR, S3, SQS, SNS, DynamoDB, Secrets Manager and the GitHub OIDC IAM role.
- Updated documentation (`README.md`, `deploy/README.md`) and removed legacy `buildspec.*`/`codepipeline.yml`.

## 2018-10-31

### AWS migration (S3, SQS, SNS, DynamoDB, CloudSearch)
- Replaced Azure stack with AWSSDK v3 integrations: S3 attachment storage, SQS dispatcher, SNS/CloudWatch Events publishers, DynamoDB audit writer, CloudSearch indexer, Secrets Manager provider.
- Added `AwsServiceCollectionExtensions` for DI registration plus `IAwsInitializable` bootstrap pipeline.
- Updated QueueWorker to poll Amazon SQS, decode base64 payloads, manage per-message deletion and publish SNS/CloudWatch Events notifications.
- ASP.NET Core API now uses Amazon Cognito OIDC, Distributed Redis cache (ElastiCache), AWS secrets resolution, CloudWatch friendly logging, DynamoDB audit trail.
- New AWS-focused configuration (`appsettings.json`), README, architecture notes, and Helm values.
