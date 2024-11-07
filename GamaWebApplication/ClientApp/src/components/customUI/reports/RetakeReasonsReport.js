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
    CFormLabel

} from '@coreui/react';
import CIcon from '@coreui/icons-react'
import { ComboBoxComponent } from '@syncfusion/ej2-react-dropdowns';
import { DatePickerComponent } from '@syncfusion/ej2-react-calendars';
import { DataUtil } from '@syncfusion/ej2-data';
import utils from '../../../utils';

class RetakeReason extends Component {
    constructor(props) {
        super(props);
        this.state = {
            retakeReasonsReportData: [], isLoaded: false, foundries: [], selectedFoundryID: -1, selectedFromDate: utils.getOldDate(), selectedToDate: utils.getCurrentDate(),
            selectedRetakeReasonId: -1, retakeReasons: [], isButtonDisabled: false
        };

        this.onChangeFromDate = this.onChangeFromDate.bind(this);
        this.onChangeToDate = this.onChangeToDate.bind(this);
    }

    static pageSettings = { pageSize: 20, pageSizes: true };
    static sortSettings = {
        columns: [
            { field: 'ReportDate', direction: 'Ascending' }
        ]
    };
    static toolbarOptions = ['Delete'];
    static editOptions = {
        allowEditing: false, allowAdding: false, allowDeleting: true, mode: 'Normal', showDeleteConfirmDialog: true
    };

    static formatOption = { type: 'date', format: 'dd-MM-yyyy' };

    static foundryFields = { text: 'FoundryName', value: 'ID' };

    static retakeReasonsFields = { text: 'Value', value: 'ID' };
    static toolbarOptions = ['ExcelExport', 'PdfExport', 'Print'];

    componentDidMount() {
        this.getAllFoundries();
        this.getAllRetakeReasons();
    }

    onChangeFoundry = (evt) => {
        if (evt.itemData !== null)
            this.setState({ selectedFoundryID: evt.itemData.ID });
        else
            this.setState({ selectedFoundryID: -1 });

        this.generateButtonEnabled();
    }

