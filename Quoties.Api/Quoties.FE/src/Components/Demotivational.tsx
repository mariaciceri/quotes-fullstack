import {useState} from "react";
import Button from "./Button.tsx";
import ConfirmDeleteModal from "./ConfirmDeleteModal.tsx";
import {useAddQuote, useDeleteQuote, useMoods, useQuote, useQuoteIds} from "../Hooks/useQuotes.ts";
import {useRandomQuote} from "../Hooks/useRandomQuote.ts";
import MoodPicker from "./MoodPicker.tsx";
import AddQuoteModal from "./AddQuoteModal.tsx";


export default function Demotivational() {
    const [selectedMoodId, setSelectedMoodId] = useState<number | null>(null)
    const [isAddOpen, setIsAddOpen] = useState(false)
    const [deleteId, setDeleteId] = useState<number | null>(null);
    const {data: ids} = useQuoteIds(selectedMoodId)
    const {data: moods} = useMoods()
    const {quoteId, next} = useRandomQuote(ids)
    const {data: quote} = useQuote(quoteId)
    const addQuote = useAddQuote()
    const removeQuote = useDeleteQuote()

    return (
        <div className="background-div flex flex-1 flex-col w-full">
            <MoodPicker moods={moods ?? []} selectedId={selectedMoodId} onSelect={setSelectedMoodId}/>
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
