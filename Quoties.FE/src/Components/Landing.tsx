export default function Landing() {
    return (
        <div className="landing-bg flex w-full flex-1 flex-col items-center justify-center px-6 py-10 text-center text-slate-800">
            <h1 className="mb-6 text-4xl font-medium tracking-wide sm:text-6xl">
                Welcome to Quoties
            </h1>

            <p className="mb-4 max-w-2xl text-lg sm:text-xl">
                Quoties is a small place for quotes that make your day a little
                worse, in a funny way. Pick a mood, get a quote, and add your own.
            </p>

            <p className="mb-8 max-w-2xl rounded-2xl bg-white/40 p-4 text-sm shadow-md backdrop-blur-md sm:text-base">
                Everything here is a joke. These are not real advice, and they are
                not meant to help with real problems. If you are having a hard
                time, please talk to someone you trust or to a professional.
            </p>

            <p className="text-lg font-medium">
                Click on the menu above to check it out ↑
            </p>
        </div>
    )
}