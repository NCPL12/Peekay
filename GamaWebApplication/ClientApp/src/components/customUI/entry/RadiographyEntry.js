import React, { Component } from 'react';
import { ColumnDirective, ColumnsDirective, CommandColumn, Filter, GridComponent, Group, Inject, Toolbar } from '@syncfusion/ej2-react-grids';
import { Page, Sort, Edit, ExcelExport, PdfExport } from '@syncfusion/ej2-react-grids';
import { CommandModel } from '@syncfusion/ej2-react-grids';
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
import { toast } from 'react-toastify';
import { DialogUtility } from '@syncfusion/ej2-popups';
import { TextBoxComponent } from '@syncfusion/ej2-react-inputs';

class RadiographyEntry extends Component {
    DialogObj;
    IsFilmSizeInCms = false;
    constructor(props) {
        super(props);
        this.state = {
            radiographyReportsData: [], isLoaded: false, foundries: [], coverages: [], selectedFoundryID: -1, selectedFromDate: utils.getOldDate(),
            selectedToDate: utils.getCurrentDate(), selectedRTNo: "", selectedHeatNo: "", selectedCoverageId: -1, isButtonDisabled: false,
            selectedRgReportId: -1, selectedIsFilmSizeInCms: false, radiographyExcelReport: [], grdColumns: [], userRole: localStorage.getItem('UserRole')
        };

        this.handleChange = this.handleChange.bind(this);
        this.onChangeFromDate = this.onChangeFromDate.bind(this);
        this.onChangeToDate = this.onChangeToDate.bind(this);
    }

    static pageSettings = { pageSize: 10, pageSizes: true };
    static sortSettings = {
        columns: [
            { field: 'Date', direction: 'Ascending' }
        ]
    };
    static toolbarOptions = ['ExcelExport', 'PdfExport', 'Print'];

    static settings = { checkboxOnly: true, persistSelection: true };

    static selectionSettings = { cellSelectionMode: 'Box', type: 'Multiple', mode: 'Cell' };

    static editOptions = {
        allowEditing: false, allowAdding: false, allowDeleting: true, mode: 'Normal', showDeleteConfirmDialog: true
    };

    static formatOption = { type: 'date', format: 'dd-MM-yyyy' };

    static foundryFields = { text: 'FoundryName', value: 'ID' };
    static coverageFields = { text: 'CoverageName', value: 'ID' };
    static grid: GridComponent;
    static excelGrid: GridComponent;

    componentDidMount() {
        this.getAllFoundries();
        this.getAllCoverages();

        this.generateButtonEnabled();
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
            this.setState({ selectedFromDate: "" });
        } else {
            if (typeof evt.target.value !== 'undefined' && evt.target.value !== null)
                this.setState({ selectedFromDate: utils.getFormattedDate(evt.target.value) });
            else
                this.setState({ selectedFromDate: "" });
        }


