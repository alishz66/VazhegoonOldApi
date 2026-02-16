import React, { Component, Fragment } from 'react';
import { connect } from "react-redux";
import $ from 'jquery';
import { logoutUser, act_setUserCoins } from "../actions";
import API from '../baseJs/API';
import * as signalR from '@aspnet/signalr';
import LetterChoose from './LetterChoose';
import { withRouter } from 'react-router-dom';
import MyLoader from './BaseComponent/MyLoader';
import styles from './game.module.css'
import classNames from 'classnames'
import store from '../store';
import Rodal from 'rodal';
import 'rodal/lib/rodal.css';
import anime from 'animejs/lib/anime.es.js';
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
var gtimer = -1;
var ctx;
var intervalid;
var posChangeAnim = false;
const VZApi = new API({ url: '/api' });

class Game extends Component {
    constructor(props) {
        super(props);
        this.state = {
            pageLoadComplete: false,
            hubConnection: null,
            isBlocking: false,
            gameIsEnd: false,
            timerset: false,
            helpClick: false,
            disHelp: false,
            theCanvas: null,
            posChangeAnim: false,
            onlineGameModel: null,
            userCoins: null,
            showCancelGameModal: false,
            notReconnect: false,
            ctx: null
        }
        VZApi.createEntity({ name: 'game' });
    }


    confirmCancelGame() {
        this.showCancelModal();
        return;
        $('<div id="cancelDiv" style="display:none" class="' + styles.cancelDiv + '"></div>').appendTo('body')
            .html('<div><h6>' + "آیا مطمئن هستید" + '؟</h6></div>');
        $("#cancelDiv").dialog({
            closeOnEscape: false,
            open: function (event, ui) {
                $(".ui-dialog-titlebar-close", ui.dialog | ui).hide();
            },
            modal: true, title: 'تاییدیه انصراف', zIndex: 10000, autoOpen: true,
            width: 'auto', resizable: false,
            buttons: {
                "بلی": function () {
                    this.cancelGame();
                },
                "خیر": function () {
                    $(this).dialog("close");
                }
            }
        });
    }
    cancelGame() {
        VZApi.endpoints.game.getAll({}, 'cancelGame?gameId=' + this.state.onlineGameModel.activeGame.gameRequestID)
            .then((dt) => {
                var data = dt.data;
                // $("#cancelDiv").dialog("close");
                this.gotoOnlineGame();
            }).catch((err, i) => {
                this.hideCancelModal();
                console.log(err);
            });
    }

    refreshGame() {
        this.hideWinDialog();
        this.gotoOnlineGame();
    }
    hideWinDialog() {
        $("." + styles.blockUI).remove();
        $("." + styles.youWin).remove();
        $("." + styles.winLight).remove();
    }
    logout() {
        this.hideWinDialog();
        this.gotoHome();
    }

    CreateGamePlan(item) {
        var gpcn = 1;
        var row = $("<div></div>").addClass("row");


        if (item.wordCount > 0) {
            var dv = $("<div style='padding-right:10px'></div>").addClass("col-md-12");
            var ul = $("<ul></ul>").addClass(styles.word)
                .attr("wl", item.letterCount)
                .attr("fnd", "0");
            for (var j = 0; j < item.letterCount; j++) {
                $("<li></li>").addClass(item.remainWordCount > 0 ? styles.letter : styles.letter + " " + styles.letterEnd).appendTo(ul);
            }
            ul.appendTo(dv);
            dv.appendTo(row);
            //}
            row.appendTo("#divGamePlan");
            if (item.letterCount == 3) {
                if (item.wordCount != 0) {
                    $("<div class='" + styles.divGPBoxTitle + " " + ((item.remainWordCount > 0) ? "" : styles.success) + "'><span>" + item.remainWordCount + "</span> سه حرفی" + "</div>")
                        .attr("wl", item.letterCount)
                        .attr("wrc", item.remainWordCount)
                        .appendTo(dv);
                    gpcn++;
                }
            }
            if (item.letterCount == 4) {
                if (item.wordCount != 0) {
                    $("<div class='" + styles.divGPBoxTitle + " " + ((item.remainWordCount > 0) ? "" : styles.success) + "'><span>" + item.remainWordCount + "</span> چهار حرفی" + "</div>")
                        .attr("wl", item.letterCount)
                        .attr("wrc", item.remainWordCount)
                        .appendTo(dv);
                    gpcn++;
                }
            }
            if (item.letterCount == 5) {
                if (item.wordCount != 0) {
                    $("<div class='" + styles.divGPBoxTitle + " " + ((item.remainWordCount > 0) ? "" : styles.success) + "'><span>" + item.remainWordCount + "</span> پنج حرفی" + "</div>")
                        .attr("wl", item.letterCount)
                        .attr("wrc", item.remainWordCount)
                        .appendTo(dv);
                    gpcn++;
                }
            }
            if (item.letterCount == 6) {
                if (item.wordCount != 0) {
                    $("<div class='" + styles.divGPBoxTitle + " " + ((item.remainWordCount > 0) ? "" : styles.success) + "'><span>" + item.remainWordCount + "</span> شش حرفی" + "</div>")
                        .attr("wl", item.letterCount)
                        .attr("wrc", item.remainWordCount)
                        .appendTo(dv);
                    gpcn++;
                }
            }
            if (item.letterCount == 7) {
                if (item.wordCount != 0) {
                    $("<div class='" + styles.divGPBoxTitle + " " + ((item.remainWordCount > 0) ? "" : styles.success) + "'><span>" + item.remainWordCount + "</span> هفت حرفی" + "</div>")
                        .attr("wl", item.letterCount)
                        .attr("wrc", item.remainWordCount)
                        .appendTo(dv);
                    gpcn++;
                }
            }
        }
        var wheight = $(window).height();
        $("#divMainG").height(wheight - $("#divTopBar").height() + 10);
        //$(".divGamePlanBorder").height(($(".word").height() * $(".word").length) + 35);
        $("#divGamePlanBorder").height($("#divMainG").height() - $("#letterContainer").height() - 20);
        //$(".divMainG").css("background-position-y", ($(".divGamePlanBorder").height() - 24).toString() + "px");
    }


