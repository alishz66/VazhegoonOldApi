
import React, { Component } from 'react'
import BeatLoader from 'react-spinners/BeatLoader';
const override = {
    display: "block",
    margin: "0 auto",
    borderColor: "red",
    top: "50%",
    position: "absolute",
    left: "50%",
    marginLeft: "-50px",
    textAlign:"center"
};

export default class MyLoader extends Component {
    constructor(props) {
        super(props);
    }
    render() {
        return (
            <div className="loader" style={override}>
                <BeatLoader {...this.props}
                    sizeUnit={"px"}
                    name={"Asdassda"}
                    color={'#3dc8e7'}
                    loading={true}
                />
                در حال بارگزاری
            </div>
        )
    }
}
