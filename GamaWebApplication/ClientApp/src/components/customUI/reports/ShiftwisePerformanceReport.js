import React, { Component } from 'react';
import { ColumnDirective, ColumnsDirective, Filter, GridComponent, Group, Inject, Toolbar, ToolbarItems } from '@syncfusion/ej2-react-grids';
import { Page, PageSettingsModel, Sort, SortSettingsModel, EditSettingsModel, Edit, DialogEditEventArgs, ExcelExport, PdfExport } from '@syncfusion/ej2-react-grids';
import {
    CRow,
    CButton,
    CCard,
    CCardHeader,
    CCardBody,
    CCol,
    CFormLabel,
    CFormInput
} from '@coreui/react';
import CIcon from '@coreui/icons-react'
import { ComboBoxComponent } from '@syncfusion/ej2-react-dropdowns';
import { DatePickerComponent } from '@syncfusion/ej2-react-calendars';
import { DataUtil } from '@syncfusion/ej2-data';
import utils from '../../../utils';

class ShiftwisePerformance extends Component {
    constructor(props) {
        super(props);
        this.state = {
            shiftwiseReportData: [], isLoaded: true, technicians: [], selectedFromDate: utils.getOldDate(),
            selectedToDate: utils.getCurrentDate(), selectedTechnicianId: -1, grdColumns: [], grdSubHeaderColumns: [], isButtonDisabled: false
        };

        this.handleChange = this.handleChange.bind(this);
        this.onChangeFromDate = this.onChangeFromDate.bind(this);
        this.onChangeToDate = this.onChangeToDate.bind(this);
    }

    static pageSettings = { pageSize: 20, pageSizes: true };
    static sortSettings = {
        columns: [
            { field: 'FPNo', direction: 'Descending' }
        ]
    };
    static toolbarOptions = ['ExcelExport', 'PdfExport', 'Print'];
    static editOptions = {
        allowEditing: false, allowAdding: false, allowDeleting: true, mode: 'Normal', showDeleteConfirmDialog: true
    };

    static formatOption = { type: 'date', format: 'dd-MM-yyyy' };

    static technicianFields = { text: 'Name', value: 'ID' };
    static grid: GridComponent;

    componentDidMount() {
        this.getAllTechnicians();
        this.generateButtonEnabled();
    }

    onChangeTechnician = (evt) => {
        if (evt.itemData !== null)
            this.setState({ selectedTechnicianId: evt.itemData.ID });
        else
            this.setState({ selectedTechnicianId: -1 });
    }

    onChangeFromDate = (evt) => {
        if (evt.name === "cleared") {
            this.setState({ selectedFromDate: null });
        } else {
            if (typeof evt.target.value !== 'undefined' && evt.target.value !== null)
                this.setState({ selectedFromDate: utils.getFormattedDate(evt.target.value) });
            else
                this.setState({ selectedFromDate: null });
        }

        this.generateButtonEnabled();
    }

    onChangeToDate = (evt) => {
        if (evt.name === "cleared") {
            this.setState({ selectedToDate: null });
        } else {
            if (typeof evt.target.value !== 'undefined' && evt.target.value !== null)
                this.setState({ selectedToDate: utils.getFormattedDate(evt.target.value) });
            else
                this.setState({ selectedToDate: null });
        }

        this.generateButtonEnabled();
    }

    handleChange(event) {
        this.setState({
            [event.target.name]: event.target.value
        })
    }

    handleGenerate = async event => {
        this.grid.showSpinner();
        await this.getShiftWisePerformanceReport(utils.getAPIFormattedDate(this.state.selectedFromDate), utils.getAPIFormattedDate(this.state.selectedToDate), this.state.selectedTechnicianId);        
        this.grid.columns = this.state.grdColumns;
        this.grid.dataSource = this.state.shiftwiseReportData;
        this.grid.hideSpinner();
    }

    toolbarClick = (args: ClickEventArgs) => {
        if (this.grid && args.item.id.includes('excelexport')) {
            this.grid.showSpinner();
            this.grid.excelExport();
        } else if (this.grid && args.item.id.includes('pdfexport')) {
            this.grid.showSpinner();
            this.grid.pdfExport();
        }
    }

    pdfExportComplete(): void {
        if (this.grid) {
            this.grid.hideSpinner();
        }
    }

    excelExportComplete(): void {
        if (this.grid) {
            this.grid.hideSpinner();
        }
    }

    excelQueryCellInfo(args) {
        args.style = { hAlign: 'Center', vAlign: 'Center', borders: { lineStyle: 'thin', bold: true }, fontSize: 11, fontName: 'Arial' };
    }

