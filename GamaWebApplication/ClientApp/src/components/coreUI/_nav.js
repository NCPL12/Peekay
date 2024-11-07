import React from 'react'
import CIcon from '@coreui/icons-react'
import { CNavGroup, CNavItem, CNavTitle } from '@coreui/react'
import {
    cilPuzzle,
    cilSpeedometer,
    cilGrid,
    cilPencil,
    cilFactory,
    cilTask
} from '@coreui/icons'

const navigation = {
    adminNavItems: [
        {
            component: CNavItem,
            name: 'Dashboard',
            to: '/dashboard',
            icon: <CIcon icon={cilSpeedometer} customClassName="nav-icon" />,
            badge: {
                color: 'info',
                text: 'NEW',
            },
        },
        {
            component: CNavGroup,
            name: 'Company Setup',
            route: '/company-setup',
            icon: <CIcon icon={cilTask} customClassName="nav-icon" />,
            items: [
                {
                    component: CNavItem,
                    name: 'Company',
                    to: '/company-setup/company',
                },
                {
                    component: CNavItem,
                    name: 'Foundry',
                    to: '/company-setup/foundry',
                },
                {
                    component: CNavItem,
                    name: 'Users',
                    to: '/company-setup/users',
                },
                {
                    component: CNavItem,
                    name: 'Energy',
                    to: '/company-setup/energy',
                },
                {
                    component: CNavItem,
                    name: 'Thickness-Energy',
                    to: '/company-setup/thickness-energy',
                },
                {
                    component: CNavItem,
                    name: 'Film Sizes',
                    to: '/company-setup/film-sizes',
                },
                {
                    component: CNavItem,
                    name: 'Technicians',
                    to: '/company-setup/technicians',
                },
                {
                    component: CNavItem,
                    name: 'Master Data',
                    to: '/company-setup/master-data',
                },
            ],
        },
        {
            component: CNavGroup,
            name: 'Foundry Setup',
            route: '/foundry-setup',
            icon: <CIcon icon={cilFactory} customClassName="nav-icon" />,
            items: [
                {
                    component: CNavItem,
                    name: 'Customers',
                    to: '/foundry-setup/customers',
                },
                {
                    component: CNavItem,
                    name: 'Coverages',
                    to: '/foundry-setup/coverage',
                },
                {
                    component: CNavItem,
                    name: 'Fixed Patterns',
                    to: '/foundry-setup/fixed-patterns',
                },
                {
                    component: CNavItem,
                    name: 'Welders',
                    to: '/foundry-setup/welder',
                }
            ],
        },
        {
            component: CNavGroup,
            name: 'Entry',
            route: '/entry',
            icon: <CIcon icon={cilPencil} customClassName="nav-icon" />,
            items: [
                {
                    component: CNavItem,
                    name: 'Film Transactions',
                    to: '/entry/film-transactions',
                },
                {
                    component: CNavItem,
                    name: 'Radiography Entry',
                    to: '/entry/radiography-entry',
                },
                {
                    component: CNavItem,
                    name: 'Corner Stickers',
                    to: '/entry/corner-stickers',
                }
            ],
        },
        {
            component: CNavGroup,
            name: 'Reports',
            route: '/reports',
            icon: <CIcon icon={cilGrid} customClassName="nav-icon" />,
            items: [
                {
                    component: CNavItem,
                    name: 'Film Consumption',
                    to: '/reports/film-consumption',
                },
                {
                    component: CNavItem,
                    name: 'Film Stock Report',
                    to: '/reports/film-stock-report',
                },
                {
                    component: CNavItem,
                    name: 'Casting Status',
                    to: '/reports/casting-status',
                },
                {
                    component: CNavItem,
                    name: 'Casting Handled',
                    to: '/reports/casting-handled',
                },
                {
                    component: CNavItem,
                    name: 'Casting History',
                    to: '/reports/casting-history',
                },
                {
                    component: CNavItem,
                    name: 'Shiftwise Performance',
                    to: '/reports/shiftwise-performance',
                },
                {
                    component: CNavItem,
                    name: 'FP Performance',
                    to: '/reports/fp-performance',
                },
                {
                    component: CNavItem,
                    name: 'Changes Made',
                    to: '/reports/changes-made',
                },
                {
                    component: CNavItem,
                    name: 'Retake Reasons',
                    to: '/reports/retake-reasons',
                }
            ],
        },
    ],

    supervisorNavItems: [
        {
            component: CNavItem,
            name: 'Dashboard',
            to: '/dashboard',
            icon: <CIcon icon={cilSpeedometer} customClassName="nav-icon" />,
            badge: {
                color: 'info',
                text: 'NEW',
            },
        },
        {
            component: CNavGroup,
            name: 'Foundry Setup',
            route: '/foundry-setup',
            icon: <CIcon icon={cilFactory} customClassName="nav-icon" />,
            items: [
                {
                    component: CNavItem,
                    name: 'Customers',
                    to: '/foundry-setup/customers',
                },
                {
                    component: CNavItem,
                    name: 'Fixed Patterns',
                    to: '/foundry-setup/fixed-patterns',
                },
                {
                    component: CNavItem,
                    name: 'Welders',
                    to: '/foundry-setup/welder',
                }
            ],
        },
        {
            component: CNavGroup,
            name: 'Entry',
            route: '/entry',
            icon: <CIcon icon={cilPencil} customClassName="nav-icon" />,
            items: [
                {
                    component: CNavItem,
                    name: 'Film Transactions',
                    to: '/entry/film-transactions',
                },
                {
                    component: CNavItem,
                    name: 'Radiography Entry',
                    to: '/entry/radiography-entry',
                },
                {
                    component: CNavItem,
                    name: 'Corner Stickers',
                    to: '/entry/corner-stickers',
                }
            ],
        },
        {
            component: CNavGroup,
            name: 'Reports',
            route: '/reports',
            icon: <CIcon icon={cilGrid} customClassName="nav-icon" />,
            items: [
                {
                    component: CNavItem,
                    name: 'Film Consumption',
                    to: '/reports/film-consumption',
                },
                {
                    component: CNavItem,
                    name: 'Film Stock Report',
                    to: '/reports/film-stock-report',
                },
                {
                    component: CNavItem,
                    name: 'Casting Status',
                    to: '/reports/casting-status',
                },
                {
                    component: CNavItem,
                    name: 'Shiftwise Performance',
                    to: '/reports/shiftwise-performance',
                },
                {
                    component: CNavItem,
                    name: 'FP Performance',
                    to: '/reports/fp-performance',
                }
            ],
        },
    ],

    clerkNavItems: [
        {
            component: CNavItem,
            name: 'Dashboard',
            to: '/dashboard',
            icon: <CIcon icon={cilSpeedometer} customClassName="nav-icon" />,
            badge: {
                color: 'info',
                text: 'NEW',
            },
        },
        {
            component: CNavGroup,
            name: 'Foundry Setup',
            route: '/foundry-setup',
            icon: <CIcon icon={cilFactory} customClassName="nav-icon" />,
            items: [
                {
                    component: CNavItem,
                    name: 'Fixed Patterns',
                    to: '/foundry-setup/fixed-patterns',
                }
            ],
        },
        {
            component: CNavGroup,
            name: 'Entry',
            route: '/entry',
            icon: <CIcon icon={cilPencil} customClassName="nav-icon" />,
            items: [
                {
                    component: CNavItem,
                    name: 'Film Transactions',
                    to: '/entry/film-transactions',
                },
                {
                    component: CNavItem,
                    name: 'Radiography Entry',
                    to: '/entry/radiography-entry',
                },
                {
                    component: CNavItem,
                    name: 'Corner Stickers',
                    to: '/entry/corner-stickers',
                }
            ],
        }
    ],

    managingDirectorNavItems: [
        {
            component: CNavItem,
            name: 'Dashboard',
            to: '/dashboard',
            icon: <CIcon icon={cilSpeedometer} customClassName="nav-icon" />,
            badge: {
                color: 'info',
                text: 'NEW',
            },
        },
        {
            component: CNavGroup,
            name: 'Reports',
            route: '/reports',
            icon: <CIcon icon={cilGrid} customClassName="nav-icon" />,
            items: [
                {
                    component: CNavItem,
                    name: 'Film Consumption',
                    to: '/reports/film-consumption',
                },
                {
                    component: CNavItem,
                    name: 'Film Stock Report',
                    to: '/reports/film-stock-report',
                },
                {
                    component: CNavItem,
                    name: 'Casting Status',
                    to: '/reports/casting-status',
                },
                {
                    component: CNavItem,
                    name: 'Shiftwise Performance',
                    to: '/reports/shiftwise-performance',
                },
                {
                    component: CNavItem,
                    name: 'FP Performance',
                    to: '/reports/fp-performance',
                },
                {
                    component: CNavItem,
                    name: 'Changes Made',
                    to: '/reports/changes-made',
                }
            ],
        },
    ],

    customerNavItems: [
        {
            component: CNavItem,
            name: 'Dashboard',
            to: '/dashboard',
            icon: <CIcon icon={cilSpeedometer} customClassName="nav-icon" />,
            badge: {
                color: 'info',
                text: 'NEW',
            },
        },
        {
            component: CNavGroup,
            name: 'Entry',
            route: '/entry',
            icon: <CIcon icon={cilPencil} customClassName="nav-icon" />,
            items: [
                {
                    component: CNavItem,
                    name: 'Radiography Entry',
                    to: '/entry/radiography-entry',
                }
            ],
        },
        {
            component: CNavGroup,
            name: 'Reports',
            route: '/reports',
            icon: <CIcon icon={cilGrid} customClassName="nav-icon" />,
            items: [
                {
                    component: CNavItem,
                    name: 'Casting Status',
                    to: '/reports/casting-status',
                },
                {
                    component: CNavItem,
                    name: 'FP Performance',
                    to: '/reports/fp-performance',
                }
            ],
        },
    ],

    noAccessNavItems: [
        {
            component: CNavItem,
            name: 'Dashboard',
            to: '/dashboard',
            icon: <CIcon icon={cilSpeedometer} customClassName="nav-icon" />,
            badge: {
                color: 'info',
                text: 'NEW',
            },
        }
    ]

}

export default navigation;