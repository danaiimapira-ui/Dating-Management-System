using DateConnect.DataStructures;
using System;
using System.Net.Http;
using System.Text.Json;
using System.Threading.Tasks;
using DateConnect.Matching;

namespace DateConnect.Matching
{
    // Represents a place result from the location search service or stored places.
    public class PlaceResult
    {
        public string Name = "";
        public string Region = "";     
        public double Latitude;
        public double Longitude;

        public string Display
        {
            get { return Region.Length > 0 && Region != Name ? Name + ", " + Region : Name; }
        }

        public override string ToString()
        {
            return Display;
        }
    }

    // Represents the status of a location search result.
    public enum LocationStatus { Ok, NotFound, InvalidInput, NetworkError }

    // Represents the result of a location search, including status, message, and found places.
    public class LocationSearchResult
    {
        public LocationStatus Status;
        public string Message = "";
        public DynamicArray<PlaceResult> Places = new DynamicArray<PlaceResult>();
        public bool FromStoredList;     
    }

    // Provides location search functionality, including searching for places and caching results.
    public class LocationService
    {
        private const string BaseUrl = "https://geocoding-api.open-meteo.com/v1/search";
        private const string CountryCode = "MU";
        private const int MaxResults = 5;
        private static readonly HttpClient SharedHttpClient = CreateClient();  
        private readonly DynamicArray<PlaceResult> storedPlaces;                            
        private readonly StringHashTable cacheIndex = new StringHashTable();                
        private readonly DynamicArray<LocationSearchResult> cache = new DynamicArray<LocationSearchResult>();

        // Initializes a new instance of the LocationService class with the specified stored places.
        public LocationService(DynamicArray<PlaceResult> storedPlaces)
        {
            this.storedPlaces = storedPlaces ?? new DynamicArray<PlaceResult>();
        }

        // Creates a new HttpClient instance with a timeout and user agent for the location search service.
        private static HttpClient CreateClient()
        {
            HttpClient client = new HttpClient();
            client.Timeout = TimeSpan.FromSeconds(6);
            client.DefaultRequestHeaders.UserAgent.ParseAdd("DateConnect-Coursework/1.0");
            return client;
        }

        // Performs an asynchronous search for places based on the provided text, returning a LocationSearchResult.
        public async Task<LocationSearchResult> SearchAsync(string text)
        {
            string query = (text ?? "").Trim();

            if (query.Length < 2 || query.Length > 100 || !HasLetter(query))
            {
                LocationSearchResult invalidResult = new LocationSearchResult();  
                invalidResult.Status = LocationStatus.InvalidInput;
                invalidResult.Message = "Please type at least 2 letters of a place in Mauritius.";
                return invalidResult;
            }

            string cacheKey = query.ToLowerInvariant();  
            double cachePosition; 
            if (cacheIndex.TryGet(cacheKey, out cachePosition)) return cache[(int)cachePosition];

            DynamicArray<PlaceResult> foundPlaces; 
            try
            {
                string url = BaseUrl + "?name=" + Uri.EscapeDataString(query)
                           + "&count=" + MaxResults + "&language=en&format=json&countryCode=" + CountryCode;
                string json = await SharedHttpClient.GetStringAsync(url);
                foundPlaces = ParsePlaces(json);
            }
            catch (Exception)
            {
                return Fallback(query, true);
            }

            LocationSearchResult searchResult;  
            if (foundPlaces.Count > 0)
            {
                searchResult = new LocationSearchResult();
                searchResult.Status = LocationStatus.Ok;
                searchResult.Places = foundPlaces;
            }
            else
            {
                searchResult = Fallback(query, false);
            }

            cacheIndex.Put(cacheKey, cache.Count);
            cache.Add(searchResult);
            return searchResult;
        }

