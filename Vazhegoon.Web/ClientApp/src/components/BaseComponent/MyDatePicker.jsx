import React, { Component } from "react";
import "react-persian-calendar-date-picker/lib/DatePicker.css";
import DatePicker from "react-persian-calendar-date-picker";


class MyDatePicker extends Component {
    constructor(props) {
        super(props);
        this.state = {
            selectedDayRange: { from: null, to: null }
        };
        this.setSelectedDay = this.setSelectedDay.bind(this);
    }
    setSelectedDay(arg) {
        this.setState({ selectedDayRange: { from: arg.from, to: arg.to } }, () => {
            
        });
        this.props.onChange(this.state.selectedDayRange);
    }
    value() {
        return this.state.selectedDayRange
    }
    render() {
        return (
            <div>
                <DatePicker
                    selectedDayRange={this.state.selectedDayRange}
                    onChange={this.setSelectedDay}
                    isDayRange
                    inputPlaceholder="انتخاب بازه اجرا"
                />
            </div>
        );
    }
}

export default MyDatePicker;