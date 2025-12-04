import { CityService } from "../../../api/location";
import { useApi } from "./api.hook";

export function useFindCityByName() {
    return useApi(CityService.findByName)
}

