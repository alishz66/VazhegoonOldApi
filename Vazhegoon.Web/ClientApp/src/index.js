import "bootstrap/dist/css/bootstrap.css";
import React from "react";
import ReactDOM from "react-dom/client";
import { BrowserRouter as Router, Route } from "react-router-dom";
import "mdbreact/dist/css/mdb.css";
import registerServiceWorker from "./registerServiceWorker";
import { Provider } from "react-redux";
import "react-awesome-button/dist/themes/theme-rickiest.css";
import store from "./store";
import AppWrapper from "./AppWrapper";

const baseUrl = document.getElementsByTagName("base")[0].getAttribute("href");
// const rootElement = document.getElementById('root');
const root = ReactDOM.createRoot(document.getElementById("root"));
root.render(
  <Provider store={store}>
    <Router basename={baseUrl}>
      <Route path="/" component={() => <AppWrapper />} />
    </Router>
  </Provider>
);
// ReactDOM.render(
//   <Provider store={store}>
//     <Router basename={baseUrl} >
//       <Route path="/" component={() => <AppWrapper />} />

//     </Router>
//   </Provider>,
// rootElement);

registerServiceWorker();
