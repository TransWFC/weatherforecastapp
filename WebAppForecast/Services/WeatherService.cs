using MongoDB.Driver;
using WebAppForeCast;

namespace WebAppForeCast.Services
{
    public class WeatherService
    {
        private readonly IMongoCollection<WeatherForecast> _forecasts;

        public WeatherService(MongoDBService mongoDBService)
        {
            _forecasts = mongoDBService._database.GetCollection<WeatherForecast>("WeatherForecasts");
        }

        public IEnumerable<WeatherForecast> GetAll()
        {
            return _forecasts.Find(_ => true).ToList();
        }

        public WeatherForecast? GetById(string id)
        {
            return _forecasts.Find(f => f.Id == id).FirstOrDefault();
        }

        public WeatherForecast Create(WeatherForeCastDTO forecastdto)
        {
            if (forecastdto == null)
            {
                throw new ArgumentNullException(nameof(forecastdto));
            }
            var forecast = new WeatherForecast
            {
                Date = forecastdto.Date,
                Summary = forecastdto.Summary,
                TemperatureC = forecastdto.TemperatureC,
            };
            _forecasts.InsertOne(forecast);
            return forecast;
        }

        public bool Update(string id, WeatherForecast updatedForecast)
        {
            if (updatedForecast == null)
            {
                throw new ArgumentNullException(nameof(updatedForecast));
            }
            var result = _forecasts.ReplaceOne(f => f.Id == updatedForecast.Id, updatedForecast);
            return result.ModifiedCount > 0;
        }

        public bool Delete(string id)
        {
            var result = _forecasts.DeleteOne(f => f.Id == id);
            return result.DeletedCount > 0;
        }

        internal object Create(WeatherForecast forecast)
        {
            throw new NotImplementedException();
        }
    }
}