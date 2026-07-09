import Select from "@eds-modules/select";

interface ManagerMkplListSearchConfigModel {
    inputSelector: string;
    submitSelector: string;
    matchDropdown?: Select | null;
}

class ManagerMkplListSearch {
    inputSelector: string;
    submitSelector: string;
    matchDropdown?: Select | null;

    constructor({
        inputSelector,
        submitSelector,
        matchDropdown,
    }: ManagerMkplListSearchConfigModel) {
        this.inputSelector = inputSelector;
        this.submitSelector = submitSelector;
        this.matchDropdown = matchDropdown;

        this.init();
    }

    init() {
        this.initDropdown();
        this.addEventListener();
    }

    addEventListener() {
        // add input event, enter press in input is same like click on search button
        const searchInputField = document.querySelector<HTMLInputElement>(this.inputSelector);

        searchInputField?.addEventListener('keyup', this.processInput.bind(this));

        // submit button event
        const submitButton = document.querySelector<HTMLButtonElement>(this.submitSelector);

        submitButton?.addEventListener('click', this.processButtonClick.bind(this));
    }

    processButtonClick(event: MouseEvent) {
        event.preventDefault();
        const button = event.currentTarget as HTMLButtonElement;

        const searchUrl = button.getAttribute('data-search-url');

        if (searchUrl) {
            const searchInput = document.querySelector<HTMLInputElement>(this.inputSelector)?.value.trim();
            const matches = this.matchDropdown?.selectedOptions;

            if (searchInput) {
                const url = new URL(searchUrl, window.location.origin);
                const searchParams = url.searchParams;

                searchParams.delete('match');

                matches?.forEach((match) => {
                    searchParams.append('match', match);
                });

                searchParams.set('query', searchInput);

                url.search = searchParams.toString().replace(/\+/g, '%20');

                window.location.href = url.toString();
            }
        }
    }

    processInput(event: KeyboardEvent) {
        if (event.key === 'Enter') {
            event.preventDefault();
            document.getElementById(this.submitSelector)?.click();
        }
    }

    initDropdown() {
        this.matchDropdown?.init();
    }
}

const matchDropdown = document.querySelector<HTMLElement>('#selectMatchBlock');

const managerMkplListSearch = new ManagerMkplListSearch({
    inputSelector: '#search-textfield-block',
    submitSelector: '#search-submitbutton-block',
    matchDropdown: matchDropdown && new Select(matchDropdown),
});

export { managerMkplListSearch };
export default ManagerMkplListSearch;
