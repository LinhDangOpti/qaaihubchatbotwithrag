import Row from './Row.js';
function DataTable({
  rows,
  setIsLoading,
  setMessage,
  cancelAddingNewRow,
  onRowDataChanged
}) {
  return /*#__PURE__*/React.createElement("div", null, /*#__PURE__*/React.createElement("table", {
    className: "table table-bordered"
  }, /*#__PURE__*/React.createElement("thead", null, /*#__PURE__*/React.createElement("tr", null, /*#__PURE__*/React.createElement("th", {
    scope: "col"
  }, "Id"), /*#__PURE__*/React.createElement("th", {
    scope: "col"
  }, "From Host"), /*#__PURE__*/React.createElement("th", {
    scope: "col"
  }, "To Host"), /*#__PURE__*/React.createElement("th", {
    scope: "col"
  }, "Active"), /*#__PURE__*/React.createElement("th", {
    scope: "col"
  }, "Last Modified At"), /*#__PURE__*/React.createElement("th", {
    scope: "col"
  }, "Last Modified By"), /*#__PURE__*/React.createElement("th", {
    scope: "col"
  }, "Action"))), /*#__PURE__*/React.createElement("tbody", null, rows.map(row => /*#__PURE__*/React.createElement(Row, {
    key: row.id,
    dataSource: row,
    setIsLoading: setIsLoading,
    setMessage: setMessage,
    cancelAddingNewRow: cancelAddingNewRow,
    onRowDataChanged: onRowDataChanged
  })))));
}
export default DataTable;