// src/pages/Downtime/DowntimePage.tsx
import React, { useEffect, useState } from 'react';
import { useParams } from 'react-router-dom';
import {
    DowntimeActivityCreateRequest,
    DowntimeActivityDto,
    DowntimePeriodCreateRequest,
    DowntimePeriodDto,
    DowntimeActivityTypeCreateRequest,
    DowntimeActivityTypeDto,
    createDowntimeActivity,
    createDowntimeActivityType,
    createDowntimePeriod,
    getDowntimeActivityTypes,
    getDowntimePeriods,
} from '../../api/downtimeApi';

// For now, just use a characterId manually or later wire from selected character.
const TEMP_CHARACTER_ID = '';

export const DowntimePage: React.FC = () => {
    const { id: campaignId } = useParams<{ id: string }>();
    const [periods, setPeriods] = useState<DowntimePeriodDto[]>([]);
    const [types, setTypes] = useState<DowntimeActivityTypeDto[]>([]);
    const [activities, setActivities] = useState<DowntimeActivityDto[]>([]);
    const [error, setError] = useState<string | null>(null);

    const load = async () => {
        if (!campaignId) return;
        try {
            const [p, t] = await Promise.all([
                getDowntimePeriods(campaignId),
                getDowntimeActivityTypes(campaignId),
            ]);
            setPeriods(p);
            setTypes(t);
            // Activities will need a specific character – wire this once you have character selection
        } catch (err: any) {
            setError(err?.response?.data ?? 'Failed to load downtime data');
        }
    };

    useEffect(() => {
        void load();
    }, [campaignId]);

    if (!campaignId) return <div>Invalid campaign id</div>;

    return (
        <div>
            <h1>Downtime (Campaign)</h1>
            {error && <div style={{ color: 'red' }}>{String(error)}</div>}

            <section>
                <h2>Periods</h2>
                <ul>
                    {periods.map((p) => (
                        <li key={p.id}>
                            {p.name} ({p.startDate} – {p.endDate}) [{p.baseHoursPerCharacter}h]
                        </li>
                    ))}
                </ul>
            </section>

            <section>
                <h2>Activity Types</h2>
                <ul>
                    {types.map((t) => (
                        <li key={t.id}>
                            {t.name} – {t.category}
                        </li>
                    ))}
                </ul>
            </section>

            {/* Activities section is placeholder until you decide how to select character */}
            <section>
                <h2>Activities (TODO: choose character)</h2>
                <ul>
                    {activities.map((a) => (
                        <li key={a.id}>
                            {a.status} – {a.durationHours}h – {a.outcomeSummary}
                        </li>
                    ))}
                </ul>
            </section>
        </div>
    );
};
