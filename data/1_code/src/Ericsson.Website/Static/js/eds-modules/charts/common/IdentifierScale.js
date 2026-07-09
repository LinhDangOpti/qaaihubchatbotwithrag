import * as d3 from 'd3';

export class IdentifierScale {

  /**
   * Common identifiers scale component
   * @param {Object} props - The properties of the identifier scale
   * @param {number} props.length - The length of the identifier scale
   * @param {function[]} props.identifiers - An array of d3 identifier functions
   */
  constructor(props){
    this.scale = [
      'diamond',
      'square',
      'triangle',
      'circle',
      'cross'
    ];
    this.length = props.length || this.scale.length;
    this.identifiers = props.identifiers || this._generateIdentifiersMatrix(this.length);
  }

  /**
   * Initialize the identifier scale
   */
  init() {
    this.identifierScale = d3
      .scaleOrdinal()
      .range(this.identifiers);
  }

  /**
   * Get the identifier scale
   * @returns {Function} - A d3 scale function to generate the identifiers
   */
  get() {
    return this.identifierScale;
  }

  /**
   * Set the identifier scale
   * @param {Function} scale - d3 scale function to generate the identifiers
   */
  set(scale) {
    this.identifierScale = scale;
  }

  /**
   * Get the identifier functions array
   * @return {Array} - An array containing the identifier objects
   */
  getIdentifiers() {
    return this.identifiers;
  }

  /**
   * Set the identifiers
   * @param {Array} identifiers - An array containing the identifier objects
   */
  setIdentifiers(identifiers) {
    this.identifiers = identifiers;
  }

  /**
   * Get the names of the identifier functions
   * @return {Array} - An array containing the names of the identifier functions
   */
  getIdentifierNames() {
    return this.identifiers.map(s => s.name);
  }

  /**
   * Generate the array containing the identifier objects
   * @param {number} length - The length of the array
   * @return {Array} identifiers - An array containing the identifier objects
   */
  _generateIdentifiersMatrix(length) {
    const matrix = [];
    for(let i = 0; i < length; i += 1){
      const identifier = this.scale[i % this.scale.length];
      matrix.push({
        name: identifier,
        draw: this[identifier].bind(this)
      });
    }
    return matrix;
  }

  /**
   * Generate a d3 diamond path
   * @return {d3.path} - A d3 diamond path
   */
  diamond() {
    const context = d3.path();
    const side = 7;
    const x = side / 2;
    const y = side / 2;
    context.moveTo((- x / 2), 0);
    context.lineTo(0, (- y / 2));
    context.lineTo((x / 2), 0);
    context.lineTo(0, (y / 2));
    context.closePath();
    return context;
  }

  /**
   * Generate a d3 square path
   * @return {d3.path} - A d3 square path
   */
  square() {
    const context = d3.path();
    const side = 6;
    const w = side / 2;
    context.rect((-w / 2), (-w / 2), w, w);
    return context;
  }

  /**
   * Generate a d3 triangle path
   * @return {d3.path} - A d3 triangle path
   */
  triangle() {
    const context = d3.path();
    const base = 6.5;
    const height = 6;
    const b = base / 2;
    const h = height / 2;
    context.moveTo((- b / 2), (- h / 2));
    context.lineTo((b / 2), (- h / 2));
    context.lineTo(0, (h / 2));
    context.closePath();
    return context;
  }

  /**
   * Generate a d3 circle path
   * @return {d3.path} - A d3 circle path
   */
  circle() {
    const context = d3.path();
    const radius = 3;
    const r = radius / 2;
    const tau = 2 * Math.PI;
    context.moveTo(r, 0);
    context.arc(0, 0, r, 0, tau);
    return context;
  }

  /**
   * Generate a d3 cross path
   * @return {d3.path} - A d3 cross path
   */
  cross() {
    const context = d3.path();
    const radius = 4.6;
    const width = 1;
    const r = radius / 2;
    const w = width / 2;
    context.moveTo(...this._rot(-w, r));
    context.lineTo(...this._rot(w, r));
    context.lineTo(...this._rot(w, w));
    context.lineTo(...this._rot(r, w));
    context.lineTo(...this._rot(r, -w));
    context.lineTo(...this._rot(w, -w));
    context.lineTo(...this._rot(w, -r));
    context.lineTo(...this._rot(-w, -r));
    context.lineTo(...this._rot(-w, -w));
    context.lineTo(...this._rot(-r, -w));
    context.lineTo(...this._rot(-r, w));
    context.lineTo(...this._rot(-w, w));
    context.closePath();
    return context;
  }

  /**
   * Rotate a point around a center positioned at [0, 0]
   * @param {number} x - The x coordinate for the point to be rotated
   * @param {number} y - The y coordinate for the point to be rotated
   * @param {number} [angle = 45] - The angle of rotation in degrees. Positive values rotate CW
   * @return {number[]} - An array containing the coordinates for the rotated poin
   */
  _rot(x, y, angle = 45) {
    const rads = angle * (Math.PI / 180);
    const rotX = (Math.cos(rads) * x) + (Math.sin(rads) * y);
    const rotY = (Math.cos(rads) * y) - (Math.sin(rads) * x);
    return [rotX, rotY];
  }

  /**
   * Generate a d3 line path
   * @return {d3.path} - A d3 line path
   */
  default() {
    const context = d3.path();
    context
      .moveTo(0, -1.5);
    context
      .lineTo(0, 1.5);
    return context;
  }
}
