import React, { Component } from 'react';
import { BrowserRouter as Router, Route, Redirect } from 'react-router-dom'
import styles from './login.module.css'
import { connect } from "react-redux";
import $ from 'jquery';
import API from '../../baseJs/API';
import { loginUser, showMessage, hideMessage } from '../../actions';
import BlockUi from 'react-block-ui';
import classNames from 'classnames'
import 'react-block-ui/style.css';
import Home from '../Home';
import MessageContainer from '../BaseComponent/MessageContainer';
import { enumMessageType } from '../../constants/action-types';

const VazhegoonApi = new API({ url: '/api' });
const addEnterKeyPress = (arg, arg1) => {
    $(arg).each(function (i, elm) {
        $(elm).keypress(function (e) {
            if (window.event) {
                e = window.event;
            }
            if (e.keyCode == 13) {
                var targetType = e.originalTarget ? e.originalTarget.type.toLowerCase() : e.srcElement == undefined ? e.target.tagName.toLowerCase() : e.srcElement.tagName.toLowerCase();
                if (targetType != "textarea") {
                    try {
                        e.preventDefault();
                    } catch (e) { }
                    try {
                        e.stopPropagation();
                    }
                    catch (e) { }
                    arg1(elm);
                }
            }
        });
    });
}

const validateForm = (arg) => {
    $(".notValid").removeClass("notValid");
    var res = { isValid: true, msg: [] };
    $(arg).find("[required]").each(function (idx, elm) {
        console.log($(elm).val());
        if ($(elm).val().trim() == "") {
            if (res.isValid)
                res.msg.push("فیلد های قرمز رنگ باید تکمیل شوند");
            res.isValid = false;
            $(elm).next().addClass("notValid");
        }
    });
    var regMobile = RegExp(/^(\+98|0)?9\d{9}$/g);
    var regEmail = RegExp(/^(("[\w-\s]+")|([\w-]+(?:\.[\w-]+)*)|("[\w-\s]+")([\w-]+(?:\.[\w-]+)*))(@((?:[\w-]+\.)*\w[\w-]{0,66})\.([a-z]{2,6}(?:\.[a-z]{2})?)$)|(@\[?((25[0-5]\.|2[0-4][0-9]\.|1[0-9]{2}\.|[0-9]{1,2}\.))((25[0-5]|2[0-4][0-9]|1[0-9]{2}|[0-9]{1,2})\.){2}(25[0-5]|2[0-4][0-9]|1[0-9]{2}|[0-9]{1,2})\]?$)/g)
    var mobile = $("#txtMobile").val();
    var email = $("#txtEmail").val();
    if (mobile.trim() !== "" && !regMobile.test(mobile)) {
        res.isValid = false;
        res.msg.push("شماره موبایل صحیح نمی باشد.");
        $("#txtMobile").next().addClass("notValid");
    }
    if (email.trim() !== "" && !regEmail.test(email)) {
        res.isValid = false;
        res.msg.push("فرمت ایمیل صحیح نمی باشد.");
        $("#txtEmail").next().addClass("notValid");
    }
    return res;
}

class ConnectedLogin extends Component {
    constructor(props) {
        super(props);
        this.state = {
            UserName: "",
            PassWord: "",
            toDashboard: false,
            isBlocking: false
        }
        this.blockUI = this.blockUI.bind(this);
        this.loginVZ = this.loginVZ.bind(this);
        VazhegoonApi.createEntity({ name: 'user' });
    }
    renderRedirect = () => {
        if (this.state.redirect) {
            return <Redirect to='/target' />
        }
    }

    blockUI() {
        this.setState({ isBlocking: true }, () => {
        });
    }
    unblockUI() {
        this.setState({ isBlocking: false }, () => {
        });
    }

    loginApi(userName, password) {
        VazhegoonApi.endpoints.user.post({
            "userName": userName,
            "passwordStr": password
        }, "authenticate").then((dt) => {
            var data = dt.data;
            console.log(data);
            localStorage.setItem("token", data.token);
            this.props.loginUser(data.user);
            this.setState({ toDashboard: true });
            this.props.hideMessage();
        }).catch((err) => {
            console.log(err);
            this.unblockUI();
        });
    }

