using System.Net.Http;
using System.Threading.Tasks;
using System.Text.Json; 

public class DistanceCalculator
{
    private readonly string _apiKey;

    public DistanceCalculator(string apiKey)
    {
        _apiKey = apiKey;
    }

    public async Task<int> CalculateDistanceAsync(string origin, string destination)
    {
        // Construct the URL for the Google Maps Distance Matrix API
        string url = $"https://maps.googleapis.com/maps/api/distancematrix/json?origins={origin}&destinations={destination}&key={_apiKey}";

        using HttpClient client = new HttpClient();
        HttpResponseMessage response = await client.GetAsync(url);
        response.EnsureSuccessStatusCode();

        string responseBody = await response.Content.ReadAsStringAsync();
        using JsonDocument doc = JsonDocument.Parse(responseBody);
        int tripDistanceKm = (int)(doc.RootElement.GetProperty("rows")[0].GetProperty("elements")[0].GetProperty("distance").GetProperty("value").GetInt32() / 1000); // Convert meters to kilometers
        return tripDistanceKm;
    }
}