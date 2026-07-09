import { BREAKPOINT } from "../../non-requiredJs/src/main";

const pillGlitchActiveMode = () => {
    document.addEventListener('click', (event: Event) => {
        if(window.innerWidth > BREAKPOINT.MD) {
            return;
        }

        const target = event.target as HTMLElement;
        const pill = target.closest<HTMLElement>('.chart-legend .pill');

        if(!pill) {
            return;
        }

        pill.focus();
        
        setTimeout(() => {
            pill.blur();
        });
    });
};

export { pillGlitchActiveMode };