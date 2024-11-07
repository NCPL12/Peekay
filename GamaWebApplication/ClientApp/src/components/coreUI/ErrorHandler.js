import React from "react";
import { useLocation } from "react-router-dom";
import { get } from "lodash";
import Page404 from "./Page404";
import Page500 from "./Page500";

const ErrorHandler = ({ children }) => {
    const location = useLocation();

    switch (get(location.state, "errorStatusCode")) {
        case 404:
            return <Page404 />;
        case 500:
            return <Page500 />;
        // ... cases for other types of errors

        default:
            return children;
    }
};

export default ErrorHandler;
