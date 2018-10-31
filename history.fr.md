# Historique du depot

Ce journal recense les jalons clefs de `Facturation.Aws`.

## 2018-10-31 | HEAD

### Migration AWS (S3, SQS, SNS, DynamoDB, CloudSearch)
- Portage complet de l'infrastructure vers AWSSDK v3 (S3, SQS, SNS, CloudWatch Events, CloudSearch, DynamoDB, Secrets Manager).
- Ajout d'`AwsServiceCollectionExtensions` (DI), `S3AttachmentStorage`, `SqsQueueDispatcher`, `SnsTopicPublisher`, `CloudWatchEventsPublisher`, `DynamoDbAuditWriter`, `CloudSearchIndexer` et secrets Secrets Manager.
- Worker `BackgroundService` converti pour Amazon SQS (polling, suppression messages, fallback base64) et publication SNS/CloudWatch Events.
- API ASP.NET Core 2.1 met a jour l'authentification (Cognito), le cache (ElastiCache Redis via DistributedRedis), l'initialisation AWS, health checks et audit DynamoDB.
- Nouveaux `appsettings` orientes AWS (Region, S3, SQS, SNS, DynamoDB, CloudSearch, Redis, Cognito) + README/architecture en francais.
