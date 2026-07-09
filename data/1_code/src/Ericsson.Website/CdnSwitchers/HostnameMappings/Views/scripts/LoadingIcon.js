export default function LoadingIcon() {
  return /*#__PURE__*/React.createElement("div", {
    className: "loading-background",
    style: {
      'position': 'absolute',
      'background': 'rgba(255,255,255,0.8)',
      'top': '0',
      'left': '0',
      'bottom': 0,
      right: 0,
      'zIndex': '9',
      'display': 'flex',
      'justifyContent': 'center',
      'alignItems': 'center'
    }
  }, /*#__PURE__*/React.createElement("div", {
    className: "spinner-border mb-2",
    role: "status"
  }, /*#__PURE__*/React.createElement("span", {
    className: "visually-hidden"
  }, "Loading...")));
}