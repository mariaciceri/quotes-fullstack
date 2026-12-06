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
                <div
                    className="max-w-[1100px] backdrop-blur-sm rounded-lg text-2xl sm:text-5xl mx-4 my-auto wrap-break-word text-dark">
                    {ids?.length === 0 ?
                        <p>No quotes for this mood, try another one or add one yourself.</p>
                        :
                        <>
                            {quote ?
                                <div>
                                    {quote.content}
                                    <button
                                        type="button" 
                                        aria-label="Delete quote"
                                        onClick={() => setDeleteId(quote.id)}
                                    >
                                        ×
                                    </button>
                                </div> :
                                "Click on the button to get something uninspirational!"
                            }
                        </>
                    }
                </div>
                <div className="flex w-full flex-col items-center gap-3 sm:grid sm:grid-cols-3 max-w-[1100px]">
                    <div className="sm:col-start-2 sm:justify-self-center">
                        <Button
                            text="New Quote"
                            onClick={() => next()}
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
                    moods={moods ?? []}
                    onClose={() => {
                        setIsAddOpen(false)
                        addQuote.reset()
                    }}
                    onSubmit={(newQuote) =>
                        addQuote.mutate(newQuote, {
                            onSuccess: () => setIsAddOpen(false),
                        })
                    }
                    isPending={addQuote.isPending}
                />
            )}

            {deleteId !== null && (
                <ConfirmDeleteModal
                    quoteText={quote?.content ?? ""}
                    onConfirm={() =>
                        removeQuote.mutate(deleteId, {
                            onSuccess: (_, id) => {
                                setDeleteId(null);
                                next(id)
                            },
                        })
                    }
                    onCancel={() => {
                        setDeleteId(null)
                        removeQuote.reset()
                    }}
                    isPending={removeQuote.isPending}
                />
            )}

            {addQuote.isError && <p className="text-center">Could not add quote</p>}
            {removeQuote.isError && <p className="text-center">Could not delete quote</p>}
        </div>
    )
}
