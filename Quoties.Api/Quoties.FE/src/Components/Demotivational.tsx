import '../App.css'
import {useState} from "react";
import {useQuery} from '@tanstack/react-query'
import Button from "./Button.tsx";
import MoodPicker, {type Mood} from './MoodPicker'
import AddQuoteModal from "./AddQuoteModal.tsx";

const moods: Mood[] = [
    {id: 1, name: 'Mondayish', description: 'It might not be, but you feel the hell out of it.'},
    {id: 2, name: 'Low Battery', description: "Running at 1%, about to die, can't perform tasks."},
    {id: 3, name: 'Overthinking', description: 'Your brain has 47 tabs open, and one of them is playing music.'},
    {id: 4, name: 'Mildly Doomed', description: 'Nothing is wrong or happening, or is it?'},
    {id: 5, name: 'Need Snacks', description: 'This is not a mood problem. This is a lunch problem.'},
]


type Quote = {
    id: number;
    content: string;
    author: string;
}

export default function Demotivational() {
    const [usedIds, setUsedIds] = useState<number[]>([]);
    const [quoteId, setQuoteId] = useState<number | null>(null);
    const [selectedMoodId, setSelectedMoodId] = useState<number | null>(null)
    const [isAddOpen, setIsAddOpen] = useState(false)
    
    const {data: ids} = useQuery({
        queryKey: ['quote-ids'],
        queryFn: async () => {
            const res = await fetch('/api/quotes/ids')
            if (!res.ok) throw new Error('Failed to load ids')
            return (await res.json()) as number[];
        },
    })

    const {data: quote} = useQuery({
        queryKey: ['quote', quoteId],
        queryFn: async () => {
            const res = await fetch(`/api/quotes/${quoteId}`)
            if (!res.ok) throw new Error('Failed to load ids')
            return (await res.json()) as Quote;
        },
        enabled: quoteId !== null,
    })

    function getRandomQuoteId(): void {
        if (!ids || ids.length === 0) return;

        const remaining = ids.filter(id => !usedIds.includes(id));
        const pool = remaining.length > 0 ? remaining : ids;
        const next = pool[Math.floor(Math.random() * pool.length)];

        setUsedIds(remaining.length > 0 ? [...usedIds, next] : [next]);
        setQuoteId(next);
    }

    return (
        <div className="background-div flex flex-1 flex-col w-full">
            <MoodPicker moods={moods} selectedId={selectedMoodId} onSelect={setSelectedMoodId} />
            <div className="text-center p-5 flex flex-1 flex-col items-center">
                <p className="max-w-[1100px] backdrop-blur-sm rounded-lg text-2xl sm:text-5xl mx-4 my-auto wrap-break-word text-dark">
                    {quote ? 
                        <div>
                            {quote.content} 
                            <Button 
                                text="×"
                                onClick={() => console.log("CLICK")}
                            />
                        </div> :
                        "Click on the button to get something uninspirational!"}
                </p>
                <div className="flex w-full flex-col items-center gap-3 sm:grid sm:grid-cols-3 max-w-[1100px]">
                    <div className="sm:col-start-2 sm:justify-self-center">
                        <Button
                            text="New Quote"
                            onClick={() => getRandomQuoteId()}
                        />
                    </div>
                    <div className="sm:col-start-3 sm:justify-self-end">
                        <Button
                            text="Add Quote"
                            onClick={() => setIsAddOpen(true)}
                        />
                    </div>
                </div>
            </div>

            {isAddOpen && (
                <AddQuoteModal
                    moods={moods}
                    onClose={() => setIsAddOpen(false)}
                    onSubmit={(newQuote) => {
                        console.log(newQuote) // later: send it to the API
                        setIsAddOpen(false)
                    }}
                />
            )}
        </div>
    )
}
