type ButtonProps = {
    text: string
    onClick: () => void
    disabled?: boolean
}

export default function Button({text, onClick, disabled = false}: ButtonProps) {
    return (
        <button
            type="button"
            onClick={onClick}
            disabled={disabled}
            className="cursor-pointer rounded-full bg-dark px-6 py-2 
            font-medium text-light shadow-md transition-colors 
            hover:bg-light hover:text-dark"
        >
            {text}
        </button>
    )
}