    letterPosChange() {
        if (posChangeAnim)
            return;
        // this.setState({ posChangeAnim: true });
        posChangeAnim = true;
        let letArray = [];
        $("circle.svItem").each(function (idx, elm) {
            letArray.push($(elm).attr("let"));
        });
        // console.log(letArray);

        $("circle.svItem").each(function (idx, elm) {
            // console.log(elm);
            let elmLet = $(elm).attr("let");
            let tempArr = letArray.slice();
            for (var i = 0; i < tempArr.length; i++) {
                if (tempArr[i] === elmLet) {
                    tempArr.splice(i, 1);
                }
            }
            let selItem = tempArr[Math.floor(Math.random() * tempArr.length)];
            let destCXCricle = $("#cr_" + selItem).attr("cx");
            let destCYCricle = $("#cr_" + selItem).attr("cy");
            let destCXText = $("#let_" + selItem).attr("x");
            let destCYText = $("#let_" + selItem).attr("y");

            anime({
                targets: "circle.sv_" + elmLet,
                cx: destCXCricle,
                cy: destCYCricle,
                duration: 700,
                easing: 'easeInOutQuad',
                complete: () => {
                    // $("circle.sv_" + elmLet).attr("cx", destCXCricle).attr("cy", destCYCricle);
                }
            });
            var th = this;
            anime({
                targets: "text.sv_" + elmLet,
                x: destCXText,
                y: destCYText,
                easing: 'easeInOutQuad',
                duration: 700,
                complete: () => {
                    // th.setState({ posChangeAnim: false });
                    posChangeAnim = false;
                }
            });
            // $("circle.sv_" + elmLet).animate({ svgCx: destCXCricle, svgCy: destCYCricle }, 700);
            // $("text.sv_" + elmLet).animate({ svgX: destCXText, svgY: destCYText }, 700, () => {
            //posChangeAnim = false;
            // });
            for (var i = 0; i < letArray.length; i++) {
                if (letArray[i] === selItem) {
                    letArray.splice(i, 1);
                }
            }
        });
        setTimeout(() => { this.falseAnim() }, 1000);
    }
    falseAnim() {
        // this.setState({ posChangeAnim: false });
        posChangeAnim = false;
    }

    showCorrectWords() {
        var wheight = $(window).height();
        $("#divCorWords").css("max-height", wheight - 60).css("overflow-y", "auto");
        if ($("#divCorWords").height > (wheight - 60))
            $("#divCorWords").height(wheight - 60);
        var calcMargin = -($("#divCorrectWords").height() / 2);
        $("#divCorrectWords").css("margin-top", calcMargin).addClass(styles['puff-in-center']).show();
        if (!this.state.gameIsEnd) {
            var blockUI = $("<div></div>").addClass(styles.blockUI);
            blockUI.appendTo("body");
        }
    }

    closeCorWords() {
        $("#divCorrectWords").hide();
        if (!this.state.gameIsEnd) {
            $("." + styles.blockUI).hide();
        }
    }

    shuffle(array) {
        var currentIndex = array.length, temporaryValue, randomIndex;

        // While there remain elements to shuffle...
        while (0 !== currentIndex) {

            // Pick a remaining element...
            randomIndex = Math.floor(Math.random() * currentIndex);
            currentIndex -= 1;

            // And swap it with the current element.
            temporaryValue = array[currentIndex];
            array[currentIndex] = array[randomIndex];
            array[randomIndex] = temporaryValue;
        }

        return array;
    }


    componentWillMount() {
    }
    componentWillUnmount() {
        console.log("componentWillUnmount accoured");
        document.body.classList.remove(styles.body);
        clearInterval(intervalid);
        // document.body.removeChild(document.getElementById("gameStyle"));
        if (this.state.hubConnection) {
            this.state.hubConnection.off("clientUPGameScore", this.clUpdateScoreCallBack);
            console.log("off called");
            this.state.hubConnection.off("oppIsReady");
            this.state.hubConnection.off("oppNotReady");
            this.setState({ notReconnect: true }, () => {
                this.state.hubConnection.stop();
            });
        }
    }
    getActiveGame() {
        VZApi.endpoints.game.getAll({}, 'activeGame').then((dt) => {
            var data = dt.data;
            console.log(data);
            if (!data.hasActiveGame)
                this.gotoOnlineGame();
            this.setState({ onlineGameModel: data }, () => {
                this.setState({ pageLoadComplete: true });
                this.startGame();
            });
        }).catch((err, i) => {
            console.log("error in api catch");
            console.log(err);
        });
    }

