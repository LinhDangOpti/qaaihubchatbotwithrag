import { createRoot } from 'react-dom/client'
import { ToastContainer } from 'react-toastify'
import CacheControlPage from './pages/cache-control-page'
import 'react-toastify/dist/ReactToastify.css';

const App = () => {
    return (
        <>
            <CacheControlPage />
        </>
    )
}

const root = createRoot(document.getElementById('app'))
root.render(<App />)

const toastRoot = createRoot(document.getElementById('toastRoot'))
toastRoot.render(<ToastContainer />)