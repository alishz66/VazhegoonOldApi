import React, { Component } from "react";
import { connect } from "react-redux";
import $ from "jquery";
import { logoutUser } from "../actions";
import API from "../baseJs/API";
import BlockUi from "react-block-ui";
import MyLoader from "./BaseComponent/MyLoader";
import MyBlockLoader from "./BaseComponent/BlockLoader";
import * as signalR from "@aspnet/signalr";
import { withRouter } from "react-router-dom";
import Swiper from "swiper";
import { AwesomeButton } from "react-awesome-button";

if (window.jQuery == undefined) {
  window.jQuery = $;
  console.log("J1");
}
if (!window.$ == undefined) {
  window.$ = $;
  console.log("J2");
}
if (!global.jQuery == undefined) {
  global.jQuery = $;
  console.log("J3");
}

const VZApi = new API({ url: "/api" });

class OnlineGame extends Component {
  constructor(props) {
    super(props);
    this.state = {
      pageLoadComplete: false,
      hubConnection: null,
      isBlocking: false,
      onlineGameModel: {
        HasActiveGame: false,
        Message: "",
        ActiveGame: {},
        ActiveTournoment: {},
      },
    };
  }
  logOutUser() {
    localStorage.removeItem("token");
    this.props.logoutUser();
  }

  gotoGame() {
    this.props.history.push("/game");
  }
  componentWillMount() {
    VZApi.createEntity({ name: "game" });
  }

  CreateGame(gameTypeId, idx) {
    this.blockUI(true);
    localStorage.setItem("gindex", idx);
    VZApi.endpoints.game
      .getAll({}, "creategame?gameTypeId=" + gameTypeId)
      .then((dt) => {
        var data = dt.data;
        console.log(dt);
        this.blockUI(false);
        this.checkActiveGame();
      })
      .catch((err, i) => {
        this.blockUI(false);
      });
  }

  blockUI(isBlock) {
    this.setState({ isBlocking: isBlock }, () => {});
  }

  checkActiveGame() {
    VZApi.endpoints.game
      .getAll({}, "activeGame")
      .then((dt) => {
        var data = dt.data;
        console.log(data);
        const ftStyle = document.createElement("link");
        ftStyle.href =
          "https://cdn.jsdelivr.net/npm/swiper@10/swiper-bundle.min.css";
        ftStyle.rel = "stylesheet";
        ftStyle.id = "st1";
        if (!document.getElementById("st1")) document.body.appendChild(ftStyle);

        this.setState({ onlineGameModel: data }, () => {
          this.setState({ pageLoadComplete: true }, () => {
            var mySwiper = new Swiper(".swiper-container", {
              navigation: {
                nextEl: ".swiper-button-next",
                prevEl: ".swiper-button-prev",
              },
            });
            if (!this.state.onlineGameModel.hasActiveGame)
              if (localStorage.getItem("gindex")) {
                mySwiper.slideTo(
                  parseInt(localStorage.getItem("gindex"), 10),
                  false,
                  false
                );
              }
          });
          this.startHub();
        });
      })
      .catch((err, i) => {
        this.setState({ pageLoadComplete: true });
        console.log(err);
      });
  }
  componentWillUnmount() {
    if (document.getElementById("st1"))
      document.body.removeChild(document.getElementById("st1"));
    if (document.getElementById("sc1"))
      document.body.removeChild(document.getElementById("sc1"));
    if (this.state.hubConnection) this.state.hubConnection.stop();
  }

  registerUserRqToSignalr() {
    if (this.state.hubConnection.connectionState !== 1) {
      console.log("connection not started to invoke method");
      return;
    }
    if (this.state.onlineGameModel.hasActiveGame) {
      console.log("before invoke registerUserRq");
      this.state.hubConnection
        .invoke(
          "registerUserRq",
          this.props.currentUser.id.toString(),
          this.state.onlineGameModel.activeGame.gameRequestID.toString()
        )
        .then(() => {
          console.log("Signalr registerUserRq done");
          if (this.state.onlineGameModel.activeGame.isStart) {
            this.state.hubConnection
              .invoke(
                "startGame",
                this.state.onlineGameModel.activeGame.gameRequestID.toString()
              )
              .then(() => {
                this.gotoGame();
              });
          }
        })
        .catch((err) => {
          console.log("error invoke");
          console.log(err);
        });
    }
  }
  startHub() {
    let connection = new signalR.HubConnectionBuilder()
      .withUrl("/gameHub")
      .build();

    this.setState({ hubConnection: connection }, () => {
      this.state.hubConnection.start().then(() => {
        console.log("Signalr connection start");
        this.registerUserRqToSignalr();
      });
      this.state.hubConnection.on("clStartGame", () => {
        this.gotoGame();
      });
    });
  }

