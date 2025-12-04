/* generated using openapi-typescript-codegen -- do not edit */
/* istanbul ignore file */
/* tslint:disable */
/* eslint-disable */
import type { CheckForecastDto } from '../models/CheckForecastDto';
import type { CancelablePromise } from '../core/CancelablePromise';
import { OpenAPI } from '../core/OpenAPI';
import { request as __request } from '../core/request';
export class WeatherForecastService {
    /**
     * @returns CheckForecastDto OK
     * @throws ApiError
     */
    public static getWeatherForecast(): CancelablePromise<Array<CheckForecastDto>> {
        return __request(OpenAPI, {
            method: 'GET',
            url: '/WeatherForecast',
        });
    }
}
