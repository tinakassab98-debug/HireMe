namespace HireMe.MSSQL.Data.Configurations;

internal class DbConfiguration
{
    public DbConfiguration(
        string server,
        string username,
        string password,
        string database)
    {
        Server = server;
        Username = username;
        Password = password;
        Database = database;
    }

    public string Server { get; set; }
    public string Username { get; set; }
    public string Password { get; set; }
    public string Database { get; set; }

    public string ConnectionString =>
        string.IsNullOrWhiteSpace(Username)
            ? $"Server={Server};Database={Database};Trusted_Connection=True;TrustServerCertificate=True;"
            : $"Server={Server};Database={Database};User Id={Username};Password={Password};Persist Security Info=True;TrustServerCertificate=True;Encrypt=True;";
}