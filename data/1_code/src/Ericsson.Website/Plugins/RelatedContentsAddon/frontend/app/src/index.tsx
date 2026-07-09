import 'react-toastify/dist/ReactToastify.css';
import './styles.css';

import { createRoot } from 'react-dom/client';
import { ToastContainer } from 'react-toastify';

import { AppProvider } from './context/AppContext';
import RelatedContentsPage from './pages/related-contents-page';

const App = () => {


    return (
        <>
            <AppProvider>
                <RelatedContentsPage />
                <ToastContainer />
            </AppProvider >

        </>
    )
}
const renderApp = () => {
    const rootElement = document.getElementById('app');
    const root = createRoot(rootElement)
    root.render(<App />)
}
renderApp()
