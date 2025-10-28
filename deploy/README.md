# Déploiement AWS

Ce dossier regroupe les artefacts d'infrastructure utilisés par la solution Facturation migrée vers .NET 8.
Les templates ont été modernisés pour fonctionner avec les nouveaux workflows GitHub Actions et les
SDK AWS en version LTS 3.7.x.

## Contenu

- `cloudformation/facturation-infra.yml` : template CloudFormation qui crée les ECR (API/worker),
  le bucket S3 des pièces jointes, la file SQS, le topic SNS, la table DynamoDB d'audit, le secret
  de connexion ainsi qu'un rôle IAM et (optionnellement) le provider OIDC GitHub Actions.
- `terraform/` : module Terraform équivalent au template CloudFormation avec les mêmes ressources et
  options (provider AWS ≥ 5.58, Terraform ≥ 1.6).
- `docker/` : Dockerfiles multi-stage compatibles .NET 8 pour l’API et le worker.
- `helm/` : chart Helm (inchangé) pour déployer les conteneurs dans EKS/ECS.

## CloudFormation

Déployer l’infrastructure partagée :

```bash
aws cloudformation deploy \
  --template-file deploy/cloudformation/facturation-infra.yml \
  --stack-name facturation-shared \
  --capabilities CAPABILITY_NAMED_IAM \
  --parameter-overrides \
    ProjectName=facturation \
    EnvironmentName=dev \
    GitHubOrganisation=my-org \
    GitHubRepository=aws \
    GitHubRefFilter=refs/heads/main \
    CreateGitHubOidcProvider=false
```

Les sorties de la stack alimentent la configuration applicative (`AWS__SqsQueueUrl`, `AWS__SnsTopicArn`,
`AWS__DynamoDbAuditTable`, `AWS__S3BucketName`, `AWS__SecretsManagerSecretPrefix`, etc.) et les secrets
GitHub Actions (`AWS_ROLE_TO_ASSUME`, `AWS_REGION`, `ECR_REPOSITORY_API`, `ECR_REPOSITORY_WORKER`).  
Si le provider OIDC GitHub est déjà présent dans le compte, laissez `CreateGitHubOidcProvider` à `false`
et fournissez simplement l’ARN existant via `GitHubOidcProviderArn` côté Terraform (ou utilisez la valeur
par défaut du template CloudFormation).

## Terraform

Le module Terraform reflète le template CloudFormation. Exemple d’exécution :

```bash
cd deploy/terraform
terraform init
terraform apply \
  -var project_name=facturation \
  -var environment=dev \
  -var github_organisation=my-org \
  -var github_repository=aws \
  -var region=eu-west-1
```

Les valeurs d’outputs sont identiques à celles du template CloudFormation et doivent être propagées
à la configuration applicative (.NET et workloads) ainsi qu'aux secrets GitHub Actions.

## Workflows GitHub Actions

Les workflows `ci.yml` (build/tests .NET 8) et `docker.yml` (build & push ECR) s’appuient sur le rôle
IAM défini ci-dessus. Assurez-vous que les secrets suivants sont présents dans le dépôt ou l’organisation :

- `AWS_REGION` : région AWS cible (ex. `eu-west-1`).
- `AWS_ROLE_TO_ASSUME` : ARN du rôle exposé dans l’output `GithubActionsRoleArn` / `github_actions_role_arn`.
- `ECR_REPOSITORY_API` et `ECR_REPOSITORY_WORKER` : noms simples des dépôts ECR (sans préfixe registre).

Le chart Helm et les manifests Kubernetes/ECS existants continuent de fonctionner : seules les images
conteneur et la chaîne CI/CD ont été actualisées pour correspondre à l’environnement .NET 8.
