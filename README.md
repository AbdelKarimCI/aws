# Facturation AWS

Modernisation de la solution `C:\GitHub\dotnet core` vers l'ecosysteme AWS : .NET Core 2.1, SDK AWS v3, Amazon S3/SQS/SNS, DynamoDB pour l'audit, CloudSearch, Secrets Manager, conteneurs Docker deployes sur EKS/ECS et pipeline CodePipeline/CodeBuild.

## Projets

- `src/Facturation.Domain` (`netstandard2.0`) : modeles metiers partages.
- `src/Facturation.Data` (`netstandard2.0`) : EF Core 2.1 cible Amazon RDS (SQL Server/Aurora) avec configuration externalisee.
- `src/Facturation.Infrastructure` (`netstandard2.0`) : integrations AWS (S3, SQS, SNS, CloudWatch Events, CloudSearch, DynamoDB, Secrets Manager) via AWSSDK v3.
- `src/Facturation.Api` (`netcoreapp2.1`) : API REST (auth Cognito, cache ElastiCache Redis, health checks, CloudWatch Logs/X-Ray, audit DynamoDB).
- `src/Facturation.Worker` (`netcoreapp2.1`) : worker `BackgroundService` (ECS Task, Fargate ou pod EKS) consommant SQS et orchestrant recherche/audit.

## Nouveautes DevOps / Conteneurs

- `deploy/docker/` : Dockerfiles multi-stage (API & Worker) + `docker-compose` pour tests locaux.
- `deploy/helm/facturation/` : chart Helm pour EKS (deployment API/worker, service, secrets config/Secrets Manager).
- `codepipeline.yml` : gabarit CloudFormation CodePipeline + CodeBuild (tests, build Docker, push ECR, deploy Helm sur EKS).
- `buildspec.*.yml` : scripts CodeBuild (tests .NET, build Docker, deploiement Helm).
- Observabilite: CloudWatch Logs/X-Ray, traces SNS/SQS, alertes CloudWatch (a creer dans `deploy/`).

## Prerequis

- .NET Core SDK 2.1.x (LTS 2018).
- AWS CLI v1/v2 et `kubectl` 1.11+, Helm 2.9 (client), `eksctl` (optionnel).
- AWS: compte IAM, Amazon RDS (SQL Server/Aurora), S3, SQS, SNS, DynamoDB, CloudSearch, ElastiCache Redis, Secrets Manager, ECR, cluster EKS (ou ECS/Fargate).
- Pipeline: CodeCommit (ou GitHub), CodeBuild, CodePipeline, roles IAM (voir `deploy/README.md`).

## Demarrage rapide (local)

1. Configurer `src/Facturation.Api/appsettings.json` et `src/Facturation.Worker/appsettings.json` ou variables d'environnement :
   - `Facturation:ConnectionString` ou `ConnectionStringSecretName` (Secrets Manager).
   - Section `AWS` (Region, S3, SQS, SNS, DynamoDB, CloudSearch, Redis, Cognito, Secrets).
2. Restaurer et compiler :
   ```bash
   dotnet restore Facturation.Aws.sln
   dotnet build Facturation.Aws.sln -c Release
   ```
3. Lancer l'API :
   ```bash
   dotnet run --project src/Facturation.Api/Facturation.Api.csproj
   ```
   - Health check : `https://localhost:5001/health`
4. Lancer le worker :
   ```bash
   dotnet run --project src/Facturation.Worker/Facturation.Worker.csproj
   ```
5. Option conteneurs locaux :
   ```bash
   docker-compose -f deploy/docker/docker-compose.yml up --build
   ```
   (Fournir les secrets via `.env` ou variables shell).

## Pipeline AWS (CI/CD)

1. Creer/parametrer un depôt CodeCommit (`CodeCommitRepositoryName`) sur la branche cible.
2. Provisionner le repository ECR `facturation` et les ressources EKS/ECR/Secrets via `deploy/`.
3. Deployer `codepipeline.yml` (CloudFormation) en fournissant : bucket artefacts, repo CodeCommit, repo ECR, cluster EKS, role IAM pour kubectl.
4. Configurer les secrets (Secrets Manager, ConfigMap/Secret Kubernetes) : connexion RDS, credos Redis, Cognito, etc.
5. Pipeline :
   - **Build** : restore/build/test .NET Core 2.1 (CodeBuild `buildspec.tests.yml`).
   - **Containerize** : build & push images `api`/`worker` sur ECR (CodeBuild `buildspec.docker.yml`).
   - **Deploy** : `helm upgrade --install` sur EKS avec l'image taggee (CodeBuild `buildspec.deploy.yml`).
6. Surveiller CloudWatch Logs, X-Ray et les alarmes (CPU/memoire/SQS) apres deploiement.

## Documentation

- Architecture detaillee : `docs/architecture.md` (AWS).
- Historique : `history.fr.md`, `history.en.md`, `history.ar.md`.
- Portfolio mis a jour (README + history) dans `C:\GitHub\portfolio`.

## Contribution

- Respecter l'encodage ASCII (hors contenu multilingue necessaire).
- Ajouter des tests automatisés (xUnit 2.4) pour les evolutions majeures.
- Mettre a jour la doc/pipeline (README, history, codepipeline) lors de nouvelles integrations AWS/DevOps.
