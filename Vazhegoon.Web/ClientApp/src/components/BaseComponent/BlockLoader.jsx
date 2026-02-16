
import React, { Component, Fragment } from 'react'
import BeatLoader from 'react-spinners/BeatLoader';
const override = {
    display: "block",
    margin: "0 auto",
    borderColor: "red",
    top: "50%",
    position: "absolute",
    left: "50%",
    transform: "translate(-50%, -50%)",
    zIndex: 11,
    backgroundColor: "#ffffff",
    padding: "20px",
    borderRadius: 15,
    textAlign: "center",
    border: "5px solid #52c4f0"
};

const blkUI = {
    display: "block",
    margin: "0 auto",
    top: 0,
    position: "absolute",
    left: 0,
    bottom: 0,
    height: "100%",
    textAlign: "center",
    backgroundColor: "#000000",
    opacity: 0.4,
    zIndex: 10,
    width: "100%"
};

export default class MyBlockLoader extends Component {
    constructor(props) {
        super(props);
    }
    render() {
        return (
            <Fragment>
                <div style={blkUI}>
                </div>
                <div className="loader" style={override}>
                    <BeatLoader {...this.props}
                        sizeUnit={"px"}
                        name={"Asdassda"}
                        color={'#3dc8e7'}
                        loading={true}
                    />
                    {this.props.loadingMsg}
                </div>
            </Fragment>
        )
    }
}
