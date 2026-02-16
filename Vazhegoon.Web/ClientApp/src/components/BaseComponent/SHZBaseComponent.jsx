import React, { Component } from 'react'

export default class SHZBaseComponent extends Component {
    componentWillMount() {
        console.log("hello");
    }
    componentDidMount() {
        console.log("I'm from parent");
    }
}
