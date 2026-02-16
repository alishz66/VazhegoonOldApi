import React from 'react';
import { connect } from "react-redux";

const mapStateToProps = state => {
    return {
        pgHeader: state.pgHeader
    };
};
const ConnectedPGHeader = ({ pgHeader }) => {
    return (
        <span>{pgHeader}</span>
    )
}

const PGHeader = connect(mapStateToProps)(ConnectedPGHeader);
export default PGHeader;