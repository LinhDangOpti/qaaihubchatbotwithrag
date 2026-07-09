(() => {
    window.addEventListener("load", function () {
        if (window.location.hash) {
            const targetEl = getTargetElement();
            if (!targetEl) return;

            const rect = targetEl.getBoundingClientRect();
            const offset = {
                top: rect.top + window.scrollY,
                left: rect.left + window.scrollX,
            };

            if (offset !== null && offset !== undefined) {
                const destination = getScrollDestination(targetEl, offset);
                setTimeout(() => {
                    window.scrollTo({ top: destination, behavior: 'smooth' });
                }, 2000);
            }
        }
    })

    const getTargetElement = () => {
        const hashUrl = decodeURIComponent(window.location.hash);
        const targetEl = document.getElementById(hashUrl.split('#')[1]);
        console.log("Target element = " + targetEl);
        return targetEl;
    }

    const getScrollDestination = (targetEl, offset) => {
        const isStoryTelling = document.querySelector("#page")?.classList.contains("storytelling-container");
        const hasSectionMenu = document.querySelector('.section-menu__inner') as HTMLElement;
        const targetPos = offset.top;
        let destination = 0;
        let hashScrollOffset = hasSectionMenu ? 148 : 96;

        if (!isStoryTelling) {
            destination = targetPos - hashScrollOffset;
        } else {
            const block = targetEl.closest(".block");
            if (block) {
                const vw = window.innerWidth;
                const vh = window.innerHeight;
                const or = block.getAttribute("data-orientation");

                const spString = block.getAttribute("data-speed");
                const sp =
                    spString !== undefined && !isNaN(parseInt(spString || ""))
                        ? parseInt(spString || "")
                        : 0;

                const blockRect = block.getBoundingClientRect();
                const ds = targetPos - (blockRect.top + window.scrollY || 0);
                const ty = block.getAttribute("data-translatey") || "0";
                const py = parseInt(ty);
                const noParallax = document.querySelector('#page')?.classList.contains('no-parallax');
                let offset = 96;

                if (or == "up" && vw > 1023 && !noParallax) {
                    destination =
                        targetPos -
                        py -
                        ((vh + ds) * sp) / 100 / (1 + sp / 100) -
                        (hashScrollOffset - 2) / (1 + sp / 100);
                } else if (or == "down" && vw > 1023 && !noParallax) {
                    destination =
                        targetPos -
                        py +
                        ((vh + ds) * sp) / 100 / (1 - sp / 100) -
                        hashScrollOffset / (1 - sp / 100);
                } else {
                    destination = targetPos - hashScrollOffset;
                }
            }
        }

        return destination;
    }
})();