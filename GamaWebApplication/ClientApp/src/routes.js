import React from 'react';

const Dashboard = React.lazy(() => import('./components/customUI/Dashboard'));
const Page404 = React.lazy(() => import('./components/coreUI/Page404'));
const Page500 = React.lazy(() => import('./components/coreUI/Page500'));
const Login = React.lazy(() => import('./components/coreUI/Login'));

const Company = React.lazy(() => import('./components/customUI/company-setup/Company'));
const Energy = React.lazy(() => import('./components/customUI/company-setup/Energy'));
const FilmSizes = React.lazy(() => import('./components/customUI/company-setup/FilmSizes'));
const Foundry = React.lazy(() => import('./components/customUI/company-setup/Foundry'));
const MasterData = React.lazy(() => import('./components/customUI/company-setup/MasterData'));
const Technicians = React.lazy(() => import('./components/customUI/company-setup/Technicians'));
const ThicknessEnergy = React.lazy(() => import('./components/customUI/company-setup/ThicknessEnergy'));
const Users = React.lazy(() => import('./components/customUI/company-setup/Users'));

const CornerStickers = React.lazy(() => import('./components/customUI/entry/CornerStickers'));
const FilmTransactions = React.lazy(() => import('./components/customUI/entry/FilmTransaction'));
const RadiographyEntry = React.lazy(() => import('./components/customUI/entry/RadiographyEntry'));
const EnterRadiographyEntryReport = React.lazy(() => import('./components/customUI/entry/EnterRadiographyReport'));
const FinalRadiographyReport = React.lazy(() => import('./components/customUI/entry/FinalRadiographyReport'));

const Coverage = React.lazy(() => import('./components/customUI/foundry-setup/Coverage'));
const Customers = React.lazy(() => import('./components/customUI/foundry-setup/Customers'));
const FixedPatterns = React.lazy(() => import('./components/customUI/foundry-setup/FixedPattern'));
const FixedPatternTemplate = React.lazy(() => import('./components/customUI/foundry-setup/FixedPatternTemplate'));
const Welder = React.lazy(() => import('./components/customUI/foundry-setup/Welder'));

const CastingHandledReport = React.lazy(() => import('./components/customUI/reports/CastingHandledReport'));
const CastingHistoryReport = React.lazy(() => import('./components/customUI/reports/CastingHistoryReport'));
const CastingStatusReport = React.lazy(() => import('./components/customUI/reports/CastingStatusReport'));
const ChangesMadeReport = React.lazy(() => import('./components/customUI/reports/ChangesMadeReport'));
const FilmConsumptionReport = React.lazy(() => import('./components/customUI/reports/FilmConsumptionReport'));
const FilmStockReport = React.lazy(() => import('./components/customUI/reports/FilmStockReport'));
const FPPerformanceReport = React.lazy(() => import('./components/customUI/reports/FPPerformanceReport'));
const RetakeReasonsReport = React.lazy(() => import('./components/customUI/reports/RetakeReasonsReport'));
const ShiftwisePerformanceReport = React.lazy(() => import('./components/customUI/reports/ShiftwisePerformanceReport'));


const routes = [
    { path: '/', exact: true, name: 'Home' },
    { path: '/dashboard', name: 'Dashboard', component: Dashboard },
    { path: '/company-setup', name: 'Company Setup', component: Company, exact: true },
    { path: '/company-setup/company', name: 'Company', component: Company },
    { path: '/company-setup/foundry', name: 'Foundry', component: Foundry },
    { path: '/company-setup/users', name: 'Users', component: Users },
    { path: '/company-setup/energy', name: 'Energy', component: Energy },
    { path: '/company-setup/thickness-energy', name: 'Thickness-Energy', component: ThicknessEnergy },
    { path: '/company-setup/film-sizes', name: 'Film Sizes', component: FilmSizes },
    { path: '/company-setup/technicians', name: 'Technicians', component: Technicians },
    { path: '/company-setup/master-data', name: 'Master Data', component: MasterData },
    { path: '/entry', name: 'Entry', component: FilmTransactions, exact: true },
    { path: '/entry/film-transactions', name: 'Film Transctions', component: FilmTransactions },
    { path: '/entry/radiography-entry', name: 'Radiography Entry', component: RadiographyEntry },
    { path: '/entry/corner-stickers', name: 'Corner Stickers', component: CornerStickers },
    { path: '/entry/enter-radiography-entry-report', name: 'Enter Radiography Entry Report', component: EnterRadiographyEntryReport },
    { path: '/entry/final-radiography-report', name: 'Final Radiography Report', component: FinalRadiographyReport },
    { path: '/foundry-setup', name: 'Foundry Setup', component: Customers, exact: true },
    { path: '/foundry-setup/customers', name: 'Customers', component: Customers },
    { path: '/foundry-setup/coverage', name: 'Coverages', component: Coverage },
    { path: '/foundry-setup/fixed-patterns', name: 'Fixed Patterns', component: FixedPatterns },
    { path: '/foundry-setup/fixed-pattern-template', name: 'Fixed Pattern Template', component: FixedPatternTemplate },
    { path: '/foundry-setup/welder', name: 'Welders', component: Welder },
    { path: '/reports', name: 'Reports', component: FilmConsumptionReport, exact: true },
    { path: '/reports/film-consumption', name: 'Film Consumption', component: FilmConsumptionReport },
    { path: '/reports/film-stock-report', name: 'Film Stock Report', component: FilmStockReport },
    { path: '/reports/casting-status', name: 'Casting Status', component: CastingStatusReport },
    { path: '/reports/casting-handled', name: 'Casting Handled', component: CastingHandledReport },
    { path: '/reports/casting-history', name: 'Casting History', component: CastingHistoryReport },
    { path: '/reports/shiftwise-performance', name: 'Shiftwise Performance', component: ShiftwisePerformanceReport },
    { path: '/reports/fp-performance', name: 'FP Performance', component: FPPerformanceReport },
    { path: '/reports/changes-made', name: 'Changes Made', component: ChangesMadeReport },
    { path: '/reports/retake-reasons', name: 'Retake Reasons', component: RetakeReasonsReport },
    { path: '/404', name: 'Page not found', component: Page404 },
    { path: '/500', name: 'Internal error', component: Page500 },
    { path: '/Login', name: 'Login Page', component: Login },
];

export default routes;
