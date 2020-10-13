using System;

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
                        $"Initial Catalog={this.Database};" +
                        $"User ID={this.User};" +
                        $"Password={this.Password};" +
                        $"Persist Security Info=True;" +
                        $"MultipleActiveResultSets=False;" +
                        $"Encrypt = True;" +
                        $"TrustServerCertificate={(this.Host.Equals("localhost", StringComparison.OrdinalIgnoreCase) ? "True" : "False")};" +
                        $"Connection Timeout = 30;";
            }
        }
    }
}