    gethelp(isRead) {
        if (this.state.helpClick || this.state.disHelp)
            return;
        if (this.state.userCoins < this.state.onlineGameModel.activeGame.helpPrice)
            return;
        this.setState({ helpClick: true });
        VZApi.endpoints.game.getAll({}, 'getHelp?gameId=' + this.state.onlineGameModel.activeGame.gameRequestID + '&isRead=' + isRead)
            .then((data) => {
                this.setState({ helpClick: false });
                var dt = data.data;
                if (dt.isSuccess) {
                    var hmodel = JSON.parse(dt.helpContent);
                    // store.dispatch(act_setUserCoins(dt.userCoin));
                    this.setState({ userCoins: dt.userCoin });
                    // console.log(dt);
                    // console.log(hmodel);
                    $.each(hmodel, function (idx, elm) {
                        var wrdLen = elm.WLength;
                        var wordUL = new Object();
                        if ($("." + styles.divCorWord + "[wid=" + elm.ID + "]").length === 0) {
                            wordUL = $($("." + styles.word + "[wl=" + wrdLen + "]")[0]);
                            wordUL.attr("hlpid", elm.ID);
                            $.each(elm.LetterIndexes, function (i, el) {
                                $(wordUL.find("li")[el.Index]).html(el.Letter).addClass(styles.helpLetter);
                            });
                        }
                    });
                    if (dt.helpCount == this.state.onlineGameModel.activeGame.helpCount) {
                        $("#divHelp").addClass(styles.helpDisable);
                        // disHelp = true;
                        this.setState({ disHelp: true });
                    }
                    $("#divCoin #coin").html(this.state.userCoins);
                    if (this.state.userCoins < this.state.onlineGameModel.activeGame.helpPrice) {
                        $("#divHelp").addClass(styles.helpDisable);
                        this.setState({ disHelp: true });
                        // disHelp = true;
                    }
                }
                else {
                    //fff
                }
            }).catch((err, i) => {
                this.setState({ helpClick: false });
                console.log(err);
            });
    }
    removeBlink() {
        $(".oppScore").removeClass(styles.blinkingHover);
        $("#divWordGuessed").slideUp(800, () => { $("#divWordGuessed").remove(); });
    }


    removeBlinkUser() {
        $(".yourScore").removeClass(styles.blinkingHover);
        $("#divWordGuessedUser").addClass(styles['swirl-out-bck']).removeClass(styles['swirl-in-fwd']);
        setTimeout(() => {
            $("#divWordGuessedUser").remove();
        }, 700);
    }

    removeGetCoin(coin) {
        $("." + styles.coinGet).appendTo("#divLetterBG");
        var t = $("#divCoin").position().top + 14;
        var l = $("#divCoin").position().left + 100;
        $("." + styles.coinGet).animate({ height: 0, top: t, left: l }, 700, function () {
            $(this).remove();
            $("#divCoin #coin").html(coin);
        });
    }
    clearCanvas() {
        ctx.clearRect(0, 0, this.state.theCanvas.width, this.state.theCanvas.height);
    }
    findWordINList(list, word) {
        var res;
        $.each(list, function (idx, elm) {
            if (elm.word == word)
                res = elm;
        });
        return res;
    }
    gotoOnlineGame() {
        this.props.history.push('/onlineGame');
    }
    gotoHome() {
        this.props.history.push('/home');
    }
    gameUIGenerate() {
        if (!this.state.onlineGameModel.hasActiveGame)
            this.gotoOnlineGame();

        var data = this.state.onlineGameModel.activeGame;
        console.log("i'm in GenerateUI");
        $(".yourScore").html(data.userScore);
        $(".oppScore").html(data.oppScore);
        if (this.state.onlineGameModel.activeGame.gameScore - data.userScore < data.userScore) {
            $(".yourScore").addClass(styles.winnerScore);
        }
        if (this.state.onlineGameModel.activeGame.gameScore - data.oppScore < data.oppScore) {
            $(".oppScore").addClass(styles.winnerScore);
        }
        LetterChoose.endDrag("setTimer");
        this.gethelp(true);
        //gtimer = data.SecToEnd;
        var trdist = $("#divLetterBG").width() / 3;
        var lets = data.letters;
        var cnt = lets.length;
        var deg = 360 / cnt;
        var radius = 35;
        $.each(lets, function (idx, elm) {
            var angle = idx * deg;
            var x = (radius * Math.sin(Math.PI * 2 * angle / 360)) + 50;
            var y = (radius * Math.cos(Math.PI * 2 * angle / 360)) + 50;

            var letElement = "<circle class='svItem sv_" + idx + "' id='cr_" + idx + "' letter='" + elm + "' fill='white' stroke-width='1px' stroke='#e39609' cx='" + x + "' cy='" + (y - 2) + "' r='9' let='" + idx + "' />";
            var txt = "<text id='let_" + idx + "' class='svgLet svItem sv_" + idx + "' x='" + x + "' y='" + (y - 2) + "' fill='#875905' text-anchor='middle' font-size='5px' font-weight='bold' stroke-width='1px' dy='.3em'>" + elm + "</text>";
            $("#letChoose-dots").html($("#letChoose-dots").html() + letElement + txt);
        });
        var lc = $('#letterChoose')[0];
        var pl = new LetterChoose(lc, {
            onPattern: function () {
                this.success();
            }
        });
        var cgp = this.CreateGamePlan;
        $.each(data.gamePlan, function (idx, item) {
            cgp(item);
        });
        if (data.userWords != null) {
            $.each(data.userWords, function (idx, item) {
                $("<div></div>").addClass(styles.divCorWord).html(item.word).attr("wid", item.id).attr("wrd", item.word).appendTo("." + styles.divUserCorrectWords);
                var wlength = item.word.trim().length;
                var wordUL = $("." + styles.word + "[wid=" + item.id + "]")[0];
                $(wordUL).attr("isFound", "1").attr("wrd", item.word);
                $.each(item.word.split(''), function (index, elm) {
                    $($(wordUL).find("li")[index]).html(elm).addClass(styles.correct);
                });
            });
        }
        if (data.oppWords != null) {
            $.each(data.oppWords, function (idx, item) {
                if ($("." + styles.divCorWord + "[wid=" + item.id + "]").length == 0) {
                    $("<div></div>").addClass(styles.divCorWord).html(item.word).attr("wid", item.id).attr("wrd", item.word).appendTo("." + styles.divOppCorrectWords);
                }
                var wlength = item.word.trim().length;
                var wordUL = $("." + styles.word + "[wid=" + item.id + "]")[0];
                $(wordUL).attr("isFound", "1").attr("wrd", item.word);
                $.each(item.word.split(''), function (index, elm) {
                    $($(wordUL).find("li")[index]).html(elm).addClass(styles.correctOpp);
                });
            });
        }
    }

