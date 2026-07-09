/* eslint-disable semi */
/* eslint-disable comma-dangle */
/* eslint-disable indent */

function KeyboardNav() {
  this.init = async (container, element, options) => {
    const defaults = {
      delimiter: element,
      openClass: "open",
      ignore: ".ignore",
      flatten: null,
      navFlow: "column",
    };
    const opts = Object.assign(defaults, options);
    this.container = container;
    this.element = element;
    this.delimiter = opts.delimiter;
    this.openClass = opts.openClass;
    this.ignore = opts.ignore;
    this.flatten = opts.flatten;
    this.navFlow = opts.navFlow;
    this.listeners = [];
    this.isMenu = false;
    this.map = this.createMap(container);
    this.topItem = this.getElement(0, 0, 0);
    this.position = [0, 0, 0];
    this.addKBListeners();
    this.clickOutSide();
    if (!["column", "row"].includes(this.navFlow)) {
      throw new Error(
        `Property navFlow cannot be set to value "${this.navFlow}". Please set to "column" or "row".`
      );
    }
  };

    this.updateMapComponent = () => {
        if (this.container != undefined) {
            this.map = this.createMap(this.container);
            this.addKBListeners();
        }
    };

  this.createMap = (container, first = true) => {
    const group = [];
    Array.from(container.children).forEach((el) => {
      const subGroup = this.createMap(el, false);
      if (el.matches(this.delimiter) && container.matches(this.delimiter)) {
        this.isMenu = true;
      }
      if (subGroup) {
        if (
          el.matches(`${this.delimiter}, ${this.element}`) &&
          !this.isFlattened(el) &&
          subGroup.length !== 1
        ) {
          group.push(subGroup);
        } else {
          group.push(...subGroup);
        }
      }
    });
    if (!container.matches(this.ignore)) {
      if (container.matches(this.element)) {
        this.makeTabable(container);
        if (group.length === 0) {
          return container;
        }
        return [container, ...group];
      }
      return first && !this.isMenu ? [group] : group;
    }
    return null;
  };

  this.isFlattened = (el) => {
    if (this.flatten) {
      return el.matches(this.flatten);
    }
    return false;
  };

  this.makeTabable = (el) => {
    const target = el;
    if (target) {
      target.tabIndex = 0;
      this.registerListener(target, "keydown", (event) => {
        if (event.keyCode === 13) {
          if (event.target.matches("select")) {
            var eventOpenDropDown = document.createEvent("MouseEvents");
            eventOpenDropDown.initMouseEvent("mousedown", true, true, window);
            event.target.dispatchEvent(eventOpenDropDown);
          } else if(event.target.matches("button.header__menu-category")){
            event.preventDefault();
          } else{
            event.preventDefault();
            event.stopPropagation();
            event.stopImmediatePropagation();
            target.click();
          }
        }
      });
      /* this.registerListener(target, 'keyup', (event) => {
			  if (![32, 13].includes(event.keyCode)) {
				this.updatePosition();
			  }
			}); */
      const screenWidth = Math.max(document.documentElement.clientWidth, window.innerWidth || 0);
      if(screenWidth > 1024) {
        this.registerListener(target, "focus", () => {
          this.updatePosition();
        });
      }
    }
  };

  this.registerListener = (element, event, callback) => {
    element.addEventListener(event, callback, false);
    this.listeners.push({ event, element, callback });
  };

  this.addKBListeners = () => {
    this.registerListener(this.container, "keydown", (event) => {
      const key = event.keyCode;
      if ([13, 32, 37, 38, 39, 40].includes(key)) {
        if (!event.target.matches("select")) {
          if (key === 32 || (key === 13 && event.target.matches("button.header__menu-category"))) {
            // Spacebar pressed or Enter on button of TopNav
            this.toggleOpen();
          } else {
            // Anything BUT spacebar AND tab key pressed
            event.preventDefault();
            event.stopImmediatePropagation();
            this.moveFocus(key);
          }
        }
      }
      if (key === 9) {
        if (event.target.matches("select")) {
          event.preventDefault();
          event.stopImmediatePropagation();
          if(event.shiftKey){
            this.moveFocus(38);
          }else{
            this.moveFocus(40);
          }
        } else {
          // this.isTabOutside();
        }
      }
    });
  };

  this.clickOutSide = () => {
    this.registerListener(document, "click", (element) => {
      if (!this.container.contains(element.target)) {
        this.position = [0, 0, 0];
        this.updateTopItem();
      }
    });
  }

  this.toggleOpen = () => {
    if (this.position[1] > 0) {
      const newPos = [this.position[0], 0, 0];
      this.setFocus(newPos);
    } else if (Array.isArray(this.map[this.position[0]])) {
      this.topItem.classList.toggle(this.openClass);
    }
  };

  this.updatePosition = () => {
    const getPosition = (element, list = this.map, level = 0) => {
      const position = [0, 0, 0];
      let index = 0;
      while (list[index]) {
        if (Array.isArray(list[index])) {
          const newPos = getPosition(element, list[index], level + 1);
          if (newPos) {
            newPos[level] = index;
            return newPos;
          }
        }
        if (list[index] === element) {
          position[level] = index;
          return position;
        }
        index += 1;
      }
      return null;
    };
    this.position = getPosition(document.activeElement);
    this.updateTopItem(document.activeElement);
  };

  this.moveFocus = (key) => {
    let [x, y, z] = this.position;

    const colSet = this.navFlow === "row" && y > 0 ? [38, 40] : [37, 39];
    const rowSet = this.navFlow === "row" && y > 0 ? [37, 39] : [38, 40];

    const colIncrement = colSet.includes(key) ? 1 : 0; // Moving between cols
    const rowIncrement = rowSet.includes(key) ? 1 : 0; // Moving between rows
    const direction = [37, 38].includes(key) ? -1 : 1; // Forward or backward

    if (y === 0) {
      // You are on the top level
      x += colIncrement * direction;
      y += rowIncrement * direction;
    } else {
      // You are anywhere else
      y += colIncrement * direction;
      z += rowIncrement * direction;
    }
    const finalPosition = this.applyBounds([x, y, z], colIncrement * direction);
    this.setFocus(finalPosition, key);
  };

  this.isTabOutside = () => {
    this.topItem.classList.remove(this.openClass);
    /* if (this.position[1] === this.map[this.position[0]].length - 1
		  && this.position[2] === this.map[this.position[0]][this.position[1]].length - 1
		) {
		  this.topItem.classList.remove(this.openClass);
		} */
  };

  this.applyBounds = (pos, colChange) => {
    let [x, y, z] = pos;
    /* Rules for cases where the pointer goes out of bounds */
    if (z >= this.getItemLength(x, y)) {
      if (colChange !== 0) {
        z = this.getItemLength(x, y) - 1;
      } else {
        y += 1;
        z = 0;
      }
    }

    if (z < 0) {
      y -= 1;
      z = this.getItemLength(x, y) - 1;
    }

    if (y >= this.getItemLength(x)) {
      x += colChange;
      y = 0;
      z = 0;
    }
    if (this.position[1] === 1 && colChange === -1) {
      x -= 1;
    }
    if (y < 0) {
      y = this.getItemLength(x) - 1;
      z = this.getItemLength(x, y) - 1;
    }

    if (x >= this.map.length) {
      x = 0;
    }
    if (x < 0) {
      x = this.map.length - 1;
    }

    return [x, y, z];
  };

  this.getItemLength = (x, y = null) => {
    let item;
    if (y === null || !Array.isArray(this.map[x])) {
      item = this.map[x];
    } else {
      item = this.map[x][y];
    }

    return Array.isArray(item) ? item.length : 1;
  };

  this.setFocus = ([x, y, z], key) => {
    this.position = [x, y, z];
    const active = this.getElement(x, y, z);
    this.updateTopItem(active);
    active.focus();
    this.checkVisibility(active, key);
  };

  this.updateTopItem = (active) => {
    if (this.position && this.position[1] > 0) {
      this.topItem.classList.add(this.openClass);
    } else if (active) {
      this.topItem.classList.remove(this.openClass);
      this.topItem = active.parentNode;
    }
  };

  this.getElement = (x, y, z) => {
    const position = [x, y, z];
    let element = this.map;
    let index = 0;

    while (element[position[index]]) {
      element = element[position[index]];
      index += 1;
    }

    return element;
  };

  this.checkVisibility = (active, key) => {
    if (document.activeElement !== active) {
      this.moveFocus(key);
    }
  };
}

export default KeyboardNav;
