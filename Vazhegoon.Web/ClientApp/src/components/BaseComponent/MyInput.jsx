import React, { Component } from 'react';
import { DebounceInput } from 'react-debounce-input';

export default class MyInput extends Component {
    constructor(props) {
        super(props);
        // this.state = { value: '' }

        this.handleChange = this.handleChange.bind(this);
        this._handleKeyDown = this._handleKeyDown.bind(this);
    }
    _handleKeyDown = (e) => {
        if (e.key === 'Enter') {
            this.props.onEnter();
        }
    }
    handleChange(e) {
        this.props.onChange(e.target.name, e.target.value);
        // this.setState({ value: e.target.value });
    }

    render() {
        const className = `form-control inputField my-1 ${this.props.className}`;
        return (
            <DebounceInput  debounceTimeout={300}  value={this.props.inpValue} placeholder={this.props.placeHolder} className={className} type="text" name={this.props.name} onChange={this.handleChange} onKeyDown={this._handleKeyDown}>

            </DebounceInput>
            // <input value={this.props.inpValue} placeholder={this.props.placeHolder} className={className} type="text" name={this.props.name} onBlur={this.handleChange} onKeyDown={this._handleKeyDown} />
        );
    }
}
