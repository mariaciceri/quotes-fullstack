import {
    createRootRoute,
    createRoute,
    createRouter
} from '@tanstack/react-router'
import Landing from './Components/Landing'
import Demotivational from './Components/Demotivational'
import Nav from './Components/Nav.tsx'

const rootRoute = createRootRoute({component: Nav})

const homeRoute = createRoute(
    {getParentRoute: () => rootRoute, path: '/', component: Landing}
)
const demoRoute = createRoute(
    {getParentRoute: () => rootRoute, path: '/demotivational', component: Demotivational}
)

const routeTree = rootRoute.addChildren([homeRoute, demoRoute])

export const router = createRouter({routeTree})

// This helps TypeScript know your routes
declare module '@tanstack/react-router' {
    interface Register {
        router: typeof router
    }
}