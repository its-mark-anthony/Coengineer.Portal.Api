namespace Coengineer.Portal.Core
{
    public class DbConfigBase : IDbConfig
    {
        public string Host { get; set; }

        public uint Port { get; set; }

        public string Database { get; set; }

        public string User { get; set; }

        public string Password { get; set; }

        public bool Pooling { get; set; }

        public string ConnectionString
        {
            get
            {
                return $"Server={this.Host};" +
                        $"Port={this.Port};" +
                        $"Database={this.Database};" +
                        $"User ID={this.User};" +
                        $"Password={this.Password};" +
                        $"Pooling={this.Pooling};" +
                        "SslMode=Require;" +
                        "CommandTimeout=0;";
            }
        }
    }
}
