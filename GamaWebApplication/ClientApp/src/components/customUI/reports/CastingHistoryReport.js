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
import { TextBoxComponent } from '@syncfusion/ej2-react-inputs';

class CastingHistory extends Component {
    constructor(props) {
        super(props);
        this.state = {
            castingHistoryReportData: [], isLoaded: false, foundries: [], selectedFoundryID: -1, coverages: [], grdColumns: [], columns: []
            , selectedRTNo: "", selectedHeatNo: "", selectedFPNo: "", selectedCoverageId: -1, isButtonDisabled: false
        };        
    }

    static pageSettings = { pageSize: 20, pageSizes: true };

    static toolbarOptions = ['Delete'];
    static editOptions = {
        allowEditing: false, allowAdding: false, allowDeleting: true, mode: 'Normal', showDeleteConfirmDialog: true
    };

    static formatOption = { type: 'date', format: 'dd-MM-yyyy' };

    static foundryFields = { text: 'FoundryName', value: 'ID' };
    static coverageFields = { text: 'CoverageName', value: 'ID' };
    static toolbarOptions = ['ExcelExport', 'PdfExport', 'Print'];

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

    handleChange = (event) => {
        this.setState({ [event.target.name]: event.target.value });
        this.generateButtonEnabled();
    }

    static grid: GridComponent;

    handleGenerate = async event => {
        this.grid.showSpinner();
        await this.getAllCastingHistoryReports(this.state.selectedFoundryID, this.state.selectedRTNo, this.state.selectedHeatNo, this.state.selectedFPNo, this.state.selectedCoverageId);
        this.grid.columns = this.state.grdColumns;
        this.grid.dataSource = this.state.castingHistoryReportData;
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
                            Casting History Report
                        </CCardHeader>
                        <CCardBody>
                            <div className="p-3 preview" >
                                <CRow className="mb-3">
                                    <CCol xs="auto" className="float-right">
                                        <CFormLabel htmlFor="name" className="col-form-label">Foundry : </CFormLabel>
                                    </CCol>
                                    <CCol xs="auto">
                                        <ComboBoxComponent
                                            dataSource={this.state.foundries} fields={CastingHistory.foundryFields}
                                            change={this.onChangeFoundry.bind(this)} placeholder="Select a Foundry"></ComboBoxComponent>
                                    </CCol>
                                </CRow>
                                <CRow className="mb-3">
                                    <CCol xs="auto" className="float-right">
                                        <CFormLabel htmlFor="selectedRTNo" className="col-form-label">RT No : </CFormLabel>
                                    </CCol>
                                    <CCol xs="auto">
                                        <TextBoxComponent id="selectedRTNo" name="selectedRTNo" value={this.state.selectedRTNo} onChange={this.handleChange.bind(this)} placeholder="Enter RT No" />                                                     
                                    </CCol>
                                    <CCol xs="auto">
                                        <CFormLabel htmlFor="selectedHeatNo" className="col-form-label">Heat No : </CFormLabel>
                                    </CCol>
                                    <CCol xs="auto">
                                        <TextBoxComponent id="selectedHeatNo" name="selectedHeatNo" value={this.state.selectedHeatNo} onChange={this.handleChange.bind(this)} placeholder="Enter Heat No" />                                                                                
                                    </CCol>
                                    <CCol xs="auto">
                                        <CFormLabel htmlFor="selectedFPNo" className="col-form-label">FP No : </CFormLabel>
                                    </CCol>
                                    <CCol xs="auto">
                                        <TextBoxComponent id="selectedFPNo" name="selectedFPNo" value={this.state.selectedFPNo} onChange={this.handleChange.bind(this)} placeholder="Enter FP No" />                                        
                                    </CCol>
                                    <CCol xs="auto" className="float-right">
                                        <CFormLabel htmlFor="selectedCoverage" className="col-form-label">Coverage : </CFormLabel>
                                    </CCol>
                                    <CCol xs="auto">
                                        <ComboBoxComponent
                                            dataSource={this.state.coverages} fields={CastingHistory.coverageFields} popupWidth="450px"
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
                                    <GridComponent dataSource={this.state.castingHistoryReportData} ref={g => this.grid = g} allowPaging={true} pageSettings={CastingHistory.pageSettings}
                                        filterSettings={CastingHistory.filterSettings} gridLines={"Both"} rowHeight="20"
                                        allowSorting={false} allowFiltering={false} pdfExportComplete={this.pdfExportComplete} excelExportComplete={this.excelExportComplete}
                                        actionBegin={CastingHistory.actionBegin}
                                        allowTextWrap={true} allowPdfExport={true} allowExcelExport={true} toolbar={CastingHistory.toolbarOptions} toolbarClick={this.toolbarClick}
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

    async getAllCoverages() {
        this.setState({ coverages: await utils.getAllCoverages(), isLoaded: true });
    }

    async getAllCastingHistoryReports(foundryId, rtNo, heatNo, fpNo, coverageId) {
        const data = await utils.getAPICall('CastingHistoryReport/GetCastingHistoryReport?foundryId=' + foundryId + '&rtNo=' + rtNo + '&heatNo=' + heatNo + '&fpNo=' + fpNo + '&coverageId=' + coverageId);
        this.setState({ isLoaded: true, castingHistoryReportData: DataUtil.parse.parseJson(data.castingHistoryReportRows), grdColumns: data.gridHeaderColumns });
    }

    generateButtonEnabled() {
        this.setState({
            isButtonDisabled: ((this.state.selectedFoundryID !== -1 && !utils.checkIfValueIsNullOrEmpty(this.state.selectedRTNo) && !utils.checkIfValueIsNullOrEmpty(this.state.selectedHeatNo)) ||
                (this.state.selectedFoundryID !== -1 && !utils.checkIfValueIsNullOrEmpty(this.state.selectedFPNo) && this.state.selectedCoverageId !== -1))
        });
    }
}


export default CastingHistory;