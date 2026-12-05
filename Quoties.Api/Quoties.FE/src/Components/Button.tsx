type ButtonProps = {
    text: string
    onClick: () => void
}

export default function Button({text, onClick}: ButtonProps) {
    return (
        <button
            type="button"
            onClick={onClick}
            className="cursor-pointer rounded-full bg-dark px-6 py-2 
            font-medium text-light shadow-md transition-colors 
            hover:bg-light hover:text-dark"
        >
            {text}
        </button>
    )
}