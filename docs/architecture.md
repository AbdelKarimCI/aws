# Plateforme de facturation sur AWS

La solution `Facturation.Aws` s'appuie sur .NET Core 2.1 et les services AWS. Objectif : migrer l'application de facturation legacy vers une architecture cloud-native (IAAS -> conteneurs) avec une forte automatisation DevOps.

## Architecture applicative

- **Facturation.Api** : API ASP.NET Core 2.1 exposee via Amazon ALB/NLB sur EKS/ECS. Authentification OpenID Connect Amazon Cognito, mise en cache ElastiCache Redis, instrumentation CloudWatch Logs + X-Ray.
- **Facturation.Worker** : worker .NET Core `BackgroundService` (pod EKS ou tache ECS/Fargate) consomme Amazon SQS (`facturation-tasks`), maintient l'index CloudSearch et publie des evenements SNS/CloudWatch Events.
- **Facturation.Infrastructure** : couche d'integration AWSSDK v3 (S3, SQS, SNS, CloudWatch Events, CloudSearch Domain, DynamoDB, Secrets Manager). Initialisation automatique des ressources (buckets, files, tables).
- **Facturation.Data** : EF Core 2.1 cible Amazon RDS (SQL Server ou Aurora) avec options externalisees (Secrets Manager/Parameter Store).

## Services AWS utilises

| Domaine | Service AWS | Usage principal |
| --- | --- | --- |
| Calcul | Amazon EKS (ou ECS/Fargate) | Conteneurs API & worker, rolling update, autoscaling.
| Donnees | Amazon RDS (SQL Server/Aurora) | Base transactionnelle EF Core.
| Stockage | Amazon S3 | Pieces jointes facture (bucket prive, prefixes par facture).
| Files | Amazon SQS | File `facturation-tasks` (messages base64) pour recalculs/indexation.
| Evenements | Amazon SNS + CloudWatch Events | Diffusion evenementielle (`InvoiceProcessed`, notifications cross-systeme).
| Recherche | Amazon CloudSearch Domain | Indexation full-text (numero, client, produits).
| Audit | Amazon DynamoDB | Table `facturation-audit` (schema flexible, TTL optionnel).
| Secrets | AWS Secrets Manager / Parameter Store | Connexions RDS, credos Redis, API keys.
| Cache | Amazon ElastiCache for Redis | Cache distribue (sessions, cache API).
| Observabilite | Amazon CloudWatch Logs + AWS X-Ray | Logs, traces, alarmes (latences, erreurs, SQS depth).
| Registry | Amazon ECR | Images Docker `facturation/api` et `facturation/worker`.

## Flux fonctionnels

1. **Creation/MAJ facture**
   - API valide et persiste la facture (RDS).
   - Publication SNS (`InvoiceCreated`) + envoi message SQS (`facture-changed`).
   - Audit DynamoDB (categorie `factures`).

2. **Worker**
   - Poll SQS, recuperation facture (RepositoryFactory -> RDS ou InMemory).
   - Index CloudSearch (`CloudSearchIndexer`) et publication evenement SNS/CloudWatch Events (`InvoiceProcessed`).
   - Audit DynamoDB (categorie `factures-worker`).

3. **Pieces jointes**
   - API charge le fichier dans S3 (`S3AttachmentStorage`).
   - Message SQS `invoice-attachment-uploaded` -> audit DynamoDB.

## DevOps / CI-CD

- **CodePipeline** (gabarit `codepipeline.yml`) : Source CodeCommit -> CodeBuild tests (`buildspec.tests.yml`) -> CodeBuild Docker (`buildspec.docker.yml`) -> CodeBuild deploy Helm (`buildspec.deploy.yml`).
- **ECR** : repository `facturation` versionne images taggees `$(commitSha)`.
- **Helm 2.9** : chart `deploy/helm/facturation` deploie API/worker (replicas, service, secrets `env.secrets/configMaps`).
- **IAM** : roles dedies pour CodeBuild (ECR/S3/SQS/SNS/DynamoDB/EKS) et workloads (IRSA ou IAM roles for service accounts).

## Configuration & securite

- `AwsOptions` (Secrets Manager) fournit Region/S3/SQS/SNS/DynamoDB/CloudSearch/Redis/Cognito.
- Secrets sensibles stockes dans Secrets Manager (`facturation/database`, `facturation/redis-password`, `facturation/cognito`).
- Chiffrement : KMS par defaut (S3 SSE-S3/SSE-KMS, DynamoDB, ECR, Secrets Manager).
- Observabilite : dashboards CloudWatch (latence API, profondeur SQS, erreurs SNS), alarmes SNS/Email.

## Cartographie fichiers clefs

- `Facturation.Infrastructure/DependencyInjection/AwsServiceCollectionExtensions.cs` : enregistrement des clients AWS + initialisation.
- `S3AttachmentStorage`, `SqsQueueDispatcher`, `SnsTopicPublisher`, `CloudWatchEventsPublisher`, `DynamoDbAuditWriter`, `CloudSearchIndexer` : integrations principales.
- `QueueWorker` : consommation SQS + orchestration recherche/audit.
- `buildspec.*.yml` & `codepipeline.yml` : automatisation CI/CD AWS.
- `deploy/helm/facturation` : packaging EKS (utilise secrets/configmaps pour injecter `AWS__*`).

## Evolutions envisagees

- Migration Helm 3 + IRSA (post 2019) lorsque disponible.
- Passage a EventBridge (remplace CloudWatch Events) et OpenSearch Service (successeur CloudSearch).
- Support AWS App Mesh / ALB ingress controller pour observabilite avancee.
- Compatibilite .NET Core 3.1+ (apres 2019) avec upgrade SDK et suppression des librairies EOL.
