import React from "react";
import { useHistory } from "react-router-dom";

const ApiCalls = ({ requestUrl, requestParam, requestType }) => {
    const history = useHistory();
    const [apiData, setApiData] = React.useState();

    React.useEffect(() => {
        fetch(requestUrl, {
            method: requestType,
            headers: {
                'Accept': 'application/json, text/plain, */*',
                'Content-Type': 'application/json'
            },
            body: JSON.stringify(requestParam)
        })
            .then(data => data.json())
            .then(({ code, status, ...apiData }) => {
                if (code > 400) {
                    history.replace(history.location.pathname, {
                        errorStatusCode: code
                    });
                } else {
                    setApiData(apiData);
                }
            });
    }, [requestUrl, history]);

    return { data: apiData };
};

export default ApiCalls;
