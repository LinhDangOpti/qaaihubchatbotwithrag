(() => {
	if (typeof window.CustomEvent === 'function') {
		return;
	}

	function CustomEvent(event, params) {
		// eslint-disable-next-line
		params = params || { bubbles: false, cancelable: false, detail: undefined };
		const evt = document.createEvent('CustomEvent');
		evt.initCustomEvent(event, params.bubbles, params.cancelable, params.detail);
		return evt;
	}

	CustomEvent.prototype = window.Event.prototype;

	window.CustomEvent = CustomEvent;
})();

class Calendar {
	constructor(options = {}) {
		this.calendarContainer = document.getElementById(options.id);
		this.selectedElement = null;
		this.today = new Date();
		this.calendarElements = {};
		this.firstWeekDayNumber = 0;
		this.localeDays = [];
		this.listeners = [];
		this.weekDays = [];
		this.locale = '';
		this.language = '';
		this.isVisible = false;
		this.showWeeks = false;
		this.calendarID = '';
		this.activeField = null;
		this.popup = null;

		this.setOptions(options);
	}

	setOptions(options) {
		const {
			isVisible,
			showWeeks,
			locale,
			id,
			language,
			startDate,
			endDate,
			selectedDate,
		} = options;
		this.locale = locale ? locale.toUpperCase() : null;
		this.language = language || Calendar.getLanguage();
		this.showWeeks = !!showWeeks;
		this.firstWeekDayNumber = Calendar.getFirstDayOfWeek(this.locale);
		this.calendarID = id || 'undefined';
		this.isVisible = !!isVisible;
		this.startDate = startDate || null;
		this.endDate = endDate || null;
		this.selectedDate = selectedDate || null;
		this.activeDate = selectedDate || new Date();
	}

	init() {
		this.generateCalendarFrame(this.calendarContainer);
		this.activeField.placeholder = this.getPlaceholder();
		document.addEventListener('date_changed', (date) => {
			const newDate = date.detail.date;
			if (date.detail.calendar === this.calendarID) {
				this.activeField.value = this.getPlaceholder(newDate);
			}
		});
		this.addEventListeners(this.activeField, 'keydown', this.kbInput.bind(this));
		this.addEventListeners(this.calendarContainer, 'keydown', (event) => {
			if (event.key === 'Escape') {
			  this.hideCalendar();
			}
		});
	}

	inputIsValid(inputDate) {
		const regEx = /^\d{4}-\d{2}-\d{2}$/;
		let isValid = true;
		if (this.activeField.value.match(regEx) && !Number.isNaN(inputDate.getTime())) {
			if (this.endDate && inputDate > this.endDate) return false
			if (this.startDate && inputDate < this.startDate) return false
			return true;
		} else {
			return false
		}
	}

	inputCalendarUpdated() {

		const inputDate = new Date(this.activeField.value);
		if (this.activeField.value == '') {
			this.selectedDate = null;
			this.activeDate = new Date();
			this.activeField.value = '';
			this.updateCalendar();
			if (this.onChangeCallback) {
				this.onChangeCallback({
					date: null
				});
			}
		} else if (this.inputIsValid(inputDate)) {
			this.selectedDate = inputDate;
			this.activeDate = this.selectedDate;
			this.updateCalendar();
			if (this.onChangeCallback) {
				this.onChangeCallback({
					date: inputDate
				});
			}
		} else {
			this.activeField.value = this.selectedDate ? this.getPlaceholder(this.selectedDate) : '';
		}
	}

	kbInput(event) {
		if (event.keyCode === 13) {
			this.inputCalendarUpdated();
		}
	}

	onChange(callback) {
		this.onChangeCallback = callback;
	}

	updateOptions(options) {
		const keys = Object.keys(options);
		for (let i = 0; i < keys.length; i += 1) {
			this[keys[i]] = options[keys[i]];
		}
		this.updateCalendar();
	}

	static getLanguage() {
		return (navigator.language || navigator.languages[0]);
	}