  componentDidMount() {
    this.checkActiveGame();
  }

  cancelGame() {
    VZApi.endpoints.game
      .getAll(
        {},
        "cancelGame?gameId=" +
          this.state.onlineGameModel.activeGame.gameRequestID
      )
      .then((dt) => {
        var data = dt.data;
        this.setState({
          onlineGameModel: {
            HasActiveGame: false,
            Message: "",
            ActiveGame: {},
            ActiveTournoment: {},
          },
        });
      })
      .catch((err, i) => {
        console.log(err);
      });
  }

  renderBlock() {
    if (this.state.isBlocking)
      return <MyBlockLoader loadingMsg="در حال ساخت بازی"></MyBlockLoader>;
    else return "";
  }
  render() {
    const blk = this.renderBlock();
    if (!this.state.pageLoadComplete) return <MyLoader size={30}></MyLoader>;
    else if (!this.state.onlineGameModel.hasActiveGame)
      return (
        <div>
          {blk}
          <div className="buttonCGame">
            <div className="swiper-container">
              <div className="swiper-wrapper">
                <div className="swiper-slide">
                  <div className="divGameTypeBorder">
                    <div className="gt-title">
                      <div className="gt-title-r"></div>
                      <div className="gt-title-m"> مبتدی</div>
                      <div className="gt-title-l"></div>
                    </div>
                    <div className="divGameType">
                      <div className="divGameContent">
                        <div className="divGameContent-Row ">
                          <label className="lblGameContent-Outline vzOT ml-1">
                            ورودی
                          </label>
                          <div className="divGameContent-Text">
                            <label className="lblGameContent pt-1 fts23">
                              ۵۰
                            </label>
                            <div className="divGameRow-CoinIcon">
                              <i className="shz-coins"></i>
                            </div>
                          </div>
                        </div>
                        <div className="divGameContent-Row">
                          <label className="lblGameContent-Outline vzOT">
                            جایزه
                          </label>
                          <div className="divGameContent-Text">
                            <label className="lblGameContent pt-1  fts23">
                              ۱۰۰
                            </label>
                            <div className="divGameRow-CoinIcon">
                              <i className="shz-coins"></i>
                            </div>
                          </div>
                        </div>
                        <div className="divGameContent-Row">
                          <label className="lblGameContent-Outline vzOT">
                            امتیاز
                          </label>
                          <div className="divGameContent-Text divContent-Score">
                            <i className="shz-score1 divContent-ScoreIcon"></i>
                            <div className="lblGameContent scoreWin">
                              <span> برد :</span>
                              <span>۵۰ +</span>
                            </div>
                            <div className="lblGameContent scoreDraw">
                              <span>مساوی :</span>
                              <span> ۱۵ +</span>
                            </div>
                            <div className="lblGameContent scoreLose">
                              <span>باخت :</span>
                              <span>۱۰ -</span>
                            </div>
                          </div>
                          <div className="divGameInfo">
                            <i className="fa fa-info"></i>
                          </div>
                        </div>
                        <div className="divGameContent-Row justify-content-center ">
                          <button
                            gtype="1"
                            onClick={() => {
                              this.CreateGame(1, 0);
                            }}
                            itemindex="0"
                            className="reqGame btnGame-Start "
                          >
                            شروع بازی
                          </button>
                        </div>
                      </div>
                    </div>
                  </div>
                </div>
                <div className="swiper-slide">
                  <div className="divGameTypeBorder">
                    <div className="gt-title">
                      <div className="gt-title-r"></div>
                      <div className="gt-title-m"> متوسط</div>
                      <div className="gt-title-l"></div>
                    </div>
                    <div className="divGameType">
                      <div className="divGameContent">
                        <div className="divGameContent-Row ">
                          <label className="lblGameContent-Outline ml-1  vzOT">
                            ورودی
                          </label>
                          <div className="divGameContent-Text">
                            <label className="lblGameContent pt-1 fts23">
                              ۱۰۰
                            </label>
                            <div className="divGameRow-CoinIcon">
                              <i className="shz-coins"></i>
                            </div>
                          </div>
                        </div>
                        <div className="divGameContent-Row">
                          <label className="lblGameContent-Outline   vzOT">
                            جایزه
                          </label>
                          <div className="divGameContent-Text">
                            <label className="lblGameContent pt-1 fts23">
                              ۲۰۰
                            </label>
                            <div className="divGameRow-CoinIcon">
                              <i className="shz-coins"></i>
                            </div>
                          </div>
                        </div>
                        <div className="divGameContent-Row">
                          <label className="lblGameContent-Outline   vzOT">
                            امتیاز
                          </label>
                          <div className="divGameContent-Text divContent-Score">
                            <i className="shz-score1 divContent-ScoreIcon"></i>
                            <div className="lblGameContent scoreWin">
                              <span> برد :</span>
                              <span>۶۰ +</span>
                            </div>
                            <div className="lblGameContent scoreDraw">
                              <span>مساوی :</span>
                              <span> ۲۰ +</span>
                            </div>
                            <div className="lblGameContent scoreLose">
                              <span>باخت :</span>
                              <span>۱۵ -</span>
                            </div>
                          </div>
                          <div className="divGameInfo">
                            <i className="fa fa-info"></i>
                          </div>
                        </div>
                        <div className="divGameContent-Row justify-content-center ">
                          <button
                            gtype="2"
                            onClick={() => {
                              this.CreateGame(2, 1);
                            }}
                            itemindex="1"
                            className="fotorama__select btnGame-Start reqGame"
                          >
                            شروع بازی
                          </button>
                        </div>
                      </div>
                    </div>
                  </div>
                </div>
                <div className="swiper-slide">
                  <div className="divGameTypeBorder">
                    <div className="gt-title">
                      <div className="gt-title-r"></div>
                      <div className="gt-title-m">حرفه ای</div>
                      <div className="gt-title-l"></div>
                    </div>
                    <div className="divGameType">
                      <div className="divGameContent">
                        <div className="divGameContent-Row ">
                          <label className="lblGameContent-Outline  ml-1 vzOT">
                            ورودی
                          </label>
                          <div className="divGameContent-Text">
                            <label className="lblGameContent pt-1 fts23">
                              ۳۰۰
                            </label>
                            <div className="divGameRow-CoinIcon">
                              <i className="shz-coins"></i>
                            </div>
                          </div>
                        </div>
                        <div className="divGameContent-Row">
                          <label className="lblGameContent-Outline   vzOT">
                            جایزه
                          </label>
                          <div className="divGameContent-Text">
                            <label className="lblGameContent pt-1 fts23">
                              ۶۰۰
                            </label>
                            <div className="divGameRow-CoinIcon">
                              <i className="shz-coins"></i>
                            </div>
                          </div>
                        </div>
                        <div className="divGameContent-Row">
                          <label className="lblGameContent-Outline   vzOT">
                            امتیاز
                          </label>
                          <div className="divGameContent-Text divContent-Score">
                            <i className="shz-score1 divContent-ScoreIcon"></i>
                            <div className="lblGameContent scoreWin">
                              برد :<span>۱۰۰ +</span>
                            </div>
                            <div className="lblGameContent scoreDraw">
                              مساوی :<span> ۳۰ +</span>
                            </div>
                            <div className="lblGameContent scoreLose">
                              باخت :<span>۴۰ -</span>
                            </div>
                          </div>
                          <div className="divGameInfo">
                            <i className="fa fa-info"></i>
                          </div>
                        </div>
                        <div className="divGameContent-Row justify-content-center ">
                          <button
                            gtype="4"
                            onClick={() => {
                              this.CreateGame(4, 2);
                            }}
                            itemindex="2"
                            className="fotorama__select btnGame-Start reqGame"
                          >
                            شروع بازی
                          </button>
                        </div>
                      </div>
                    </div>
                  </div>
                </div>
                <div className="swiper-slide">
                  <div className="divGameTypeBorder">
                    <div className="gt-title">
                      <div className="gt-title-r"></div>
                      <div className="gt-title-m ">سرعتی</div>
                      <div className="gt-title-l"></div>
                    </div>
                    <div className="divGameType">
                      <div className="divGameContent">
                        <div className="divGameContent-Row ">
                          <label className="lblGameContent-Outline ml-1  vzOT">
                            ورودی
                          </label>
                          <div className="divGameContent-Text">
                            <label className="lblGameContent pt-1 fts23">
                              ۵۰۰
                            </label>
                            <div className="divGameRow-CoinIcon">
                              <i className="shz-coins"></i>
                            </div>
                          </div>
                        </div>
                        <div className="divGameContent-Row">
                          <label className="lblGameContent-Outline   vzOT">
                            جایزه
                          </label>
                          <div className="divGameContent-Text">
                            <label className="lblGameContent pt-1 fts23">
                              ۱۰۰۰
                            </label>
                            <div className="divGameRow-CoinIcon">
                              <i className="shz-coins"></i>
                            </div>
                          </div>
                        </div>
                        <div className="divGameContent-Row">
                          <label className="lblGameContent-Outline   vzOT">
                            امتیاز
                          </label>
                          <div className="divGameContent-Text divContent-Score">
                            <i className="shz-score1 divContent-ScoreIcon"></i>
                            <div className="lblGameContent scoreWin">
                              <span> برد :</span>
                              <span>۱۵۰ +</span>
                            </div>
                            <div className="lblGameContent scoreDraw">
                              <span>مساوی :</span>
                              <span> ۵۰ +</span>
                            </div>
                            <div className="lblGameContent scoreLose">
                              <span>باخت :</span>
                              <span>۵۰ -</span>
                            </div>
                          </div>
                          <div className="divGameInfo">
                            <i className="fa fa-info"></i>
                          </div>
                        </div>
                        <div className="divGameContent-Row justify-content-center">
                          <button
                            gtype="6"
                            onClick={() => {
                              this.CreateGame(6, 3);
                            }}
                            itemindex="3"
                            className="fotorama__select btnGame-Start reqGame"
                          >
                            شروع بازی
                          </button>
                        </div>
                      </div>
                    </div>
                  </div>
                </div>
              </div>
              <div className="swiper-button-prev"></div>
              <div className="swiper-button-next"></div>
            </div>
          </div>
        </div>
      );
    else {
      return this.state.onlineGameModel.activeGame.isStart ? (
        <div className="buttonCGame">
          <a
            href="OnlineGame"
            className="btn btn-sm animated-button victoria-three"
          >
            بازی در حال انجام
            <div className="gameBtnScores">
              <div className="gameBtnYS">
                امتیاز شما : {this.state.onlineGameModel.activeGame.userScore}
              </div>
              <div className="gameBtnOS">
                امتیاز حریف : {this.state.onlineGameModel.activeGame.oppScore}
              </div>
            </div>
            <div>
              نام حریف : {this.state.onlineGameModel.activeGame.oppUserName}
            </div>
          </a>
        </div>
      ) : (
        <div className="buttonCGame">
          <div className="waitingForGameContainer">
            <div className="dash uno">ه</div>
            <div className="dash dos">ژ</div>
            <div className="dash tres">ا</div>
            <div className="dash cuatro">و</div>
          </div>

          <h1 id="waiting" data-text="در حال پیدا کردن حریف">
            در حال پیدا کردن حریف
          </h1>
          <AwesomeButton
            ripple
            type="secondary"
            size="medium"
            onPress={() => {
              this.cancelGame();
            }}
          >
            انصراف{" "}
          </AwesomeButton>
          {/* <a href="#" className="btn btn-light btnCancelGame" onClick={() => { this.cancelGame(); return false; }}>انصراف</a> */}
        </div>
      );
    }
  }
}
const mapStateToProps = (state) => {
  return {
    currentUser: state.currentUser,
  };
};
function mapDispatchToProps(dispatch) {
  return {
    logoutUser: () => dispatch(logoutUser()),
  };
}
export default withRouter(
  connect(mapStateToProps, mapDispatchToProps, null, { pure: false })(
    OnlineGame
  )
);
