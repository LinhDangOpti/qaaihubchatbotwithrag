const {
  useState,
  useEffect
} = window.React;
function MyApp() {
  const [message, setMessage] = useState('Loading...');
  const [rows, setRows] = useState([]);
  const [count, setCount] = useState(0);
  const [isLoading, setLoading] = useState(false);
  // const [availableCount, setAvailableCount] = useState(0);

  useEffect(() => {
    fetch('/CleanupQbankMedia/Get', {
      method: 'GET'
    }).then(handleFetchResponse).then(({
      item1,
      item2
    }) => {
      if (item1.isSuccess) {
        item1.data.forEach(element => {
          element.isSelected = false;
        });
        setRows(item1.data);
        if (item1.data.length === 0) {
          setMessage("Should import valid excel file from Site setting or have no origin qbanks media in excel were used in CMS system ");
        } else {
          let displayMessage = "Loaded data " + item1.message;
          if (item2.length > 0) {
            let listIdsNotUse = '';
            item2.forEach(function (entry) {
              listIdsNotUse = listIdsNotUse + ", " + entry;
            });
            const messageOriginQbankNotUse = "Have (" + item2.length + ") origin qbanks not use: " + listIdsNotUse.replace(/(^,)|(,$)/g, "") + "";
            displayMessage = displayMessage + ", " + messageOriginQbankNotUse;
            setMessage(displayMessage);
          } else {
            setMessage(displayMessage);
          }
        }
        setCount(item1.data.length);
        //   setAvailableCount(item1.data.filter(row => !row.disabled).length);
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
    //  const availableRecords = rows.filter(x => !x.disabled);
    const isSelectAll = !rows.find(x => !x.isSelected);
    setRows(rows.map(row => {
      /*          if (row.disabled) {
                    return row;
                } else {*/
      return {
        ...row,
        isSelected: !isSelectAll
      };
      //   }
    }));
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
  function onDeleteSelectedMediasClick() {
    // const availableRows = rows.filter(x => !x.disabled);
    if (count > 0) {
      const formData = {
        SelectedIds: rows.filter(x => x.isSelected).map(row => row.id)
      };
      if (confirm('This action is can not be cancelled. Are you sure you want to continue deleting selected Qbank media from assets?')) {
        setLoading(true);
        fetch('/CleanupQbankMedia/DeleteQbankMedia', {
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
            setMessage('Our system has received your request for delete Qbank media from assets. This process will take a while. The result will be sent to your email once completed.');
          } else {
            setMessage(message);
          }
        }).catch(handleFetchError);
      }
    }
  }
  return /*#__PURE__*/React.createElement(React.Fragment, null, /*#__PURE__*/React.createElement("h3", null, "(", count, ") Qbank media in assets"), /*#__PURE__*/React.createElement("pre", null, message), /*#__PURE__*/React.createElement("div", {
    className: "row"
  }, /*#__PURE__*/React.createElement("form", {
    className: "col-auto g-3"
  }, /*#__PURE__*/React.createElement("button", {
    type: "button",
    className: "btn btn-primary mb-3 btn-danger",
    onClick: onDeleteSelectedMediasClick,
    disabled: !rows.find(x => x.isSelected) || isLoading
  }, "Delete selected Qbank media"))), /*#__PURE__*/React.createElement(DataTable, {
    rows: rows,
    onSelectAllClick: onSelectAllClick,
    onToggleRowSelect: onToggleRowSelect,
    isLoading: isLoading
  }));
}
function DataTable({
  rows,
  onSelectAllClick,
  onToggleRowSelect,
  isLoading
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
    disabled: isLoading,
    onChange: onSelectAllClick
  }), "Select/Deselect all Qbank media on this page"))), /*#__PURE__*/React.createElement("th", {
    scope: "col"
  }, "CMSMediaId"), /*#__PURE__*/React.createElement("th", {
    scope: "col"
  }, "Name"), /*#__PURE__*/React.createElement("th", {
    scope: "col"
  }, "MediaType"), /*#__PURE__*/React.createElement("th", {
    scope: "col"
  }, "QbankMediaId"), /*#__PURE__*/React.createElement("th", {
    scope: "col"
  }, "QbankObjectId"), /*#__PURE__*/React.createElement("th", {
    scope: "col"
  }, "CMSMediaEditLink"), /*#__PURE__*/React.createElement("th", {
    scope: "col"
  }, "CMSMediaViewLink"))), /*#__PURE__*/React.createElement("tbody", null, rows.map(row => /*#__PURE__*/React.createElement(React.Fragment, null, /*#__PURE__*/React.createElement("tr", {
    key: row.id
  }, /*#__PURE__*/React.createElement("th", {
    scope: "row"
  }, /*#__PURE__*/React.createElement("div", {
    className: "form-check",
    style: {
      textAlign: 'center'
    }
  }, /*#__PURE__*/React.createElement("input", {
    disabled: row.disabled || isLoading,
    className: "form-check-input",
    type: "checkbox",
    checked: row.isSelected,
    onChange: () => onToggleRowSelect(row.id)
  }))), /*#__PURE__*/React.createElement("td", null, row.id), /*#__PURE__*/React.createElement("td", null, row.name), /*#__PURE__*/React.createElement("td", null, row.type), /*#__PURE__*/React.createElement("td", null, row.qbankMediaId), /*#__PURE__*/React.createElement("td", null, row.qbankObjectId), /*#__PURE__*/React.createElement("td", null, /*#__PURE__*/React.createElement("a", {
    href: row.editLink,
    target: "_blank",
    rel: "noopener noreferrer"
  }, "Edit Link")), /*#__PURE__*/React.createElement("td", null, /*#__PURE__*/React.createElement("a", {
    href: row.url,
    target: "_blank",
    rel: "noopener noreferrer"
  }, "Link"))), row.listContentRefs.length > 0 && /*#__PURE__*/React.createElement(React.Fragment, null, /*#__PURE__*/React.createElement("tr", null, /*#__PURE__*/React.createElement("td", {
    colSpan: "7"
  }, /*#__PURE__*/React.createElement("table", {
    className: "table"
  }, /*#__PURE__*/React.createElement("thead", null, /*#__PURE__*/React.createElement("tr", null, /*#__PURE__*/React.createElement("th", {
    scope: "col"
  }, "Block/PageId"), /*#__PURE__*/React.createElement("th", {
    scope: "col"
  }, "Block/PageName"), /*#__PURE__*/React.createElement("th", {
    scope: "col"
  }, "Block/PageType"), /*#__PURE__*/React.createElement("th", {
    scope: "col"
  }, "Block/PageEditLink"), /*#__PURE__*/React.createElement("th", {
    scope: "col"
  }, "PageLink"))), /*#__PURE__*/React.createElement("tbody", null, row.listContentRefs.map(row2 => /*#__PURE__*/React.createElement("tr", {
    key: row2.id
  }, /*#__PURE__*/React.createElement("td", null, row2.id), /*#__PURE__*/React.createElement("td", null, row2.name), /*#__PURE__*/React.createElement("td", null, row2.type), /*#__PURE__*/React.createElement("td", null, /*#__PURE__*/React.createElement("a", {
    href: row2.editLink,
    target: "_blank",
    rel: "noopener noreferrer"
  }, "Edit Link")), row2.url !== "" ? /*#__PURE__*/React.createElement(React.Fragment, null, /*#__PURE__*/React.createElement("td", null, /*#__PURE__*/React.createElement("a", {
    href: row2.url,
    target: "_blank",
    rel: "noopener noreferrer"
  }, "Link"))) : /*#__PURE__*/React.createElement(React.Fragment, null, /*#__PURE__*/React.createElement("td", null, row2.pagesUrlRefs.length > 1 ? row2.pagesUrlRefs.map((row3, index) => /*#__PURE__*/React.createElement("a", {
    key: index,
    href: row3,
    target: "_blank",
    rel: "noopener noreferrer"
  }, "Link,\xA0")) : row2.pagesUrlRefs.map((row3, index) => /*#__PURE__*/React.createElement("a", {
    key: index,
    href: row3,
    target: "_blank",
    rel: "noopener noreferrer"
  }, "Link"))))))))))))))));
}
const container = document.getElementById('app');
const root = window.ReactDOM.createRoot(container);
root.render( /*#__PURE__*/React.createElement(MyApp, null));