// src/pages/Campaigns/CampaignDetailPage.tsx
import React, { useEffect, useState } from 'react';
import { Link, useParams } from 'react-router-dom';
import { CampaignDto, getCampaign } from '../../api/campaignApi';

export const CampaignDetailPage: React.FC = () => {
    const { id } = useParams<{ id: string }>();
    const [campaign, setCampaign] = useState<CampaignDto | null>(null);
    const [error, setError] = useState<string | null>(null);

    useEffect(() => {
        if (!id) return;
        (async () => {
            try {
                const data = await getCampaign(id);
                setCampaign(data);
            } catch (err: any) {
                setError(err?.response?.data ?? 'Failed to load campaign');
            }
        })();
    }, [id]);

    if (!id) return <div>Invalid campaign id</div>;
    if (error) return <div style={{ color: 'red' }}>{error}</div>;
    if (!campaign) return <div>Loading...</div>;

    return (
        <div>
            <h1>{campaign.name}</h1>
            <p>System: {campaign.systemType}</p>

            <nav>
                <ul>
                    <li>
                        <Link to={`/campaigns/${id}/characters`}>Characters</Link>
                    </li>
                    <li>
                        <Link to={`/campaigns/${id}/downtime`}>Downtime</Link>
                    </li>
                </ul>
            </nav>
        </div>
    );
};
