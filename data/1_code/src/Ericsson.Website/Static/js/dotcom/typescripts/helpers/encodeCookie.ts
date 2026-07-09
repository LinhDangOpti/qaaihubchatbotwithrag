// third-party code so we don't need to check it
// @ts-nocheck

function cmp_reader(a: string, b ?: string) {
  this.rpl = function (e, c, d) {
    return e.split(c).join(d);
  };
  this.repeat = function (d) {
    var e = "";
    for (var c = 0; c < d; c++) {
      e += "0";
    }
    return e;
  };
  this.padLeft = function (c, d) {
    return this.repeat(Math.max(0, d)) + c;
  };
  this.base64toBits = function (h) {
    h = this.rpl(h, "%2B", "+");
    h = this.rpl(h, "%2F", "/");
    h = this.rpl(h, "-", "+");
    h = this.rpl(h, "_", "/");
    h = this.rpl(h, " ", "+");
    h = this.rpl(h, "%2B", "+");
    while (h.length % 4 !== 0) {
      h += "=";
    }
    var c;
    try {
      c = window.atob2(h);
    } catch (j) {
      try {
        c = window.atob(h);
      } catch (k) {
        c = "";
      }
    }
    var d = "";
    for (var g = 0; g < c.length; g++) {
      var e = c.charCodeAt(g).toString(2);
      d += this.padLeft(e, 8 - e.length);
    }
    return d;
  };
  this.read = function (c) {
    var d = this.cs.substring(0, c);
    this.cs = this.cs.substring(c, 99999999);
    return d;
  };
  this.readInt = function (c) {
    return parseInt(this.read(c), 2);
  };
  this.readIntFibo = function () {
    var c = this.cs.substring(0, this.cs.indexOf("11") + 2);
    if (c != "") {
      this.cs = this.cs.substring(c.length);
      return this.fibo.decode(c);
    } else {
      return "";
    }
  };
  this.readDate = function () {
    return new Date(this.readInt(36) * 100);
  };
  this.readLang = function () {
    return this.readString(2).toLowerCase();
  };
  this.readString = function (c) {
    var e = "";
    for (var d = 0; d < c; d++) {
      e += String.fromCharCode(this.readInt(6) + 65);
    }
    return e;
  };
  this.readBool = function () {
    return parseInt(this.read(1), 2) === 1;
  };
  this.readBitField = function (c) {
    var f = this.read(c);
    if (f === "") {
      return [];
    }
    f = f.split("");
    var d = [];
    for (var e = 0; e < c; e++) {
      if (parseInt(f[e]) === 1) {
        if (d.indexOf(e + 1) === -1) {
          d.push(e + 1);
        }
      }
    }
    return d;
  };
  this.readNBitField = function (e, d) {
    var c = [];
    for (var f = 1; f <= e; f++) {
      c.push(this.readInt(d));
    }
    return c;
  };
  this.readVarBitField = function () {
    var c = this.readInt(16);
    return this.readBitField(c);
  };
  this.readRange = function () {
    var f = this.readInt(12);
    var l = [];
    var h = 0;
    var k = 0;
    for (var g = 0; g < f; g++) {
      if (this.readBool()) {
        h = this.readInt(16);
        k = this.readInt(16);
      } else {
        h = this.readInt(16);
        k = h;
      }
      for (var d = h; d <= k; d++) {
        if (d < 1) {
          continue;
        }
        l.push(d);
      }
    }
    return l;
  };
  this.readRangeFibo = function () {
    var g = this.readInt(12);
    var m = [];
    var k = 0;
    var l = 0;
    var d = 0;
    for (var h = 0; h < g; h++) {
      if (this.readBool()) {
        k = this.readIntFibo() + d;
        l = k + this.readIntFibo();
      } else {
        k = this.readIntFibo() + d;
        l = k;
      }
      d = l;
      for (var f = k; f <= l; f++) {
        if (f < 1) {
          continue;
        }
        m.push(f);
      }
    }
    return m;
  };
  this.readOptimizedRange = function () {
    var c = this.readBool();
    if (c === true) {
      return this.readRangeFibo();
    } else {
      return this.readVarBitField();
    }
  };
  this.readOptimizedIntRange = function () {
    var c = this.readInt(16);
    var d = this.readBool();
    if (d === true) {
      return this.readRange();
    } else {
      return this.readBitField(c);
    }
  };
  this.readArrayOfRanges = function () {
    var d = this.readInt(12);
    var c = [];
    for (var f = 0; f < d; f++) {
      var e = this.readInt(6);
      var h = this.readInt(2);
      var g = this.readOptimizedIntRange();
      c.push({
        key: e,
        type: h,
        ids: g,
      });
    }
    return c;
  };
  this.readNArrayOfRanges = function (c, k) {
    var e = this.readInt(12);
    var d = [];
    for (var g = 0; g < e; g++) {
      var f = this.readInt(c);
      var j = this.readInt(k);
      var h = this.readOptimizedRange();
      d.push({
        key: f,
        type: j,
        ids: h,
      });
    }
    return d;
  };
  if (typeof b === "string" && b !== "") {
    this.cs = b;
  } else {
    this.cs = this.base64toBits(a);
  }
}

export { cmp_reader as encodeConsentManagerCookie }
