import {useMutation, useQuery, useQueryClient} from '@tanstack/react-query'
import {deleteQuote, getMoods, getQuote, getQuoteIds, postNewQuote} from '../api/quotesApi'

const keys = {
    ids: ['quoteIds'] as const,
    quote: (id: number | null) => ['quote', id] as const,
    moods: ['moods'] as const
}

export function useQuoteIds(moodId: number | null) {
    return useQuery({
        queryKey: [...keys.ids, moodId],
        queryFn: () => getQuoteIds(moodId),
    })
}

export function useQuote(id: number | null) {
    return useQuery({
        queryKey: keys.quote(id),
        queryFn: () => getQuote(id as number),
        enabled: id !== null,
    })
}

export function useMoods() {
    return useQuery({
        queryKey: keys.moods,
        queryFn: () => getMoods(),
    })
}

export function useAddQuote() {
    const queryClient = useQueryClient()
    return useMutation({
        mutationFn: postNewQuote,
        onSuccess: () => queryClient.invalidateQueries({queryKey: keys.ids})
    })
}

export function useDeleteQuote() {
    const queryClient = useQueryClient()
    return useMutation({
        mutationFn: deleteQuote,
        onSuccess: () => queryClient.invalidateQueries({queryKey: keys.ids})
    })
}