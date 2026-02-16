import React, { Component } from 'react'

export default class
    extends Component {
        constructor(props){
            super(props);
        }
    render() {
        return (

            <div className="card border-info mb3 mg5">
                <div className="card-header">{this.props.Title}</div>
                <div className="card-body text-info">
                    <div className="card-text">
                        {this.props.children[0] === undefined ?  this.props.children : this.props.children[0]}
                    </div>
                </div>
                {
                    this.props.HasFooter &&
                    <div className="card-footer text-muted">
                        {this.props.children[1]}
                    </div>
                }

            </div>           
        );
    }
}
