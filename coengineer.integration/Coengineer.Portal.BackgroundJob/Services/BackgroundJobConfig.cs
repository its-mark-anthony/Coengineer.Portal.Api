namespace Coengineer.Portal.BackgroundJob
{
    public class BackgroundJobConfig : IBackgroundJobConfig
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
                return $"Server={Host};" +
                        $"Port={Port};" +
                        $"Database={Database};" +
                        $"User ID={User};" +
                        $"Password={Password};" +
                        $"Pooling={Pooling};" +
                        $"SslMode={(Host.Equals("localhost") ? "Prefer" : "VerifyCA")};" +
                        "CommandTimeout=0;";
            }
        }
    }
}
