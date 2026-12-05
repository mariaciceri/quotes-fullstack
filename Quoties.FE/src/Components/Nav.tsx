import {Link, Outlet} from '@tanstack/react-router'

const linkStyle = 'border-b-1 border-transparent font-medium tracking-wide transition-colors data-[status=active]:border-nav'

export default function Nav() {
    return (
        <div className="flex min-h-screen flex-col items-center text-center text-nav">
            <nav className="fixed top-0 left-0 z-50 flex w-full justify-center gap-8 bg-white/30 py-3 backdrop-blur-md">
                <Link to="/" activeOptions={{exact: true}} className={linkStyle}>
                    Home
                </Link>
                <Link to="/demotivational" className={linkStyle}>
                    Demotivational
                </Link>
            </nav>
            <main className="flex w-full flex-1 flex-col">
                <Outlet/>
            </main>
        </div>
    )
}