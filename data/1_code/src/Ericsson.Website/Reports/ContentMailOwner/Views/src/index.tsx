import { createRoot } from "react-dom/client";
import { BrowserRouter } from "react-router-dom";
import { MailOwnerReportPage } from "./pages/mail-owner-reports/mail-owner-report-page";

export default function App() {
    return (
        <>
            <MailOwnerReportPage></MailOwnerReportPage>
        </>
    );
}

const container = document.getElementById("app");
const root = createRoot(container);
root.render(
    <BrowserRouter>
        <App />
    </BrowserRouter>
);
