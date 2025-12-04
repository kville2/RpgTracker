// src/api/characterApi.ts
import { http } from './http';

export interface CharacterDto {
    id: string;
    campaignId: string;
    ownerUserId: string;
    name: string;
    class: string;
    level: number;
    house?: string | null;
    experience: number;
    gold: number;
    externalSheetUrl?: string | null;
    createdAt: string;
}

export interface CharacterCreateRequest {
    name: string;
    class: string;
    level: number;
    house?: string | null;
    gold: number;
    externalSheetUrl?: string | null;
}

export interface CharacterUpdateRequest extends CharacterCreateRequest { }

export async function getCharactersByCampaign(campaignId: string): Promise<CharacterDto[]> {
    const { data } = await http.get<CharacterDto[]>(`/api/campaigns/${campaignId}/characters`);
    return data;
}

export async function createCharacter(
    campaignId: string,
    req: CharacterCreateRequest,
): Promise<CharacterDto> {
    const { data } = await http.post<CharacterDto>(`/api/campaigns/${campaignId}/characters`, req);
    return data;
}

export async function getCharacter(id: string): Promise<CharacterDto> {
    const { data } = await http.get<CharacterDto>(`/api/characters/${id}`);
    return data;
}

export async function updateCharacter(id: string, req: CharacterUpdateRequest): Promise<CharacterDto> {
    const { data } = await http.put<CharacterDto>(`/api/characters/${id}`, req);
    return data;
}