    loginVZ() {
        this.blockUI();
        this.loginApi($('#username').val(), $('#password').val());
        return;

    }

    signUpVZ() {
        this.blockUI();
        var user = {};
        user["firstName"] = $("#txtFirstName").val();
        user["lastName"] = $("#txtLastName").val();
        user["email"] = $("#txtEmail").val();
        user["mobile"] = $("#txtMobile").val();
        user["userName"] = $("#txtUserName").val();
        user["passwordStr"] = $("#txtPassword").val();
        user["confirmPassword"] = $("#txtConfirmPassword").val();
        var vld = validateForm($("#frmSignup"));
        if (!vld.isValid) {
            this.props.showMessage({
                messages: vld.msg,
                isShow: true,
                messageType: enumMessageType.Error
            });
            this.unblockUI();
            return;
        }
        if (user.ConfirmPassword != user.Password) {
            this.props.showMessage({
                messages: ["رمز عبور و تکرار آن برابر نیستند"],
                isShow: true,
                messageType: enumMessageType.Error
            });
            this.unblockUI();
            return;
        }
        console.debug(user);
        VazhegoonApi.endpoints.user.post(user, "signup").then((dt) => {
            var data = dt.data;
            console.log(data);
            if (data.id > 0) {
                this.loginApi(user.userName, user.passwordStr);
            }
        }).catch((err) => {
            console.log(err);
            this.unblockUI();
        });
        return;
        $.ajax({
            type: "POST",
            url: "/Login/SignUp",
            data: JSON.stringify(user),
            contentType: "application/json; charset=utf-8",
            dataType: "json",
            success: function (response) {
                $('.divMainLogin').unblock();
                if (!response.IsSuccess) {
                    showMessage(response.Message, "Error", 5000, "", true);
                }
                else {
                    showMessage("ثبت نام شما با موفقیت انجام شد.", "Success", 4000, "", true);
                    $(".divMLogin").addClass("showLogin");
                    $(".divLogin").addClass("showL");
                    $(".divLoginForm").addClass("divLoginFormShow");
                }
            },
            failure: function (response) {
                $('.divMainLogin').unblock();
                showMessage("متاسفانه خطایی رخ داده، لطفا بعدا مجددا تلاش کنید.", "Warning", 4000, "", true);
                //alert(response.responseText);
            },
            error: function (response) {
                $('.divMainLogin').unblock();
                showMessage("متاسفانه خطایی رخ داده، لطفا بعدا مجددا تلاش کنید.", "Warning", 4000, "", true);
                //alert(response.responseText);
            }
        });
    }

