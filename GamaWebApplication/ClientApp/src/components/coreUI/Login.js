import React, { useState, useEffect  } from 'react';
import authService from '../authorization/AuthorizeService';
import { AuthenticationResultStatus } from '../authorization/AuthorizeService';
import { useHistory } from "react-router-dom";

import {
    CButton,
    CCard,
    CCardBody,
    CCardGroup,
    CCol,
    CContainer,
    CForm,
    CFormInput,
    CInputGroup,
    CInputGroupPrepend,
    CInputGroupText,
    CRow,
    CAlert,
    CFormLabel
} from '@coreui/react';
import CIcon from '@coreui/icons-react';
import { Spinner } from "./Spinner";
import Logo from '../../assets/icons/Gama_Logo.png'

const Login = () => {
    const [username, setUserName] = useState();
    const [password, setPassword] = useState();
    const [wrongUsernamePasswordLabel, setWrongUsernamePasswordLabel] = useState(false);
    const [wrongUsernamePasswordLabelText, setWrongUsernamePasswordLabelText] = useState("Wrong login/password");
    const [loggedInState, setLoggedInState] = useState();

    let history = useHistory();

    const handleSubmit = async e => {
        e.preventDefault();
        setLoggedInState("logging in");        

        const result = await authService.signIn({
            username,
            password
        });

        switch (result.status) {
            case AuthenticationResultStatus.Success:
                history.push("/dashboard");
                break;
            case AuthenticationResultStatus.Fail:
                setWrongUsernamePasswordLabel(true);
                setWrongUsernamePasswordLabelText(result.message);
                setLoggedInState("login failed");
                break;
            default:
                throw new Error(`Invalid status result ${result.status}.`);
        }
    }

    return (
        <div className="c-app c-default-layout updateHeightForLoginScreen">
            <div className="c-wrapper">
                <div className="c-body">
                    <div className="bg-light min-vh-100 d-flex flex-row align-items-center">
                        <CContainer>
                            <CRow className="justify-content-center">
                                <CCol md="5">
                                    <CCardGroup>
                                        <CCard className="p-2">
                                            <CCardBody>
                                                <CForm onSubmit={handleSubmit}>
                                                    <h1>Login</h1>
                                                    <p className="text-muted">Sign In to your account</p>
                                                    <CInputGroup className="mb-3">
                                                            <CInputGroupText>
                                                                <CIcon name="cil-user" />
                                                            </CInputGroupText>
                                                        <CFormInput type="text" placeholder="Username" autoComplete="username" onChange={e => setUserName(e.target.value)} />
                                                    </CInputGroup>
                                                    <CInputGroup className="mb-4">
                                                            <CInputGroupText>
                                                                <CIcon name="cil-lock-locked" />
                                                            </CInputGroupText>
                                                        <CFormInput type="password" placeholder="Password" autoComplete="current-password" onChange={e => setPassword(e.target.value)} />
                                                    </CInputGroup>
                                                    {wrongUsernamePasswordLabel ? <CAlert color="danger">
                                                        {wrongUsernamePasswordLabelText}
                                                    </CAlert> : null}
                                                    <CRow className="align-items-center">
                                                        <CCol xs="3">
                                                            <CButton color="primary" className="px-4" type="submit" disabled={!username || !password}>Login</CButton>
                                                        </CCol>
                                                        <CCol xs="4">
                                                            {loggedInState === "logging in" ? <Spinner /> : ""}
                                                        </CCol>
                                                    </CRow>
                                                </CForm>
                                            </CCardBody>
                                        </CCard>
                                    </CCardGroup>
                                </CCol>
                            </CRow>
                        </CContainer>
                    </div>
                </div>
            </div>
        </div>
    )
}

export default Login
