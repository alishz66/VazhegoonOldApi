import axios from "axios";
Object.defineProperty(exports, "__esModule", {
  value: true,
});

var _createClass = (function () {
  function defineProperties(target, props) {
    for (var i = 0; i < props.length; i++) {
      var descriptor = props[i];
      descriptor.enumerable = descriptor.enumerable || false;
      descriptor.configurable = true;
      if ("value" in descriptor) descriptor.writable = true;
      Object.defineProperty(target, descriptor.key, descriptor);
    }
  }
  return function (Constructor, protoProps, staticProps) {
    if (protoProps) defineProperties(Constructor.prototype, protoProps);
    if (staticProps) defineProperties(Constructor, staticProps);
    return Constructor;
  };
})();

function _classCallCheck(instance, Constructor) {
  if (!(instance instanceof Constructor)) {
    throw new TypeError("Cannot call a class as a function");
  }
}

// const axios = require("axios");
var redux = require("react-redux");
var Message = require("../components/BaseComponent/Message");
var ReactDom = require("react-dom");
var MessageBox = require("../components/BaseComponent/MessageBox").default;

function showMsg(msg) {
  console.log(msg);
  ReactDom.render(
    Message.ShowMessage({ messageType: "Error", messages: [msg] }),
    rootElement
  );
}
function showMsgValidation(msg) {
  var result = [];
  for (var i in msg) result.push([msg[i]]);
  console.log(result);
  ReactDom.render(
    Message.ShowMessage({ messageType: "Error", messages: result }),
    rootElement
  );
}

function kebabCaseToCamel(str) {
  return str.replace(/(\-\w)/g, function (matches) {
    return matches[1].toUpperCase();
  });
}

const rootElement = document.getElementById("apiMsg");
var API = (function () {
  function API(_ref) {
    var url = _ref.url;

    _classCallCheck(this, API);

    this.url = url;
    this.endpoints = {};
  }
  /**
   * Create and store a single entity's endpoints
   * @param {A entity Object} entity
   */

  _createClass(API, [
    {
      key: "createEntity",
      value: function createEntity(entity) {
        /**
         * If there is a - in the entity.name, then change it
         * to camelCase. E.g
         * ```
         * myApi.createEntity({ name : 'foo-bar'})
         * myApi.endpoints.fooBar.getAll(...)
         */

        var name = kebabCaseToCamel(entity.name);
        this.endpoints[name] = this.createBasicCRUDEndpoints(entity);
      },
    },
    {
      key: "createEntities",
      value: function createEntities(arrayOfEntity) {
        arrayOfEntity.forEach(this.createEntity.bind(this));
      },
      /**
       * Create the basic endpoints handlers for CRUD operations
       * @param {A entity Object} entity
       */
    },
    {
      key: "createBasicCRUDEndpoints",
      value: function createBasicCRUDEndpoints(_ref2) {
        var name = _ref2.name;
        axios.interceptors.request.use(function (config) {
          if (localStorage.token) {
            const token = "Bearer " + localStorage.token;
            config.headers.Authorization = token;
          }

          return config;
        });
        var endpoints = {};

        var resourceURL = this.url + "/" + name;
        function handleError(error) {
          if (error) {
            if (typeof error === "string") MessageBox.showError(error);
            else if (error.response) {
              if (
                error.response.data &&
                typeof error.response.data === "string"
              )
                MessageBox.showError(error.response.data);
              else if (error.response.data.errors != undefined)
                MessageBox(error.response.data.errors);
              else MessageBox(error.response.data.Message);
            } else if (error.request) {
              console.error(error.request);
            } else {
              console.error("Error", error.message);
            }
          }
        }
        endpoints.getAll = function (_ref3, methodName) {
          var _methodName = "";
          if (methodName !== undefined) _methodName = "/" + methodName;
          var _ref3$params = _ref3.params,
            params = _ref3$params === undefined ? {} : _ref3$params;
          var config =
            arguments.length > 2 && arguments[2] !== undefined
              ? arguments[2]
              : {};
          console.log(resourceURL + _methodName);
          return axios
            .get(resourceURL + _methodName, { params: params }, config)
            .catch((error) => {
              handleError(error);
              return Promise.reject(error);
            });
        };

        endpoints.getOne = function (_ref4) {
          var id = _ref4.id;
          var config =
            arguments.length > 1 && arguments[1] !== undefined
              ? arguments[1]
              : {};
          return axios.get(resourceURL + "/" + id, config);
        };

        endpoints.create = function (toCreate) {
          var config =
            arguments.length > 1 && arguments[1] !== undefined
              ? arguments[1]
              : {};
          return axios.post(resourceURL, toCreate, config).catch((error) => {
            handleError(error);
            return Promise.reject(error);
          });
        };

        endpoints.post = function (toPost, methodName) {
          var _methodName = "";
          if (methodName !== undefined) _methodName = "/" + methodName;
          var config =
            arguments.length > 2 && arguments[2] !== undefined
              ? arguments[2]
              : {};
          console.log(resourceURL + _methodName);
          return axios
            .post(resourceURL + _methodName, toPost, config)
            .catch((error) => {
              handleError(error);
              return Promise.reject(error);
            });
        };

        endpoints.update = function (toUpdate) {
          var config =
            arguments.length > 1 && arguments[1] !== undefined
              ? arguments[1]
              : {};
          return axios
            .put(resourceURL + "/" + toUpdate.id, toUpdate, config)
            .catch((error) => {
              handleError(error);
              return Promise.reject(error);
            });
        };

        endpoints.patch = function (_ref5, toPatch) {
          var id = _ref5.id;
          var config =
            arguments.length > 2 && arguments[2] !== undefined
              ? arguments[2]
              : {};
          return axios.patch(resourceURL + "/" + id, toPatch, config);
        };

        endpoints.delete = function (_ref6) {
          var id = _ref6.id;
          var config =
            arguments.length > 1 && arguments[1] !== undefined
              ? arguments[1]
              : {};
          return axios.delete(resourceURL + "/" + id, config).catch((error) => {
            handleError(error);
            return Promise.reject(error);
          });
        };

        return endpoints;
      },
    },
  ]);

  return API;
})();

export default API;
