using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Respellion.WeatherForecast.Application.Usecases.CheckForecast;

namespace Respellion.WeatherForecast.API.Controllers
{
    [ApiController]
    [Authorize]
    [Route("[controller]")]
    public class WeatherForecastController : ControllerBase
    {
        private readonly CheckForecastHandler _handler;

        public WeatherForecastController(CheckForecastHandler handler)
        {
            _handler = handler;
        }

        [HttpGet(Name = "GetWeatherForecast")]
        public IEnumerable<CheckForecastDto> Get()
        {
            return _handler.GetForecasts();
        }
    }
}
