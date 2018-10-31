# Deploiement AWS

Ce dossier regroupe les gabarits et scripts d'infrastructure pour provisionner l'ecosysteme AWS :

- Amazon RDS (SQL Server ou Aurora) pour la base transactionnelle.
- Amazon S3 (pieces jointes) et Amazon SQS (file `facturation-tasks`) pour le stockage et l'orchestration.
- Amazon SNS (topic `facturation-events`) et Amazon CloudWatch Events pour la diffusion temps reel.
- Amazon DynamoDB (table `facturation-audit`) pour le journal d'audit schemaless.
- Amazon CloudSearch (ou CloudSearch Domain) pour l'index full-text `factures`.
- AWS Secrets Manager (prefixe `facturation/`) et Parameter Store pour la gestion securisee des secrets.
- Amazon ElastiCache for Redis pour le cache distribue.
- Amazon ECR (repository `facturation`) pour les images Docker de l'API et du worker.
- Amazon EKS (ou ECS/Fargate) pour l'execution des conteneurs.
- Amazon CloudWatch Logs + AWS X-Ray pour l'observabilite, les traces et les tableaux de bord.

Inclure egalement les politiques/roles IAM permettant au pipeline (CodePipeline/CodeBuild) et aux workloads (EKS/ECS) d'acceder aux services precedents (ECR push/pull, S3, SQS, SNS, DynamoDB, Secrets Manager, CloudWatch...).