	static getWeekNumber(d, activeDate, fdotw) {
		const ldotw = (fdotw - 1) || 7;
		const offset = 7 - ldotw;

		const date = new Date(d.getFullYear(), d.getMonth(), d.getDate());
		date.setDate(date.getDate() + (ldotw - (date.getDay() || 7)));

		const yearStart = new Date(activeDate.getFullYear(), 0, 1);
		yearStart.setDate(yearStart.getDate() - (offset + yearStart.getDay() || 7));

		const milisPerDay = 24 * 60 * 60 * 1000;
		return Math.ceil((((date - yearStart) / milisPerDay) + 1) / 7);
	}

	hideCalendar() {
		this.calendarContainer.classList.remove('isVisible');
	}

	showCalendar() {
		this.calendarContainer.classList.add('isVisible');
	}

	static isChildOf(target, parent) {
		if (target) {
			if (target.parentNode === parent
				|| target === parent) {
				return true;
			}
			if (target.parentNode !== document.body) {
				return Calendar.isChildOf(target.parentNode, parent);
			}
		}

		return false;
	}

	static getFirstDayOfWeek(locale) {
		const firstDayOfWeek = {
			AD: 1,
			AE: 6,
			AF: 6,
			AG: 0,
			AI: 1,
			AL: 1,
			AM: 1,
			AN: 1,
			AR: 0,
			AS: 0,
			AT: 1,
			AU: 0,
			AX: 1,
			AZ: 1,
			BA: 1,
			BD: 0,
			BE: 1,
			BG: 1,
			BH: 6,
			BM: 1,
			BN: 1,
			BR: 0,
			BS: 0,
			BT: 0,
			BW: 0,
			BY: 1,
			BZ: 0,
			CA: 0,
			CH: 1,
			CL: 1,
			CM: 1,
			CN: 0,
			CO: 0,
			CR: 1,
			CY: 1,
			CZ: 1,
			DE: 1,
			DJ: 6,
			DK: 1,
			DM: 0,
			DO: 0,
			DZ: 6,
			EC: 1,
			EE: 1,
			EG: 6,
			ES: 1,
			ET: 0,
			FI: 1,
			FJ: 1,
			FO: 1,
			FR: 1,
			GB: 1,
			GE: 1,
			GF: 1,
			GP: 1,
			GR: 1,
			GT: 0,
			GU: 0,
			HK: 0,
			HN: 0,
			HR: 1,
			HU: 1,
			ID: 0,
			IE: 1,
			IL: 0,
			IN: 0,
			IQ: 6,
			IR: 6,
			IS: 1,
			IT: 1,
			JM: 0,
			JO: 6,
			JP: 0,
			KE: 0,
			KG: 1,
			KH: 0,
			KR: 0,
			KW: 6,
			KZ: 1,
			LA: 0,
			LB: 1,
			LI: 1,
			LK: 1,
			LT: 1,
			LU: 1,
			LV: 1,
			LY: 6,
			MC: 1,
			MD: 1,
			ME: 1,
			MH: 0,
			MK: 1,
			MM: 0,
			MN: 1,
			MO: 0,
			MQ: 1,
			MT: 0,
			MV: 5,
			MX: 0,
			MY: 1,
			MZ: 0,
			NI: 0,
			NL: 1,
			NO: 1,
			NP: 0,
			NZ: 1,
			OM: 6,
			PA: 0,
			PE: 0,
			PH: 0,
			PK: 0,
			PL: 1,
			PR: 0,
			PT: 0,
			PY: 0,
			QA: 6,
			RE: 1,
			RO: 1,
			RS: 1,
			RU: 1,
			SA: 0,
			SD: 6,
			SE: 1,
			SG: 0,
			SI: 1,
			SK: 1,
			SM: 1,
			SV: 0,
			SY: 6,
			TH: 0,
			TJ: 1,
			TM: 1,
			TR: 1,
			TT: 0,
			TW: 0,
			UA: 1,
			UM: 0,
			US: 0,
			UY: 1,
			UZ: 1,
			VA: 1,
			VE: 0,
			VI: 0,
			VN: 1,
			WS: 0,
			XK: 1,
			YE: 0,
			ZA: 0,
			ZW: 0,
		};

		return firstDayOfWeek[locale] !== undefined ? firstDayOfWeek[locale] : 1;
	}

