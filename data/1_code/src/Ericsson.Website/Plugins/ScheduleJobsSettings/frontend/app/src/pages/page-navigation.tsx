import Box from '@mui/material/Box';
import { PageRouter, RouterModel } from '../models/constants';
import { useLocation, useNavigate } from 'react-router-dom';

import { Grid, Tab, Tabs } from '@mui/material';
import { useEffect, useState } from 'react';

export default function PageNavigation() {
    const navigator = useNavigate();
    const location = useLocation();
    const [activeId, setActiveId] = useState(0);
    const renderMenuItem = (routeModel: RouterModel, index: number) => {
        const isActive = window.location.hash.includes(routeModel.router);
        if (isActive) {
            // setActiveId(index);
        }
        return <>
            <Tab onClick={() => {
                navigator(routeModel.router);
            }} value={index} sx={{ width: "300px", marginLeft: "10px" }} label={routeModel.name} />

        </>

    }
    useEffect(() => {

        PageRouter.forEach((route, index) => {
            if (window.location.hash.includes(route.router)) {
                setActiveId(index);
                return;
            }
        });

    }, [location])
    return (
        <Box sx={{ backgroundColor: "white", zIndex: 10000, maxHeight: "100px", width: '100%' }}>
            <Grid container sx={{ borderBottom: 1, borderColor: 'divider', display: "flex", alignContent: "center", alignSelf: "center" }}>
                <Tabs value={activeId} aria-label="basic tabs" sx={{ width: "100%" }}>
                    {PageRouter.map((route, index) => {
                        return renderMenuItem(route, index);
                    })}
                </Tabs>
            </Grid>

        </Box>

    )
}