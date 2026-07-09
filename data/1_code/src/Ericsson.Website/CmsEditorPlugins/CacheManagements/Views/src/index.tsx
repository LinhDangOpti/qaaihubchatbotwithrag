import { createRoot } from 'react-dom/client'
import { ToastContainer } from 'react-toastify'
import PurgeMediaBankForm from './PurgeMediaBankForm'
import 'react-toastify/dist/ReactToastify.css';

const App = () => {
    return (
        <>
            <PurgeMediaBankForm />
        </>
    )
}

const root = createRoot(document.getElementById('app'))
root.render(<App />)

const toastRoot = createRoot(document.getElementById('toastRoot'))
toastRoot.render(<ToastContainer />)