    startTimer() {
        intervalid = setInterval(function () {
            if (gtimer > 0) {
                $("#gameTimer").html((parseInt(gtimer--, 10)));
                gtimer = parseInt(gtimer, 10);
            }
            if (gtimer == 0) {
                $("#gameTimer").html("0");
                setTimeout(LetterChoose.endDrag("end"), 2000);
                //endDrag("end");
                gtimer = -1;
                clearInterval(intervalid);
            }
        }, 1000);
    }
    clUpdateScoreCallBack = (gScoreModel) => {
        console.log("clientUPGameScore , called.");
        $(".yourScore").html(gScoreModel.userScore);
        if (this.state.onlineGameModel.activeGame.gameScore - gScoreModel.userPoint < gScoreModel.userPoint) {
            $(".yourScore").addClass(styles.winnerScore);
        }
        if (this.state.onlineGameModel.activeGame.gameScore - gScoreModel.oppPoint < gScoreModel.oppPoint) {
            $(".oppScore").addClass(styles.winnerScore);
        }
        $(".oppScore").html(gScoreModel.oppPoint);
        $(".oppScore").addClass(styles.blinkingHover);
        var wrg = $("<div id='divWordGuessed'></div>").addClass(styles.divWordGuessed).html(gScoreModel.word);
        console.log(wrg);
        wrg.appendTo("#divScore");
        wrg.slideDown(800);
        setTimeout(this.removeBlink(), 800);
        var wlength = gScoreModel.word.length;
        if ($("." + styles.divCorWord + "[wid=" + gScoreModel.wid + "]").length == 0) {
            $("<div></div>").addClass(styles.divCorWord).html(gScoreModel.word).attr("wid", gScoreModel.wid).attr("wrd", gScoreModel.word).appendTo("." + styles.divOppCorrectWords);
        }
        if ($("." + styles.word + "[hlpid=" + gScoreModel.wid + "]").length > 0) {
            var wordUL = $("." + styles.word + "[hlpid=" + gScoreModel.wid + "]");
            wordUL.attr("hlpid", null);
            wordUL.find("li").removeClass(styles.helpLetter).html("");
        }
        var wlable = $("." + styles.divGPBoxTitle + "[wl=" + wlength + "]");
        var wrc = parseInt(wlable.attr("wrc"), 10);
        wlable.find("span").html(wrc - 1);
        wlable.attr("wrc", wrc - 1);
        if (wrc - 1 == 0) {
            wlable.addClass(styles.success);
            var wrd = $("." + styles.word + "[wl=" + gScoreModel.word.length + "]");
            wrd.find("." + styles.letter).addClass(styles.letterEnd);
        }
        if (gScoreModel.isEnd) {
            this.state.hubConnection.invoke("endGameAndDisconnect", this.props.currentUser.id.toString(), this.state.onlineGameModel.activeGame.gameRequestID.toString()).then(() => {
                console.log("invoke endGameAndDisconnect successfully");
                this.setState({ gameIsEnd: true });
                this.state.hubConnection.stop();
            }).catch((err) => {
                console.log("error invoke endGameAndDisconnect");
                console.log(err);
            });
            var winner = (parseInt(gScoreModel.userPoint, 10) > parseInt(gScoreModel.oppPoint, 10)) ? "شما برنده شدید" : (parseInt(gScoreModel.userPoint, 10) == parseInt(gScoreModel.oppPoint, 10)) ? "مساوی شدید" : "حریف برنده شد";
            var ht = "<div class='" + styles.youWinRel + "' style=''><div class='" + styles.divYW + "'>" + winner + "</div>";
            ht += "<div class='" + styles.divYS + "'>امتیاز شما :‌ " + gScoreModel.userPoint + "</div>";
            ht += "<div class='" + styles.divOpS + "'>امتیاز حریف :‌ " + gScoreModel.oppPoint + "</div>";
            ht += "<img alt='خروج'  src='Images/cancel.svg' class='" + styles.imgLogout + "' />";
            ht += "<img alt='بازی جدید' src='Images/refresh.svg' class='" + styles.imgRefresh + "' />";
            ht += "<div class='" + styles.endCWords + "'><i class='shz-viewList'></i></div>";
            var blockUI = $("<div></div>").addClass(styles.blockUI);
            var winres = $("<div></div>").addClass(styles.youWin).addClass(styles['slide-in-elliptic-top-fwd']);
            var winLight = $("<div></div>").addClass(styles.winLight);
            $(ht).appendTo(winres);
            blockUI.appendTo("body");
            setTimeout(() => {
                winLight.addClass(styles['fade-in-fwd']).appendTo("body");
                setTimeout(() => {
                    winLight.removeClass(styles['fade-in-fwd']).addClass(styles.winLightSpin);
                }, 800);
            }, 500);
            winres.appendTo("body");
            $("." + styles.endCWords).on("click", () => {
                this.showCorrectWords();
            });
            $("." + styles.imgRefresh).on("click", () => {
                this.refreshGame();
            });
            $("." + styles.imgLogout).on("click", () => {
                this.logout();
            });
        }
    }
    startGame() {
        let connection = new signalR.HubConnectionBuilder()
            .withUrl("/gameHub")
            .build();

        this.setState({ hubConnection: connection }, () => {

            this.state.hubConnection.start().then(() => {
                this.registerUserToSignalr();
            });
            this.state.hubConnection.onclose(() => {
                if (this.state.notReconnect)
                    return;
                if (!this.state.gameIsEnd)
                    setTimeout(() => {
                        this.state.hubConnection.start().then(() => {
                            console.log("try to reconnect");
                            console.log(this.state.hubConnection);
                            this.registerUserToSignalr();
                            console.log("T1");
                        }).catch(() => {
                            var blockUI = $("<div></div>").addClass(styles.blockUI);
                            var waitingForOpp = $("<div id='waitingForOpp'></div>").addClass(styles.waitingForOpp).html("ارتباط شما قطع شده است. <br /> <a href='http://vazhegoon.ir/OnlineGame' style='text-decoration:none'>بارگزاری مجدد بازی</a>");
                            blockUI.appendTo("body");
                            waitingForOpp.appendTo("body");
                        });
                    }, 5000);
            });
            this.state.hubConnection.on("oppIsReady", () => {
                $("." + styles.blockUI).remove();
                $("#waitingForOpp").remove();
                console.log("opp is ready , called.");
            });
            this.state.hubConnection.on("oppNotReady", () => {
                var blockUI = $("<div></div>").addClass(styles.blockUI);
                var waitingForOpp = $("<div id='waitingForOpp'></div>").addClass(styles.waitingForOpp).html("منتظر وصل شدن حریف... <br /> نام حریف : " + this.state.onlineGameModel.activeGame.oppName);
                blockUI.appendTo("body");
                waitingForOpp.appendTo("body");
                console.log("opp not ready , called.");
            });
            this.state.hubConnection.on("clientUPGameScore", this.clUpdateScoreCallBack);
        });
        this.setState({ theCanvas: document.getElementById('myCanv') }, () => {
            console.log("here for set ctx")
            console.log(this.state.theCanvas.getContext('2d'));
            ctx = this.state.theCanvas.getContext('2d');
            this.state.theCanvas.width = $("#divLetterBG").width();
            this.state.theCanvas.height = $("#divLetterBG").width();
            LetterChoose.endDrag = (arg) => {

                this.clearCanvas();
                var word = "$emp$";
                if (arg == undefined)
                    word = $("#answer").html().trim();
                if (word == "")
                    return;
                if (word.length < 3)
                    return;
                if (word !== "$emp$") {
                    if (this.state.onlineGameModel.activeGame.allWW.indexOf(word) != -1)
                        return;
                    if ($("." + styles.divCorWord + "[wrd=" + word + "]").length > 0) {
                        return;
                    }
                }
                VZApi.endpoints.game.getAll({}, 'guessWord?gameId=' + this.state.onlineGameModel.activeGame.gameRequestID + '&word=' + word)
                    .then((dt) => {
                        var data = dt.data;
                        if (data.userScore != -1) {
                            gtimer = parseInt(data.secToEnd) + 5;
                            if (!this.state.timerset) {
                                this.startTimer();
                                // timerset = true;
                                this.setState({ timerset: true });
                            }
                            $(".yourScore").html(data.userScore);
                            $(".oppScore").html(data.oppScore);
                            if (this.state.onlineGameModel.activeGame.gameScore - data.userScore < data.userScore) {
                                $(".yourScore").addClass(styles.winnerScore);
                            }
                            if (this.state.onlineGameModel.activeGame.gameScore - data.oppScore < data.oppScore) {
                                $(".oppScore").addClass(styles.winnerScore);
                            }
                            $.each(data.oppWords, function (idx, item) {
                                if ($("." + styles.divCorWord + "[wid=" + item.id + "]").length == 0) {
                                    $("<div></div>").addClass(styles.divCorWord).html(item.word).attr("wid", item.id).attr("wrd", item.word).appendTo("." + styles.divOppCorrectWords);
                                }
                            });
                        }
                        if (data.isTrueGuess) {
                            var wordModel = this.findWordINList(data.userWords, word);
                            var upgModel = {
                                word: word,
                                wid: wordModel.id,
                                oppPoint: data.userScore,
                                userPoint: data.oppScore,
                                isEnd: data.isEnd
                            };
                            console.log("before invoke updateGameScore");
                            this.state.hubConnection.invoke("updateGameScore", upgModel).then(() => {
                                console.log("invoke updateGameScore successfully");
                            }).catch((err) => {
                                console.log("error invoke updateGameScore");
                                console.log(err);
                            });
                            // ghub.server.updateGameScore(word, wordModel.ID, data.UserScore, data.OppScore, data.IsEnd);
                            var wlength = word.length;
                            $(".yourScore").addClass(styles.blinkingHover);
                            var wrg = $("<div id='divWordGuessedUser'></div>").addClass(styles.divWordGuessedUser).addClass(styles['swirl-in-fwd']).html(word);
                            wrg.appendTo("#divScore");
                            var wordULForBlink = $("." + styles.word + "[wl=" + word.length + "]");
                            $.each(wordULForBlink.find("li"), function (idx, elm) {
                                setTimeout(function () {
                                    $(elm).addClass(styles['flip-in-ver-left']).addClass(styles.correct);
                                    $(elm).html(word[idx]);
                                }, idx * 250);
                            });
                            setTimeout(function () {
                                $.each(wordULForBlink.find("li").get().reverse(), function (idx, elm) {
                                    setTimeout(function () {
                                        $(elm).addClass(styles['flip-in-ver-right']).removeClass(styles.correct);
                                        $(elm).html("");
                                    }, idx * 250);
                                });
                            }, (wordULForBlink.find("li").length + 1) * 250);
                            //wordULForBlink.find("li").addClass("flip-in-ver-left");
                            //wrg.slideDown(800);
                            setTimeout(this.removeBlinkUser(), 1800);
                            var wlable = $("." + styles.divGPBoxTitle + "[wl=" + word.length + "]");
                            var wrc = parseInt(wlable.attr("wrc"), 10);
                            wlable.attr("wrc", wrc - 1);
                            wlable.find("span").html(wrc - 1);
                            if (wrc - 1 == 0) {
                                setTimeout(function () {
                                    wlable.addClass(styles.success);
                                    var wrd = $("." + styles.word + "[wl=" + word.length + "]");
                                    wrd.find("." + styles.letter).addClass(styles.letterEnd);
                                }, (wordULForBlink.find("li").length + 1) * 500);
                            }
                            $("<div></div>").addClass(styles.divCorWord).html(word).attr("wid", wordModel.id).attr("wrd", word).appendTo("." + styles.divUserCorrectWords);
                            if ($("." + styles.word + "[hlpid=" + wordModel.id + "]").length > 0) {
                                var wordUL = $("." + styles.word + "[hlpid=" + wordModel.id + "]");
                                wordUL.attr("hlpid", null);
                                wordUL.find("li").removeClass(styles.helpLetter).html("");
                            }
                        }
                        if (data.isExtWord) {
                            //$(".divCoin .coin").html(data.UserCoin);
                            var getCoinHtml = "<div class='" + styles.coinGet + "'>";
                            getCoinHtml += "       <div class='" + styles.front + "'></div>";
                            getCoinHtml += "       <div class='" + styles.front_b + "'></div>";
                            getCoinHtml += "       <div class='" + styles.back + "'></div>";
                            getCoinHtml += "       <div class='" + styles.back_b + "'></div>";
                            getCoinHtml += "</div>";
                            var getCoint = $(getCoinHtml);
                            getCoint.appendTo("#divScore");
                            setTimeout(this.removeGetCoin(data.userCoin), 1200);
                        }
                        if (data.isEnd) {
                            if (data.userScore == -2)
                                this.gotoOnlineGame();
                            else {
                                this.state.hubConnection.invoke("endGameAndDisconnect", this.props.currentUser.id.toString(), this.state.onlineGameModel.activeGame.gameRequestID.toString()).then(() => {
                                    console.log("invoke endGameAndDisconnect successfully");
                                    this.setState({ gameIsEnd: true });
                                    this.state.hubConnection.stop();
                                }).catch((err) => {
                                    console.log("error invoke endGameAndDisconnect");
                                    console.log(err);
                                });
                                var winner = (parseInt(data.userScore, 10) > parseInt(data.oppScore, 10)) ? "شما برنده شدید" : (parseInt(data.userScore, 10) == parseInt(data.oppScore, 10)) ? "مساوی شدید" : "حریف برنده شد";
                                var ht = "<div class='" + styles.youWinRel + "' style=''><div class='" + styles.divYW + "'>" + winner + "</div>";
                                ht += "<div class='" + styles.divYS + "'>امتیاز شما :‌ " + data.userScore + "</div>";
                                ht += "<div class='" + styles.divOpS + "'>امتیاز حریف :‌ " + data.oppScore + "</div>";
                                ht += "<img src='Images/cancel.svg' class='" + styles.imgLogout + "' />";
                                ht += "<img src='Images/refresh.svg' class='" + styles.imgRefresh + "' />";
                                ht += "<div class='" + styles.endCWords + "'><i class='shz-viewList'></i></div>";
                                var blockUI = $("<div></div>").addClass(styles.blockUI);
                                var winres = $("<div></div>").addClass(styles.youWin).addClass(styles['slide-in-elliptic-top-fwd']);
                                var winLight = $("<div></div>").addClass(styles.winLight);
                                $(ht).appendTo(winres);
                                blockUI.appendTo("body");
                                setTimeout(function () {
                                    winLight.addClass(styles['fade-in-fwd']).appendTo("body");
                                    setTimeout(function () {
                                        winLight.removeClass(styles['fade-in-fwd']).addClass(styles.winLightSpin);
                                    }, 800);
                                }, 500);
                                winres.appendTo("body");
                                $("." + styles.endCWords).on("click", () => {
                                    this.showCorrectWords();
                                });
                                $("." + styles.imgRefresh).on("click", () => {
                                    this.refreshGame();
                                });
                                $("." + styles.imgLogout).on("click", () => {
                                    this.logout();
                                });
                            }
                        }
                    }).catch((err, i) => {
                    });
                $("#answer").html("").attr("let", "");

            }

            this.gameUIGenerate();
        });

        $("#divLetterBG").height($("#divLetterBG").width());


        $(window).resize(() => {
            this.setState({ theCanvas: document.getElementById('myCanv') }, () => {
                this.state.theCanvas.width = $("#divLetterBG").width();
                this.state.theCanvas.height = $("#divLetterBG").width();
            });
            $("#divLetterBG").height($("#divLetterBG").width());
        });
    }

