import React from 'react'
import { useSelector, useDispatch } from 'react-redux'

import {
    CSidebar, CSidebarBrand, CSidebarNav, CSidebarToggler, CRow, CCol, CFormLabel
} from '@coreui/react'

import { AppSidebarNav } from './AppSidebarNav'
import SimpleBar from 'simplebar-react'
import 'simplebar/dist/simplebar.min.css'

// sidebar nav config
import navigation from './_nav'
import Logo from '../../assets/icons/Gama_Logo.png'

const TheSidebar = () => {
    const dispatch = useDispatch()
    const unfoldable = useSelector((state) => state.sidebarUnfoldable)
    const sidebarShow = useSelector((state) => state.sidebarShow)
    let userRole = localStorage.getItem('UserRole');
    let navs;
    switch (userRole) {
        case "Admin":
            navs = navigation.adminNavItems;
            break;
        case "Customer":
            navs = navigation.customerNavItems;
            break;
        case "Clerk":
            navs = navigation.clerkNavItems;
            break;
        case "Managing Director":
            navs = navigation.managingDirectorNavItems;
            break;
        case "Corrector":
            navs = navigation.noAccessNavItems;
            break;
        case "Foundry Supervisor":
            navs = navigation.supervisorNavItems;
            break;
        default:
            navs = navigation.noAccessNavItems;
            break;
    }

    return (
        <CSidebar
            position="fixed"
            unfoldable={unfoldable}
            visible={sidebarShow}
            onVisibleChange={(visible) => {
                dispatch({ type: 'set', sidebarShow: visible })
            }}
        >
            <CSidebarBrand className="d-none d-md-flex" to="/">
                <CRow className="align-items-center">
                    <CCol xs="2">
                        <img src={Logo} width="40" height="40"></img>
                    </CCol>
                    <CCol >
                        <CFormLabel className="h5 mb-0 pl-2">Ragiography Tracker</CFormLabel>
                    </CCol>
                </CRow>
            </CSidebarBrand>
            <CSidebarNav>
                <SimpleBar>
                    <AppSidebarNav items={navs} />
                </SimpleBar>
            </CSidebarNav>
            <CSidebarToggler
                className="d-none d-lg-flex"
                onClick={() => dispatch({ type: 'set', sidebarUnfoldable: !unfoldable })}
            />
        </CSidebar>
    )
}

export default React.memo(TheSidebar)