	get activeDate() {
		return this._activeDate;
	}

	set activeDate(value) {
		this._activeDate = value;
	}

	get selectedDate() {
		return this._selectedDate;
	}

	set selectedDate(value) {
		const event = new CustomEvent('date_changed', {
			bubbles: false,
			detail: {
				date: value,
				calendar: this.calendarID,
			},
		});
		document.dispatchEvent(event);
		this._selectedDate = value;
	}

	addEventListeners(element, action, callback) {
		element.addEventListener(action, callback);
		this.listeners.push({ action, element, callback });
	}

	destroy() {
		this.listeners.forEach(({ action, element, callback }) => {
			element.removeEventListener(action, callback);
		});
	}

	clearCalendar() {
		const { calendar } = this.calendarElements;
		Array.from(calendar.lastChild.childNodes).forEach((element) => {
			calendar.lastChild.removeChild(element);
		});
		calendar.removeChild(calendar.lastChild);
	}

	getFirstWeekdayOfMonth() {
		const { activeDate } = this;
		const monthIndex = activeDate.getMonth();
		const year = activeDate.getFullYear();
		const date = new Date();
		date.setMonth(monthIndex);
		date.setDate(1);
		date.setFullYear(year);
		return date.getDay();
	}

	reorderDays(days) {
		return days.slice(this.firstWeekDayNumber, days.length)
			.concat(days.slice(0, this.firstWeekDayNumber));
	}

	calendarHead(calendar) {
		const calendarHead = document.createElement('thead');
		const calendarHeadRow = document.createElement('tr');
		for (let day = 4; day < 11; day += 1) {
			this.weekDays.push(new Date(1970, 1 - 1, day)
				.toLocaleString(this.language, { weekday: 'short' }).slice(0, 2));
		}
		this.localeDays = this.reorderDays(this.weekDays);

		if (this.showWeeks) {
			const weeksHeadElement = document.createElement('th');
			weeksHeadElement.classList.add('week-numbers');
			calendarHeadRow.appendChild(weeksHeadElement);
		}
		for (let d = 0; d < 7; d += 1) {
			const tableHeadElement = document.createElement('th');
			tableHeadElement.innerHTML = this.localeDays[d];
			calendarHeadRow.appendChild(tableHeadElement);
		}

		calendarHead.appendChild(calendarHeadRow);
		calendar.appendChild(calendarHead);
	}

	isInRange(calendarDate) {
		if (this.startDate) {
			if (calendarDate < this.startDate) {
				return false;
			}
		}
		if (this.endDate) {
			const compareDate = new Date(this.endDate);
			compareDate.setDate(this.endDate.getDate() + 1);
			if (calendarDate > compareDate) {
				return false;
			}
		}
		return true;
	}

	generateCalendarBody(calendar) {
		const calendarBody = document.createElement('tbody');
		const firstWeekday = this.getFirstWeekdayOfMonth();
		const calendarDate = new Date();

		calendarDate.setFullYear(this.activeDate.getFullYear());
		calendarDate.setDate(1);
		calendarDate.setMonth(this.activeDate.getMonth());
		calendarDate.setDate(this.localeDays.indexOf(this.weekDays[firstWeekday]) * -1);
		const lastDayOfMonth = new Date();
		lastDayOfMonth.setFullYear(this.activeDate.getFullYear());
		lastDayOfMonth.setDate(1);
		lastDayOfMonth.setMonth(this.activeDate.getMonth() + 1);
		lastDayOfMonth.setDate(0);
		while (+calendarDate < +lastDayOfMonth) {
			const weekRow = document.createElement('tr');
			if (this.showWeeks) {
				const week = Calendar.getWeekNumber(calendarDate, this.activeDate, this.firstWeekDayNumber);
				const weekElement = document.createElement('td');
				weekElement.innerText = `${week}`;
				weekElement.classList.add('week-numbers');
				weekRow.appendChild(weekElement);
			}
			for (let weekDay = 1; weekDay <= 7; weekDay += 1) {
				calendarDate.setDate(calendarDate.getDate() + 1);
				const dayElement = document.createElement('td');
				if (calendarDate.getMonth() === this.activeDate.getMonth()) {
					// Move next line outside of "if" block to output days from previous/next month
					dayElement.innerText = `${calendarDate.getDate()}`;
					const currentDate = new Date(calendarDate.getTime());

					if (Calendar.datesMatch(currentDate, this.today)) {
						dayElement.classList.add('today');
					}
					if (this.isInRange(calendarDate)) {
						dayElement.classList.add('active-month');
						this.addEventListeners(dayElement, 'click', (event) => {
							this.selectDate(currentDate, dayElement, event);
							if (!this.isVisible) {
								this.hideCalendar();
							}
						});
						if (this.selectedDate !== null && Calendar.datesMatch(currentDate, this.selectedDate)) {
							this.selectDate(currentDate, dayElement);
							this.activeField.value = this.getPlaceholder(currentDate);
						}
					}
				}
				weekRow.appendChild(dayElement);
			}
			calendarBody.appendChild(weekRow);
		}
		calendar.appendChild(calendarBody);
	}

