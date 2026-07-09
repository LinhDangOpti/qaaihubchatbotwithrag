import { HashRouter, Route, Routes } from "react-router-dom";
import { PageRouter } from './models/constants';
import "./App.css"
function App() {
    return (
        <HashRouter>
            {PageRouter.length && <>
                <Routes>
                    <Route Component={PageRouter[0].Component} path={""}></Route>
                    {PageRouter.map((route, index) => {
                        return <Route Component={route.Component} path={route.router}></Route>
                    })}
                </Routes></>}

        </HashRouter >

    );
}

export default App;
