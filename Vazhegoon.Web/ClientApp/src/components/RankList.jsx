import React, { Component, Fragment } from 'react';
import { connect } from "react-redux";
import $ from 'jquery';
import { logoutUser, showMessage } from "../actions";
import { withRouter } from 'react-router';
import styles from './ranklist.module.css';
import API from '../baseJs/API';
import classNames from 'classnames';
import MyBlockLoader from './BaseComponent/BlockLoader';
import { AwesomeButton } from "react-awesome-button";

const VZApi = new API({ url: '/api' });
class RankList extends Component {
    constructor(props) {
        super(props);
        this.state = {
            apiLoadComplete: false,
            userRankLoadComplete: false,
            isBlocking: false,
            userStatistics: null,
            userRanksData: null,
            currentPage: 1,
            pageSize: 20
        }
    }
    logOutUser() {
        localStorage.removeItem("token")
        this.props.logoutUser()
    }
    componentWillMount() {
    }
    getUserRanks(cpage, psize) {
        VZApi.endpoints.game.getAll({}, 'userRank?currentPage=' + cpage + '&pageSize=' + psize).then((dt) => {
            var data = dt.data;
            this.setState({ userRanksData: data }, () => {
                this.setState({ userRankLoadComplete: true });
                console.log(this.state.userRanksData);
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
    nextPage() {
        this.setState({ currentPage: this.state.currentPage + 1 }, () => {
            this.getUserRanks(this.state.currentPage, this.state.pageSize);
        });
    }
    prevPage() {
        this.setState({ currentPage: this.state.currentPage - 1 }, () => {
            this.getUserRanks(this.state.currentPage, this.state.pageSize);
        });
    }
    getUserStatistic() {
        VZApi.endpoints.game.getAll({}, 'userGameStatistic').then((dt) => {
            var data = dt.data;
            this.setState({ userStatistics: data }, () => {
                this.setState({ apiLoadComplete: true });
                console.log(this.state.userStatistics);
            });
        }).catch((err, i) => {
            this.props.showMessage({
                messages: ["خطا در بارگذاری اطلاعات"],
                isShow: true,
                messageType: "Error"
            });
            console.log(err);
        });
    };
    componentDidMount() {
        VZApi.createEntity({ name: 'game' });
        this.getUserStatistic();
        this.getUserRanks(1, this.state.pageSize);
    }
    render() {
        return (
            <Fragment>
                <div className="divAllStats">
                    {this.state.apiLoadComplete ?
                        <Fragment>
                            <h3 className="text-center" style={{ direction: "rtl" }}>آمار بازی های شما</h3>
                            <h6 className="text-center" style={{ direction: "rtl" }}>
                                تعداد کل بازی های شما :   {this.state.userStatistics.gameCount}
                            </h6>
                            <div className="userRank">رتبه شما : {this.state.userStatistics.rank}</div>
                            <div className="divStatistic">
                                <div className="winCount">برد : {this.state.userStatistics.winCount} <span></span></div>
                                <div className="loseCount">باخت : {this.state.userStatistics.loseCount} <span></span></div>
                                <div className="drawCount">مساوی : {this.state.userStatistics.drawCount} <span></span></div>
                            </div>
                        </Fragment> :
                        <MyBlockLoader></MyBlockLoader>
                    }
                </div>

                <div className="card text-right mt-1" style={{ position: "relative", minWidth: "80%", minHeight: "100px" }}>
                    {(this.state.userRankLoadComplete && this.state.apiLoadComplete) ?
                        <Fragment>
                            <div className="card-header">
                                <h4>کاربران برتر</h4>
                            </div>
                            <div className="card-body p-0" style={{ height: "270px", overflowY: "auto" }}>
                                <table className={classNames("table-condensed table table-striped table-hover", styles.customTD)} style={{ direction: "rtl" }}>
                                    <thead>
                                        <tr className="thead-dark">
                                            <th>رتبه</th>
                                            <th>نام کاربری</th>
                                            <th>امتیاز</th>
                                        </tr>
                                    </thead>
                                    <tbody>
                                        {
                                            this.state.userRanksData.userRanks.map((item, idx) => {
                                                return (
                                                    <tr key={idx} className={item.rank == this.state.userStatistics.rank ? "yourRank" : ""}>
                                                        <td>{item.rank}</td>
                                                        <td>{item.userName}</td>
                                                        <td>{item.winPoint}</td>
                                                    </tr>
                                                )
                                            })
                                        }
                                    </tbody>
                                </table>
                                <div className="row" style={{ direction: "rtl", justifyContent: "center" }}>
                                    {
                                        (this.state.userRanksData.totalPage == 1)
                                            ?
                                            ""
                                            :
                                            (this.state.currentPage > this.state.userRanksData.totalPage)
                                                ?
                                                <div className="col-md-6 col-sm-6 col-6 text-left">
                                                    <AwesomeButton size="small" ripple type="primary" onPress={() => { this.prevPage(); }}>قبلی</AwesomeButton>
                                                </div>
                                                :
                                                (this.state.currentPage == 1)
                                                    ?
                                                    <div className="col-md-6 col-sm-6 col-6 text-right">
                                                        <AwesomeButton size="small" ripple type="primary" onPress={() => { this.nextPage(); }}>بعدی</AwesomeButton>
                                                    </div>
                                                    :
                                                    <Fragment>
                                                        <div className="col-md-6 col-sm-6 col-6 text-left">
                                                            <AwesomeButton size="small" ripple type="primary" onPress={() => { this.prevPage(); }}>قبلی</AwesomeButton>
                                                        </div>
                                                        <div className="col-md-6 col-sm-6 col-6 text-right">
                                                            <AwesomeButton size="small" ripple type="primary" onPress={() => { this.nextPage(); }}>بعدی</AwesomeButton>
                                                        </div>
                                                    </Fragment>
                                    }
                                </div>
                            </div>
                        </Fragment>
                        : <MyBlockLoader></MyBlockLoader>

                    }
                </div>

            </Fragment>
        );
    }
}

function mapDispatchToProps(dispatch) {
    return {
        logoutUser: () => dispatch(logoutUser()),
        showMessage: () => dispatch(showMessage())
    }
}
export default withRouter(connect(null, mapDispatchToProps, null, { pure: false })(RankList));
