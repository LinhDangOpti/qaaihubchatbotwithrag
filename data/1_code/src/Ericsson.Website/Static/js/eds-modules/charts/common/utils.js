import { colorTheme, oldColorTheme } from '../../const';

/**
 * Checks if chart data has values to display
 * @param {Object} data
 * @return {boolean} True if there is data to display
 */
export const hasValues = (data) => data && data.series && data.series.some((s) => s.values.length);

/**
 * Toggle chart and empty state box visibility
 * @param {HTMLElement} element
 * @param {boolean} showChart - When true the chart is visible, empty state is hidden
 */
export const toggleChartVisibility = (element, showChart) => {
  for (const childElem of element.children) {
    if (childElem.classList.contains('empty-state')) {
      childElem.style.display = showChart ? 'none' : '';
    } else {
      childElem.style.display = showChart ? '' : 'none';
    }
  }
};

export const getChartColorSchema = (colors, series) => {
  const colorScheme = [];
  const colorGroup = colors.split(',');
  const totalColors = 20;

  for (let i = 0; i < series.length; i++) {
    if (colorGroup[i] && colorTheme.indexOf(colorGroup[i].toUpperCase()) > -1) {
      colorScheme.push('color-data-' + (colorTheme.indexOf(colorGroup[i].toUpperCase()) + 1));
    } else {
      colorScheme.push('color-data-' + ((i + 1) % totalColors || totalColors));
    }
  }

  return colorScheme;
};
