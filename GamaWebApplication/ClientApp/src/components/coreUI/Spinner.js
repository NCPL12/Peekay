import React from "react";
import {
    CSpinner
} from '@coreui/react';
export const Spinner = () => {
    return (
        <div className="d-flex justify-content-between align-items-center">
            <CSpinner size="sm" variant="grow" />            
        </div>
    );
};