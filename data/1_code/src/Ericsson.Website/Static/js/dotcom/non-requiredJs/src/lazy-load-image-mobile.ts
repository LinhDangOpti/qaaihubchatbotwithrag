class LazyLoadImageMobile {
    isMobileDevice(): boolean {
        const toMatch: RegExp[] = [
            /Android/i,
            /webOS/i,
            /iPhone/i,
            /iPad/i,
            /iPod/i,
            /BlackBerry/i,
            /Windows Phone/i,
        ];

        const isMobile: boolean = toMatch.some((toMatchItem) => {
            return navigator.userAgent.match(toMatchItem) !== null;
        });

        return isMobile;
    }

    syncHardwarePixelWithViewportPixelsOnMobile(): void {
        if (!this.isMobileDevice()) {
            return;
        }

        // only transform pixel in mobile device
        const widthDescriptorRegex: RegExp = /(\s+\d+)w/g; // space + size + w

        const getMobileSourceSets = (sourceSet: string | undefined): string | undefined => {
            if (!sourceSet) return undefined;

            const data = sourceSet.replace(widthDescriptorRegex, (match, originWidth) => {
                const transformWidth = Math.floor(parseInt(originWidth) * window.devicePixelRatio);
                return ` ${transformWidth}w`;
            });

            return data;
        };

        const switchToMobileSourceSets = (element: HTMLElement | null, sourceKey: string): void => {
            const desktopSourceSet = element?.dataset[sourceKey];
            if (!desktopSourceSet) return;

            const pixelDensityDescriptor = getMobileSourceSets(desktopSourceSet);
            if (pixelDensityDescriptor !== undefined) {
                element!.dataset[sourceKey] = pixelDensityDescriptor;
            }
        };

        // there is a difference from viewport and hardware pixel, we need to sync these metrics to choose the best image sizes
        const convertToRealDevicePixel = async (lazyElement: HTMLElement): Promise<void> => {
            // there are 2 cases need to cover up
            // first is image with source set
            // second is the background image for div tag
            // the picture tag won't need to apply this logic
            if (lazyElement.tagName === 'IMG') {
                switchToMobileSourceSets(lazyElement, 'srcset');
            } else {
                switchToMobileSourceSets(lazyElement, 'bgset');
            }
        };

        document.addEventListener('lazyunveilread', function (e) {
            convertToRealDevicePixel(e.target as HTMLElement);
        });

    }

}
const lazyImageMobile = new LazyLoadImageMobile()
lazyImageMobile.syncHardwarePixelWithViewportPixelsOnMobile();