        // Parses the JSON response from the location search service and extracts valid PlaceResult objects.
        private static DynamicArray<PlaceResult> ParsePlaces(string json)
        {
            DynamicArray<PlaceResult> places = new DynamicArray<PlaceResult>();
            using (JsonDocument document = JsonDocument.Parse(json))  
            {
                JsonElement resultsElement; 
                if (!document.RootElement.TryGetProperty("results", out resultsElement) || resultsElement.ValueKind != JsonValueKind.Array)
                    return places;

                foreach (JsonElement item in resultsElement.EnumerateArray())
                {
                    JsonElement nameElement, latitudeElement, longitudeElement, countryElement, regionElement;  
                    if (!item.TryGetProperty("name", out nameElement) ||
                        !item.TryGetProperty("latitude", out latitudeElement) ||
                        !item.TryGetProperty("longitude", out longitudeElement)) continue;

                    if (item.TryGetProperty("country_code", out countryElement) && countryElement.GetString() != CountryCode) continue;

                    double latitudeValue = latitudeElement.GetDouble();  
                    double longitudeValue = longitudeElement.GetDouble(); 
                    if (latitudeValue < -90 || latitudeValue > 90 || longitudeValue < -180 || longitudeValue > 180) continue;

                    PlaceResult place = new PlaceResult(); 
                    place.Name = nameElement.GetString() ?? "";
                    place.Latitude = latitudeValue;
                    place.Longitude = longitudeValue;
                    if (item.TryGetProperty("admin1", out regionElement)) place.Region = regionElement.GetString() ?? "";
                    places.Add(place);
                }
            }
            return places;
        }

        // Performs a fallback search using stored places when the online service is unavailable or returns no results.
        private LocationSearchResult Fallback(string query, bool serviceProblem)
        {
            LocationSearchResult fallbackResult = new LocationSearchResult(); 
            fallbackResult.FromStoredList = true;
            string lowerQuery = query.ToLowerInvariant(); 

            for (int placeIndex = 0; placeIndex < storedPlaces.Count && fallbackResult.Places.Count < MaxResults; placeIndex++) 
            {
                string storedName = storedPlaces[placeIndex].Name.ToLowerInvariant();  
                int allowedMistakes = storedName.Length <= 4 ? 1 : 2;  
                if (storedName.Contains(lowerQuery) || lowerQuery.Contains(storedName) || EditDistance(lowerQuery, storedName) <= allowedMistakes)
                    fallbackResult.Places.Add(storedPlaces[placeIndex]);
            }

            if (fallbackResult.Places.Count > 0)
            {
                fallbackResult.Status = LocationStatus.Ok;
                fallbackResult.Message = serviceProblem
                    ? "The place search service is not available right now. These stored places look similar:"
                    : "No exact match was found. Did you mean one of these?";
            }
            else if (serviceProblem)
            {
                fallbackResult.Status = LocationStatus.NetworkError;
                fallbackResult.Message = "The place search service is not available and no stored place looks similar. Check your internet connection and try again.";
            }
            else
            {
                fallbackResult.Status = LocationStatus.NotFound;
                fallbackResult.Message = "We could not find that place in Mauritius. Please check the spelling.";
            }
            return fallbackResult;
        }

        // Computes the edit distance between two strings, which is the minimum number of single-character edits (insertions, deletions, or substitutions) required to change one string into the other.
        public static int EditDistance(string firstText, string secondText) 
        {
            int[] previousRow = new int[secondText.Length + 1]; 
            int[] currentRow = new int[secondText.Length + 1]; 
            for (int columnIndex = 0; columnIndex <= secondText.Length; columnIndex++) previousRow[columnIndex] = columnIndex; 

            for (int rowIndex = 1; rowIndex <= firstText.Length; rowIndex++) 
            {
                currentRow[0] = rowIndex;
                for (int columnIndex = 1; columnIndex <= secondText.Length; columnIndex++)  
                {
                    int substitutionCost = firstText[rowIndex - 1] == secondText[columnIndex - 1] ? 0 : 1; 
                    currentRow[columnIndex] = Math.Min(
                        Math.Min(previousRow[columnIndex] + 1, currentRow[columnIndex - 1] + 1),
                        previousRow[columnIndex - 1] + substitutionCost);
                }
                int[] swapRow = previousRow; 
                previousRow = currentRow;
                currentRow = swapRow;
            }
            return previousRow[secondText.Length];
        }

        // Checks if the provided text contains at least one letter character.
        private static bool HasLetter(string text)  
        {
            for (int characterIndex = 0; characterIndex < text.Length; characterIndex++)  
                if (char.IsLetter(text[characterIndex])) return true;
            return false;
        }
    }
}
