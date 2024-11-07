import React, { Component } from 'react';
import { ColumnDirective, ColumnsDirective, CommandColumn, Filter, GridComponent, Group, Inject, Toolbar, ToolbarItems } from '@syncfusion/ej2-react-grids';
import { Page, PageSettingsModel, Sort, SortSettingsModel, EditSettingsModel, Edit, DialogEditEventArgs, ExcelExport, PdfExport } from '@syncfusion/ej2-react-grids';
import { Column, CommandModel, CommandClickEventArgs, IRow } from '@syncfusion/ej2-react-grids';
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
import CastingHistory from './CastingHistoryReport';
import utils from '../../../utils';
import { TextBoxComponent } from '@syncfusion/ej2-react-inputs';

class CastingStatus extends Component {
    constructor(props) {
        super(props);
        this.state = {
            castingStatusReportData: [], isLoaded: false, foundries: [], coverages: [], selectedFoundryID: -1, selectedFromDate: "",
            selectedToDate: "", selectedRTNo: "", selectedHeatNo: "", selectedFPNo: "", selectedCoverageId: -1, isButtonDisabled: false
        };

        this.handleChange = this.handleChange.bind(this);
        this.onChangeFromDate = this.onChangeFromDate.bind(this);
        this.onChangeToDate = this.onChangeToDate.bind(this);
    }

    static pageSettings = { pageSize: 10, pageSizes: true };
    static sortSettings = {
        columns: [
            { field: 'FPNo', direction: 'Descending' }
        ]
    };
    static toolbarOptions = ['ExcelExport', 'PdfExport', 'Print'];
    static editOptions = {
        allowEditing: false, allowAdding: false, allowDeleting: true, mode: 'Normal', showDeleteConfirmDialog: true
    };

    static formatOption = { type: 'datetime', format: 'dd/MM/yyyy' };

    static foundryFields = { text: 'FoundryName', value: 'ID' };
    static coverageFields = { text: 'CoverageName', value: 'ID' };
    static grid: GridComponent;

    componentDidMount() {
        this.getAllFoundries();
        this.getAllCoverages();
    }

    onChangeFoundry = (evt) => {
        if (evt.itemData !== null)
            this.setState({ selectedFoundryID: evt.itemData.ID });
        else
            this.setState({ selectedFoundryID: -1 });

        this.generateButtonEnabled();
    }

