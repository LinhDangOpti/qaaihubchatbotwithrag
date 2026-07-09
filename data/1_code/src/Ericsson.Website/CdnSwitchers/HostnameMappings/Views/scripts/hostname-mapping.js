const {
  useState,
  useEffect
} = window.React;
import DataTable from './DataTable.js';
import { getAllAsync } from './api.js';
import LoadingIcon from './LoadingIcon.js';
function MyApp() {
  const [message, setMessage] = useState('');
  const [rows, setRows] = useState([]);
  const [isLoading, setIsLoading] = useState(true);
  useEffect(() => {
    reloadAsync();
  }, []);
  async function reloadAsync() {
    setIsLoading(true);
    return getAllAsync().then(({
      data,
      isSuccess,
      message
    }) => {
      if (isSuccess) {
        setRows(data);
      }
      setMessage(message);
    }).finally(() => setIsLoading(false));
  }
  function cancelAddingNewRow() {
    setRows(rows.filter(x => x.id !== -1));
  }
  function handleAddRowClick() {
    const newHostMapping = {
      id: -1,
      fromHost: '',
      toHost: '',
      isActive: false
    };
    if (!rows.find(x => x.id === -1)) {
      setRows([...rows, newHostMapping]);
    }
  }
  return /*#__PURE__*/React.createElement(React.Fragment, null, /*#__PURE__*/React.createElement("h3", null, "Hostname mapping"), message && /*#__PURE__*/React.createElement("pre", null, message), isLoading && /*#__PURE__*/React.createElement(LoadingIcon, null), /*#__PURE__*/React.createElement(DataTable, {
    rows: rows,
    setIsLoading: setIsLoading,
    setMessage: setMessage,
    cancelAddingNewRow: cancelAddingNewRow,
    onRowDataChanged: reloadAsync
  }), /*#__PURE__*/React.createElement("div", null, /*#__PURE__*/React.createElement("button", {
    className: "btn btn-primary",
    onClick: handleAddRowClick
  }, "Add mapping")));
}
const container = document.getElementById('app');
const root = window.ReactDOM.createRoot(container);
root.render( /*#__PURE__*/React.createElement(MyApp, null));