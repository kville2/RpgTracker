// src/pages/Characters/CharacterListPage.tsx
import React, { useEffect, useState } from 'react';
import { useParams } from 'react-router-dom';
import {
    CharacterCreateRequest,
    CharacterDto,
    createCharacter,
    getCharactersByCampaign,
} from '../../api/characterApi';

export const CharacterListPage: React.FC = () => {
    const { id: campaignId } = useParams<{ id: string }>();
    const [characters, setCharacters] = useState<CharacterDto[]>([]);
    const [name, setName] = useState('');
    const [charClass, setCharClass] = useState('');
    const [error, setError] = useState<string | null>(null);

    const load = async () => {
        if (!campaignId) return;
        try {
            const data = await getCharactersByCampaign(campaignId);
            setCharacters(data);
        } catch (err: any) {
            setError(err?.response?.data ?? 'Failed to load characters');
        }
    };

    useEffect(() => {
        void load();
    }, [campaignId]);

    const handleCreate = async (e: React.FormEvent) => {
        e.preventDefault();
        if (!campaignId) return;
        setError(null);
        const req: CharacterCreateRequest = {
            name,
            class: charClass,
            level: 1,
            gold: 0,
        };
        try {
            await createCharacter(campaignId, req);
            setName('');
            setCharClass('');
            await load();
        } catch (err: any) {
            setError(err?.response?.data ?? 'Create failed');
        }
    };

    if (!campaignId) return <div>Invalid campaign id</div>;

    return (
        <div>
            <h1>Characters</h1>
            {error && <div style={{ color: 'red' }}>{String(error)}</div>}

            <ul>
                {characters.map((c) => (
                    <li key={c.id}>
                        {c.name} – {c.class} (Lvl {c.level})
                    </li>
                ))}
            </ul>

            <h2>Create Character</h2>
            <form onSubmit={handleCreate}>
                <div>
                    <label>Name</label>
                    <input value={name} onChange={(e) => setName(e.target.value)} required />
                </div>
                <div>
                    <label>Class</label>
                    <input value={charClass} onChange={(e) => setCharClass(e.target.value)} required />
                </div>
                <button type="submit">Create</button>
            </form>
        </div>
    );
};
