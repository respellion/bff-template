import { useState } from "react";
import { OpenAPI, ApiError } from "../../../api/location";

const getCookie = (name: string): string | null => {
    const m = document.cookie.match(new RegExp('(^|; )' + name + '=([^;]*)'));
    return m ? decodeURIComponent(m[2]) : null;
}

const handleLogin = () => {
    window.location.href = 'auth/login';
};

OpenAPI.BASE = '/api/v1/location';
OpenAPI.WITH_CREDENTIALS = true;
OpenAPI.HEADERS = { 'X-XSRF-TOKEN': getCookie('XSRF-TOKEN')! }

export function useApi<T, U, V>(delegate: (arg1?: U, arg2?: V) => Promise<T>) {
    const [data, setData] = useState<T>();
    const [loading, setLoading] = useState(false);
    const [error, setError] = useState<string | null>(null);

    const fetch = async (arg1?: U, arg2?: V) => {
        setLoading(true);
        setError(null);
        try {
            setData(await delegate(arg1, arg2));
        } catch (err) {
            if (err instanceof ApiError) {
                if (err.status === 401) {
                    handleLogin();
                }
            }

            setError(err instanceof Error ? err.message : 'Unknown error');
        } finally {
            setLoading(false);
        }
    };

    return { data, loading, error, fetch };
}