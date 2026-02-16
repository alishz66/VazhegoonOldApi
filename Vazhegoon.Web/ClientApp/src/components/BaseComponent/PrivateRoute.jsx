import React from 'react'
import {
  BrowserRouter as Router,
  Route,
  Link,
  Redirect,
  withRouter
} from 'react-router-dom';
const PrivateRoute = ({ component: Component, ...rest }) => (
    <Route {...rest} render={(props) => (
    /*authenticate*/ true === true
        ? <Component {...props} />
        : <Redirect to='/login' />
    )} />
  )
  export default PrivateRoute;