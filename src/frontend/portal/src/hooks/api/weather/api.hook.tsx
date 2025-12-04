import { useState } from "react";
import { OpenAPI, ApiError } from "../../../api/weather";

const getCookie = (name: string): string | null => {
    const m = document.cookie.match(new RegExp('(^|; )' + name + '=([^;]*)'));
    return m ? decodeURIComponent(m[2]) : null;
}

const handleLogin = () => {
    window.location.href = 'auth/login';
};

const handleForbidden = () => {
    window.location.href = '/forbidden';
};

OpenAPI.BASE = '/api/v1/weather';
OpenAPI.WITH_CREDENTIALS = true;
OpenAPI.HEADERS = { 'X-XSRF-TOKEN': getCookie('XSRF-TOKEN')! }

export function useApi<T>(delegate: () => Promise<T>) {
    const [data, setData] = useState<T>();
    const [loading, setLoading] = useState(false);
    const [error, setError] = useState<string | null>(null);

    const fetch = async () => {
        setLoading(true);
        setError(null);
        try {
            setData(await delegate());
        } catch (err) {
            if (err instanceof ApiError) {
                if (err.status === 401) {
                    handleLogin();
                } else if (err.status == 403){
                    handleForbidden()
                }
            }

            setError(err instanceof Error ? err.message : 'Unknown error');
        } finally {
            setLoading(false);
        }
    };

    return { data, loading, error, fetch };
}