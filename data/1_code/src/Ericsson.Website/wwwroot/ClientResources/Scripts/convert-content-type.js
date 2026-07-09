(function () {

    const contentTypeProperties = {};
    const getContentTypeProperties = async (contentTypeName) => {
        let properties = [];
        try {
            if (contentTypeProperties[contentTypeName]) {
                return contentTypeProperties[contentTypeName];
            }
            const propertiesResponse = await fetch(`/plugins/convert-content-type/get-properties?contentTypeName=${contentTypeName}`)
            if (!propertiesResponse.ok) {
                properties = [];
            }
            properties = await propertiesResponse.json();
        } catch (error) {

            console.log(error);
            properties = [];
        }

        contentTypeProperties[contentTypeName] = properties;
        return properties;
    }
    const modifyTableData = async () => {
        const toTypeName = document.querySelector('.to-content-type .oui-dropdown-group button').title;
        const fromTypeName = document.querySelector('.from-content-type .oui-dropdown-group button').title;

        const fromProperties = await getContentTypeProperties(fromTypeName);
        const toProperties = await getContentTypeProperties(toTypeName);


        const tableElement = document.querySelector('.convert-content-types table');
        const trElements = tableElement.querySelectorAll('tbody tr');
        const checkHiddenProperty = (tdElement, properties) => {
            const propertyData = properties.find(property => property.name === tdElement.textContent);
            tdElement.dataset["propertyData"] = JSON.stringify(propertyData || {});
            if (propertyData && !propertyData.displayEditUI) {
                tdElement.classList.add('hidden-property');
            } else {
                tdElement.classList.remove('hidden-property');
            }
        }
        trElements.forEach(trElement => {
            const tdElement = trElement.querySelectorAll('td');
            checkHiddenProperty(tdElement[0], fromProperties);
            checkHiddenProperty(tdElement[1], toProperties);
        })
    }

    const observerContentChange = () => {

        let observerId = null;
        const observerCallback = (mutations) => {
            if (observerId) {
                clearTimeout(observerId);
            }
            observerId = setTimeout(async () => {
                await modifyTableData();
            }, 250)
        }
        const observer = new MutationObserver(observerCallback)

        const observeOptions = {
            childList: true,
            subtree: true,
            attributes: false,
        }
        const observerElement = document.querySelector('.convert-content-types .convert-content-types-header');
        observer.observe(observerElement, observeOptions);
        observerCallback();
    }

    const setupElements = () => {
        const headerElement = document.querySelector('.convert-content-types .convert-content-types-header');
        if (!headerElement) {
            return;
        }
        const noteElement = document.createElement('div');
        noteElement.innerHTML = `
            Please take a note: 
            <ul>
                <li>The red lines are hidden properties (consider to migrate these properties, it could affect the UI)</li>
            </ul>
        `
        noteElement.className = 'convert-content-types-note';
        headerElement.append(noteElement);
    }
    setupElements();
    setTimeout(observerContentChange, 1000);

}())