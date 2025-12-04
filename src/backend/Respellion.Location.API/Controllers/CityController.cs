using Microsoft.AspNetCore.Mvc;

namespace Respellion.Location.API.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class CityController : ControllerBase
    {
        [HttpGet("Find", Name = nameof(FindByName))]
        public IEnumerable<string> FindByName([FromQuery] string name)
        {
            string[] cities = ["Rotterdam, Zuid-Holland", "Pijnacker, Zuid-Holland", "Delft, Zuid-Holland", "Den Haag, Zuid-Holland"];

            return cities.Where(c => c.Contains(name));
        }
    }
}
