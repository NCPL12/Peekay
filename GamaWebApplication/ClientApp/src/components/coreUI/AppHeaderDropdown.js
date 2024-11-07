import React, { useState, useEffect } from 'react';
import {
    CAvatar,
    CDropdown,
    CDropdownDivider,
    CDropdownHeader,
    CDropdownItem,
    CDropdownMenu,
    CDropdownToggle,
    CRow,
    CCol,
    CFormLabel
} from '@coreui/react'
import {
    cilLockLocked,
    cilSettings,
    cilUser,
} from '@coreui/icons'
import CIcon from '@coreui/icons-react'

import avatar7 from './../../assets/images/avatars/7.jpg'
import authService from '../authorization/AuthorizeService';
import { AuthenticationResultStatus } from '../authorization/AuthorizeService';
import { useHistory } from "react-router-dom";
import { DialogComponent } from '@syncfusion/ej2-react-popups';
import { TextBoxComponent } from '@syncfusion/ej2-react-inputs';
import { toast } from 'react-toastify';
import { FormValidator } from '@syncfusion/ej2-inputs';

const AppHeaderDropdown = () => {
    let formObject;

    let history = useHistory();

    const logout = async e => {
        e.preventDefault();

        const result = await authService.signOut();

        switch (result.status) {
            case AuthenticationResultStatus.Success:
                history.push("/login");
                break;
            case AuthenticationResultStatus.Fail:
                history.push("/login");
                break;
            default:
                throw new Error(`Invalid status result ${result.status}.`);
        }
    }

    const userData = authService.getUserData();
    const [usernameText, setUsernameText] = useState("");
    const [friendlyNameText, setFriendlyNameText] = useState("");
    const [roleText, setRoleText] = useState("");
    const [foundryText, setFoundryText] = useState("");
    const [customerText, setCustomerText] = useState("");
    const [foundryId, setFoundryId] = useState("");
    const [customerId, setCustomerId] = useState("");
    const [password, setPassword] = useState();
    const [confirmPassword, setConfirmPassword] = useState();
    const [oldPassword, setOldPassword] = useState();

    userData.then(function (result) {
        setUsernameText(result.userViewModel.UserName);
        setFriendlyNameText(result.userViewModel.FriendlyName);
        setRoleText(result.userViewModel.RoleName);
        setFoundryText(result.userViewModel.FoundryName);
        setCustomerText(result.userViewModel.CustomerName);
        setFoundryId(result.userViewModel.FoundryId)
        setCustomerId(result.userViewModel.CustomerId)
    });

    //#region Profile content
    const profileContent = () => {
        return (
            <div>
                <CRow className="mb-3">
                    <CCol xs="auto">
                        <CFormLabel className="col-form-label">Username : </CFormLabel>
                    </CCol>
                    <CCol xs="auto">
                        <CFormLabel className="col-form-label">{usernameText} </CFormLabel>
                    </CCol>
                </CRow>
                <CRow className="mb-3">
                    <CCol xs="auto">
                        <CFormLabel className="col-form-label">Friendly Name : </CFormLabel>
                    </CCol>
                    <CCol xs="auto">
                        <CFormLabel className="col-form-label">{friendlyNameText} </CFormLabel>
                    </CCol>
                </CRow>
                <CRow className="mb-3">
                    <CCol xs="auto">
                        <CFormLabel className="col-form-label">Role : </CFormLabel>
                    </CCol>
                    <CCol xs="auto">
                        <CFormLabel className="col-form-label">{roleText} </CFormLabel>
                    </CCol>
                </CRow>
                {foundryId > 0 ?
                    <CRow className="mb-3">
                        <CCol xs="auto">
                            <CFormLabel className="col-form-label">Foundry : </CFormLabel>
                        </CCol>
                        <CCol xs="auto">
                            <CFormLabel className="col-form-label">{foundryText} </CFormLabel>
                        </CCol>
                    </CRow> : ""}
                {customerId > 0 ?
                    <CRow className="mb-3">
                        <CCol xs="auto">
                            <CFormLabel className="col-form-label">Customer : </CFormLabel>
                        </CCol>
                        <CCol xs="auto">
                            <CFormLabel className="col-form-label">{customerText} </CFormLabel>
                        </CCol>
                    </CRow> : ""}
            </div>
        );
    }

    const profileButtons = [{
        buttonModel: {
            content: 'Close',
            cssClass: 'e-flat',
            isPrimary: true,
        },
        'click': () => {
            profileSubmitClick();
        }
    }];

    let profileInstance = null;

    function profileSubmitClick() {
        profileInstance.hide();
    }

    function showProfile() {
        profileInstance.show();
    }

    //#endregion

    //#region Change Password

    let customFnForConfirmPassword = (args) => {
        return password === confirmPassword;
    };

    const options = {
        // validation rules
        rules: {
            oldPassword: {
                required: [true, '* Please enter your old password'],
            },
            newPassword: {
                required: [true, '* Please enter your new password']
            },
            confirmPassword: {
                required: [true, '* Please confirm password'], range: [customFnForConfirmPassword, 'Password and confirm password ']
            },
        },
    };

    useEffect(() => {
        // initialize the form validator
        formObject = new FormValidator('#form1', options);
    });

    const floatFocus = (args) => {
        args.target.parentElement.classList.add('e-input-focus');
    }
    const floatBlur = (args) => {
        args.target.parentElement.classList.remove('e-input-focus');
    }

    const changePasswordContent = () => {
        return (<form id="form1" method="post">
            <CRow className="mb-3">
                <CCol sm={5}>
                    <CFormLabel className="col-form-label">Old Password : </CFormLabel>
                </CCol>
                <CCol sm={6}>
                    <TextBoxComponent id="oldPassword" name="oldPassword" type='password' onChange={e => setOldPassword(e.target.value)}
                        placeholder="Enter Old Password" data-msg-containerid="oldPasswordError" onFocus={floatFocus}
                        onBlur={floatBlur} />
                    <div id="oldPasswordError" />
                </CCol>
            </CRow>
            <CRow className="mb-3">
                <CCol sm={5}>
                    <CFormLabel className="col-form-label">New Password : </CFormLabel>
                </CCol>
                <CCol sm={6}>
                    <TextBoxComponent id="newPassword" name="newPassword" type='password' onChange={e => setPassword(e.target.value)}
                        placeholder="Enter New Password" data-msg-containerid="passwordError"/>
                    <div id="passwordError" />
                </CCol>
            </CRow>
            <CRow className="mb-3">
                <CCol sm={5}>
                    <CFormLabel className="col-form-label">Confirm Password : </CFormLabel>
                </CCol>
                <CCol sm={6}>
                    <TextBoxComponent id="confirmPassword" name="confirmPassword" type='password' onChange={e => setConfirmPassword(e.target.value)}
                        placeholder="Confirm Password" data-msg-containerid="confirmPasswordError" />
                    <div id="confirmPasswordError" />
                </CCol>
            </CRow>
        </form>);
    }

    const changePasswordButtons = [{
        buttonModel: {
            content: 'Change Password',
            cssClass: 'e-flat',
            isPrimary: true,
        },
        'click': () => {
            changePasswordClick();
        }
    }, {
        buttonModel: {
            content: 'Cancel',
            cssClass: 'e-flat',
            isPrimary: true,
        },
        'click': () => {
            cancelChangePasswordClick();
        }
    }];

    let changePasswordInstance = null;

    const changePasswordClick = async e => {
        if (formObject.validate()) {
            const result = await authService.changePassword({
                password,
                oldPassword
            });

            if (result.isSuccess) {
                toast.success(result.message);
                changePasswordInstance.hide();
            } else {
                toast.error(result.message);
            }
        }
    }

    function cancelChangePasswordClick() {
        formObject.element.reset();
        changePasswordInstance.hide();
    }

    function showChangePassword() {
        formObject.element.reset();
        changePasswordInstance.show();
    }

    //#endregion

    return (
        <div>         
            <CDropdown variant="nav-item">
                <CDropdownToggle placement="bottom-end" className="py-0" caret={false}>
                    <CAvatar src={avatar7} size="md" status="success" alt={friendlyNameText} title={friendlyNameText} />
                </CDropdownToggle>
                <CDropdownMenu className="pt-0" placement="bottom-end">
                    <CDropdownHeader className="bg-light fw-semibold py-2">Settings</CDropdownHeader>
                    <CDropdownItem onClick={showProfile} className="changeMousePointer">
                        <CIcon icon={cilUser} className="me-2" />Profile
                </CDropdownItem>
                    <CDropdownItem onClick={showChangePassword} className="changeMousePointer">
                        <CIcon icon={cilSettings} className="me-2" />Change Password
                </CDropdownItem>
                    <CDropdownDivider />
                    <CDropdownItem onClick={logout} className="changeMousePointer">
                        <CIcon icon={cilLockLocked} className="mfe-2" />Log out
                </CDropdownItem>
                </CDropdownMenu>
            </CDropdown>
            <DialogComponent isModal={true} id='profileDialog' width='400px' target='#dialog-target-rightCog' header='Profile' visible={false} closeOnEscape={false} showCloseIcon={true}
                buttons={profileButtons} ref={dialog => profileInstance = dialog}
                position={{ X: 'center', Y: 'center' }} >
                <div>{profileContent()}</div>
            </DialogComponent>

            <DialogComponent isModal={true} id='changePasswordDialog' width='400px' target='#dialog-target-rightCog' header='Change Password' visible={false} closeOnEscape={false} showCloseIcon={true}
                buttons={changePasswordButtons} ref={dialog => changePasswordInstance = dialog}
                position={{ X: 'center', Y: 'center' }} >
                <div>{changePasswordContent()}</div>
            </DialogComponent>
        </div>
    )
}

export default AppHeaderDropdown
