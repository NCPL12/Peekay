import React from 'react'
import {
    TheContent,
    TheSidebar,
    TheFooter,
    TheHeader
} from './index'
import { ToastContainer } from 'react-toastify';
import 'react-toastify/dist/ReactToastify.css';

const TheLayout = () => {

    return (
        <div id='dialog-target-rightCog'>
            <ToastContainer />
            <TheSidebar />
            <div className="wrapper d-flex flex-column min-vh-100 bg-light">
                <TheHeader />
                <div className="body flex-grow-1 px-3">
                    <TheContent />
                </div>
                <TheFooter />
            </div>
        </div>
    )
}

export default TheLayout
