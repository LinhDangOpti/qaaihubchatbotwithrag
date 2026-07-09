import * as d3 from 'd3';

export class Helper{
    

  /**
   * Custom function: Extract numbers from a string (XX/YY/ZZ)
   */

  static extractValue(value) {
    let val = 0,
      valArr = [],
      err = null,
      errMax = null,
      errMin = null;

    if (!isNaN(value)) {
      val = parseFloat(value);
    } else if (typeof value === 'string' && value.includes('/')) {
      valArr = value.split('/').map(num => parseFloat(num.trim())).filter(num => !isNaN(num));

      if (valArr.length >= 1) 
        val = valArr[0];

      if (valArr.length == 2){
        err = valArr[1] < 0 || isNaN(valArr[1]) ? 0 : valArr[1];
        // errMax = err / 2;
        // errMin = err / 2;
      }else if (valArr.length >= 2) {
        err = null;
        errMax = valArr[1] < 0 || isNaN(valArr[1]) ? 0 : valArr[1];
        errMin = valArr[2] < 0 || isNaN(valArr[2]) ? 0 : valArr[2];
      }
    }

    return {
      mainValue: val,
      errorValue: err,
      errorMax: errMax,
      errorMin: errMin
    };
  }

  /**
   * Custom function: Break text into new line if label is too long
   */

  static breakTextIntoLines(text, width, transform = false) {
    text.each(function() {
      let text = d3.select(this),
          words = text.text().split(/\s+/).reverse(),
          word,
          line = [],
          lineNumber = 0,
          lineHeight = 1.2,
          i = 0,
          baseline = -14,
          xT = 3,
          y = text.attr("y"),
          tspan = text.text(null).append("text").attr("x", 0).attr("y", y);
      
      while (word = words.pop()) {
        line.push(word);
        tspan.text(line.join(" "));
        if (tspan.node().getComputedTextLength() > width) {
          line.pop();
          tspan.text(line.join(" "));
          line = [word];
          tspan = text.append("text")
            .attr("x", 0)
            .attr("y", baseline + 16 * (i+1))
            .text(word);
          i++;
        }
      }
      if(transform) text.attr('transform', 'translate(-5,' + (-14 * i) + ')');
      else text.attr('transform', 'translate(3,' + (-14 * i) + ')');
    });
  }
}