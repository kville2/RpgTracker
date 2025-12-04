// src/pages/Campaigns/CampaignListPage.tsx
import React, { useEffect, useState } from 'react';
import type {
    CampaignCreateRequest,
    CampaignDto,
    SystemType,
} from '../../api/campaignApi';
import { createCampaign, getMyCampaigns } from '../../api/campaignApi';

function getErrorMessage(err: any): string {
    const resp = err?.response;
    if (resp?.data) {
        const data = resp.data;

        // If backend returned plain string
        if (typeof data === 'string') return data;

        // ASP.NET Core ProblemDetails / ValidationProblemDetails
        if (data.title) {
            // If there are validation errors, include first one
            if (data.errors && typeof data.errors === 'object') {
                const firstKey = Object.keys(data.errors)[0];
                const firstError = data.errors[firstKey]?.[0];
                if (firstError) return `${data.title}: ${firstError}`;
            }
            return data.title;
        }

        // Fallback: stringify the object
        try {
            return JSON.stringify(data);
        } catch {
            return 'Request failed (invalid response payload)';
        }
    }

    if (err?.message) return err.message;
    return 'Request failed';
}

export const CampaignListPage: React.FC = () => {
    const [campaigns, setCampaigns] = useState<CampaignDto[]>([]);
    const [name, setName] = useState('');
    const [systemType, setSystemType] = useState<SystemType>('Hp5e');
    const [error, setError] = useState<string | null>(null);

    const load = async () => {
        try {
            const data = await getMyCampaigns();
            setCampaigns(data);
            setError(null);
        } catch (err: any) {
            console.error('Error loading campaigns:', err?.response?.data ?? err);
            setError(getErrorMessage(err));
        }
    };

    useEffect(() => {
        void load();
    }, []);

    const handleCreate = async (e: React.FormEvent) => {
        e.preventDefault();
        setError(null);
        const req: CampaignCreateRequest = { name, systemType };

        try {
            await createCampaign(req);
            setName('');
            await load();
        } catch (err: any) {
            console.error('Error creating campaign:', err?.response?.data ?? err);
            setError(getErrorMessage(err));
        }
    };

    return (
        <div>
            <h1>My Campaigns</h1>

            {error && (
                <div style={{ color: 'red', whiteSpace: 'pre-wrap' }}>
                    {error}
                </div>
            )}

            <ul>
                {campaigns.map((c) => (
                    <li key={c.id}>
                        {c.name} ({c.systemType})
                    </li>
                ))}
            </ul>

            <h2>Create Campaign</h2>
            <form onSubmit={handleCreate}>
                <div>
                    <label>Name</label>
                    <input value={name} onChange={(e) => setName(e.target.value)} required />
                </div>
                <div>
                    <label>System</label>
                    <select
                        value={systemType}
                        onChange={(e) => setSystemType(e.target.value as SystemType)}
                    >
                        <option value="Hp5e">HP 5e</option>
                        <option value="Dnd5e">D&D 5e</option>
                    </select>
                </div>
                <button type="submit">Create</button>
            </form>
        </div>
    );
};