    onChangeRetakeReason = (evt) => {
        if (evt.itemData !== null)
            this.setState({ selectedRetakeReasonId: evt.itemData.ID });
        else
            this.setState({ selectedRetakeReasonId: -1 });

        this.generateButtonEnabled();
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

    handleGenerate = async event => {
        this.grid.showSpinner();
        await this.getAllRetakeReasonReports(this.state.selectedFoundryID, utils.getAPIFormattedDate(this.state.selectedFromDate), utils.getAPIFormattedDate(this.state.selectedToDate), this.state.selectedRetakeReasonId);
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
        args.style = { hAlign: 'Center', vAlign: 'Center', borders: { lineStyle: 'thin', bold: true }, fontSize: 11, fontName: 'Calibri' };
    }

    excelHeaderQueryCellInfo(args) {
        args.style = { hAlign: 'Center', vAlign: 'Center', borders: { lineStyle: 'thin', bold: true }, bold: true, fontSize: 10, fontName: 'Calibri' };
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
                            Retake Reasons Report
                        </CCardHeader>
                        <CCardBody>
                            <div className="p-3 preview" >
                                <CRow className="mb-3">
                                    <CCol xs="auto" className="float-right">
                                        <CFormLabel htmlFor="name" className="col-form-label">Foundry : </CFormLabel>
                                    </CCol>
                                    <CCol xs="auto">
                                        <ComboBoxComponent
                                            dataSource={this.state.foundries} fields={RetakeReason.foundryFields}
                                            change={this.onChangeFoundry.bind(this)} placeholder="Select a Foundry"></ComboBoxComponent>
                                    </CCol>
                                </CRow>
                                <CRow className="mb-3">
                                    <CCol xs="auto">
                                        <CFormLabel htmlFor="name" className="col-form-label">From : </CFormLabel>
                                    </CCol>
                                    <CCol xs="auto">
                                        <DatePickerComponent id="fromDate" value={this.state.selectedFromDate} format='dd-MM-yyyy' allowEdit={false} onChange={this.onChangeFromDate} cleared={this.onChangeFromDate}></DatePickerComponent>
                                    </CCol>
                                    <CCol xs="auto">
                                        <CFormLabel htmlFor="name" className="col-form-label">To : </CFormLabel>
                                    </CCol>
                                    <CCol xs="auto">
                                        <DatePickerComponent id="toDate" format='dd-MM-yyyy' value={this.state.selectedToDate} allowEdit={false} onChange={this.onChangeToDate} cleared={this.onChangeToDate}></DatePickerComponent>
                                    </CCol>
                                    <CCol xs="auto" className="float-right">
                                        <CFormLabel htmlFor="name" className="col-form-label">Retake Reasons : </CFormLabel>
                                    </CCol>
                                    <CCol xs="auto">
                                        <ComboBoxComponent
                                            dataSource={this.state.retakeReasons} fields={RetakeReason.retakeReasonsFields} popupWidth="450px"
                                            change={this.onChangeRetakeReason.bind(this)} placeholder="Select a Retake Reason" allowCustom={true}></ComboBoxComponent>
                                    </CCol>
                                    <CCol xs="auto">
                                        <CButton type="button" size="sm" color="primary" onClick={this.handleGenerate} disabled={!this.state.isButtonDisabled}>Generate</CButton>
                                    </CCol>
                                </CRow>
                                <CRow className="mb-3">
                                    <GridComponent ref={g => this.grid = g} dataSource={this.state.retakeReasonsReportData} allowPaging={true} pageSettings={RetakeReason.pageSettings}
                                        filterSettings={RetakeReason.filterSettings} allowSorting={true} sortSettings={RetakeReason.sortSettings} allowFiltering={true} gridLines={"Both"} rowHeight="20"
                                        actionBegin={RetakeReason.actionBegin} pdfExportComplete={this.pdfExportComplete} excelExportComplete={this.excelExportComplete}
                                        allowTextWrap={true} allowPdfExport={true} allowExcelExport={true} toolbar={RetakeReason.toolbarOptions} toolbarClick={this.toolbarClick}
                                        excelQueryCellInfo={this.excelQueryCellInfo.bind(this)} excelHeaderQueryCellInfo={this.excelHeaderQueryCellInfo.bind(this)}>
                                        <ColumnsDirective>
                                            <ColumnDirective field='FPNo' headerText='FP No' width='100' textAlign="Left" />
                                            <ColumnDirective field='Coverage' headerText='Coverage' width='100' textAlign="Left" />
                                            <ColumnDirective field='RTNo' width='100' headerText='RT No' textAlign="Left" />
                                            <ColumnDirective field='ReportNo' width='100' headerText='Report No' textAlign="Left" />
                                            <ColumnDirective field='ReportDate' width='100' headerText='Report Date' textAlign="Left" format={RetakeReason.formatOption} />
                                            <ColumnDirective field='DateOfTest' width='100' headerText='Date of Test' textAlign="Left" format={RetakeReason.formatOption} />
                                            <ColumnDirective field='TechnicianID' width='100' headerText='Technician' textAlign="Left" />
                                            <ColumnDirective field='UserName' width='100' headerText='User' textAlign="Left" />
                                            <ColumnDirective field='Location' width='100' headerText='Location' textAlign="Left" />
                                            <ColumnDirective field='Segment' width='100' headerText='Segment' textAlign="Left" />
                                            <ColumnDirective field='RetakeReason' width='100' headerText='Retake Reason' textAlign="Left" />
                                        </ColumnsDirective>
                                        <Inject services={[Page, Sort, Filter, Group, Toolbar, ExcelExport, PdfExport]} />
                                    </GridComponent>
                                </CRow>
                            </div>
                        </CCardBody>
                    </CCard>
                </div>
            );
        }
    }

    async getAllFoundries() {
        this.setState({ foundries: await utils.getAllFoundries(), isLoaded: true, selectedFoundryID: (await utils.getAllFoundries().length > 0 ? await utils.getAllFoundries()[0].ID : 0) });
    }

    async getAllRetakeReasonReports(foundryId, fromDate, toDate, retakeReasonId) {
        const data = await utils.getAPICall('RetakeReasonReport/GetAllRetakeReasonReports?foundryId=' + foundryId + '&fromDate=' + fromDate + '&toDate=' + toDate + '&retakeReasonId=' + retakeReasonId);
        this.setState({ isLoaded: true, retakeReasonsReportData: DataUtil.parse.parseJson(data.allRetakeReasonReports) });
    }

    async getAllRetakeReasons() {
        this.setState({ retakeReasons: DataUtil.parse.parseJson(await utils.getAllRetakeReasons()), isLoaded: true });
    }

    generateButtonEnabled() {
        this.setState({
            isButtonDisabled: ((this.state.selectedFoundryID !== -1 && !utils.checkIfValueIsNullOrEmpty(this.state.selectedFromDate) && !utils.checkIfValueIsNullOrEmpty(this.state.selectedToDate)) ||
                this.state.selectedRetakeReasonId !== -1)
        });
    }
}


export default RetakeReason;