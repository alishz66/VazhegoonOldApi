import React, { Component, Fragment } from 'react';
import { connect } from "react-redux";
import $ from 'jquery';
import { logoutUser, showMessage, act_setUserCoins } from "../actions";
import { withRouter } from 'react-router';
import store from '../store';
import styles from './freecoin.module.css';
import API from '../baseJs/API';
import classNames from 'classnames';
import MyBlockLoader from './BaseComponent/BlockLoader';
import { AwesomeButton } from "react-awesome-button";
import MyLoader from './BaseComponent/MyLoader';
import { enumMessageType } from '../constants/action-types';

const VZApi = new API({ url: '/api' });
class FreeCoin extends Component {
    constructor(props) {
        super(props);
        this.state = {
            apiLoadComplete: false,
            userRankLoadComplete: false,
            isBlocking: false,
            userFreeCoinChooseCount: 0,
            userRanksData: null,
            currentPage: 1,
            pageSize: 20
        }
    }
    logOutUser() {
        localStorage.removeItem("token")
        this.props.logoutUser()
    }
    generateC() {
        VZApi.endpoints.freecoin.getAll({}, 'freeCoinChoices').then((dt) => {
            var data = dt.data;
            data.forEach((item, idx) => {
                var elm = $("." + styles["cube__face--back"])[idx];
                elm["fcdata"] = item;
                console.debug(elm);
            });
            var th = this;
            $("." + styles.scene).click(function () {
                th.bindClick($(this));
            });
        }).catch((err, i) => {
            this.props.showMessage({
                messages: ["خطا در بارگذاری اطلاعات"],
                isShow: true,
                messageType: "Error"
            });
            console.log(err);
        });
    }

    refreshFreeCoin() {
        $("." + styles["cube__face--back"]).html("");
        $("." + styles.cube).removeClass(styles["show-back"]);
        $("#divAnotherChoose").hide();
        var th = this;
        $("." + styles.scene).click(function () {
            th.bindClick($(this));
        });
    }
    updateUserCoin(coin) {
        $(".span-header-boxText").html(coin);
    }

    bindClick(arg) {
        var elm = $(arg).find("." + styles["cube__face--back"])[0];
        $(arg).find("." + styles["cube__face--back"]).html(elm["fcdata"] + " سکه");
        $(arg).find("." + styles.cube).addClass(styles["show-back"]);
        $("." + styles.scene).unbind("click");
        VZApi.endpoints.freecoin.getAll({}, 'freeCoin?coin=' + elm["fcdata"]).then((dt) => {
            var data = dt.data;
            if (data.getFreeCoinResult.success) {
                console.log(data);
                this.updateUserCoin(data.userCoin);
                // store.dispatch(act_setUserCoins(data.userCoin));
                $("#spnChooseCount").html(data.userChooseCount);
                if (data.userChooseCount > 0) {
                    $("#divAnotherChoose").show();
                    this.generateC();
                }
            }
        }).catch((err, i) => {
            this.props.showMessage({
                messages: ["خطا در بارگذاری اطلاعات"],
                isShow: true,
                messageType: "Error"
            });
            console.log(err);
        });
    }

