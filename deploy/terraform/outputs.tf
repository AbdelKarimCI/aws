output "api_repository_url" {
  description = "URI ECR pour l'API."
  value       = aws_ecr_repository.api.repository_url
}

output "worker_repository_url" {
  description = "URI ECR pour le worker."
  value       = aws_ecr_repository.worker.repository_url
}

output "github_actions_role_arn" {
  description = "Rôle à consommer depuis GitHub Actions."
  value       = aws_iam_role.github_actions.arn
}

output "attachments_bucket_name" {
  description = "Bucket S3 pour les pièces jointes."
  value       = aws_s3_bucket.attachments.id
}

output "tasks_queue_url" {
  description = "URL de la file SQS utilisée par le worker."
  value       = aws_sqs_queue.tasks.id
}

output "events_topic_arn" {
  description = "Topic SNS recevant les évènements Facturation."
  value       = aws_sns_topic.events.arn
}

output "audit_table_name" {
  description = "Table DynamoDB pour l'audit."
  value       = aws_dynamodb_table.audit.name
}

output "database_secret_arn" {
  description = "Secret contenant la chaîne de connexion SQL Server."
  value       = aws_secretsmanager_secret.database.arn
}
