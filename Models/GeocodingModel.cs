using Newtonsoft.Json;

// модель данных для координат, по которым определяется город
public class GeocodingResult
{
    [JsonProperty("lat")]
    public string Lat { get; set; }

    [JsonProperty("lon")]
    public string Lon { get; set; }

    [JsonProperty("display_name")]
    public string DisplayName { get; set; }
}