    registerUserToSignalr() {
        if (this.state.hubConnection.connectionState !== 1) {
            console.log("connection not started to invoke method");
            return;
        }
        console.log("before invoke register");
        this.state.hubConnection.invoke("registerUser", this.props.currentUser.id.toString(), this.state.onlineGameModel.activeGame.gameRequestID.toString()).then(() => {
            console.log("Signalr registerUser done");
        }).catch((err) => {
            console.log("error invoke");
            console.log(err);
        });
    }
    showCancelModal() {
        this.setState({ showCancelGameModal: true });
    }

    hideCancelModal() {
        this.setState({ showCancelGameModal: false });
    }
    componentDidMount() {
        this.setState({ userCoins: store.getState().userCoins });
        console.log("T2")
        document.body.classList.add(styles.body);
        this.getActiveGame();
    }
    render() {
        return (
            <Fragment>
                {
                    !this.state.pageLoadComplete ?
                        <div className={styles.divGameLoadOverlay}>
                            <MyLoader size={30}></MyLoader>
                        </div> : ""
                }
                <Rodal className={styles.cnlGameBox} measure="%" animation="flip" width={90} height={20} visible={this.state.showCancelGameModal} onClose={this.hideCancelModal.bind(this)}>
                    <div className={styles.cnlGameTitle}><h6>مطمئنی میخوای از بازی خارج بشی؟</h6></div>
                    <AwesomeButton ripple type="primary" onPress={() => { this.cancelGame(); }}>بلی </AwesomeButton>
                    <span>&nbsp;</span>
                    <AwesomeButton ripple type="secondary" onPress={() => { this.hideCancelModal(); }}>خیر</AwesomeButton>
                </Rodal>
                <div>
                    <div className="container-fluid" style={{ height: "100%", padding: "0px", overflow: "hidden" }}>
                        <div id="divTopBar" className={classNames("row", styles.divTopBar)}>
                            <div className="col-4 p-0">
                                <div className={classNames(styles.topBarBox, styles.divTimer)}>
                                    <span id="gameTimer" className={styles.gameTimer}></span>
                                    <div className={styles.divClockOuter}>
                                        <div className={styles.divClockInner}>
                                            L
                                    </div>
                                    </div>
                                </div>

                            </div>
                            <div className="col-4 p-0" style={{ direction: "ltr" }}>
                                <div id="divCoin" className={classNames(styles.topBarBox, styles.divCoin)}>
                                    <div className={styles.tpBoxTitle}>سکه ها</div>
                                    <div id="coin" className="" style={{ overflow: "hidden" }}>{this.state.userCoins}</div>
                                </div>
                            </div>
                            <div className="col-2 p-0" style={{ direction: "ltr" }}>
                                <div className={classNames(styles.topBarBox, styles.divYourScore)}>
                                    <div className={styles.tpBoxTitle}>شما</div>
                                    <div className="yourScore"></div>
                                </div>
                            </div>
                            <div className="col-2 p-0">
                                <div className={classNames(styles.topBarBox, styles.divOppScore)}>
                                    <div className={styles.tpBoxTitle}>حریف</div>
                                    <div className="oppScore"></div>
                                </div>

                            </div>
                        </div>

                        <div id="divMainG" className={classNames(styles.divMainG, "row")} style={{ width: "100%", height: "100%", margin: "0px" }}>
                            <div id="divGamePlanBorder" className={styles.divGamePlanBorder}>
                                <div className={styles.divGPBox}>
                                    <div id="divGamePlan" className={classNames(styles.divGamePlan, "col-md-6 col-sm-12 col-12 text-md-right text-right")}>

                                    </div>
                                </div>
                            </div>
                            <div id="letterContainer" className={classNames("col-md-6 col-sm-12 col-12 text-center", styles.letterContainer)}>
                                <div id="divLetterBG" className={styles.divLetterBG}>
                                    <div id='divScore' className={styles.divScore}>
                                        <div className={styles.divOppName}>
                                            <div className={styles.tpBoxTitle}>نام حریف</div>
                                            <div style={{ width: "100%", overflow: "hidden" }}>
                                                {this.state.pageLoadComplete ? this.state.onlineGameModel.activeGame.oppUserName : ""}
                                            </div>
                                        </div>
                                    </div>
                                    <canvas id="myCanv" className={styles.cnv} style={{ display: "none" }}></canvas>
                                    <svg className={styles.letterChoose} viewBox="0 0 100 100" id="letterChoose" xmlns="http://www.w3.org/2000/svg">
                                        <defs>
                                            <linearGradient id="grad" x1="0%" y1="0%" x2="0%" y2="100%">
                                                <stop offset="0%" style={{ stopColor: "#6db5ed", stopOpacity: "1" }} />
                                                <stop offset="30%" style={{ stopColor: "#d1ecff", stopOpacity: "1" }} />
                                                <stop offset="100%" style={{ stopColor: "#eff7fc", stopOpacity: "1" }} />
                                            </linearGradient>
                                            <filter id="inset-shadow">

                                                <feOffset dx='0'
                                                    dy='1' />


                                                <feGaussianBlur stdDeviation='1'
                                                    result='offset-blur' />


                                                <feComposite operator='out'
                                                    in='SourceGraphic'
                                                    in2='offset-blur'
                                                    result='inverse' />


                                                <feFlood floodColor='black'
                                                    floodOpacity='0.4'
                                                    result='color' />


                                                <feComposite operator='in'
                                                    in='color'
                                                    in2='inverse'
                                                    result='shadow' />


                                                <feComposite operator='over'
                                                    in='shadow'
                                                    in2='SourceGraphic' />
                                            </filter>
                                        </defs>
                                        <g className={styles['letChoose-actives']}></g>
                                        <g className={styles['letChoose-lines']}></g>
                                        <g id="letChoose-dots" className={styles['letChoose-dots']}>
                                        </g>
                                    </svg>
                                    <div id="answer" className={classNames(styles.answer, styles.deg180)} let="">
                                    </div>

                                </div>
                            </div>
                            <div className={classNames(styles.divToolsBorder, styles.divRightTools)}>
                                <div className={styles.divTools}>
                                    <div className={styles.divToolsTitle}>
                                        امکانات
                                </div>
                                    <div className={classNames(styles.helpBtn, styles.mrgr5, styles.letHelp)}>
                                        <i className="shz-help1"></i>
                                    </div>
                                    <div id="divHelp" className={classNames(styles.helpBtn, styles.mrgr5, styles.letHelp1, styles.divHelp)} onClick={() => { this.gethelp(false); }}>
                                        <i className={classNames("shz-coins1", styles.mrgr3)}></i>
                                        <span className={styles.hlpPrice}>{this.state.pageLoadComplete ? this.state.onlineGameModel.activeGame.helpPrice : 0}</span>
                                    </div>
                                </div>
                            </div>
                            <div className={classNames(styles.divToolsBorder, styles.divLeftTools)}>
                                <div className={styles.divTools}>
                                    <div className={styles.divToolsTitle}>
                                        امکانات
                                </div>
                                    <div className={classNames(styles.helpBtn, styles.mrgr5)} onClick={() => { this.showCorrectWords(); }}>
                                        <i className="shz-viewList"></i>
                                    </div>
                                    <div className={classNames(styles.helpBtn, styles.mrgr5)} onClick={() => { this.letterPosChange(); }}>
                                        <i className="shz-refresh"></i>
                                    </div>
                                    <div className={classNames(styles.cancelBtn, styles.mrgr5, styles.cancelIcon)} onClick={() => { this.confirmCancelGame(); }}>
                                        <i className="shz-cancel"></i>
                                    </div>
                                </div>
                            </div>
                        </div>
                    </div>
                    <div id="divCorrectWords" style={{ display: "none" }} className={styles.divCorrectWords}>
                        <div className={styles.divCorrectWordsClose} onClick={() => { this.closeCorWords() }}>

                        </div>
                        <div id="divCorWords" className={styles.divCorWords}>
                            <div className={styles.divSplit}>
                                <div className={styles.divCRWTitle}>
                                    حریف
                            </div>
                                <div className={styles.divOppCorrectWords}>

                                </div>
                            </div>
                            <div className={styles.divSplit}>
                                <div className={styles.divCRWTitle}>
                                    شما
                            </div>
                                <div className={styles.divUserCorrectWords}>

                                </div>
                            </div>
                        </div>
                    </div>
                </div>
            </Fragment>
        );
    }

}
const mapStateToProps = state => {
    return {
        currentUser: state.currentUser
    };
};
function mapDispatchToProps(dispatch) {
    return {
        logoutUser: () => dispatch(logoutUser())
    }
}
export default withRouter(connect(mapStateToProps, mapDispatchToProps, null)(Game));
