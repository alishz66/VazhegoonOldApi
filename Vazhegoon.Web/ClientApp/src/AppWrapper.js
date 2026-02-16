import React, { Component, Fragment } from 'react';
import { Route, withRouter, Switch } from 'react-router';
import { getProfileFetch } from "./actions";
import { connect } from "react-redux";
import App from './App';
import './components/Login/Site.css'
import './content/css/font.css'
import './content/css/buttons.css'
import './content/css/home.css'
import './content/css/main.css'
import Game from './components/Game';
import MyLoader from './components/BaseComponent/MyLoader';
import Login from './components/Login/Login';
import MessageContainer from './components/BaseComponent/MessageContainer';

class AppWapper extends Component {
    constructor(props) {
        super(props);
        this.state = {
            isUserAuthenticated: false
        }
    }
    componentWillMount() {
    }
    componentDidMount = () => {
        this.props.getProfileFetch();
    }
    render() {
        return (
            (this.props.currentUser.id == undefined) ?
                (localStorage.token && !this.props.userAuthChecked) ? <MyLoader size={30}>
                </MyLoader> :
                    <Fragment>
                        <Login />
                        <MessageContainer></MessageContainer>
                    </Fragment>
                :
                <Fragment>
                    <Switch>
                        <Route path="/game" component={() => <Game />} />
                        <Route exact path="**" component={() => <App />} />
                    </Switch>
                </Fragment>
        );
    }
}

const mapStateToProps = state => {
    return {
        currentUser: state.currentUser,
        userCoins: state.userCoins,
        userWinPoints: state.userPoints,
        userAuthChecked: state.userAuthChecked
    };
};

function mapDispatchToProps(dispatch) {
    return {
        getProfileFetch: () => dispatch(getProfileFetch())
    }
}

export default withRouter(connect(mapStateToProps, mapDispatchToProps)(AppWapper));