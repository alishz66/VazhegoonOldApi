import { msg_ShowMessage, actionType_pageHeader, LOGIN_USER, LOGOUT_USER, msg_HideMessage, setUserCoins, actionType_setUserWinPoints, actionType_setUserCoins, actionType_setUserAuthChecked } from "../constants/action-types";

const initialState = {
  msg_isShow: false,
  msg_messages: [],
  msg_messageType: '',
  pgHeader: '',
  currentUser: {},
  userCoins: 0,
  userAuthChecked : false,
  userPoints: 0
};
function rootReducer(state = initialState, action) {
  if (action.type === msg_ShowMessage) {
    return Object.assign({}, state, {
      msg_messages: action.payload.messages,
      msg_isShow: action.payload.isShow,
      msg_messageType: action.payload.messageType
    });
  }
  if (action.type === msg_HideMessage) {
    return Object.assign({}, state, {
      msg_isShow: false,
    });
  }
  if (action.type === actionType_pageHeader) {
    return Object.assign({}, state, {
      pgHeader: action.payload.pgHeader
    });
  }
  if (action.type === actionType_setUserCoins) {
    return Object.assign({}, state, {
      userCoins: action.payload
    });
  }

  if (action.type === actionType_setUserWinPoints) {
    return Object.assign({}, state, {
      userPoints: action.payload
    });
  }

  if (action.type === actionType_setUserAuthChecked) {
    return Object.assign({}, state, {
      userAuthChecked: action.payload
    });
  }
  if (action.type === LOGIN_USER) {
    return Object.assign({}, state, {
      currentUser: action.payload
    });
  }
  if (action.type === LOGOUT_USER) {
    return Object.assign({}, state, {
      currentUser: {}
    });
  }
  return state;
};
export default rootReducer;