	static datesMatch(dateA, dateB) {
		return dateA.getFullYear() === dateB.getFullYear()
			&& dateA.getMonth() === dateB.getMonth()
			&& dateA.getDate() === dateB.getDate();
	}

	generateCalendar(calendar) {
		this.calendarHead(calendar);
		this.generateCalendarBody(calendar);
	}

	generateControls(controls) {
		const cMonth = document.createElement('div');
		cMonth.classList.add('control-month');

		const cMonthPrev = document.createElement('i');
		cMonthPrev.classList.add('icon');
		cMonthPrev.classList.add('icon-chevron-left');
		this.addEventListeners(cMonthPrev, 'click', () => {
			this.changeMonth('prevMonth');
		});

		const cMonthValue = document.createElement('span');
		cMonthValue.classList.add('month');
		cMonthValue.innerText = this.activeDate.toLocaleString(this.language, { month: 'long' });
		this.calendarElements.month = cMonthValue;

		const cMonthNext = document.createElement('i');
		cMonthNext.classList.add('icon');
		cMonthNext.classList.add('icon-chevron-right');
		this.addEventListeners(cMonthNext, 'click', () => {
			this.changeMonth('nextMonth');
		});

		const cYear = document.createElement('div');
		cYear.classList.add('control-year');

		const cYearPrev = document.createElement('i');
		cYearPrev.classList.add('icon');
		cYearPrev.classList.add('icon-chevron-left');
		this.addEventListeners(cYearPrev, 'click', () => {
			this.changeMonth('prevYear');
		});

		const cYearValue = document.createElement('span');
		cYearValue.classList.add('year');
		cYearValue.innerText = this.activeDate.toLocaleString(this.language, { year: 'numeric' });
		this.calendarElements.year = cYearValue;

		const cYearNext = document.createElement('i');
		cYearNext.classList.add('icon');
		cYearNext.classList.add('icon-chevron-right');
		this.addEventListeners(cYearNext, 'click', () => {
			this.changeMonth('nextYear');
		});

		cMonth.appendChild(cMonthPrev);
		cMonth.appendChild(cMonthValue);
		cMonth.appendChild(cMonthNext);

		cYear.appendChild(cYearPrev);
		cYear.appendChild(cYearValue);
		cYear.appendChild(cYearNext);

		controls.appendChild(cMonth);

		controls.appendChild(cYear);
	}

	generateWindowControls(wControls) {
		if (this.calendarContainer.dataset.label) {
			const label = document.createElement('h5');
			label.innerText = this.calendarContainer.dataset.label;
			wControls.appendChild(label);
		}
		const button = document.createElement('button');
		const icon = document.createElement('i');
		const label = document.createElement("span");
		icon.classList.add('icon');
		icon.classList.add('icon-cross');
		label.classList.add("sr-only");
    	label.textContent = "Close"
		button.appendChild(icon);
		button.appendChild(label);
		button.title = "Close";
		this.addEventListeners(button, 'click', () => {
			this.hideCalendar();
		});
		wControls.appendChild(button);
	}