        this.generateButtonEnabled();
    }

    onChangeToDate = (evt) => {
        if (evt.name === "cleared") {
            this.setState({ selectedToDate: "" });
        } else {
            if (typeof evt.target.value !== 'undefined' && evt.target.value !== null)
                this.setState({ selectedToDate: utils.getFormattedDate(evt.target.value) });
            else
                this.setState({ selectedToDate: "" });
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
        await this.GetRGReportsByDate(this.state.selectedFoundryID, utils.getAPIFormattedDate(this.state.selectedFromDate), utils.getAPIFormattedDate(this.state.selectedToDate),
            this.state.selectedRTNo, this.state.selectedHeatNo, this.state.selectedCoverageId);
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

    printCommand: CommandModel[] = [
        {
            buttonOption: {
                content: 'Print', cssClass: 'e-flat', iconCss: 'e-icons e-print'
            }
        }
    ];

    excelCommand: CommandModel[] = [
        {
            buttonOption: {
                content: 'ExcelOld', cssClass: 'e-flat', iconCss: 'e-icons e-excelexport'
            }
        }
    ];

    xmlCommand: CommandModel[] = [
        {
            buttonOption: {
                content: 'Excel', cssClass: 'e-flat', iconCss: 'e-icons e-excelexport'
            }
        }
    ];

    editCommand: CommandModel[] = [
        {
            buttonOption: {
                content: 'Edit', cssClass: 'e-flat', iconCss: 'e-icons e-edit'
            }
        }
    ];

    deleteCommand: CommandModel[] = [
        {
            buttonOption: {
                content: 'Delete', cssClass: 'e-flat', iconCss: 'e-icons e-delete'
            }
        }
    ];

    commandClick = async args => {
        if (args.commandColumn.buttonOption.content == "Print") {
            window.location = "../RadiographyReports/PrintOperation?rgReportId=" + args.rowData.ID + "&isFilmSizeInCms=" + this.grid.IsFilmSizeInCms;
        } else if (args.commandColumn.buttonOption.content == "Edit") {
            this.props.history.push({
                pathname: "/entry/enter-radiography-entry-report", state: {
                    rgReportID: args.rowData.ID,
                    isReadOnlyScreen: false
                }
            });
        } else if (args.commandColumn.buttonOption.content == "Delete") {
            this.setState({ selectedRgReportId: args.rowData.ID });
            if (this.state.radiographyReportsData.filter(row => row.ID == args.rowData.ID)[0].CanDelete) {
                this.DialogObj = DialogUtility.confirm({
                    animationSettings: { effect: 'Zoom' },
                    cancelButton: { text: 'Cancel', click: this.cancelClick.bind(this) },
                    closeOnEscape: true,
                    content: "Are you sure you want to delete this record ?",
                    okButton: { text: 'OK', click: this.okClick.bind(this) },
                    showCloseIcon: true,
                    title: ' Confirmation Dialog',
                    position: { X: 'center', Y: 'center' }
                });
            } else {
                this.DialogObj = DialogUtility.alert({
                    animationSettings: { effect: 'Zoom' },
                    closeOnEscape: true,
                    content: "Can Delete only latest report for any RT",
                    okButton: { text: 'OK', click: this.alertOkClick.bind(this) },
                    showCloseIcon: true,
                    title: ' Confirmation Dialog',
                    position: { X: 'center', Y: 'center' }
                });
            }
        } else if (args.commandColumn.buttonOption.content == "ExcelOld") {
            const data = await utils.getAPICall('RadiographyReports/GetExcelRGReport?rgReportId=' + args.rowData.ID + '&isFilmSizeInCms=' + this.grid.IsFilmSizeInCms);
            this.setState({ isLoaded: true, radiographyExcelReport: DataUtil.parse.parseJson(data.excelRGReport), grdColumns: data.gridHeaderColumns });
            const excelExportProperties: ExcelExportProperties = {
                fileName: data.excelFileName + '.xlsx',
                style: {
                    textAlign: 'Center'
                }
            };
            this.excelGrid.excelExport(excelExportProperties);
        }
        else if (args.commandColumn.buttonOption.content == "Excel") {            
            window.location = "../RadiographyReports/GetExcelRGReportDataTable?rgReportId=" + args.rowData.ID + "&isFilmSizeInCms=" + this.grid.IsFilmSizeInCms;
        }
    }

    okClick = async event => {
        this.DialogObj.hide();

        let result = await utils.deleteAPICall('RadiographyReports/DeleteRGReport?rgReportId=' + this.state.selectedRgReportId);

        if (result.isSuccess)
            toast.success(result.message);
        else
            toast.error(result.message);

        this.handleGenerate();
    }

    cancelClick() {
        this.DialogObj.hide();
    }

    alertOkClick = async event => {
        this.DialogObj.hide();
    }

    rowSelected(args) {
        this.setState({ selectedRgReportId: args.data.ID });
    }

    checkBoxChange(args) {
        this.setState({ selectedIsFilmSizeInCms: args.checked });
        this.IsFilmSizeInCms = JSON.parse(JSON.stringify(args.checked));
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

    addNewReport = async event => {
        this.props.history.push({
            pathname: "/entry/enter-radiography-entry-report", state: {
                rgReportID: -1
            }
        });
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
                            Radiography Reports
                        </CCardHeader>
                        <CCardBody>
                            <div className="p-3 preview" >

                                {this.state.userRole === "Admin" ?
                                    <CRow className="mb-3">
                                        <CCol xs="auto" className="float-right">
                                            <CFormLabel htmlFor="foundry" className="col-form-label">Foundry : </CFormLabel>
                                        </CCol>
                                        <CCol xs="auto">
                                            <ComboBoxComponent
                                                dataSource={this.state.foundries} fields={RadiographyEntry.foundryFields}
                                                change={this.onChangeFoundry.bind(this)} placeholder="Select a Foundry"></ComboBoxComponent>
                                        </CCol>
                                    </CRow> : ""}
                                <CRow className="mb-3">
                                    <CCol xs="auto">
                                        <CFormLabel htmlFor="fromDate" className="col-form-label">From : </CFormLabel>
                                    </CCol>
                                    <CCol xs="auto">
                                        <DatePickerComponent id="fromDate" value={this.state.selectedFromDate} format='dd-MM-yyyy'
                                            onChange={this.onChangeFromDate} cleared={this.onChangeFromDate} allowEdit={false} ></DatePickerComponent>
                                    </CCol>
                                    <CCol xs="auto">
                                        <CFormLabel htmlFor="ToDate" className="col-form-label">To : </CFormLabel>
                                    </CCol>
                                    <CCol xs="auto">
                                        <DatePickerComponent id="toDate" format='dd-MM-yyyy' value={this.state.selectedToDate}
                                            onChange={this.onChangeToDate} cleared={this.onChangeToDate} allowEdit={false}></DatePickerComponent>
                                    </CCol>
                                </CRow>
                                <CRow className="mb-3">
                                    <CCol xs="auto" className="float-right">
                                        <CFormLabel htmlFor="selectedRTNo" className="col-form-label">RT No : </CFormLabel>
                                    </CCol>
                                    <CCol xs="auto">
                                        <TextBoxComponent id="selectedRTNo" name="selectedRTNo" value={this.state.selectedRTNo}
                                            onChange={(event) => this.handleChange(event)} placeholder="Enter RT No" />
                                    </CCol>
                                    <CCol xs="auto">
                                        <CFormLabel htmlFor="selectedHeatNo" className="col-form-label">Heat No : </CFormLabel>
                                    </CCol>
                                    <CCol xs="auto">
                                        <TextBoxComponent id="selectedHeatNo" name="selectedHeatNo" value={this.state.selectedHeatNo}
                                            onChange={(event) => this.handleChange(event)} placeholder="Enter Heat No" />
                                    </CCol>
                                    <CCol xs="auto" className="float-right">
                                        <CFormLabel htmlFor="selectedCoverage" className="col-form-label">Coverage : </CFormLabel>
                                    </CCol>
                                    <CCol xs="auto">
                                        <ComboBoxComponent
                                            dataSource={this.state.coverages} fields={RadiographyEntry.coverageFields} popupWidth="450px"
                                            change={this.onChangeCoverage.bind(this)} placeholder="Select a Coverage"></ComboBoxComponent>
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
                                    <GridComponent ref={g => this.grid = g} dataSource={this.state.radiographyReportsData} allowPaging={true} pageSettings={RadiographyEntry.pageSettings}
                                        filterSettings={RadiographyEntry.filterSettings} pdfExportComplete={this.pdfExportComplete} excelExportComplete={this.excelExportComplete}
                                        allowSorting={true} sortSettings={RadiographyEntry.sortSettings} allowFiltering={true}
                                        actionBegin={RadiographyEntry.actionBegin} editSettings={RadiographyEntry.editOptions}
                                        allowTextWrap={true} allowPdfExport={true} allowExcelExport={true} toolbar={RadiographyEntry.toolbarOptions} toolbarClick={this.toolbarClick}
                                        commandClick={this.commandClick} selectionSettings={RadiographyEntry.settings}
                                        rowSelected={this.rowSelected.bind(this)} checkBoxChange={this.checkBoxChange}>
                                        <ColumnsDirective>
                                            <ColumnDirective field='ReportNo' headerText='Report No' width='100' textAlign="Left" />
                                            <ColumnDirective field='ReportDate' headerText='Date' width='100' textAlign="Left" format={RadiographyEntry.formatOption} />
                                            <ColumnDirective field='RTNo' width='100' headerText='RT No' textAlign="Left" />
                                            <ColumnDirective field='FixedPattern.FPNo' width='100' headerText='FP No' textAlign="Left" />
                                            <ColumnDirective field='HeatNo' width='100' headerText='Heat No' textAlign="Left" />
                                            <ColumnDirective field='FixedPattern.Description' width='100' headerText='Description' textAlign="Left" />
                                            <ColumnDirective field='Coverage.CoverageName' width='100' headerText='Coverage' textAlign="Left" />
                                            {this.state.userRole !== "Customer" &&
                                                <ColumnDirective field='Edit' width='100' headerText='Edit' textAlign="Left" commands={this.editCommand} />
                                            }
                                            <ColumnDirective field='IsFilmSizeInCms' width='100' headerText='Film Size In Cms' textAlign="Left" type='checkbox' headerTemplate="<span>Film Size In Cms</span>" />
                                            <ColumnDirective field='ID' width='100' headerText='Print' textAlign="Left" commands={this.printCommand} />
                                            <ColumnDirective field='ID' width='100' headerText='Excel' textAlign="Left" commands={this.xmlCommand} />
                                            {this.state.userRole !== "Customer" &&
                                                <ColumnDirective field='ID' width='100' headerText='Delete' textAlign="Left" commands={this.deleteCommand} />
                                            }
                                        </ColumnsDirective>
                                        <Inject services={[Page, Sort, Filter, Group, Toolbar, ExcelExport, PdfExport, Edit, CommandColumn]} />
                                    </GridComponent>
                                    <div style={{ display: 'none' }}>
                                        <GridComponent dataSource={this.state.radiographyExcelReport} ref={g => this.excelGrid = g} allowExcelExport={true}
                                            excelQueryCellInfo={this.excelQueryCellInfo.bind(this)} excelHeaderQueryCellInfo={this.excelHeaderQueryCellInfo.bind(this)} >
                                            <Inject services={[ExcelExport]} />
                                        </GridComponent>
                                    </div>
                                </CRow>
                                <CRow className="mb-3">
                                    <CCol xs="auto">
                                        &nbsp;
                                    </CCol>
                                </CRow>
                                {this.state.userRole !== "Customer" ?
                                    <CRow className="mb-3">
                                        <CCol xs="auto">
                                            <CButton type="button" size="sm" color="primary" onClick={this.addNewReport}><CIcon name="cib-addthis" />Add New Report</CButton>
                                        </CCol>
                                    </CRow> : ""}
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

    async GetRGReportsByDate(foundryId, fromDate, toDate, rtNo, heatNo, coverageId) {
        const data = await utils.getAPICall('RadiographyReports/GetRGReportsByDate?foundryId=' + foundryId + '&fromDate=' + fromDate + '&toDate=' + toDate
            + '&rtNo=' + rtNo + '&heatNo=' + heatNo + '&coverageId=' + coverageId);
        this.setState({ isLoaded: true, radiographyReportsData: DataUtil.parse.parseJson(data.rgReportsViewModel) });
    }

    generateButtonEnabled() {
        this.setState({
            isButtonDisabled: ((!utils.checkIfValueIsNullOrEmpty(this.state.selectedFromDate) && !utils.checkIfValueIsNullOrEmpty(this.state.selectedToDate)) ||
                (!utils.checkIfValueIsNullOrEmpty(this.state.selectedRTNo) && !utils.checkIfValueIsNullOrEmpty(this.state.selectedHeatNo)))
        });
    }
}

export default RadiographyEntry;