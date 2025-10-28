# Facturation AWS

Modernisation de la solution de facturation vers l'écosystème AWS avec la pile suivante&nbsp;:
.NET 8, EF Core 8, SDK AWS v3.7 (LTS) et pipelines GitHub Actions pour la livraison
continue. L'application expose une API REST et un worker SQS orchestrant stockage
S3, notifications SNS, audit DynamoDB et index CloudSearch.

## Projets

- `src/Facturation.Domain` (`net8.0`) : modèles métier partagés (génération XML doc activée).
- `src/Facturation.Data` (`net8.0`) : accès SQL Server via EF Core 8 (InMemory pour tests).
- `src/Facturation.Infrastructure` (`net8.0`) : intégrations AWS (S3, SQS, SNS, CloudWatch
  Events, CloudSearch, DynamoDB, Secrets Manager) basées sur les packages `AWSSDK.*` 3.7.*.
- `src/Facturation.Api` (`net8.0`) : API ASP.NET Core (auth Cognito via OIDC, cache Redis,
  health checks, audit DynamoDB).
- `src/Facturation.Worker` (`net8.0`) : worker `BackgroundService` (ECS/EKS/Fargate) consommant
  la file SQS et orchestrant recherche/audit.

## DevOps / Conteneurs

- `.github/workflows/ci.yml` : build + tests .NET 8 (ubuntu-latest, cache NuGet).
- `.github/workflows/docker.yml` : build multi-stage et push ECR des images `api`/`worker`.
- `deploy/cloudformation/facturation-infra.yml` : template CloudFormation créant ECR, S3,
  SQS, SNS, DynamoDB, secret et rôle IAM GitHub Actions (OIDC).
- `deploy/terraform/` : équivalent Terraform (>= 1.6, provider AWS >= 5.58).
- `deploy/docker/` : Dockerfiles multi-stage (SDK/runtime 8.0) + `docker-compose` local.
- `deploy/helm/facturation/` : chart Helm pour déployer API & worker sur EKS/ECS.

## Prérequis

- .NET SDK 8.0.x (LTS).
- Docker 24+, `docker compose`, Helm 3 et `kubectl` ≥ 1.29 pour les déploiements Kubernetes.
- AWS CLI v2, Terraform ≥ 1.6 (optionnel).
- Compte AWS avec accès aux services : ECR, S3, SQS, SNS, DynamoDB, Secrets Manager,
  CloudSearch, ElastiCache Redis, CloudWatch, (EKS/ECS ou Batch pour l'exécution).
- Secrets GitHub Actions : `AWS_REGION`, `AWS_ROLE_TO_ASSUME`, `ECR_REPOSITORY_API`,
  `ECR_REPOSITORY_WORKER` (issu des outputs CloudFormation/Terraform).

## Démarrage rapide (local)

1. Renseigner `appsettings.json` (API & worker) ou variables d'environnement :
   - `Facturation:ConnectionString` ou `Facturation:ConnectionStringSecretName`.
   - `AWS` : `Region`, `S3BucketName`, `SqsQueueUrl`, `SnsTopicArn`, `DynamoDbAuditTable`,
     `SecretsManagerSecretPrefix`, `RedisEndpoint`, `CognitoAuthority` / `ClientId` / `ClientSecret`.
2. Restaurer et compiler :
   ```bash
   dotnet restore Facturation.Aws.sln
   dotnet build Facturation.Aws.sln -c Release
   dotnet test Facturation.Aws.sln -c Release --no-build
   ```
3. Lancer l'API :
   ```bash
   dotnet run --project src/Facturation.Api/Facturation.Api.csproj
   # Health check : https://localhost:7152/health
   ```
4. Lancer le worker :
   ```bash
   dotnet run --project src/Facturation.Worker/Facturation.Worker.csproj
   ```
5. Test conteneurs locaux :
   ```bash
   docker compose -f deploy/docker/docker-compose.yml up --build
   ```
   (Fournir les secrets via `.env`, AWS IAM profile ou variables d'environnement).

## CI/CD GitHub Actions

1. Déployer l'infra partagée via CloudFormation/Terraform (`deploy/README.md`) pour obtenir :
   - ECR `facturation-<env>-api` et `facturation-<env>-worker`.
   - Rôle IAM GitHub (`GithubActionsRoleArn` / `github_actions_role_arn`) et provider OIDC (si nécessaire).
   - S3/SQS/SNS/DynamoDB/secret raccordés à la configuration .NET.
2. Renseigner les secrets GitHub Actions correspondants.
3. `ci.yml` s’exécute sur PR et `main` : restore/build/test, artefacts TRX en sortie.
4. `docker.yml` (push `main`, `release/**`, tags `v*`, dispatch manuel) : build multi-stage, push ECR,
   export des digests en artefacts pour un déploiement ultérieur (Helm/Terraform/Cfn/CDK).

## Infrastructure

- CloudFormation : `aws cloudformation deploy --template-file deploy/cloudformation/facturation-infra.yml ...`
- Terraform : `terraform init && terraform apply` dans `deploy/terraform`.
- Helm : `helm upgrade --install facturation deploy/helm/facturation` (en fournissant les valeurs nécessaires
  et les secrets Kubernetes/Secrets Manager).

Les outputs doivent être propagés côté application (`appsettings`, variables d'environnement, secrets).

## Documentation

- `docs/architecture.md` : description des flux et des services AWS.
- `history.*.md` : historique multilingue.
- `deploy/README.md` : procédures CloudFormation/Terraform et configuration GitHub Actions.

## Contribution

- Conserver l'encodage ASCII (hors contenus multilingues existants).
- Préférer les tests automatisés (xUnit) pour les évolutions significatives.
- Mettre à jour la documentation (README, `deploy/`, history) et les workflows en cas de changement infra.
- Respecter les conventions `.editorconfig`/`StyleCop` si ajoutées ultérieurement.
