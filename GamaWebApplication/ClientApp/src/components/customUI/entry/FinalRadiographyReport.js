import React, { Component } from 'react';
import { ColumnDirective, ColumnsDirective, Filter, GridComponent, Group, Inject, Toolbar } from '@syncfusion/ej2-react-grids';
import { Sort } from '@syncfusion/ej2-react-grids';
import {
    CRow,
    CButton,
    CCard,
    CCardHeader,
    CCardBody,
    CCol,
    CFormLabel,
    CFormInput,
    CTable,
    CTableRow,
    CTableDataCell,
    CFormCheck,
    CTableBody
} from '@coreui/react';
import CIcon from '@coreui/icons-react'
import utils from '../../../utils';
import { ComboBoxComponent } from '@syncfusion/ej2-react-dropdowns';
import { DataUtil } from '@syncfusion/ej2-data';

class FinalRadiographyReport extends Component {
    finalRTReportRows = [];

    constructor(props) {
        super();
        if (props.location.state == undefined) {
            props.history.push({
                pathname: "/reports/casting-status"
            });
            window.location.reload(false);
        }

        this.state = {
            isLoaded: false, finalRGReport: {}, selectedRTNo: props.location.state.rtNo, reportTemplates: [], totalArea: "", energyWiseAreas: [],
            selectedReportTemplateName: "", selectedIsOnlyRepRsRt: false, selectedIsFilmSizeInCms: false, showSpinner: false
        };
    }

    //#region Grid initialization

    static grid: GridComponent;
    static progressInstance: DialogComponent;
    static pageSettings = { pageSize: 10, pageSizes: true };
    static sortSettings = {
        columns: [
            { field: 'SlNo', direction: 'Ascending' }
        ]
    };

    //#endregion

    //#region Page dropdowns and change events

    onChangeReportTemplate = (evt) => {
        if (evt.itemData !== null)
            this.setState({ selectedReportTemplateName: evt.itemData.text });
        else
            this.setState({ selectedReportTemplateName: "" });
    }

    handleChangeStaticControl(event) {
        if (event.target.type === "checkbox") {
            this.setState({
                [event.target.name]: event.target.checked
            })
        } else {
            this.setState({
                [event.target.name]: event.target.value
            })
        }

        if (event.target.id === "selectedIsOnlyRepRsRt") {
            if (event.target.checked) {
                this.setState({ finalRGReport: { ...this.state.finalRGReport, FinalRTReportRows: JSON.parse(JSON.stringify(this.finalRTReportRows.filter(row => row.RemarkText !== "ACCEPTABLE"))) } });
            } else {
                this.setState({ finalRGReport: { ...this.state.finalRGReport, FinalRTReportRows: JSON.parse(JSON.stringify(this.finalRTReportRows)) } });
            }
        }
    }

    //#endregion

    componentDidMount() {
        this.getAllReportTemplates();

        this.loadFinalRGReport();
    }

    handleCancelFromFinalReport = async event => {
        this.props.history.push({
            pathname: "/reports/casting-status"
        });
    }

    handlePrint = async event => {
        window.location = "../RadiographyReports/PrintFinalRTReport?rtNo=" + this.state.finalRGReport.RTNo
            + "&isFilmSizeInCms=" + this.state.selectedIsFilmSizeInCms
            + "&isOnlyRepairs=" + this.state.selectedIsOnlyRepRsRt
            + "&reportTemplateName=" + this.state.selectedReportTemplateName;
    }

