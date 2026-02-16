import React, { Component } from 'react';
import { Route, withRouter } from 'react-router';
import Login from "./components/Login/Login";
import MessageContainer from "./components/BaseComponent/MessageContainer";
import { getProfileFetch } from "./actions";
import { connect } from "react-redux";
import MyLoader from "./components/BaseComponent/MyLoader";

import Home from './components/Home';
import OnlineGame from './components/OnlineGame';
import RankList from './components/RankList';
import FreeCoin from './components/FreeCoin';

class App extends Component {
  static displayName = App.name;
  componentDidMount = () => {
    // this.props.getProfileFetch();
  }
  render() {
    return (
      (this.props.currentUser.id != undefined) ?
        <div className="main-layout">
          <MessageContainer></MessageContainer>
          <div style={{ overflow: "hidden" }}>
            <div className="divBGCloud"></div>
          </div>
          <div className="header-layout">
            <div className="div-header-box">

              <div className="div-header-boxText">
                <span className="span-header-boxText">{this.props.userWinPoints}</span>
              </div>
              <div className="div-header-boxIconPoint"></div>
            </div>
            <div className="div-header-box">

              <div className="div-header-boxText">
                <span className="span-header-boxText">{this.props.userCoins}</span>
              </div>
              <div className="div-header-boxIcon"></div>
            </div>
            {
              (window.location.pathname.match(/home/)) ? "" :
                <div className="div-header-box">
                  <div className="headerHomeBtn" onClick={() => { this.props.history.push('/home'); }}>
                    <div className="headerHomeBtnInner">
                      <i className="shz-home"></i>
                    </div>
                  </div>
                </div>
            }
            {/* @if (!CurrentURL.Contains("Main"))
            {
             
            } */}
          </div>
          <div style={{ height: "100%" }}>
            <Route exact path="/" component={() => <Home />} />
            <Route path="/home" component={() => <Home />} />
            <Route path="/onlineGame" component={() => <OnlineGame />} />
            <Route path="/userRank" component={() => <RankList />} />
            <Route path="/freeCoin" component={() => <FreeCoin />} />
            {/* and other routes */}
          </div>
        </div>
        :
        (localStorage.token) ? <MyLoader size={30}>

        </MyLoader> :
          <Login />
    );
  }
}  

const mapStateToProps = state => {
  return {
    currentUser: state.currentUser,
    userCoins: state.userCoins,
    userWinPoints: state.userPoints
  };
};

function mapDispatchToProps(dispatch) {
  return {
    getProfileFetch: () => dispatch(getProfileFetch())
  }
}

export default withRouter(connect(mapStateToProps, mapDispatchToProps)(App));