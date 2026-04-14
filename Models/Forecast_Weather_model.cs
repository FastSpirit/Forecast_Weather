using System.Text.Json.Serialization;
using Newtonsoft.Json;

namespace Weather_Forecast.Models
{
    public class MetadataModel
{
    [JsonProperty("name")]
    public string Name { get; set; }
}


public class WeatherResponse
{
    [JsonProperty("data_day")]
    public Forecast_Weather_model DataDay { get; set; }

    // Добавляем связь с метаданными
    [JsonProperty("metadata")]
    public MetadataModel Metadata { get; set; }
}
    // модель данных вытягиваемых из json необходимые проекту
    public class Forecast_Weather_model
    {
        // Атрибуты JsonProperty связывают "кривые" имена из JSON с красивыми в C#
        [JsonProperty("time")]
        public List<string> Time { get; set; } = new List<string>();

        [JsonProperty("temperature_max")]
        public List<double> Temperature_Max { get; set; } = new List<double>();

        [JsonProperty("temperature_min")]
        public List<double> Temperature_Min { get; set; } = new List<double>();

        [JsonProperty("temperature_mean")]
        public List<double> Temperature_Mean { get; set; } = new List<double>();

        [JsonProperty("windspeed_max")]
        public List<double> Windspeed_Max { get; set; } = new List<double>();

        [JsonProperty("relativehumidity_mean")]
        public List<double> RelativeHumidity_Mean { get; set; } = new List<double>();
        [JsonPropertyName("pictocode")]
        public List<int> Pictocode { get; set; } = new List<int>();
    }
}

