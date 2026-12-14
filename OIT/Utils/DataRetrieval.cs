using System.Net.Http.Json;

namespace OIT.Utils;

public class DataRetrieval(HttpClient client)
{
    public async Task<T> GetAsync<T>(string endpoint, CancellationToken cancellationToken)
    {
        return await client.GetFromJsonAsync<T>(endpoint, cancellationToken)
            ?? throw new InvalidDataException("The RIT API returned no data for " + endpoint);
    }
}
