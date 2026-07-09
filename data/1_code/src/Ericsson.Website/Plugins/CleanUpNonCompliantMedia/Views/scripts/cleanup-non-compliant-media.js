const {
  useState,
  useEffect
} = window.React;
function MyApp() {
  const [message, setMessage] = useState('');
  const [rows, setRows] = useState([]);
  const [count, setCount] = useState(0);
  useEffect(() => {
    fetch('/CleanUpNonCompliantMedia/Get', {
      method: 'GET'
    }).then(handleFetchResponse).then(({
      data,
      isSuccess,
      message
    }) => {
      if (isSuccess) {
        data.forEach(element => {
          element.isSelected = false;
        });
        setRows(data);
        setMessage('');
        setCount(data.length);
      } else {
        setMessage(message);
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
  function onSubmitClick() {
    if (count > 0) {
      const formData = {
        SelectedIds: rows.filter(x => x.isSelected).map(row => row.id)
      };
      if (confirm('This action is can not be cancelled. Are you sure you want to continue deleting all videos without references?')) {
        fetch('/CleanUpNonCompliantMedia/DeleteVideos', {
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
            setMessage('Our system has received your request for delete all videos without references. This process will take a while. The result will be sent to your email once completed.');
          } else {
            setMessage(message);
          }
        }).catch(handleFetchError);
      }
    }
  }
  return /*#__PURE__*/React.createElement(React.Fragment, null, /*#__PURE__*/React.createElement("h3", null, "All Videos In Assets Without References (", count, ")"), message && /*#__PURE__*/React.createElement("pre", null, message), /*#__PURE__*/React.createElement("form", {
    className: "row g-3"
  }, /*#__PURE__*/React.createElement("div", {
    className: "col-auto"
  }, /*#__PURE__*/React.createElement("button", {
    type: "button",
    className: "btn btn-primary mb-3 btn-danger",
    onClick: onSubmitClick,
    disabled: !rows.find(x => x.isSelected)
  }, "Delete videos"))), /*#__PURE__*/React.createElement(DataTable, {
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
  }), "Select/Deselect all"))), /*#__PURE__*/React.createElement("th", {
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
    href: row.url,
    target: "_blank",
    rel: "noopener noreferrer"
  }, "Link")), /*#__PURE__*/React.createElement("td", null, row.site))))));
}
const container = document.getElementById('app');
const root = window.ReactDOM.createRoot(container);
root.render( /*#__PURE__*/React.createElement(MyApp, null));