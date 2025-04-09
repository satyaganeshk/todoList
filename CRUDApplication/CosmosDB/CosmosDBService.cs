using Microsoft.Azure.Cosmos;
using Microsoft.Extensions.Configuration;

namespace CRUDApplication.CosmosDBService
{
    public class CosmosDBService : ICosmosService
    {
        private readonly IConfiguration _configuration;
        private Container _container;

        public CosmosDBService(IConfiguration configuration)
        {
            _configuration = configuration;
            InitializeCosmosClient();
        }

        private void InitializeCosmosClient()
        {
            var account = _configuration["CosmosDb:Account"];
            var key = _configuration["CosmosDb:Key"];
            var databaseName = _configuration["CosmosDb:DatabaseName"];
            var containerName = "StudentContainer"; // Hardcoded or you can move to appsettings too

            CosmosClient client = new CosmosClient(account, key);
            Database db = client.GetDatabase(databaseName);
            _container = db.GetContainer(containerName);
        }

        public Container CreateDBConnection()
        {
            return _container;
        }
    }
}
