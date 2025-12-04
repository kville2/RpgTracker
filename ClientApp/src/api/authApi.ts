import { http } from './http';

export interface RegisterRequest {
    email: string;
    displayName: string;
    password: string;
}

export interface LoginRequest {
    email: string;
    password: string;
}

export interface UserDto {
    id: string;
    email: string;
    displayName: string;
}

export interface AuthResponse {
    token: string;
    user: UserDto;
}

export async function register(req: RegisterRequest): Promise<AuthResponse> {
    const { data } = await http.post<AuthResponse>('/api/auth/register', req);
    return data;
}

export async function login(req: LoginRequest): Promise<AuthResponse> {
    const { data } = await http.post<AuthResponse>('/api/auth/login', req);
    return data;
}

export async function me(): Promise<UserDto> {
    const { data } = await http.get<UserDto>('/api/auth/me');
    return data;
}
