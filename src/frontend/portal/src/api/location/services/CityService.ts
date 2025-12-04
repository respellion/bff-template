/* generated using openapi-typescript-codegen -- do not edit */
/* istanbul ignore file */
/* tslint:disable */
/* eslint-disable */
import type { CancelablePromise } from '../core/CancelablePromise';
import { OpenAPI } from '../core/OpenAPI';
import { request as __request } from '../core/request';
export class CityService {
    /**
     * @param name
     * @returns string OK
     * @throws ApiError
     */
    public static findByName(
        name?: string,
    ): CancelablePromise<Array<string>> {
        return __request(OpenAPI, {
            method: 'GET',
            url: '/City/Find',
            query: {
                'name': name,
            },
        });
    }
}
