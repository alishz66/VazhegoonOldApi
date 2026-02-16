import React from 'react';
import { MDBContainer, MDBNotification } from "mdbreact";
import { enumMessageType } from '../../constants/action-types';
const autoHideTime = 3000;
const Notification = (msg, messageType) => {
    switch (messageType) {
        case enumMessageType.Info:
            return <MDBNotification
                bodyClassName="msgBody-Info"
                className="msgMain-Info"
                autohide={autoHideTime}
                closeClassName="msgClose-Info"
                fade
                iconClassName="msgIcon-Info"
                show
                titleClassName="msgTitle-Info"
                icon="info"
                title="پیام"
                message={msg}
            />;
        case enumMessageType.Warning:
            return <MDBNotification
                bodyClassName="msgBody-Warn"
                className="msgMain-Warn"
                autohide={autoHideTime}
                closeClassName="msgClose-Warn"
                fade
                iconClassName="msgIcon-Warn"
                show
                titleClassName="msgTitle-Warn"
                title="هشدار"
                icon="exclamation-triangle"
                message={msg}
            />;
        case enumMessageType.Error:
            return <MDBNotification
                bodyClassName="msgBody-Error"
                className="msgMain-Error"
                autohide={autoHideTime}
                closeClassName="msgClose-Error"
                fade
                iconClassName="msgIcon-Error"
                show
                titleClassName="msgTitle-Error"
                icon="exclamation"
                title="خطا"
                message={msg}
            />;
            case enumMessageType.Success:
            return <MDBNotification
                bodyClassName="msgBody-Success"
                className="msgMain-Success"
                autohide={autoHideTime}
                closeClassName="msgClose-Success"
                fade
                iconClassName="msgIcon-Success"
                show
                titleClassName="msgTitle-Success"
                icon="check-circle"
                title="پیام"
                message={msg}
            />;
        default:
            return null;
    }
}
export const ShowMessage = (props) => {
    // const msgType = props.messageType;
    return (
        <MDBContainer className="msgContainer" style={{ direction: "ltr" }}>
            {
                props.messages.map((msg, idx) => {
                    return (
                        Notification(msg, props.messageType)
                    )
            })
        }
        </MDBContainer>
    )
}
