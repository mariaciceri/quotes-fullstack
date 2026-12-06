import type {Mood} from '../Components/MoodPicker'
import type {NewQuote} from '../Components/AddQuoteModal'

export type Quote = {
    id: number
    content: string
    author: string
    moodId: number | null
}

async function fetchJson<T>(url: string, options?: RequestInit): Promise<T> {
    const res = await fetch(url, options)
    if (!res.ok) throw new Error(`Request failed: ${res.status}`)
    return res.status === 204 ? (undefined as T) : res.json()
}

export const getQuoteIds = (moodId: number | null) => {
    return fetchJson<number[]>(moodId === null ?
        '/api/quotes/ids' : `/api/quotes/ids?moodId=${moodId}`
    );
}

export const getQuote = (id: number) => {
    return fetchJson<Quote>(`/api/quotes/${id}`);
}

export const getMoods = () => {
    return fetchJson<Mood[]>('/api/Moods');
}

export const postNewQuote = (quote: NewQuote) => {
    return fetchJson<Quote>(
        '/api/Quotes', {
            method: "POST",
            headers: {'Content-Type': 'application/json'},
            body: JSON.stringify(quote),
        });
}

export const deleteQuote = (id: number) => {
    return fetchJson<void>(
        `/api/Quotes/${id}`, {
            method: 'DELETE'
        })
}
