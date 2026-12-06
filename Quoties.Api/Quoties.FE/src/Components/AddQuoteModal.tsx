import {useEffect, useState} from 'react'
import Button from './Button'
import type {Mood} from './MoodPicker'

export type NewQuote = {
    content: string
    author: string
    moodId: number | null
}

type AddQuoteModalProps = {
    moods: Mood[]
    onClose: () => void
    onSubmit: (quote: NewQuote) => void
    isPending: boolean
}

const fieldStyle =
    'w-full rounded-xl bg-transparent px-3 py-2 text-dark placeholder:text-dark/40 outline-none transition-colors hover:bg-white/40'

const labelStyle = 'm-1 block px-3 text-xs font-medium uppercase tracking-widest text-dark/70'

export default function AddQuoteModal({moods, onClose, onSubmit, isPending}: AddQuoteModalProps) {
    const [content, setContent] = useState('')
    const [author, setAuthor] = useState('')
    const [moodId, setMoodId] = useState<number | null>(null)
    const [error, setError] = useState('')

    // Close with the Escape key
    useEffect(() => {
        const onKeyDown = (e: KeyboardEvent) => {
            if (e.key === 'Escape') onClose()
        }
        window.addEventListener('keydown', onKeyDown)
        return () => window.removeEventListener('keydown', onKeyDown)
    }, [onClose])

    const handleSubmit = () => {
        if (content.trim() === '' || author.trim() === '') {
            setError('Please write a quote and a name.')
            return
        }
        onSubmit({content: content.trim(), author: author.trim(), moodId})
    }

    return (
        <div
            className="fixed inset-0 z-60 flex items-center justify-center bg-black/30 p-4 backdrop-blur-sm"
            onClick={onClose}
        >
            <div
                role="dialog"
                aria-modal="true"
                aria-labelledby="add-quote-title"
                className="relative w-full max-w-md rounded-3xl bg-white p-6 text-dark shadow-xl"
                onClick={(e) => e.stopPropagation()}
            >
                <button
                    type="button"
                    aria-label="Close"
                    onClick={onClose}
                    className="absolute top-4 right-5 cursor-pointer text-2xl leading-none text-dark/60 transition-colors hover:text-dark"
                >
                    ×
                </button>

                <h2 id="add-quote-title" className="mb-4 text-center text-xl font-medium tracking-wide">
                    New quote
                </h2>

                <div className="divide-y divide-dark/20">
                    <div className="py-3">
                        <label htmlFor="quote-content" className={labelStyle}>Quote</label>
                        <textarea
                            id="quote-content"
                            rows={4}
                            maxLength={200}
                            value={content}
                            onChange={(e) => setContent(e.target.value)}
                            placeholder="Write something uninspirational..."
                            className={`${fieldStyle} resize-none`}
                        />
                        <p className="px-3 text-right text-xs text-dark/60">{content.length}/200</p>
                    </div>

                    <div className="py-3">
                        <label htmlFor="quote-author" className={labelStyle}>Name</label>
                        <input
                            id="quote-author"
                            type="text"
                            maxLength={50}
                            value={author}
                            onChange={(e) => setAuthor(e.target.value)}
                            placeholder="Who said it?"
                            className={fieldStyle}
                        />
                        <p className="px-3 text-right text-xs text-dark/60">{author.length}/50</p>
                    </div>

                    <div className="py-3">
                        <label htmlFor="quote-mood" className={labelStyle}>Mood</label>
                        <select
                            id="quote-mood"
                            value={moodId ?? ''}
                            onChange={(e) => setMoodId(e.target.value === '' ? null : Number(e.target.value))}
                            className={`${fieldStyle} cursor-pointer`}
                        >
                            <option value="">No mood</option>
                            {moods.map((mood) => (
                                <option key={mood.id} value={mood.id}>
                                    {mood.name}
                                </option>
                            ))}
                        </select>
                    </div>
                </div>

                {error && <p className="mt-2 text-center text-sm text-dark">{error}</p>}

                <div className="mt-4 flex justify-center">
                    <Button text={isPending ? 'Sending...' : 'Demotivate Someone'} 
                            onClick={handleSubmit} disabled={isPending}/>
                </div>
            </div>
        </div>
    )
}