    render() {
        if (!this.state.isLoaded) {
            return <div>Loading...</div>;
        } else {
            return (
                <div>
                    <CCard>
                        <CCardHeader>
                            RT STATUS REPORT
                        </CCardHeader>
                        <CCardBody>
                            <div className="p-3 preview" >
                                <div>
                                    <CRow className="mb-3">
                                        <CCol sm={2} className="float-right">
                                            <CFormLabel htmlFor="fpNo" className="col-form-label">FP No : </CFormLabel>
                                        </CCol>
                                        <CCol sm={4}>
                                            <CFormInput type="text" id="staticfpNo" value={this.state.finalRGReport.FixedPattern != undefined ? this.state.finalRGReport.FixedPattern.FPNo : ""}
                                                readOnly plainText />
                                        </CCol>
                                        <CCol sm={2} className="float-right">
                                            <CFormLabel htmlFor="fpDescription" className="col-form-label">Description : </CFormLabel>
                                        </CCol>
                                        <CCol sm={4}>
                                            <CFormInput type="text" id="staticFPDescription" value={this.state.finalRGReport.FixedPattern != undefined ? this.state.finalRGReport.FixedPattern.Description : ""}
                                                readOnly plainText />
                                        </CCol>
                                    </CRow>
                                    <CRow className="mb-3">
                                        <CCol sm={2} className="float-right">
                                            <CFormLabel htmlFor="customer" className="col-form-label">Customer </CFormLabel>
                                        </CCol>
                                        <CCol sm={4}>
                                            <CFormInput type="text" id="staticCustomer" value={this.state.finalRGReport.FixedPattern != undefined ? this.state.finalRGReport.FixedPattern.Customer.CustomerName : ""}
                                                readOnly plainText />
                                        </CCol>
                                        <CCol sm={2} className="float-right">
                                            <CFormLabel htmlFor="rtNo" className="col-form-label">RT No </CFormLabel>
                                        </CCol>
                                        <CCol sm={4}>
                                            <CFormInput type="text" id="staticRTNo" name="staticRTNo" value={this.state.finalRGReport != undefined ? this.state.finalRGReport.RTNo : ""} readOnly plainText />
                                        </CCol>
                                    </CRow>
                                    <CRow className="mb-3">
                                        <CCol sm={2} className="float-right">
                                            <CFormLabel htmlFor="coverage" className="col-form-label">Coverage </CFormLabel>
                                        </CCol>
                                        <CCol sm={4}>
                                            <CFormInput type="text" id="staticCoverage" name="staticCoverage" value={this.state.finalRGReport.Coverage != undefined ? this.state.finalRGReport.Coverage.CoverageName : ""}
                                                readOnly={true} plainText />
                                        </CCol>
                                        <CCol sm={2} className="float-right">
                                            <CFormLabel htmlFor="source" className="col-form-label">Source </CFormLabel>
                                        </CCol>
                                        <CCol sm={4}>
                                            <CFormInput type="text" id="Source" name="Source" value={this.state.finalRGReport != undefined ? this.state.finalRGReport.Source : ""}
                                                readOnly={true} plainText={true} />
                                        </CCol>
                                    </CRow>
                                    <CRow className="mb-3">
                                        <CCol sm={2} className="float-right">
                                            <CFormLabel htmlFor="leadScreen" className="col-form-label">Lead Screen (Front) </CFormLabel>
                                        </CCol>
                                        <CCol sm={4}>
                                            <CFormInput type="text" id="LeadScreen" name="LeadScreen" value={this.state.finalRGReport != undefined ? this.state.finalRGReport.LeadScreen : ""}
                                                readOnly={true} plainText={true} />
                                        </CCol>
                                        <CCol sm={2} className="float-right">
                                            <CFormLabel htmlFor="leadScreenBack" className="col-form-label">Lead Screen (Back) </CFormLabel>
                                        </CCol>
                                        <CCol sm={4}>
                                            <CFormInput type="text" id="LeadScreenBack" name="LeadScreenBack" value={this.state.finalRGReport != undefined ? this.state.finalRGReport.LeadScreenBack : ""}
                                                readOnly={true} plainText={true} />
                                        </CCol>
                                    </CRow>
                                    <CRow className="mb-3">
                                        <CCol sm={2} className="float-right">
                                            <CFormLabel htmlFor="strength" className="col-form-label">Strength </CFormLabel>
                                        </CCol>
                                        <CCol sm={4}>
                                            <CFormInput type="text" id="Strength" name="Strength" value={this.state.finalRGReport != undefined ? this.state.finalRGReport.Strength : ""}
                                                readOnly={true} plainText={true} />
                                        </CCol>
                                        <CCol sm={2} className="float-right">
                                            <CFormLabel htmlFor="sourceSize" className="col-form-label">Source Size </CFormLabel>
                                        </CCol>
                                        <CCol sm={4}>
                                            <CFormInput type="text" id="SourceSize" name="SourceSize" value={this.state.finalRGReport != undefined ? this.state.finalRGReport.SourceSize : ""}
                                                readOnly={true} plainText={true} />
                                        </CCol>
                                    </CRow>
                                    <CRow className="mb-3">
                                        <CCol sm={2} className="float-right">
                                            <CFormLabel htmlFor="reportNo" className="col-form-label">Report No </CFormLabel>
                                        </CCol>
                                        <CCol sm={4}>
                                            <CFormInput type="text" id="ReportNo" name="ReportNo" value={this.state.finalRGReport != undefined ? this.state.finalRGReport.ReportNo : ""}
                                                readOnly={true} plainText={true} />
                                        </CCol>
                                        <CCol sm={2} className="float-right">
                                            <CFormLabel htmlFor="film" className="col-form-label">Film </CFormLabel>
                                        </CCol>
                                        <CCol sm={4}>
                                            <CFormInput type="text" id="Film" name="Film" value={this.state.finalRGReport != undefined ? this.state.finalRGReport.Film : ""}
                                                readOnly={true} plainText={true} />
                                        </CCol>
                                    </CRow>
                                    <CRow className="mb-3">
                                        <CCol sm={2} className="float-right">
                                            <CFormLabel htmlFor="dateOfTest" className="col-form-label">Date Of Test </CFormLabel>
                                        </CCol>
                                        <CCol sm={4}>
                                            <CFormInput type="text" id="DateOfTest" name="DateOfTest" value={this.state.finalRGReport != undefined ? this.state.finalRGReport.DateOfTest : ""}
                                                readOnly={true} plainText={true} />
                                        </CCol>
                                        <CCol sm={2} className="float-right">
                                            <CFormLabel htmlFor="shift" className="col-form-label">Shift </CFormLabel>
                                        </CCol>
                                        <CCol sm={4}>
                                            <CFormInput type="text" id="shift" name="shift" value={this.state.finalRGReport.Shift != undefined ? this.state.finalRGReport.Shift.Value : ""}
                                                readOnly={true} plainText={true} />
                                        </CCol>
                                    </CRow>
                                    <CRow className="mb-3">
                                        <CCol sm={2} className="float-right">
                                            <CFormLabel htmlFor="reportData" className="col-form-label">Report Date </CFormLabel>
                                        </CCol>
                                        <CCol sm={4}>
                                            <CFormInput type="text" id="ReportDate" name="ReportDate" value={this.state.finalRGReport != undefined ? this.state.finalRGReport.ReportDate : ""}
                                                readOnly={true} plainText={true} />
                                        </CCol>
                                        <CCol sm={2} className="float-right">
                                            <CFormLabel htmlFor="heatNo" className="col-form-label">Heat No </CFormLabel>
                                        </CCol>
                                        <CCol sm={4}>
                                            <CFormInput type="text" id="HeatNo" name="HeatNo" value={this.state.finalRGReport != undefined ? this.state.finalRGReport.HeatNo : ""}
                                                readOnly={true} plainText={true} />
                                        </CCol>
                                    </CRow>
                                    <CRow className="mb-3">
                                        <CCol sm={2} className="float-right">
                                            <CFormLabel htmlFor="evaluationAsPer" className="col-form-label">Evaluation As Per </CFormLabel>
                                        </CCol>
                                        <CCol sm={4}>
                                            <CFormInput type="text" id="EvaluationAsPer" name="EvaluationAsPer"
                                                value={this.state.finalRGReport != undefined ? this.state.finalRGReport.EvaluationAsPer : ""}
                                                readOnly plainText />
                                        </CCol>
                                        <CCol sm={2} className="float-right">
                                            <CFormLabel htmlFor="procedureRef" className="col-form-label">Procedure Ref </CFormLabel>
                                        </CCol>
                                        <CCol sm={4}>
                                            <CFormInput type="text" id="txtProcedureRef" name="ProcedureRef" value={this.state.finalRGReport != undefined ? this.state.finalRGReport.ProcedureRef : ""}
                                                readOnly={true} plainText={true} />
                                        </CCol>
                                    </CRow>
                                    <CRow className="mb-3">
                                        <CCol sm={2} className="float-right">
                                            <CFormLabel htmlFor="acceptanceAsPer" className="col-form-label">Acceptance As Per </CFormLabel>
                                        </CCol>
                                        <CCol sm={4}>
                                            <CFormInput type="text" id="txtAcceptanceAsPer" name="AcceptanceAsPer" value={this.state.finalRGReport != undefined ? this.state.finalRGReport.AcceptanceAsPer : ""}
                                                readOnly={true} plainText={true} />
                                        </CCol>
                                        <CCol sm={2} className="float-right">
                                            <CFormLabel htmlFor="specifications" className="col-form-label">Specifications </CFormLabel>
                                        </CCol>
                                        <CCol sm={4}>
                                            <CFormInput type="text" id="txtSpecifications" name="Specifications" value={this.state.finalRGReport != undefined ? this.state.finalRGReport.Specifications : ""}
                                                readOnly={true} plainText={true} />
                                        </CCol>
                                    </CRow>
                                    <CRow className="mb-3">
                                        <CCol sm={2} className="float-right">
                                            <CFormLabel htmlFor="endCustomerName" className="col-form-label">End Customer Name </CFormLabel>
                                        </CCol>
                                        <CCol sm={4}>
                                            <CFormInput type="text" id="EndCustomerName" name="EndCustomerName" value={this.state.finalRGReport != undefined ? this.state.finalRGReport.EndCustomerName : ""}
                                                readOnly={true} plainText={true} />
                                        </CCol>
                                        <CCol sm={2} className="float-right">
                                            <CFormLabel htmlFor="drawingNo" className="col-form-label">Drawing No </CFormLabel>
                                        </CCol>
                                        <CCol sm={4}>
                                            <CFormInput type="text" id="DrawingNo" name="DrawingNo" value={this.state.finalRGReport != undefined ? this.state.finalRGReport.DrawingNo : ""}
                                                readOnly={true} plainText={true} />
                                        </CCol>
                                    </CRow>
                                    <CRow className="mb-3">
                                        <CCol sm={2} className="float-right">
                                            <CFormLabel htmlFor="viewing" className="col-form-label">Viewing </CFormLabel>
                                        </CCol>
                                        <CCol sm={4}>
                                            <CFormInput type="text" id="Viewing" name="Viewing"
                                                value={this.state.finalRGReport != undefined ? this.state.finalRGReport.Viewing : ""} readOnly plainText />
                                        </CCol>
                                        <CCol sm={2} className="float-right">
                                            <CFormLabel htmlFor="status" className="col-form-label">Status </CFormLabel>
                                        </CCol>
                                        <CCol sm={4}>
                                            <CFormInput type="text" id="StatusID" name="StatusID"
                                                value={this.state.finalRGReport != undefined ? this.state.finalRGReport.Status.Status : ""} readOnly plainText />
                                        </CCol>
                                    </CRow>
                                    <CRow className="mb-3">
                                        <CCol sm={2}>
                                            &nbsp;
                                        </CCol>
                                    </CRow>
                                </div>
                                <div id='dialog-target'>
                                    <CRow className="mb-3">
                                        { /*
                                        <ColumnDirective field='WelderText' headerText='Welder' width='100' textAlign="Left" />
                                        */}
                                        <GridComponent ref={g => this.grid = g} dataSource={this.state.finalRGReport.FinalRTReportRows != undefined ? this.state.finalRGReport.FinalRTReportRows : []} allowPaging={false}
                                            pageSettings={FinalRadiographyReport.pageSettings} gridLines={"Both"} rowHeight="20" height="350"
                                            filterSettings={FinalRadiographyReport.filterSettings}
                                            allowSorting={true} sortSettings={FinalRadiographyReport.sortSettings}>
                                            <ColumnsDirective>
                                                <ColumnDirective field='ID' headerText='ID' width='100' textAlign="Right" isPrimaryKey={true} visible={false} />
                                                <ColumnDirective field='SlNo' headerText='SlNo' width='100' textAlign="Left" />
                                                <ColumnDirective field='Location' headerText='Location' width='100' textAlign="Left" />
                                                <ColumnDirective field='Segment' headerText='Segment' width='100' textAlign="Left" />
                                                <ColumnDirective field='ThicknessRange' headerText='Thickness' width='100' textAlign="Left" />
                                                <ColumnDirective field='Energy.Name' headerText='Energy' width='100' textAlign="Left" />
                                                <ColumnDirective field='SFD' headerText='SFD' width='100' textAlign="Left" />
                                                <ColumnDirective field='Designation' headerText='Designation' width='100' textAlign="Left" />
                                                <ColumnDirective field='Sensitivity' headerText='Sensitivity' width='100' textAlign="Left" />
                                                <ColumnDirective field='Density' headerText='Density' width='100' textAlign="Left" />
                                                <ColumnDirective field='FilmSizeWithCount' headerText='Film Size' width='100' textAlign="Left" />
                                                <ColumnDirective field='Observations' headerText='Observation' width='100' textAlign="Left" />
                                                <ColumnDirective field='RemarkText' headerText='Remark' width='100' textAlign="Left" />
                                                <ColumnDirective field='RetakeReasonText' headerText='Retake Reason' width='100' textAlign="Left" />
                                                <ColumnDirective field='TechnicianText' headerText='Technician' width='100' textAlign="Left" />
                                            </ColumnsDirective>
                                            <Inject services={[Sort, Filter, Group, Toolbar]} />
                                        </GridComponent>
                                    </CRow>
                                    <CRow className="mb-3">
                                        <CCol sm={2} className="float-right">
                                            <CFormLabel htmlFor="totalAreaOfFilmSubmitted" className="col-form-label">Total Area of films Submitted : </CFormLabel>
                                        </CCol>
                                        <CCol sm={2}>
                                            <CFormInput type="text" id="totalArea" value={this.state.totalArea} readOnly plainText />
                                        </CCol>
                                    </CRow>
                                    <CRow className="mb-3">
                                        <CCol sm={4}>
                                            <CTable className="table table-bordered">
                                                <CTableBody>
                                                    {this.state.energyWiseAreas.map((val, key) => {
                                                        return (
                                                            <CTableRow key={key}>
                                                                <CTableDataCell>{val[0]}</CTableDataCell>
                                                                <CTableDataCell>{val[1]}</CTableDataCell>
                                                                <CTableDataCell>{val[2]}</CTableDataCell>
                                                                <CTableDataCell>{val[3]}</CTableDataCell>
                                                            </CTableRow>
                                                        )
                                                    })}
                                                </CTableBody>
                                            </CTable>
                                        </CCol>
                                    </CRow>
                                    <CRow className="mb-3">
                                        <CCol sm={2}>
                                            &nbsp;
                                    </CCol>
                                    </CRow>
                                    <CRow className="mb-3">
                                        <CCol xs="auto" cssClass="alignmentPaddingTop">
                                            <CFormCheck type="checkbox" className="customCheckbox" id="selectedIsOnlyRepRsRt" name="selectedIsOnlyRepRsRt" label="Show only Rep/RS/RT"
                                                value={this.state.selectedIsOnlyRepRsRt} onChange={(event) => this.handleChangeStaticControl(event)} />
                                        </CCol>
                                        <CCol xs="auto" cssClass="alignmentPaddingTop">
                                            <CFormCheck type="checkbox" className="customCheckbox" id="selectedIsFilmSizeInCms" name="selectedIsFilmSizeInCms" label="Film Size In Cms"
                                                value={this.state.selectedIsFilmSizeInCms} onChange={(event) => this.handleChangeStaticControl(event)} />
                                        </CCol>
                                        <CCol xs="auto">
                                            <CFormLabel htmlFor="selectedRTNo" className="col-form-label">Report Template : </CFormLabel>
                                        </CCol>
                                        <CCol sm={4}>
                                            <ComboBoxComponent id="selectedReportTemplateName" name="selectedReportTemplateName" popupWidth="450px"
                                                dataSource={this.state.reportTemplates} value={this.state.selectedReportTemplateName}
                                                placeholder="Select a Report Template"
                                                change={this.onChangeReportTemplate.bind(this)}></ComboBoxComponent>
                                        </CCol>
                                    </CRow>
                                    <CRow className="mb-3">
                                        <CCol sm={4}>
                                            <CButton type="button" size="sm" color="primary" onClick={this.handlePrint} disabled={this.state.selectedReportTemplateID === ""}><CIcon icon="cil-scrubber" /> Print </CButton> <CButton type="button" size="sm" color="danger" onClick={this.handleCancelFromFinalReport}><CIcon icon="cil-ban" /> Cancel </CButton>
                                        </CCol>
                                    </CRow>
                                </div>
                            </div>
                        </CCardBody>
                    </CCard>
                </div>
            );
        }
    }

    //#region Dropdown binding

    async getAllReportTemplates() {
        const data = await utils.getAPICall('EnterRadiographyReport/ReportTemplatesList');
        this.setState({ reportTemplates: DataUtil.parse.parseJson(data.reportTemplates), isLoaded: false });
    }
    //#endregion

    async loadFinalRGReport() {
        const data = await utils.getAPICall('FinalRadiographyReport/GetFinalRTReport?rtNo=' + this.state.selectedRTNo);
        this.setState({ isLoaded: true, finalRGReport: DataUtil.parse.parseJson(data.finalRGReport) });

        this.updateEnergyWiseArea();

        this.finalRTReportRows = JSON.parse(JSON.stringify(this.state.finalRGReport.FinalRTReportRows));
    }

    async updateEnergyWiseArea() {
        const data = await utils.postAPICall('FinalRadiographyReport/UpdateEnergyWiseArea', this.state.finalRGReport.FinalRTReportRows);
        this.setState({ isLoaded: true, energyWiseAreas: DataUtil.parse.parseJson(data.energyWiseAreas), totalArea: data.totalArea });
    }
}

export default FinalRadiographyReport;