// src/api/http.ts
import axios from 'axios';

const baseURL = import.meta.env.VITE_API_BASE_URL as string;

export const http = axios.create({
    baseURL,
    withCredentials: false,
});

// Attach JWT token from localStorage
http.interceptors.request.use((config) => {
    const token = localStorage.getItem('authToken');
    if (token) {
        config.headers = config.headers ?? {};
        config.headers.Authorization = `Bearer ${token}`;
    }
    return config;
});
