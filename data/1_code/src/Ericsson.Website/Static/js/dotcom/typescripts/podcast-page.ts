
// Define the podcast page module
const PodCastPage = (() => {
    // Function to initialize toggling for contributors
    const initToggleContributors = () => {
        document.querySelectorAll<HTMLElement>(".accordion-contributors-list .contributors-list-title").forEach(item => {
            item.addEventListener("click", function () {
                if (!item.classList.contains("open")) {
                    item.classList.add("open");

                    document.querySelectorAll<HTMLElement>(".accordion-contributors-list .contributors-list-item").forEach(child => {
                        child.style.display = "block";
                    });
                } else {
                    item.classList.remove("open");
                    document.querySelectorAll<HTMLElement>(".accordion-contributors-list .contributors-list-item").forEach(child => {
                        child.style.display = "none";
                    });
                }
            });
        });
    };

    // Handle window resize event
    window.addEventListener('resize', () => {
        clearTimeout((window as any).resizedFinished);
        (window as any).resizedFinished = setTimeout(() => {            
            initToggleContributors();
        }, 250);
    });

    // Initial function calls
    initToggleContributors();
})();

export default PodCastPage;
