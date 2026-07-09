const spinnerClass = "preloader";
const spinnerHiddenClass = 'hidden';
export class SpinnerHelper {
    public static showSpinner(element?: Element | null) {
        if (!element) {
            return
        }
        let spinnerEl = element.querySelector<HTMLDivElement>(`.${spinnerClass}`);
        if (spinnerEl) {
            spinnerEl.classList.remove(spinnerHiddenClass)
            return;
        }
        spinnerEl = document.createElement('div');
        spinnerEl.classList.add(spinnerClass);
        spinnerEl.style.position = 'relative';
        element.append(spinnerEl)
    }

    public static hideSpinner(element?: Element | null) {
        if (!element) {
            return
        }
        let spinner = element.querySelector<HTMLDivElement>(`.${spinnerClass}`);
        if (!spinner) {
            return;
        }
        spinner.classList.add(spinnerHiddenClass)
    }
}