    getFreeCoinData() {
        VZApi.endpoints.freecoin.getAll({}, 'userFreeCoinChooseCount').then((dt) => {
            var data = dt.data;
            this.setState({ userFreeCoinChooseCount: data }, () => {
                this.setState({ apiLoadComplete: true });
                if (this.state.userFreeCoinChooseCount > 0) {
                    this.generateC();
                }
            });
        }).catch((err, i) => {
            var msgPl = {
                isShow: true,
                messages: ["خطا در بارگذاری اطلاعات"],
                messageType: enumMessageType.Error
            };
            this.props.showMessage(msgPl);
            console.log(err);
        });
    };
    componentDidMount() {
        VZApi.createEntity({ name: 'freecoin' });
        this.getFreeCoinData();
    }
    render() {
        return (
            (this.state.apiLoadComplete) ?
                <Fragment>
                    <h5 className={styles.chooseCount}>
                        تعداد انتخاب های امروز شما :  <span id="spnChooseCount">{this.state.userFreeCoinChooseCount}</span>
                    </h5>
                    <table className={styles.tblFreeCoin}>
                        <tbody>
                            <tr>
                                <td>
                                    <div className={styles.scene}>
                                        <div className={styles.cube}>
                                            <div className={classNames(styles["cube__face"], styles["cube__face--front"])}>کلیک کنید</div>
                                            <div className={classNames(styles["cube__face"], styles["cube__face--back"])}></div>
                                            <div className={classNames(styles["cube__face"], styles["cube__face--right"])}></div>
                                            <div className={classNames(styles["cube__face"], styles["cube__face--left"])}></div>
                                            <div className={classNames(styles["cube__face"], styles["cube__face--top"])}></div>
                                            <div className={classNames(styles["cube__face"], styles["cube__face--bottom"])}></div>
                                        </div>
                                    </div>
                                </td>
                                <td>
                                    <div className={styles.scene}>
                                        <div className={styles.cube}>
                                            <div className={classNames(styles["cube__face"], styles["cube__face--front"])}>کلیک کنید</div>
                                            <div className={classNames(styles["cube__face"], styles["cube__face--back"])}></div>
                                            <div className={classNames(styles["cube__face"], styles["cube__face--right"])}></div>
                                            <div className={classNames(styles["cube__face"], styles["cube__face--left"])}></div>
                                            <div className={classNames(styles["cube__face"], styles["cube__face--top"])}></div>
                                            <div className={classNames(styles["cube__face"], styles["cube__face--bottom"])}></div>
                                        </div>
                                    </div>
                                </td>
                                <td>
                                    <div className={styles.scene}>
                                        <div className={styles.cube}>
                                            <div className={classNames(styles["cube__face"], styles["cube__face--front"])}>کلیک کنید</div>
                                            <div className={classNames(styles["cube__face"], styles["cube__face--back"])}></div>
                                            <div className={classNames(styles["cube__face"], styles["cube__face--right"])}></div>
                                            <div className={classNames(styles["cube__face"], styles["cube__face--left"])}></div>
                                            <div className={classNames(styles["cube__face"], styles["cube__face--top"])}></div>
                                            <div className={classNames(styles["cube__face"], styles["cube__face--bottom"])}></div>
                                        </div>
                                    </div>
                                </td>
                            </tr>
                            <tr>
                                <td>
                                    <div className={styles.scene}>
                                        <div className={styles.cube}>
                                            <div className={classNames(styles["cube__face"], styles["cube__face--front"])}>کلیک کنید</div>
                                            <div className={classNames(styles["cube__face"], styles["cube__face--back"])}></div>
                                            <div className={classNames(styles["cube__face"], styles["cube__face--right"])}></div>
                                            <div className={classNames(styles["cube__face"], styles["cube__face--left"])}></div>
                                            <div className={classNames(styles["cube__face"], styles["cube__face--top"])}></div>
                                            <div className={classNames(styles["cube__face"], styles["cube__face--bottom"])}></div>
                                        </div>
                                    </div>
                                </td>
                                <td>
                                    <div className={styles.scene}>
                                        <div className={styles.cube}>
                                            <div className={classNames(styles["cube__face"], styles["cube__face--front"])}>کلیک کنید</div>
                                            <div className={classNames(styles["cube__face"], styles["cube__face--back"])}></div>
                                            <div className={classNames(styles["cube__face"], styles["cube__face--right"])}></div>
                                            <div className={classNames(styles["cube__face"], styles["cube__face--left"])}></div>
                                            <div className={classNames(styles["cube__face"], styles["cube__face--top"])}></div>
                                            <div className={classNames(styles["cube__face"], styles["cube__face--bottom"])}></div>
                                        </div>
                                    </div>
                                </td>
                                <td>
                                    <div className={styles.scene}>
                                        <div className={styles.cube}>
                                            <div className={classNames(styles["cube__face"], styles["cube__face--front"])}>کلیک کنید</div>
                                            <div className={classNames(styles["cube__face"], styles["cube__face--back"])}></div>
                                            <div className={classNames(styles["cube__face"], styles["cube__face--right"])}></div>
                                            <div className={classNames(styles["cube__face"], styles["cube__face--left"])}></div>
                                            <div className={classNames(styles["cube__face"], styles["cube__face--top"])}></div>
                                            <div className={classNames(styles["cube__face"], styles["cube__face--bottom"])}></div>
                                        </div>
                                    </div>
                                </td>
                            </tr>
                            <tr>
                                <td>
                                    <div className={styles.scene}>
                                        <div className={styles.cube}>
                                            <div className={classNames(styles["cube__face"], styles["cube__face--front"])}>کلیک کنید</div>
                                            <div className={classNames(styles["cube__face"], styles["cube__face--back"])}></div>
                                            <div className={classNames(styles["cube__face"], styles["cube__face--right"])}></div>
                                            <div className={classNames(styles["cube__face"], styles["cube__face--left"])}></div>
                                            <div className={classNames(styles["cube__face"], styles["cube__face--top"])}></div>
                                            <div className={classNames(styles["cube__face"], styles["cube__face--bottom"])}></div>
                                        </div>
                                    </div>
                                </td>
                                <td>
                                    <div className={styles.scene}>
                                        <div className={styles.cube}>
                                            <div className={classNames(styles["cube__face"], styles["cube__face--front"])}>کلیک کنید</div>
                                            <div className={classNames(styles["cube__face"], styles["cube__face--back"])}></div>
                                            <div className={classNames(styles["cube__face"], styles["cube__face--right"])}></div>
                                            <div className={classNames(styles["cube__face"], styles["cube__face--left"])}></div>
                                            <div className={classNames(styles["cube__face"], styles["cube__face--top"])}></div>
                                            <div className={classNames(styles["cube__face"], styles["cube__face--bottom"])}></div>
                                        </div>
                                    </div>
                                </td>
                                <td>
                                    <div className={styles.scene}>
                                        <div className={styles.cube}>
                                            <div className={classNames(styles["cube__face"], styles["cube__face--front"])}>کلیک کنید</div>
                                            <div className={classNames(styles["cube__face"], styles["cube__face--back"])}></div>
                                            <div className={classNames(styles["cube__face"], styles["cube__face--right"])}></div>
                                            <div className={classNames(styles["cube__face"], styles["cube__face--left"])}></div>
                                            <div className={classNames(styles["cube__face"], styles["cube__face--top"])}></div>
                                            <div className={classNames(styles["cube__face"], styles["cube__face--bottom"])}></div>
                                        </div>
                                    </div>
                                </td>
                            </tr>
                        </tbody>
                    </table>

                    <div id="divAnotherChoose" className={classNames(styles["divAnotherChoose"], "text-center")}>
                        <AwesomeButton size="medium" ripple type="secondary" onPress={() => { this.refreshFreeCoin(); }}>انتخاب مجدد</AwesomeButton>
                    </div>
                </Fragment>
                :
                <MyLoader size={30}>

                </MyLoader>
        );
    }
}

function mapDispatchToProps(dispatch) {
    return {
        logoutUser: () => dispatch(logoutUser()),
        showMessage: () => dispatch(showMessage())
    }
}
export default withRouter(connect(null, mapDispatchToProps, null, { pure: false })(FreeCoin));
