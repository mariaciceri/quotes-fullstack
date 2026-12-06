import {useState} from 'react'

export function useRandomQuote(ids: number[] | undefined) {
    const [usedIds, setUsedIds] = useState<number[]>([])
    const [quoteId, setQuoteId] = useState<number | null>(null)

    // a quote that must not be picked (for example, the one just deleted)
    function next(excludeId?: number) {
        const available = (ids ?? []).filter((id) => id !== excludeId)
        if (available.length === 0) {
            setQuoteId(null)
            return
        }

        const remaining = available.filter((id) => !usedIds.includes(id))
        const pool = remaining.length > 0 ? remaining : available
        const picked = pool[Math.floor(Math.random() * pool.length)]

        setUsedIds(remaining.length > 0 ? [...usedIds, picked] : [picked])
        setQuoteId(picked)
    }

    return {quoteId, next}
}