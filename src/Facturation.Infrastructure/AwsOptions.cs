namespace Facturation.Infrastructure
{
    /// <summary>
    /// Regroupe la configuration AWS necessaire pour la solution facturation.
    /// </summary>
    public class AwsOptions
    {
        public string Region { get; set; }

        // Stockage d'attachements (Amazon S3)
        public string S3BucketName { get; set; }
        public string S3Prefix { get; set; }

        // Files d'attente (Amazon SQS)
        public string SqsQueueUrl { get; set; }

        // Diffusion d'evenements (Amazon SNS)
        public string SnsTopicArn { get; set; }

        // Journal d'audit (Amazon DynamoDB)
        public string DynamoDbAuditTable { get; set; }

        // Recherche full-text (Amazon CloudSearch)
        public string CloudSearchDocumentEndpoint { get; set; }
        public string CloudSearchIndexName { get; set; }

        // Gestion de secrets (AWS Secrets Manager)
        public string SecretsManagerSecretPrefix { get; set; }

        // Cache distribue (Amazon ElastiCache/Redis)
        public string RedisEndpoint { get; set; }
        public string RedisPasswordSecretName { get; set; }

        // Observabilite
        public string CloudWatchEventSource { get; set; }
        public string XRayDaemonAddress { get; set; }

        // Authentification (Amazon Cognito)
        public string CognitoAuthority { get; set; }
        public string CognitoClientId { get; set; }
        public string CognitoClientSecret { get; set; }
    }
}
