namespace Facturation.Data
{
    public class FacturationOptions
    {
        public string Provider { get; set; }
        public string Database { get; set; }
        public string ConnectionString { get; set; }
        public string ConnectionStringSecretName { get; set; }
    }
}
