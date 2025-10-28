# Historique du depot

Ce journal recense les jalons clefs de `Facturation.Aws`.

## 2025-11-04 | HEAD

### Migration .NET 8 + GitHub Actions
- Passage complet des projets Domain/Data/Infrastructure/Api/Worker vers .NET 8 avec EF Core 8 et paquets `Microsoft.Extensions.*` 8.0.
- Mise à jour des intégrations AWS (`AWSSDK.*` 3.7) : CloudSearch `ContentType.ApplicationJson`, S3 `DoesS3BucketExistV2Async`, cache Redis via `AddStackExchangeRedisCache`.
- API ASP.NET Core adoptant le modèle d’hébergement minimal (`WebApplication.CreateBuilder`), routage `MapControllers`, authentification OpenID Connect Cognito actualisée.
- Dockerfiles basés sur les images SDK/ASP.NET/runtime 8.0 avec `dotnet publish --no-restore`.
- Remplacement de CodePipeline/CodeBuild par workflows GitHub Actions (`ci.yml`, `docker.yml`) pour build/test .NET 8 et push ECR.
- Nouveaux gabarits IaC : CloudFormation `deploy/cloudformation/facturation-infra.yml` et équivalent Terraform provisionnant ECR, S3, SQS, SNS, DynamoDB, secret et rôle IAM OIDC.
- Documentation mise à jour (`README.md`, `deploy/README.md`) et suppression des anciens `buildspec`/`codepipeline.yml`.

## 2018-10-31

### Migration AWS (S3, SQS, SNS, DynamoDB, CloudSearch)
- Portage complet de l'infrastructure vers AWSSDK v3 (S3, SQS, SNS, CloudWatch Events, CloudSearch, DynamoDB, Secrets Manager).
- Ajout d'`AwsServiceCollectionExtensions` (DI), `S3AttachmentStorage`, `SqsQueueDispatcher`, `SnsTopicPublisher`, `CloudWatchEventsPublisher`, `DynamoDbAuditWriter`, `CloudSearchIndexer` et secrets Secrets Manager.
- Worker `BackgroundService` converti pour Amazon SQS (polling, suppression messages, fallback base64) et publication SNS/CloudWatch Events.
- API ASP.NET Core 2.1 met a jour l'authentification (Cognito), le cache (ElastiCache Redis via DistributedRedis), l'initialisation AWS, health checks et audit DynamoDB.
- Nouveaux `appsettings` orientes AWS (Region, S3, SQS, SNS, DynamoDB, CloudSearch, Redis, Cognito) + README/architecture en francais.
