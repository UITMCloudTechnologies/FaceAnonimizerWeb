using FaceAnonimizer.Web.Models;
using Microsoft.Azure.Cosmos;

namespace FaceAnonimizer.Web.Services;

public class AnonimizationCosmosDbService(CosmosClient cosmosClient, string databaseId, string containerId)
{
    private readonly Container _container = cosmosClient.GetDatabase(databaseId).GetContainer(containerId);

    public async Task CreateAnonimizationAsync(AnonimizationDbModel anonimization) =>
        await _container.CreateItemAsync(anonimization, new PartitionKey(anonimization.PartitionId));

    public async Task<AnonimizationDbModel> GetAnonymizationByIdAndUserIdAsync(string anonymizationId, string userId) =>
        (await _container.ReadItemAsync<AnonimizationDbModel>(anonymizationId, new PartitionKey(userId))).Resource;

    public async Task<List<AnonimizationDbModel>> GetAnonymizationsByUserIdAsync(string userId)
    {
        var query = _container.GetItemQueryIterator<AnonimizationDbModel>(
            requestOptions: new QueryRequestOptions { PartitionKey = new PartitionKey(userId) });

        var results = new List<AnonimizationDbModel>();

        while (query.HasMoreResults)
        {
            var response = await query.ReadNextAsync();
            results.AddRange(response);
        }

        return results;
    }
}