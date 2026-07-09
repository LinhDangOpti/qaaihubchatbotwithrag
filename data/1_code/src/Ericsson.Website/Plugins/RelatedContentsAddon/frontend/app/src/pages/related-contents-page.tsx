/* eslint-disable no-empty */
/* eslint-disable react-hooks/exhaustive-deps */
/* eslint-disable @typescript-eslint/no-empty-function */
import {
    useEffect,
    useState,
} from 'react';

import {
    Box,
    Tab,
    Tabs,
} from '@mui/material';

import { useAppContext } from '../context/AppContext';
import { ReplacementLinkType } from '../models/common';
import ReplaceExternalLinksComponent from './replace-external-links-page';
import ReplaceInternalLinksComponent from './replace-internal-links-page';

const RelatedContentsPage = () => {
    const { setIsLoading } = useAppContext();
    const [replacementType, setReplacementType] = useState(ReplacementLinkType.internal);
    const [isExternalLinkMode, setIsExternalLinkMode] = useState(false);
    useEffect(() => {
        if (replacementType == ReplacementLinkType.external) {
            setIsExternalLinkMode(true)

        } else {
            setIsExternalLinkMode(false)
        }
    }, [replacementType])

    return (
        <>
            <div className='page' style={{ position: 'relative' }}>
                <Box sx={{ width: '100%', marginBottom: '20px' }}>
                    <Tabs
                        value={replacementType}
                        onChange={(_, newValue) => { setReplacementType(newValue) }}
                        textColor="primary"
                        indicatorColor="primary"
                        aria-label="primary tabs"
                    >
                        <Tab value={ReplacementLinkType.internal} label="Internal Links" />
                        <Tab value={ReplacementLinkType.external} label="External Links" />
                    </Tabs>
                </Box>

                <div className='page-content'>
                    {isExternalLinkMode ? <ReplaceExternalLinksComponent /> : <ReplaceInternalLinksComponent />}
                </div>
            </div >
        </>
    )
}

export default RelatedContentsPage;
