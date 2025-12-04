// src/api/campaignApi.ts
import { http } from './http';

export type SystemType = 'Dnd5e' | 'Hp5e';

export interface CampaignDto {
    id: string;
    name: string;
    systemType: SystemType;
    createdByUserId: string;
    createdAt: string;
}

export interface CampaignCreateRequest {
    name: string;
    systemType: SystemType;
}

export interface CampaignUpdateRequest {
    name: string;
    systemType: SystemType;
}

export async function getMyCampaigns(): Promise<CampaignDto[]> {
    const { data } = await http.get<CampaignDto[]>('/api/campaigns');
    return data;
}

export async function getCampaign(id: string): Promise<CampaignDto> {
    const { data } = await http.get<CampaignDto>(`/api/campaigns/${id}`);
    return data;
}

export async function createCampaign(req: CampaignCreateRequest): Promise<CampaignDto> {
    const { data } = await http.post<CampaignDto>('/api/campaigns', req);
    return data;
}

export async function updateCampaign(id: string, req: CampaignUpdateRequest): Promise<CampaignDto> {
    const { data } = await http.put<CampaignDto>(`/api/campaigns/${id}`, req);
    return data;
}

export async function deleteCampaign(id: string): Promise<void> {
    await http.delete(`/api/campaigns/${id}`);
}
