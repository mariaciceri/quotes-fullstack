import {useEffect} from 'react'
import Button from './Button'

type ConfirmDeleteModalProps = {
    quoteText: string
    onConfirm: () => void
    onCancel: () => void
    isPending: boolean
}

export default function ConfirmDeleteModal({quoteText, onConfirm, onCancel, isPending}: ConfirmDeleteModalProps) {
    useEffect(() => {
        const onKeyDown = (e: KeyboardEvent) => {
            if (e.key === 'Escape') onCancel()
        }
        window.addEventListener('keydown', onKeyDown)
        return () => window.removeEventListener('keydown', onKeyDown)
    }, [onCancel])

    return (
        <div
            className="fixed inset-0 z-60 flex items-center justify-center bg-black/30 p-4 backdrop-blur-sm"
            onClick={onCancel}
        >
            <div
                role="dialog"
                aria-modal="true"
                aria-labelledby="delete-quote-title"
                className="w-full max-w-md rounded-3xl bg-light p-6 text-center text-dark shadow-xl"
                onClick={(e) => e.stopPropagation()}
            >
                <h2 id="delete-quote-title" className="mb-4 text-xl font-medium tracking-wide">
                    Delete this quote?
                </h2>

                <p className="mb-6 rounded-xl bg-white/40 p-3 text-sm italic wrap-break-word">
                    “{quoteText}”
                </p>

                <p className="mb-6 text-sm text-dark/70">This cannot be undone.</p>

                <div className="flex justify-center gap-4">
                    <Button text={isPending ? 'Deleting...' : 'Delete'} onClick={onCancel} />
                    <Button text="Delete" onClick={onConfirm} disabled={isPending}/>
                </div>
            </div>
        </div>
    )
}