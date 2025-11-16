using FaceAnonimizer.Web.Controllers;
using Microsoft.Azure.Cosmos;
using Microsoft.Azure.Cosmos.Linq;
using User = FaceAnonimizer.Web.Models.User;

namespace FaceAnonimizer.Web.Services;
public class UserCosmosDbService(CosmosClient cosmosClient, string databaseId, string containerId)
{
    private readonly Container _container = cosmosClient.GetContainer(databaseId, containerId);

    public async Task CreateUserAsync(User user) => await _container.CreateItemAsync(user, new PartitionKey(user.PartitionId));

    public async Task<User> GetUserByEmailAsync(string email)
    {
        var query = _container.GetItemLinqQueryable<User>()
            .Where(u => u.Email == email)
            .ToFeedIterator();

        while (query.HasMoreResults)
        {
            var response = await query.ReadNextAsync();
            return response.FirstOrDefault();
        }

        return null;
    }
}