import React, { Component } from 'react';
import { colGroupRefresh, ColumnDirective, ColumnsDirective, Filter, GridComponent, Group, Inject, Toolbar, ToolbarItems } from '@syncfusion/ej2-react-grids';
import { Page, PageSettingsModel, Sort, SortSettingsModel, EditSettingsModel, Edit, DialogEditEventArgs, ExcelExport, PdfExport } from '@syncfusion/ej2-react-grids';
import {
    CRow,
    CButton,
    CCard,
    CCardHeader,
    CCardBody,
    CCol,
    CFormLabel,
    CFormInput,
    CFormCheck
} from '@coreui/react';
import CIcon from '@coreui/icons-react'
import { ComboBoxComponent } from '@syncfusion/ej2-react-dropdowns';
import { DatePickerComponent } from '@syncfusion/ej2-react-calendars';
import { DataUtil } from '@syncfusion/ej2-data';
import utils from '../../../utils';

class FilmConsumption extends Component {
    constructor(props) {
        super(props);
        this.state = {
            filmConsumptionReportData: [], isLoaded: false, foundries: [], selectedFoundryID: -1,
            selectedFromDate: utils.getOldDate(), selectedToDate: utils.getCurrentDate(), grdColumns: [], columns: [], isButtonDisabled: false
        };

        this.onChangeFromDate = this.onChangeFromDate.bind(this);
        this.onChangeToDate = this.onChangeToDate.bind(this);
    }

    static pageSettings = { pageSize: 20, pageSizes: true };

    static toolbarOptions = ['ExcelExport', 'PdfExport', 'Print'];
    static editOptions = {
        allowEditing: false, allowAdding: false, allowDeleting: true, mode: 'Normal', showDeleteConfirmDialog: true
    };

    static formatOption = { type: 'date', format: 'dd-MM-yyyy' };

    static foundryFields = { text: 'FoundryName', value: 'ID' };

    componentDidMount() {
        this.getAllFoundries();
    }

    onChangeFoundry = (evt) => {
        if (evt.itemData !== null)
            this.setState({ selectedFoundryID: evt.itemData.ID });
        else
            this.setState({ selectedFoundryID: -1 });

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
                this.setState({ selectedFromDate: null });
        }

        this.generateButtonEnabled();
    }

    static grid: GridComponent;

    handleGenerate = async event => {
        this.grid.showSpinner();
        await this.getAllFilmConsumptionReports(this.state.selectedFoundryID, utils.getAPIFormattedDate(this.state.selectedFromDate), utils.getAPIFormattedDate(this.state.selectedToDate));
        this.grid.columns = this.state.grdColumns;
        this.grid.dataSource = this.state.filmConsumptionReportData;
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
                            Film Consumption Report
                        </CCardHeader>
                        <CCardBody>
                            <div className="p-3 preview" >
                                <CRow className="mb-3">
                                    <CCol xs="auto" className="float-right">
                                        <CFormLabel htmlFor="name" className="col-form-label">Foundry : </CFormLabel>
                                    </CCol>
                                    <CCol xs="auto">
                                        <ComboBoxComponent
                                            dataSource={this.state.foundries} fields={FilmConsumption.foundryFields}
                                            change={this.onChangeFoundry.bind(this)} placeholder="Select a Foundry"></ComboBoxComponent>
                                    </CCol>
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
                                    <CCol xs="auto">
                                        <CButton type="button" size="sm" color="primary" onClick={this.handleGenerate} disabled={!this.state.isButtonDisabled}>Generate</CButton>
                                    </CCol>
                                </CRow>
                                <CRow className="mb-3">
                                    <GridComponent dataSource={this.state.filmConsumptionReportData} ref={g => this.grid = g} allowPaging={true} pageSettings={FilmConsumption.pageSettings}
                                        filterSettings={FilmConsumption.filterSettings} gridLines={"Both"} rowHeight="20"
                                        allowSorting={false} allowFiltering={false} pdfExportComplete={this.pdfExportComplete} excelExportComplete={this.excelExportComplete}
                                        actionBegin={FilmConsumption.actionBegin}
                                        allowTextWrap={true} allowPdfExport={true} allowExcelExport={true} toolbar={FilmConsumption.toolbarOptions} toolbarClick={this.toolbarClick}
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

    async getAllFoundries() {
        this.setState({ foundries: await utils.getAllFoundries(), isLoaded: true, selectedFoundryID: (await utils.getAllFoundries().length > 0 ? await utils.getAllFoundries()[0].ID : 0) });
    }

    async getAllFilmConsumptionReports(foundryId, fromDate, toDate) {
        const data = await utils.getAPICall('FilmConsumptionReport/GetFilmConsumptionReport?foundryId=' + foundryId + '&fromDate=' + fromDate + '&toDate=' + toDate);
        this.setState({ isLoaded: true, filmConsumptionReportData: DataUtil.parse.parseJson(data.filmConsumptionReportRows), grdColumns: data.gridHeaderColumns });
    }

    generateButtonEnabled() {
        this.setState({ isButtonDisabled: (this.state.selectedFoundryID !== -1 && !utils.checkIfValueIsNullOrEmpty(this.state.selectedFromDate) && !utils.checkIfValueIsNullOrEmpty(this.state.selectedToDate)) });
    }
}

export default FilmConsumption;