    excelHeaderQueryCellInfo(args) {
        args.style = { hAlign: 'Center', vAlign: 'Center', borders: { lineStyle: 'thin', bold: true }, bold: true, fontSize: 10, fontName: 'Arial' };
    }

    render() {
        this.pdfExportComplete = this.pdfExportComplete.bind(this);
        this.excelExportComplete = this.excelExportComplete.bind(this);
        this.toolbarClick = this.toolbarClick.bind(this);

        if (!this.state.isLoaded) {
            return <div>Loading...</div>;
        } else {
            return (
                <div>
                    <CCard>
                        <CCardHeader>
                            Shiftwise Performance Report
                        </CCardHeader>
                        <CCardBody>
                            <div className="p-3 preview" >
                                <CRow className="mb-3">
                                    <CCol xs="auto" className="float-right">
                                        <CFormLabel htmlFor="foundry" className="col-form-label">Foundry : </CFormLabel>
                                    </CCol>
                                    <CCol xs="auto">
                                        <ComboBoxComponent
                                            dataSource={this.state.technicians} fields={ShiftwisePerformance.technicianFields} popupWidth="450px"
                                            change={this.onChangeTechnician.bind(this)} placeholder="Select a Technician"></ComboBoxComponent>
                                    </CCol>
                                    <CCol xs="auto">
                                        <CFormLabel htmlFor="fromDate" className="col-form-label">From : </CFormLabel>
                                    </CCol>
                                    <CCol xs="auto">
                                        <DatePickerComponent id="fromDate" placeholder="Select From Date" value={this.state.selectedFromDate} allowEdit={false} format='dd-MM-yyyy' onChange={this.onChangeFromDate} cleared={this.onChangeFromDate}></DatePickerComponent>
                                    </CCol>
                                    <CCol xs="auto">
                                        <CFormLabel htmlFor="ToDate" className="col-form-label">To : </CFormLabel>
                                    </CCol>
                                    <CCol xs="auto">
                                        <DatePickerComponent id="toDate" placeholder="Select To Date" format='dd-MM-yyyy' allowEdit={false} value={this.state.selectedToDate} onChange={this.onChangeToDate} cleared={this.onChangeToDate}></DatePickerComponent>
                                    </CCol>
                                    <CCol xs="auto">
                                        <CButton type="button" size="sm" color="primary" onClick={this.handleGenerate} disabled={!this.state.isButtonDisabled}>Generate</CButton>
                                    </CCol>
                                </CRow>
                                <CRow className="mb-3">
                                    <CCol xs="auto">
                                        &nbsp;
                                    </CCol>
                                </CRow>
                                <CRow className="mb-3">
                                    <GridComponent dataSource={this.state.shiftwiseReportData} ref={g => this.grid = g} allowPaging={true} pageSettings={ShiftwisePerformance.pageSettings}
                                        filterSettings={ShiftwisePerformance.filterSettings} gridLines={"Both"} rowHeight="20"
                                        allowSorting={false} sortSettings={ShiftwisePerformance.sortSettings} allowFiltering={false}
                                        actionBegin={ShiftwisePerformance.actionBegin} pdfExportComplete={this.pdfExportComplete} excelExportComplete={this.excelExportComplete}
                                        allowTextWrap={true} allowPdfExport={true} allowExcelExport={true} toolbar={ShiftwisePerformance.toolbarOptions} toolbarClick={this.toolbarClick}
                                        excelQueryCellInfo={this.excelQueryCellInfo.bind(this)} excelHeaderQueryCellInfo={this.excelHeaderQueryCellInfo.bind(this)}>
                                        <Inject services={[Page, Group, Toolbar, ExcelExport, PdfExport]} />
                                    </GridComponent>
                                </CRow>
                            </div>
                        </CCardBody>
                    </CCard>
                </div>
            );
        }
    }

    async getAllTechnicians() {
        const data = await utils.getAPICall('Technician/GetAllTechnicians');
        this.setState({ technicians: data.allTechnicians, isLoaded: true });
    }

    async getShiftWisePerformanceReport(fromDate, toDate, technicianId) {
        const data = await utils.getAPICall('ShiftWisePerformance/GetShiftWisePerformanceReport?fromDate=' + fromDate + '&toDate=' + toDate + '&technicianId=' + technicianId);
        this.setState({ isLoaded: true, shiftwiseReportData: DataUtil.parse.parseJson(data.shiftWisePerformanceRowRows), grdColumns: data.gridHeaderColumns, grdSubHeaderColumns: data.gridSubHeaderColumns });
    }

    generateButtonEnabled() {
        this.setState({
            isButtonDisabled: (!utils.checkIfValueIsNullOrEmpty(this.state.selectedFromDate) && !utils.checkIfValueIsNullOrEmpty(this.state.selectedToDate))
        });
    }
}

export default ShiftwisePerformance;