    componentWillUnmount() {
        document.body.removeChild(document.getElementById("borderBox"));
    }
    componentDidMount() {
        const stl = `*, ::before, ::after{
            -webkit-box-sizing: unset !important;
            box-sizing: unset !important;
        }`;
        const styleToAdd = document.createElement("style");
        styleToAdd.id = "borderBox";
        styleToAdd.append(stl);
        document.body.appendChild(styleToAdd);
        $("#btnHaveAccount").click(function () {
            $("." + styles.divMLogin).addClass(styles.showLogin);
            $("." + styles.divLogin).addClass(styles.showL);
            $("." + styles.divLoginForm).addClass(styles.divLoginFormShow);
            return false;
        });
        $("#btnSup").click(function () {
            $("." + styles.divMLogin).removeClass(styles.showLogin);
            $("." + styles.divLogin).removeClass(styles.showL);
            $("." + styles.divLoginForm).removeClass(styles.divLoginFormShow);
        });
        addEnterKeyPress($("#username,#password"), function () {
            $("#btnLogin").click();
        });
        $("#btnSignUp").click(() => {
            this.signUpVZ();
            return false;
        });
        $("#btnLogin").click(() => {
            this.loginVZ();
            return false;
        });
    }
    showSignUp() {
        $(".divLoginBox").removeClass("bounce-in-top").addClass("roll-out-blurred-left");
        setTimeout(() => {
            $(".signUpDiv").show();
            $(".signUpDiv").removeClass("roll-out-blurred-left").addClass("bounce-in-top");
        }, 550);

    }
    showLogin() {
        $(".signUpDiv").removeClass("bounce-in-top").addClass("roll-out-blurred-left");
        setTimeout(() => {
            $(".divLoginBox").removeClass("roll-out-blurred-left").addClass("bounce-in-top");
        }, 550);
    }
    render() {
        if (this.state.toDashboard === true) {
            //return <Redirect to='/login' />
            return (
                <Route path="/home" component={() => <Home />} />
            )
        }
        return (

            <BlockUi tag="div" blocking={this.state.isBlocking} style={{ height: "100%", overflow: "hidden" }}>
                <div className="main-layout">
                    <div style={{ overflow: "hidden" }}>
                        <div className="divBGCloud"></div>
                    </div>

                    <div className="divBoxBorder divLoginBox">
                        <div className="gt-title">
                            <div className="gt-title-r"></div>
                            <div className="gt-title-m">ورود</div>
                            <div className="gt-title-l"></div>
                        </div>
                        <div className="divGameType">
                            <div className="divGameContent">
                                <div className="divGameBox-Row mt10">
                                    <label className="lblLoginBox">نام کاربری :</label>
                                </div>
                                <div className="divGameBox-Row">
                                    <input id="username" className="divGameBox-Input" type="text" placeholder="نام کاربری" />
                                    {/* <div className="divGameContent-Text">
                                </div> */}
                                </div>
                                <div className="divGameBox-Row mt10">
                                    <label className="lblLoginBox">کلمه عبور :</label>
                                </div>
                                <div className="divGameBox-Row">
                                    <input id="password" className="divGameBox-Input" type="password" placeholder="رمز عبور" />
                                </div>

                                <div className="divGameBox-Row mt25 justify-content-center ">
                                    <button onClick={() => { this.loginVZ(); }} itemindex="0" className="btnGame-Login ">
                                        <span>ورود</span>
                                    </button>
                                </div>
                            </div>
                        </div>
                        <div className={styles.divSignUpBtn}>
                            <button onClick={() => { this.showSignUp(); }} itemindex="0" className="btnGame-signUp ">
                                <span>ثبت نام</span>
                            </button>
                        </div>
                    </div>
                    <div className="divBoxBorder signUpDiv">
                        <div className="gt-title">
                            <div className="gt-title-r"></div>
                            <div className="gt-title-m">ثبت نام</div>
                            <div className="gt-title-l"></div>
                        </div>
                        <div className="divGameType">
                            <div className="divGameContent">

                                <div className="divGameBox-Row">
                                    <input required id="txtFirstName" className="divGameBox-Input" type="text" placeholder="نام" />

                                </div>
                                <div className="divGameBox-Row">
                                    <input required id="txtLastName" className="divGameBox-Input" placeholder="نام خانوادگی" />
                                </div>
                                <div className="divGameBox-Row">
                                    <input required id="txtEmail" className="divGameBox-Input" placeholder="ایمیل" />
                                </div>
                                <div className="divGameBox-Row">
                                    <input required id="txtMobile" className="divGameBox-Input" placeholder="موبایل" />
                                </div>
                                <div className="divGameBox-Row">
                                    <input required id="txtUserName" className="divGameBox-Input" placeholder="نام کاربری" />
                                </div>
                                <div className="divGameBox-Row">
                                    <input required id="txtPassword" className="divGameBox-Input" placeholder="رمز عبور" />
                                </div>
                                <div className="divGameBox-Row">
                                    <input required id="txtConfirmPassword" className="divGameBox-Input" placeholder="تکرار رمز عبور" />
                                </div>

                                <div className="divGameBox-Row mt25 justify-content-center ">
                                    <button onClick={() => { this.signUpVZ(); }} itemindex="0" className="btnGame-Login ">
                                        <span>ثبت نام</span>
                                    </button>
                                </div>
                            </div>
                        </div>
                        <div className={styles.divSignUpBtn}>
                            <button onClick={() => { this.showLogin(); }} itemindex="0" className="btnGame-signUp ">
                                <span>ورود</span>
                            </button>
                        </div>
                    </div>
                    <div className={styles.divMainLogin}>
                        <div className={`${styles.divMLogin} ${styles.dlogin}`}>
                            <div className={styles.divLogin}>
                                <h1 className={styles.infoTitle}>
                                    واژه گون
                                </h1>
                                <p className={styles.infoContent}>
                                    واژه گون یک بازی بسیار سرگرم کننده و هیجان انگیز آنلاینه
                                    همونطور که از اسمش پیداست بازی با کلمات و پیدا کردن کلمه هاست. <br />
                                    اگر ثبت نام نکردی حتما امتحانش کن!
                                    حافظه و اطلاعاتت رو تو مسابقه با بقیه محک بزن.<br />
                                    توی رتبه بندی برو بالا و سکه بگیر و جایزه برنده شو..
                                </p>
                                <a href="" id="btnHaveAccount" className={`${styles.vzbtn} ${styles.btnHaveAccount}`}>عضو هستم</a>

                            </div>
                            <div className={styles.divLoginForm}>
                                <div className={styles.loginCenter}>
                                    <div className={styles.row}>
                                        <span>
                                            <input id="username" className={styles.gate} type="text" placeholder="نام کاربری" /><label htmlFor="username">نام کاربری</label>
                                        </span>
                                    </div>
                                    <div className={styles.row}>
                                        <span>
                                            <input id="password" className={styles.gate} type="password" placeholder="رمز عبور" /><label htmlFor="password">رمز عبور</label>
                                        </span>
                                    </div>

                                    <a href="#" id="btnLogin" className={`${styles.vzbtn} ${styles.btnLogin}`} onClick={() => { this.loginVZ(); }}>ورود</a>
                                    <a href="#" id="btnSup" className={styles.btnSup}>ثبت نام</a>
                                </div>

                            </div>
                        </div>
                        <div className={`${styles.divSignup} ${styles.dlogin}`}>
                            <h1 className={styles.signupTitle}>
                                ثبت نام
                            </h1>
                            <div style={{ direction: "ltr" }} id="frmSignup">
                                <div className={styles.row}>
                                    <span>
                                        <input required id="txtFirstName" className={styles.gateBlue} type="text" placeholder="نام" /><label htmlFor="username">نام</label>
                                    </span>
                                </div>
                                <div className={styles.row}>
                                    <span>
                                        <input required id="txtLastName" className={styles.gateBlue} type="text" placeholder="نام خانوادگی" /><label htmlFor="username">نام خانوادگی</label>
                                    </span>
                                </div>
                                <div className={styles.row}>
                                    <span>
                                        <input required id="txtEmail" className={styles.gateBlue} type="text" placeholder="ایمیل" /><label htmlFor="username">ایمیل</label>
                                    </span>
                                </div>
                                <div className={styles.row}>
                                    <span>
                                        <input required id="txtMobile" className={styles.gateBlue} type="text" placeholder="موبایل" /><label htmlFor="username">موبایل</label>
                                    </span>
                                </div>
                                <div className={styles.row}>
                                    <span>
                                        <input required id="txtUserName" className={styles.gateBlue} type="text" placeholder="نام کاربری" /><label htmlFor="username">نام کاربری</label>
                                    </span>
                                </div>
                                <div className={styles.row}>
                                    <span>
                                        <input required id="txtPassword" className={styles.gateBlue} type="password" placeholder="رمزعبور" /><label htmlFor="username">رمزعبور</label>
                                    </span>
                                </div>
                                <div className={styles.row}>
                                    <span>
                                        <input required id="txtConfirmPassword" className={styles.gateBlue} type="password" placeholder="تکرار رمز عبور" /><label htmlFor="username">تکرار رمز عبور</label>
                                    </span>
                                </div>
                            </div>
                            <a href="#" className={`${styles.vzbtn} ${styles.btnSignUp}`} id="btnSignUp">ثبت نام</a>
                        </div>
                    </div>

                </div>
            </BlockUi>
        )
    }
}
function mapDispatchToProps(dispatch) {
    return {
        showMessage: msgPayload => dispatch(showMessage(msgPayload)),
        hideMessage: () => dispatch(hideMessage()),
        loginUser: userPayLoad => dispatch(loginUser(userPayLoad))
    };
}

const Login = connect(null, mapDispatchToProps)(ConnectedLogin);
export default Login;
