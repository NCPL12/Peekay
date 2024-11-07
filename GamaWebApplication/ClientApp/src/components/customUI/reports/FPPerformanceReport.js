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

class FPPerformance extends Component {
    constructor(props) {
        super(props);
        this.state = {
            fpPerformanceReportData: [], isLoaded: true, selectedFPNo: "", selectedUseLike: false, grdColumns: [], columns: []
        };

        this.handleChange = this.handleChange.bind(this);
    }

    static pageSettings = { pageSize: 20, pageSizes: true };
    static sortSettings = {
        columns: [
            { field: 'FPNo', direction: 'Descending' }
        ]
    };

    static editOptions = {
        allowEditing: false, allowAdding: false, allowDeleting: true, mode: 'Normal', showDeleteConfirmDialog: true
    };

    static formatOption = { type: 'date', format: 'dd-MM-yyyy' };
    static grid: GridComponent;

    static toolbarOptions = ['ExcelExport', 'PdfExport', 'Print'];

    componentDidMount() {

    }

    handleChange(event) {
        if (event.target.type === "checkbox") {
            this.setState({
                [event.target.name]: event.target.checked
            })
        } else {
            this.setState({
                [event.target.name]: event.target.value
            })
        }
    }

    handleGenerate = async event => {
        this.grid.showSpinner();
        await this.getFixedPatternPerformanceReport(this.state.selectedFPNo, this.state.selectedUseLike);
        this.grid.columns = this.state.grdColumns;
        this.grid.dataSource = this.state.fpPerformanceReportData;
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
                            Fixed Pattern Performance Report
                        </CCardHeader>
                        <CCardBody>
                            <div className="p-3 preview" >
                                <CRow className="mb-3">
                                    <CCol xs="auto" className="float-right">
                                        <CFormLabel htmlFor="selectedFPNo" className="col-form-label">FP No : </CFormLabel>
                                    </CCol>
                                    <CCol xs="auto">
                                        <TextBoxComponent id="selectedFPNo" name="selectedFPNo" value={this.state.selectedFPNo} onChange={(event) => this.handleChange(event)} placeholder="Enter FP No" />                                                
                                    </CCol>
                                    <CCol xs="auto">
                                        <CFormCheck type="checkbox" className="customCheckbox" id="selectedUseLike" label="Use Like-Search" name="selectedUseLike" value={this.state.selectedUseLike} onChange={(event) => this.handleChange(event)} />
                                    </CCol>
                                    <CCol xs="auto">
                                        <CButton type="button" size="sm" color="primary" onClick={this.handleGenerate} disabled={!this.state.selectedFPNo}>Generate</CButton>
                                    </CCol>
                                </CRow>
                                <CRow className="mb-3">
                                    <CCol xs="auto">
                                        &nbsp;
                                    </CCol>
                                </CRow>
                                <CRow className="mb-3">
                                    <GridComponent dataSource={this.state.fpPerformanceReportData} ref={g => this.grid = g} allowPaging={true} pageSettings={FPPerformance.pageSettings}
                                        filterSettings={FPPerformance.filterSettings} pdfExportComplete={this.pdfExportComplete} excelExportComplete={this.excelExportComplete}
                                        allowSorting={false} sortSettings={FPPerformance.sortSettings} allowFiltering={false} gridLines={"Both"} rowHeight="20"
                                        actionBegin={FPPerformance.actionBegin}
                                        allowTextWrap={true} allowPdfExport={true} allowExcelExport={true} toolbar={FPPerformance.toolbarOptions} toolbarClick={this.toolbarClick}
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

    async getFixedPatternPerformanceReport(fpNo, useLike) {
        const data = await utils.getAPICall('FPPerformanceReport/GetFixedPatternPerformanceReport?fpNo=' + fpNo + '&useLike=' + useLike);
        this.setState({ isLoaded: true, fpPerformanceReportData: DataUtil.parse.parseJson(data.fixedPatternPerformanceRows), grdColumns: data.gridHeaderColumns });
    }
}

export default FPPerformance;