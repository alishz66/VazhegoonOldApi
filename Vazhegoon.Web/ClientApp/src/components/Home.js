import React, { Component } from 'react';
import { connect } from "react-redux";
import $ from 'jquery';
import { logoutUser } from "../actions";
import { withRouter } from 'react-router';

class Home extends Component {
  constructor(props) {
    super(props);
  }
  static displayName = Home.name;
  logOutUser() {
    localStorage.removeItem("token")
    this.props.logoutUser()
  }
  componentDidMount() {
    this.setState({ endDrag: () => { alert(1); } });
    $(".div-boxFrame").each(function (i, el) {
      if ((i % 2) == 0)
        $(el).show().addClass('bounce-in-left');
      else
        $(el).show().addClass('bounce-in-right');
    });
  }
  render() {
    return (
      <div>
        <div className="vzLogo tracking-in-contract">
          واژه&zwnj;گون
        </div>
        <div className="div-content">   
          <div className="div-boxFrame btn-onlineGame" onClick={() => { this.props.history.push('/onlineGame'); }}>
            <span className="box-font ">بازی آنلاین</span>
          </div>
          <div className="div-boxFrame btn-ranking" onClick={() => { this.props.history.push('/userRank'); }}>
            <span className="box-font ">رتبه بندی</span>
          </div>
          <div className="div-boxFrame btn-shop" onClick={() => { this.props.history.push('/freeCoin');}} >
            <span className="box-font ">فروشگاه</span>
          </div>
          <div className="div-boxFrame btn-setting" onClick={() => { this.logOutUser(); }}><span className="box-font">خروج</span></div>
        </div >

        <div className="footerBtn">
          <div className="circleBtn bigBtn orangeBtn" onClick={() => { }}>
            <div className="circleBtnInner">
              <i className="shz-addWord"></i>
            </div>
          </div>
        </div >
      </div >
    );
  }
}

function mapDispatchToProps(dispatch) {
  return {
    logoutUser: () => dispatch(logoutUser())
  }
}
export default withRouter(connect(null, mapDispatchToProps, null, { pure: false })(Home));
