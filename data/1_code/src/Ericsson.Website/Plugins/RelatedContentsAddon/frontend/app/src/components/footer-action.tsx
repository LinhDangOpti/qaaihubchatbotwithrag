
export const FooterActionComponent = ({ children }: { children: any }) => {
    return <>
        <button style={{ opacity: 0 }} className='remove-reference common-button'>Remove</button>
        <button className='common-button' style={{ opacity: 0 }} onClick={() => window.location.reload()}>Reload</button>
        <button className='common-button' style={{ opacity: 1 }} onClick={() => window.open('/addons/related-contents/history', '_blank')}>History</button>
        <button className='common-button' style={{ opacity: 1 }} onClick={() => window.open('/addons/related-contents/schedule-job-queue-list', '_blank')}>Job Queue</button>
        {children}
    </>
}