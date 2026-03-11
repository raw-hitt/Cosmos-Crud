using CosmosCrud.Models;
using Microsoft.Azure.Cosmos;
using Microsoft.Extensions.Options;
using System.ComponentModel;
using Container = Microsoft.Azure.Cosmos.Container;

namespace CosmosCrud.Services
{
    public class CosmosService
    {
        private readonly Container _container;
 

        public CosmosService(IOptions<CosmosDbSettings> settings)
        {
            var cosmosSettings = settings.Value;

            CosmosClient client = new CosmosClient(
                cosmosSettings.Endpoint,
                cosmosSettings.Key);

            _container = client.GetContainer(
                cosmosSettings.DatabaseName,
                cosmosSettings.ContainerName);
        }

        public async Task AddEmployee(Employee emp)
        {
            await _container.CreateItemAsync(emp);
        }

        public async Task<List<Employee>> GetEmployeesByName(string name)
        {
            var query = new QueryDefinition(
                "SELECT * FROM c WHERE c.Name = @name")
                .WithParameter("@name", name);

            var iterator = _container.GetItemQueryIterator<Employee>(query);

            List<Employee> employees = new List<Employee>();

            while (iterator.HasMoreResults)
            {
                var response = await iterator.ReadNextAsync();
                employees.AddRange(response);
            }

            return employees;
        }

        public async Task UpdateEmployee(Employee emp)
        {
            await _container.UpsertItemAsync(emp);
        }

        public async Task DeleteEmployee(string id)
        {
            await _container.DeleteItemAsync<Employee>(id, new PartitionKey(id));
        }
    }
}