	updateCalendar() {
		const { calendar, year, month } = this.calendarElements;

		year.innerText = this.activeDate.toLocaleString(this.language, { year: 'numeric' });
		month.innerText = this.activeDate.toLocaleString(this.language, { month: 'long' });

		this.clearCalendar();
		this.generateCalendarBody(calendar);
	}

	checkInputChange() {
		if (this.selectedDate === null && this.activeField.value === '') {
			return false;
		}
		return this.getPlaceholder(this.selectedDate) !== this.activeField.value;
	}

	generateCalendarFrame(container) {
		const calendar = document.createElement('div');
		this.popup = document.createElement('div');
		this.calendarElements.container = calendar;
		calendar.classList.add('calendar');
		if (!this.isVisible) {
			const inputFields = container.getElementsByClassName('input-field');
			Array.from(inputFields).forEach((inputField) => {
				this.activeField = inputField;
				this.addEventListeners(inputField, 'click', () => {
                    this.showCalendar();
				});
				this.addEventListeners(inputField, 'focus', () => {
                    this.showCalendar();
                });
			});
			this.addEventListeners(calendar, 'click', (event) => {
				event.stopPropagation();
			});
			this.popup.classList.add('popup');
			this.addEventListeners(document, 'click', (event) => {
				if ((event.target.parentNode !== this.calendarContainer) && this.calendarContainer.classList.contains("isVisible") &&
					document.activeElement !== this.activeField) {
					event.stopImmediatePropagation();
					if (this.checkInputChange()) {
						this.inputCalendarUpdated();
					}
					this.hideCalendar();
				}
			});
		}

		const controls = document.createElement('div');
		controls.classList.add('controls');

		const windowControls = document.createElement('div');
		windowControls.classList.add('window-controls');

		const calendarBody = document.createElement('table');
		calendarBody.classList.add('calendar-body');
		this.calendarElements.calendar = calendarBody;

		this.generateWindowControls(windowControls);

		this.generateControls(controls);

		this.generateCalendar(calendarBody);

		calendar.appendChild(windowControls);

		calendar.appendChild(controls);

		calendar.appendChild(calendarBody);

		this.popup.appendChild(calendar);

		container.appendChild(this.popup);
	}

	changeMonth(change) {
		const { activeDate } = this;
		const currentMonth = activeDate.getMonth();
		const currentYear = activeDate.getFullYear();
		activeDate.setDate(1);
		switch (change) {
			case 'prevMonth':
				this.activeDate = new Date(activeDate.setMonth(currentMonth - 1));
				break;
			case 'nextMonth':
				this.activeDate = new Date(activeDate.setMonth(currentMonth + 1));
				break;
			case 'prevYear':
				this.activeDate = new Date(activeDate.setFullYear(currentYear - 1));
				break;
			case 'nextYear':
				this.activeDate = new Date(activeDate.setFullYear(currentYear + 1));
				break;
			default:
				throw new Error('invalid option received');
		}
		this.updateCalendar();
	}

	selectDate(date, element, event = null) {
		this.selectedDate = date;
		if (this.selectedElement) {
			this.selectedElement.classList.remove('selected');
		}
		this.selectedElement = element;
		this.selectedElement.classList.add('selected');
		if (this.onChangeCallback && event) {
			this.onChangeCallback({ ...event, date, element });
		}
	}

	getDateFormat(d) {
		if (this.locale) {
			return d.toLocaleString(this.locale, {
				year: 'numeric',
				month: 'numeric',
				day: 'numeric',
			});
		}
		return `${d.getUTCFullYear()}-${`0${(d.getUTCMonth() + 1)}`.slice(-2)}-${`0${d.getUTCDate()}`.slice(-2)}`;
	}

	getPlaceholder(d = null) {
		if (!d) {
			const tempDate = new Date('October 31, 1979 12:00:00 UTC');
			const tempFormat = this.getDateFormat(tempDate);
			const mapObj = {
				1979: 'YYYY',
				10: 'MM',
				31: 'DD',
			};
			const placeholder = tempFormat.replace(/1979|10|31/g, match => mapObj[match]);
			return placeholder;
		}
		return this.getDateFormat(d);
	}
}

export default Calendar;
