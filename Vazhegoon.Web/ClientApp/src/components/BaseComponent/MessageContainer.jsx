import React, { Component } from 'react';
import { connect } from "react-redux";
import { ShowMessage } from './Message';
import { Route, withRouter } from "react-router-dom";
import { showMessage } from '../../actions';

const mapStateToProps = state => {
    return {
        msg_isShow: state.msg_isShow,
        msg_messages: state.msg_messages,
        msg_messageType: state.msg_messageType
    };
};
function mapDispatchToProps(dispatch) {
    return {
        showMessage: msgPayload => dispatch(showMessage(msgPayload))
    };
}

class ConnectedMessageContainer extends Component {
    componentDidUpdate(prevProps) {
        if (this.props.location !== prevProps.location) {
            this.onRouteChanged();
        }
    }

    onRouteChanged() {
        // this.props.showMessage({
        //     isShow: false,
        //     messages: []
        // });
    }
    render() {
        return (

            this.props.msg_isShow ? <ShowMessage messages={this.props.msg_messages} messageType={this.props.msg_messageType}></ShowMessage> : ""

        );
    }
}
const MessageContainer = connect(mapStateToProps, mapDispatchToProps)(withRouter(ConnectedMessageContainer));

export default MessageContainer;
