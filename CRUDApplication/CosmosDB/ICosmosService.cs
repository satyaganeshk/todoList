using Microsoft.Azure.Cosmos;

namespace CRUDApplication.CosmosDBService
{
    public interface ICosmosService
    {
        Container CreateDBConnection();
    }
}
