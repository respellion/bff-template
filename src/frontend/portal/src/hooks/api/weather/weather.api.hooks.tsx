import { WeatherForecastService } from "../../../api/weather";
import { useApi } from "./api.hook";

export function useWeatherForecast() {
  return useApi(WeatherForecastService.getWeatherForecast)
}
