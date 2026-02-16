import { msg_ShowMessage, actionType_pageHeader, LOGIN_USER, LOGOUT_USER, msg_HideMessage, actionType_setUserCoins, actionType_setUserWinPoints, actionType_setUserAuthChecked } from "../constants/action-types";
import API from "../baseJs/API";
const VZApi = new API({ url: '/api' });

// export function showMessage(payload) {
//     return { type: msg_ShowMessage, payload };
// };
//salam baraye test
export const showMessage = (payload) => dispatch => {
    dispatch(hideMessage()).then(() => {
        dispatch({
            type: msg_ShowMessage,
            payload
        })
    })
}
export const hideMessage = () => dispatch => {
    dispatch({
        type: msg_HideMessage
    })
    return Promise.resolve()
}

export function setPageHeader(payload) {
    return { type: actionType_pageHeader, payload };
};

export const loginUser = (payload) => dispatch => {
    dispatch(act_setUserCoins(payload.coin));
    dispatch(act_setUserWinPoints(payload.winPoint));
    dispatch({ type: LOGIN_USER, payload });
};

export function act_setUserCoins(payload) {
    return { type: actionType_setUserCoins, payload };
};
export function act_setUserWinPoints(payload) {
    return { type: actionType_setUserWinPoints, payload };
};

export function act_setUserAuthChecked(payload) {
    return { type: actionType_setUserAuthChecked, payload };
};

export const logoutUser = () => ({
    type: LOGOUT_USER
})

export function getProfileFetch() {
    VZApi.createEntity({ name: 'user' });
    return function (dispatch) {
        const token = localStorage.token;
        if (token) {
            return VZApi.endpoints.user.getAll({}, 'profile', { headers: { 'Authorization': "bearer " + token } })
                .then((dt) => {
                    var data = dt.data;
                    dispatch(loginUser(data));
                    dispatch(act_setUserCoins(data.coin));
                    dispatch(act_setUserWinPoints(data.winPoint));
                    dispatch(act_setUserAuthChecked(true));
                }).catch((err, i) => {
                    localStorage.removeItem("token");
                    dispatch(act_setUserAuthChecked(true));
                });
        }
    }
}