    onChangeCoverage = (evt) => {
        if (evt.itemData !== null)
            this.setState({ selectedCoverageId: evt.itemData.ID });
        else
            this.setState({ selectedCoverageId: -1 });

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

    handleChange(event) {
        this.setState({
            [event.target.name]: event.target.value
        })

        this.generateButtonEnabled();
    }

    handleGenerate = async event => {
        this.grid.showSpinner();
        await this.getCastingStatusReports(this.state.selectedFoundryID, utils.getAPIFormattedDate(this.state.selectedFromDate), utils.getAPIFormattedDate(this.state.selectedToDate),
            this.state.selectedRTNo, this.state.selectedHeatNo, this.state.selectedFPNo, this.state.selectedCoverageId);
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

    detailsCommand: CommandModel[] = [
        {
            buttonOption: {
                content: 'details', cssClass: 'e-flat', iconCss: 'e-icons e-excelexport'
            }
        }
    ];

    commandClick(args: CommandClickEventArgs): void {
        if (args.commandColumn.buttonOption.content == "details") {
            this.props.history.push({
                pathname: "/entry/final-radiography-report", state: {
                    rtNo: args.rowData.RTNo
                }
            });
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
        this.commandClick = this.commandClick.bind(this);
        if (!this.state.isLoaded) {
            return <div>Loading...</div>;
        } else {
            return (
                <div>
                    <CCard>
                        <CCardHeader>
                            Casting Status Report
                        </CCardHeader>
                        <CCardBody>
                            <div className="p-3 preview" >
                                <CRow className="mb-3">
                                    <CCol xs="auto" className="float-right">
                                        <CFormLabel htmlFor="foundry" className="col-form-label">Foundry : </CFormLabel>
                                    </CCol>
                                    <CCol xs="auto">
                                        <ComboBoxComponent
                                            dataSource={this.state.foundries} fields={CastingStatus.foundryFields}
                                            change={this.onChangeFoundry.bind(this)} placeholder="Select a Foundry"></ComboBoxComponent>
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
                                    <CCol xs="auto" className="float-right">
                                        <CFormLabel htmlFor="selectedCoverage" className="col-form-label">Coverage : </CFormLabel>
                                    </CCol>
                                    <CCol xs="auto">
                                        <ComboBoxComponent
                                            dataSource={this.state.coverages} fields={CastingStatus.coverageFields} popupWidth="450px"
                                            change={this.onChangeCoverage.bind(this)} placeholder="Select a Coverage"></ComboBoxComponent>
                                    </CCol>
                                </CRow>
                                <CRow className="mb-3">
                                    <CCol xs="auto" className="float-right">
                                        <CFormLabel htmlFor="selectedRTNo" className="col-form-label">RT No : </CFormLabel>
                                    </CCol>
                                    <CCol xs="auto">
                                        <TextBoxComponent id="selectedRTNo" name="selectedRTNo" value={this.state.selectedRTNo} onChange={(event) => this.handleChange(event)} placeholder="Enter RT No" />
                                    </CCol>
                                    <CCol xs="auto">
                                        <CFormLabel htmlFor="selectedHeatNo" className="col-form-label">Heat No : </CFormLabel>
                                    </CCol>
                                    <CCol xs="auto">
                                        <TextBoxComponent id="selectedHeatNo" name="selectedHeatNo" value={this.state.selectedHeatNo} onChange={(event) => this.handleChange(event)} placeholder="Enter Heat No" />
                                    </CCol>
                                    <CCol xs="auto">
                                        <CFormLabel htmlFor="selectedFPNo" className="col-form-label">FP No : </CFormLabel>
                                    </CCol>
                                    <CCol xs="auto">
                                        <TextBoxComponent id="selectedFPNo" name="selectedFPNo" value={this.state.selectedFPNo} onChange={(event) => this.handleChange(event)} placeholder="Enter FP No" />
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
                                    <GridComponent ref={g => this.grid = g} dataSource={this.state.castingStatusReportData} allowPaging={true} pageSettings={CastingStatus.pageSettings}
                                        filterSettings={CastingStatus.filterSettings} pdfExportComplete={this.pdfExportComplete} excelExportComplete={this.excelExportComplete}
                                        allowSorting={true} sortSettings={CastingStatus.sortSettings} allowFiltering={true}
                                        actionBegin={CastingStatus.actionBegin}
                                        allowTextWrap={true} allowPdfExport={true} allowExcelExport={true} toolbar={CastingStatus.toolbarOptions}
                                        toolbarClick={this.toolbarClick} commandClick={this.commandClick}
                                        excelQueryCellInfo={this.excelQueryCellInfo.bind(this)} excelHeaderQueryCellInfo={this.excelHeaderQueryCellInfo.bind(this)}>
                                        <ColumnsDirective>
                                            <ColumnDirective field='FPNo' headerText='FP No' width='80' textAlign="Left" />
                                            <ColumnDirective field='Coverage' headerText='Coverage' width='200' textAlign="Left" />
                                            <ColumnDirective field='RTNo' width='80' headerText='RT No' textAlign="Left" />
                                            <ColumnDirective field='Date' width='100' headerText='Date Of Inspection' textAlign="Left" type="datetime" format="dd/MM/yyyy"/>
                                            <ColumnDirective field='Repairs' width='60' headerText='Repairs' textAlign="Left" />
                                            <ColumnDirective field='Retakes' width='60' headerText='Retakes' textAlign="Left" />
                                            <ColumnDirective field='Reshoots' width='70' headerText='Reshoots' textAlign="Left" />
                                            <ColumnDirective field='Checkshots' width='70' headerText='Checkshots' textAlign="Left" />
                                            <ColumnDirective field='Status' width='100' headerText='Status' textAlign="Left" />
                                            <ColumnDirective field='RTNo' width='100' headerText='Details' textAlign="Left" commands={this.detailsCommand} />
                                        </ColumnsDirective>
                                        <Inject services={[Page, Sort, Filter, Group, Toolbar, ExcelExport, PdfExport, Edit, CommandColumn]} />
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
        this.setState({ foundries: await utils.getAllFoundries(), isLoaded: true });
    }

    async getAllCoverages() {
        this.setState({ coverages: await utils.getAllCoverages(), isLoaded: true });
    }

    async getCastingStatusReports(foundryId, fromDate, toDate, rtNo, heatNo, fpNo, coverageId) {
        const data = await utils.getAPICall('CastingStatusReport/GetCastingStatusReport?foundryId=' + foundryId + '&fromDate=' + fromDate + '&toDate=' + toDate
            + '&rtNo=' + rtNo + '&heatNo=' + heatNo + '&fpNo=' + fpNo + '&coverageId=' + coverageId);
        this.setState({ isLoaded: true, castingStatusReportData: DataUtil.parse.parseJson(data.rtStatusReportRows) });
    }

    generateButtonEnabled() {
        this.setState({
            isButtonDisabled: ((this.state.selectedFoundryID !== -1 && !utils.checkIfValueIsNullOrEmpty(this.state.selectedFromDate) && !utils.checkIfValueIsNullOrEmpty(this.state.selectedToDate)) ||
                (this.state.selectedFoundryID !== -1 && !utils.checkIfValueIsNullOrEmpty(this.state.selectedRTNo) && utils.checkIfValueIsNullOrEmpty(this.state.selectedHeatNo)) ||
                (this.state.selectedFoundryID !== -1 && !utils.checkIfValueIsNullOrEmpty(this.state.selectedFPNo) && this.state.selectedCoverageId !== -1))
        });
    }
}

export default CastingStatus;