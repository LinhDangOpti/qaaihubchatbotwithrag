class PortfolioPageHelpers {
    init() {
        this.setAltTextForProductImages();
        this.removeInlineStylingForDescriptionLinks();
    }

    setAltTextForProductImages() {
        //set alt text for all child product images
        const productImages = document.querySelectorAll('.product-families .product-link-image img');
        productImages.forEach(e => e.setAttribute('alt', ""));
        // set alt text for images in explored product
        const customTabProductImages = document.querySelectorAll('.product-custom-tabs img');
        customTabProductImages.forEach(e => e.setAttribute('alt', ""));
    }

    removeInlineStylingForDescriptionLinks() {
        const descriptionLinks = document.querySelectorAll('.productdesc-cnt a');
        descriptionLinks.forEach(e => {
            const childNodes = e.querySelectorAll('*');
            // remove all inline styles for links in description
            childNodes.forEach(e => e.removeAttribute('style'));
            e.removeAttribute('style');
        });
    }
}

export default PortfolioPageHelpers;


