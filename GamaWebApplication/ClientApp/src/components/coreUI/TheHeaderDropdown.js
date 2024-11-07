import React, { useState } from 'react';
import {
    CBadge,
    CDropdown,
    CDropdownItem,
    CDropdownMenu,
    CDropdownToggle,
    CImg,
    CAvatar
} from '@coreui/react';
import CIcon from '@coreui/icons-react';
import authService from '../authorization/AuthorizeService';
import { AuthenticationResultStatus } from '../authorization/AuthorizeService';
import { useHistory } from "react-router-dom";
import avatar7 from './../../assets/images/avatars/7.jpg'

const TheHeaderDropdown = () => {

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
    return (
        <CDropdown
            inNav
            className="c-header-nav-items mx-2"
            direction="down">
            <CDropdownToggle className="c-header-nav-link" caret={false}>
                <CAvatar src={avatar7} size="md" />
            </CDropdownToggle>
            <CDropdownMenu className="pt-0" placement="bottom-end">               
                <CDropdownItem header tag="div" color="light" className="text-center">
                    <strong>Account</strong>
                </CDropdownItem>
                <CDropdownItem divider />
                <CDropdownItem onClick={logout}>
                    <CIcon name="cil-lock-locked" className="mfe-2" />
                        Log out
                </CDropdownItem>
            </CDropdownMenu>
        </CDropdown>
    )
}

export default TheHeaderDropdown
