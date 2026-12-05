export type Mood = {
    id: number
    name: string
    description: string
}

type MoodPickerProps = {
    moods: Mood[]
    selectedId: number | null
    onSelect: (id: number | null) => void
}

export default function MoodPicker({moods, selectedId, onSelect}: MoodPickerProps) {
    return (
        <section
            className="mx-auto flex w-[90%] max-w-6xl flex-col items-center gap-4 rounded-3xl bg-white/30 px-6 pt-5 pb-2 shadow-md backdrop-blur-md">
            <h2 className="font-medium text-dark">How are you feeling today?</h2>

            <div className="flex flex-wrap justify-center gap-3">
                {moods.map((mood) => {
                    const isSelected = mood.id === selectedId

                    return (
                        <div key={mood.id} className="group relative">
                            <button
                                type="button"
                                aria-pressed={isSelected}
                                onClick={() => onSelect(isSelected ? null : mood.id)}
                                className={`cursor-pointer rounded-full px-5 py-2 font-medium shadow-md transition-colors ${
                                    isSelected
                                        ? 'bg-dark text-light'
                                        : 'bg-light text-dark hover:bg-dark hover:text-light'
                                }`}
                            >
                                {mood.name}
                            </button>

                            <span
                                role="tooltip"
                                className="pointer-events-none absolute top-full left-1/2 z-10 mt-2 w-56 
                                -translate-x-1/2 rounded-xl bg-light p-3 text-sm text-dark opacity-0 
                                shadow-lg transition-opacity group-has-[:focus-visible]:opacity-100 group-hover:opacity-100"
                            >
                                {mood.description}
                            </span>
                        </div>
                    )
                })}
            </div>
        </section>
    )
}