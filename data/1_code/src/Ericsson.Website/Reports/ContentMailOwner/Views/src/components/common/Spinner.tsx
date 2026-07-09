export default function LoadingIcon() {
    return (
        <div
            className="loading-background"
            style={{
                position: "absolute",
                background: "rgba(255,255,255,0.8)",
                top: "0",
                left: "0",
                bottom: 0,
                right: 0,
                zIndex: "10000",
                display: "flex",
                justifyContent: "center",
                alignItems: "center",
            }}
        >
            <div className="spinner-border mb-2" role="status">
                <span className="visually-hidden">Loading...</span>
            </div>
        </div>
    );
}
