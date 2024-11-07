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

class ChangesMade extends Component {
    constructor(props) {
        super(props);
        this.state = { changesReportData: [], isLoaded: false, foundries: [], selectedFoundryID: 0, selectedFromDate: "", selectedToDate: "" };

        this.onChangeFromDate = this.onChangeFromDate.bind(this);
        this.onChangeToDate = this.onChangeToDate.bind(this);
    }

    static pageSettings = { pageSize: 20, pageSizes: true };
    static sortSettings = {
        columns: [
            { field: 'When', direction: 'Ascending' }
        ]
    };
    static toolbarOptions = ['Delete'];
    static editOptions = {
        allowEditing: false, allowAdding: false, allowDeleting: true, mode: 'Normal', showDeleteConfirmDialog: true
    };

    static formatOption = { type: 'date', format: 'dd-MM-yyyy' };

    static foundryFields = { text: 'FoundryName', value: 'ID' };
    static toolbarOptions = ['ExcelExport', 'PdfExport', 'Print'];

    componentDidMount() {
        this.getAllFoundries();
    }

    onChangeFoundry = (evt) => {
        if (evt.itemData !== null)
            this.setState({ selectedFoundryID: evt.itemData.ID });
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
    }

    handleGenerate = async event => {
        this.grid.showSpinner();
        await this.getAllChangesReports(this.state.selectedFoundryID, utils.getAPIFormattedDate(this.state.selectedFromDate), utils.getAPIFormattedDate(this.state.selectedToDate));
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
                            Changes Made Report
                        </CCardHeader>
                        <CCardBody>
                            <div className="p-3 preview" >
                                <CRow className="mb-3">
                                    <CCol xs="auto" className="float-right">
                                        <CFormLabel htmlFor="name" className="col-form-label">Foundry : </CFormLabel>
                                    </CCol>
                                    <CCol xs="auto">
                                        <ComboBoxComponent
                                            dataSource={this.state.foundries} fields={ChangesMade.foundryFields}
                                            change={this.onChangeFoundry.bind(this)} placeholder="Select a Foundry"></ComboBoxComponent>
                                    </CCol>
                                    <CCol xs="auto">
                                        <CFormLabel htmlFor="name" className="col-form-label">From : </CFormLabel>
                                    </CCol>
                                    <CCol xs="auto">
                                        <DatePickerComponent id="fromDate" value={this.state.selectedFromDate} format='MM/dd/yyyy' allowEdit={false}
                                            onChange={this.onChangeFromDate} cleared={this.onChangeFromDate}></DatePickerComponent>
                                    </CCol>
                                    <CCol xs="auto">
                                        <CFormLabel htmlFor="name" className="col-form-label">To : </CFormLabel>
                                    </CCol>
                                    <CCol xs="auto">
                                        <DatePickerComponent id="toDate" format='MM/dd/yyyy' value={this.state.selectedToDate} allowEdit={false} onChange={this.onChangeToDate} cleared={this.onChangeToDate}></DatePickerComponent>
                                    </CCol>
                                    <CCol xs="auto">
                                        <CButton type="button" size="sm" color="primary" onClick={this.handleGenerate}>Generate</CButton>
                                    </CCol>
                                </CRow>
                                <CRow className="mb-3">
                                    <GridComponent ref={g => this.grid = g} dataSource={this.state.changesReportData} allowPaging={true} pageSettings={ChangesMade.pageSettings}
                                        filterSettings={ChangesMade.filterSettings} allowSorting={true} sortSettings={ChangesMade.sortSettings} allowFiltering={true} gridLines={"Both"} rowHeight="20"
                                        actionBegin={ChangesMade.actionBegin} pdfExportComplete={this.pdfExportComplete} excelExportComplete={this.excelExportComplete}
                                        allowTextWrap={true} allowPdfExport={true} allowExcelExport={true} toolbar={ChangesMade.toolbarOptions} toolbarClick={this.toolbarClick}
                                        excelQueryCellInfo={this.excelQueryCellInfo.bind(this)} excelHeaderQueryCellInfo={this.excelHeaderQueryCellInfo.bind(this)}>
                                        <ColumnsDirective>
                                            <ColumnDirective field='When' headerText='When' width='100' textAlign="Left" format={ChangesMade.formatOption} />
                                            <ColumnDirective field='Where' headerText='Where' width='100' textAlign="Left" />
                                            <ColumnDirective field='What' width='100' headerText='What' textAlign="Left" />
                                            <ColumnDirective field='FromValue' width='100' headerText='From' textAlign="Left" />
                                            <ColumnDirective field='ToValue' width='100' headerText='To' textAlign="Left" />
                                            <ColumnDirective field='ByWhom' width='100' headerText='Who' textAlign="Left" />
                                            <ColumnDirective field='Why' width='100' headerText='Why' textAlign="Left" />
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

    async getAllChangesReports(foundryId, fromDate, toDate) {
        const data = await utils.getAPICall('ChangesMadeReport/GetAllChangesReports?foundryId=' + foundryId + '&fromDate=' + fromDate + '&toDate=' + toDate);
        this.setState({ isLoaded: true, changesReportData: DataUtil.parse.parseJson(data.changesReportRows) });
    }
}

export default ChangesMade;