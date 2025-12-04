/* generated using openapi-typescript-codegen -- do not edit */
/* istanbul ignore file */
/* tslint:disable */
/* eslint-disable */
import type { PrecipationDto } from './PrecipationDto';
import type { SunDto } from './SunDto';
import type { TemperatureDto } from './TemperatureDto';
import type { WindDto } from './WindDto';
export type CheckForecastDto = {
    date: string;
    summary: string;
    temperature: TemperatureDto;
    precipation: PrecipationDto;
    wind: WindDto;
    sun: SunDto;
};

