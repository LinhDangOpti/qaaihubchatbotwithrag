const {
  useState,
  useEffect
} = window.React;
function MyApp() {
  const [message, setMessage] = useState('');
  const [rows, setRows] = useState([]);
  const [count, setCount] = useState(0);
  const [currentCount, setCurrentCount] = useState(0);
  const [isLoading, setLoading] = useState(false);
  useEffect(() => {
    fetch('/CleanFilesUploadedViaForms/Get', {
      method: 'GET'
    }).then(handleFetchResponse).then(({
      item1,
      item2,
      item3
    }) => {
      if (item3.isSuccess) {
        item3.data.forEach(element => {
          element.isSelected = false;
        });
        setRows(item3.data);
        setMessage(item3.message);
        setCount(item1);
        setCurrentCount(item2);
      } else {
        setMessage('');
        setCount(0);
      }
    }).catch(handleFetchError);
  }, []);
  function handleFetchResponse(response) {
    const contentType = response.headers.get('content-type');
    if (!contentType || !contentType.includes('application/json')) {
      throw new TypeError('Oops, we haven\'t got JSON!');
    }
    return response.json();
  }
  function handleFetchError(error) {
    setMessage(error);
  }
  function onSelectAllClick() {
    const isSelectingAll = !rows.find(x => !x.isSelected);
    setRows(rows.map(row => ({
      ...row,
      isSelected: !isSelectingAll
    })));
  }
  function onToggleRowSelect(id) {
    setRows(rows.map(row => {
      if (row.id !== id) {
        return row;
      }
      return {
        ...row,
        isSelected: !row.isSelected
      };
    }));
  }
  function onDeleteSelectedFilesClick() {
    if (currentCount > 0) {
      const formData = {
        SelectedIds: rows.filter(x => x.isSelected).map(row => row.id)
      };
      if (confirm('This action is can not be cancelled. Are you sure you want to continue deleting selected files uploaded via forms?')) {
        setLoading(true);
        fetch('/CleanFilesUploadedViaForms/DeleteMedias', {
          method: 'POST',
          headers: {
            'content-type': 'application/json'
          },
          body: JSON.stringify(formData)
        }).then(handleFetchResponse).then(({
          isSuccess,
          message
        }) => {
          if (isSuccess) {
            setMessage('Our system has received your request for delete files uploaded via forms. This process will take a while. The result will be sent to your email once completed.');
          } else {
            setMessage(message);
          }
        }).catch(handleFetchError);
      }
    }
  }
  function onDeleteAllFilesClick() {
    if (count > 0) {
      if (confirm('This action is can not be cancelled. Are you sure you want to continue deleting all files uploaded via forms?')) {
        setLoading(true);
        fetch('/CleanFilesUploadedViaForms/DeleteAllMediasUploadedViaForm', {
          method: 'GET'
        }).then(handleFetchResponse).then(({
          isSuccess,
          message
        }) => {
          if (isSuccess) {
            setMessage('Our system has received your request for delete all files uploaded via forms. This process will take a while. The result will be sent to your email once completed.');
          } else {
            setMessage(message);
          }
        }).catch(handleFetchError);
      }
    }
  }
  function onExportAllFilesClick() {
    if (count > 0) {
      if (confirm('Are you sure you want to continue exporting all files uploaded via forms?')) {
        setLoading(true);
        fetch('/CleanFilesUploadedViaForms/ExportAllMediasUploadedViaForm', {
          method: 'GET'
        }).then(handleFetchResponse).then(({
          isSuccess,
          message
        }) => {
          if (isSuccess) {
            setMessage('Our system has received your request for export all files uploaded via forms. This process will take a while. The result will be sent to your email once completed.');
          } else {
            setMessage(message);
          }
        }).catch(handleFetchError);
      }
    }
  }
  return /*#__PURE__*/React.createElement(React.Fragment, null, /*#__PURE__*/React.createElement("h3", null, "(", currentCount, ") files on total of (", count, ") files uploaded via forms"), message && /*#__PURE__*/React.createElement("pre", null, message), /*#__PURE__*/React.createElement("div", {
    class: "row"
  }, /*#__PURE__*/React.createElement("form", {
    className: "col-auto g-3"
  }, /*#__PURE__*/React.createElement("button", {
    type: "button",
    className: "btn btn-primary mb-3",
    onClick: onExportAllFilesClick,
    disabled: !(count > 0) || isLoading
  }, "Export all files uploaded via forms")), /*#__PURE__*/React.createElement("form", {
    className: "col-auto g-3"
  }, /*#__PURE__*/React.createElement("button", {
    type: "button",
    className: "btn btn-primary mb-3 btn-danger",
    onClick: onDeleteSelectedFilesClick,
    disabled: !rows.find(x => x.isSelected) || isLoading
  }, "Delete selected files")), /*#__PURE__*/React.createElement("form", {
    className: "col-auto g-3"
  }, /*#__PURE__*/React.createElement("button", {
    type: "button",
    className: "btn btn-primary mb-3 btn-danger",
    onClick: onDeleteAllFilesClick,
    disabled: !(count > 0) || isLoading
  }, "Delete all files uploaded via form"))), /*#__PURE__*/React.createElement(DataTable, {
    rows: rows,
    onSelectAllClick: onSelectAllClick,
    onToggleRowSelect: onToggleRowSelect
  }));
}
function DataTable({
  rows,
  onSelectAllClick,
  onToggleRowSelect
}) {
  const isSelectAll = !rows.find(x => !x.isSelected);
  return /*#__PURE__*/React.createElement("div", null, /*#__PURE__*/React.createElement("table", {
    className: "table"
  }, /*#__PURE__*/React.createElement("thead", null, /*#__PURE__*/React.createElement("tr", null, /*#__PURE__*/React.createElement("th", {
    scope: "col",
    width: "200"
  }, /*#__PURE__*/React.createElement("div", {
    className: "form-check"
  }, /*#__PURE__*/React.createElement("label", {
    className: "form-check-label"
  }, /*#__PURE__*/React.createElement("input", {
    className: "form-check-input",
    type: "checkbox",
    checked: isSelectAll,
    onChange: onSelectAllClick
  }), "Select/Deselect all files on this page"))), /*#__PURE__*/React.createElement("th", {
    scope: "col"
  }, "Id"), /*#__PURE__*/React.createElement("th", {
    scope: "col"
  }, "Name"), /*#__PURE__*/React.createElement("th", {
    scope: "col"
  }, "Type"), /*#__PURE__*/React.createElement("th", {
    scope: "col"
  }, "File Extension"), /*#__PURE__*/React.createElement("th", {
    scope: "col"
  }, "Picked By"), /*#__PURE__*/React.createElement("th", {
    scope: "col"
  }, "Picked Date"), /*#__PURE__*/React.createElement("th", {
    scope: "col"
  }, "Edit Link"), /*#__PURE__*/React.createElement("th", {
    scope: "col"
  }, "Link"), /*#__PURE__*/React.createElement("th", {
    scope: "col"
  }, "Site"))), /*#__PURE__*/React.createElement("tbody", null, rows.map(row => /*#__PURE__*/React.createElement("tr", {
    key: row.id
  }, /*#__PURE__*/React.createElement("th", {
    scope: "row"
  }, /*#__PURE__*/React.createElement("div", {
    className: "form-check",
    style: {
      textAlign: 'center'
    }
  }, /*#__PURE__*/React.createElement("input", {
    className: "form-check-input",
    type: "checkbox",
    checked: row.isSelected,
    onChange: () => onToggleRowSelect(row.id)
  }))), /*#__PURE__*/React.createElement("td", null, row.id), /*#__PURE__*/React.createElement("td", null, row.name), /*#__PURE__*/React.createElement("td", null, row.type), /*#__PURE__*/React.createElement("td", null, row.fileExtension), /*#__PURE__*/React.createElement("td", null, row.uploadBy), /*#__PURE__*/React.createElement("td", null, row.uploadedDate), /*#__PURE__*/React.createElement("td", null, /*#__PURE__*/React.createElement("a", {
    href: row.editLink,
    target: "_blank",
    rel: "noopener noreferrer"
  }, "Edit Link")), /*#__PURE__*/React.createElement("td", null, /*#__PURE__*/React.createElement("a", {
    href: row.link,
    target: "_blank",
    rel: "noopener noreferrer"
  }, "Link")), /*#__PURE__*/React.createElement("td", null, row.site))))));
}
const container = document.getElementById('app');
const root = window.ReactDOM.createRoot(container);
root.render( /*#__PURE__*/React.createElement(MyApp, null));