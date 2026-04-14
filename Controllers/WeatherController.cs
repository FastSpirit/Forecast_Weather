using Microsoft.AspNetCore.Mvc;
using Weather_Forecast.Models;
using Newtonsoft.Json;


namespace Weather_Forecast.Controllers
{
    public class WeatherController : Controller
    {
      private readonly IConfiguration _configuration;

public WeatherController(IConfiguration configuration)
{
    _configuration = configuration;
}
public async Task<IActionResult> Index(string? city) 
{
    
    // используем город по умолчанию, например, "Basel"
    string searchCity = string.IsNullOrWhiteSpace(city) ? "Basel" : city;

    using (var client = new HttpClient())
    {

        client.DefaultRequestHeaders.Add("User-Agent", "MyWeatherApp");

        // 1. Сначала ищем координаты через Nominatim

        var geoUrl = $"https://nominatim.openstreetmap.org/search?q={Uri.EscapeDataString(searchCity)}&format=json&limit=1";
        var geoResponse = await client.GetStringAsync(geoUrl);
        var geoData = JsonConvert.DeserializeObject<List<GeocodingResult>>(geoResponse);

        if (geoData != null && geoData.Count > 0)
        {
            var location = geoData[0];
            
            // 2. Затем запрашиваем погоду по найденным lat и lon
            string apiKey = _configuration["WeatherApi:Key"];
            var weatherUrl = $"https://my.meteoblue.com/packages/basic-1h_basic-day?lat={location.Lat}&lon={location.Lon}&apikey={apiKey}";
            var weatherResponseStr = await client.GetStringAsync(weatherUrl);
            var forecast = JsonConvert.DeserializeObject<WeatherResponse>(weatherResponseStr);

            // Сохраняем название для отображения внизу карточек
            ViewBag.City = location.DisplayName.Split(',')[0];

            return View(forecast.DataDay);
        }
        else
        {
            ViewBag.Error = "Город не найден!";
            // Возвращаем пустую модель, чтобы View не выдал ошибку NullReference
            return View(new Forecast_Weather_model());
        }
    }
}}}
    

    


