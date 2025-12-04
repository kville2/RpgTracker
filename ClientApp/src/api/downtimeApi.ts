// src/api/downtimeApi.ts
import { http } from './http';

export interface DowntimePeriodDto {
    id: string;
    campaignId: string;
    name: string;
    startDate: string;
    endDate: string;
    baseHoursPerCharacter: number;
}

export interface DowntimePeriodCreateRequest {
    name: string;
    startDate: string;
    endDate: string;
    baseHoursPerCharacter: number;
}

export interface DowntimeActivityTypeDto {
    id: string;
    campaignId: string;
    name: string;
    category: string;
    rulesJson?: string | null;
}

export interface DowntimeActivityTypeCreateRequest {
    name: string;
    category: string;
    rulesJson?: string | null;
}

export type DowntimeStatus = 'Planned' | 'Completed' | 'Cancelled';

export interface DowntimeActivityDto {
    id: string;
    characterId: string;
    downtimePeriodId: string;
    downtimeActivityTypeId: string;
    durationHours: number;
    status: DowntimeStatus;
    rollResult?: number | null;
    outcomeSummary?: string | null;
    createdAt: string;
}

export interface DowntimeActivityCreateRequest {
    downtimePeriodId: string;
    downtimeActivityTypeId: string;
    durationHours: number;
}

export interface DowntimeActivityCompleteRequest {
    rollResult?: number | null;
    outcomeSummary?: string | null;
}

// Periods
export async function getDowntimePeriods(campaignId: string): Promise<DowntimePeriodDto[]> {
    const { data } = await http.get<DowntimePeriodDto[]>(`/api/campaigns/${campaignId}/downtime-periods`);
    return data;
}

export async function createDowntimePeriod(
    campaignId: string,
    req: DowntimePeriodCreateRequest,
): Promise<DowntimePeriodDto> {
    const { data } = await http.post<DowntimePeriodDto>(
        `/api/campaigns/${campaignId}/downtime-periods`,
        req,
    );
    return data;
}

// Activity types
export async function getDowntimeActivityTypes(campaignId: string): Promise<DowntimeActivityTypeDto[]> {
    const { data } = await http.get<DowntimeActivityTypeDto[]>(
        `/api/campaigns/${campaignId}/downtime-activity-types`,
    );
    return data;
}

export async function createDowntimeActivityType(
    campaignId: string,
    req: DowntimeActivityTypeCreateRequest,
): Promise<DowntimeActivityTypeDto> {
    const { data } = await http.post<DowntimeActivityTypeDto>(
        `/api/campaigns/${campaignId}/downtime-activity-types`,
        req,
    );
    return data;
}

// Activities
export async function getDowntimeActivities(
    characterId: string,
    periodId?: string,
): Promise<DowntimeActivityDto[]> {
    const { data } = await http.get<DowntimeActivityDto[]>(
        `/api/characters/${characterId}/downtime-activities`,
        { params: periodId ? { periodId } : undefined },
    );
    return data;
}

export async function createDowntimeActivity(
    characterId: string,
    req: DowntimeActivityCreateRequest,
): Promise<DowntimeActivityDto> {
    const { data } = await http.post<DowntimeActivityDto>(
        `/api/characters/${characterId}/downtime-activities`,
        req,
    );
    return data;
}

export async function completeDowntimeActivity(
    characterId: string,
    activityId: string,
    req: DowntimeActivityCompleteRequest,
): Promise<DowntimeActivityDto> {
    const { data } = await http.post<DowntimeActivityDto>(
        `/api/characters/${characterId}/downtime-activities/${activityId}/complete`,
        req,
    );
    return data;
}
