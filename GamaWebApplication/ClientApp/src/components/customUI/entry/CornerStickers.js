import React, { Component } from 'react';
import {
    CRow,
    CButton,
    CCard,
    CCardHeader,
    CCardBody,
    CCol,
    CFormLabel
} from '@coreui/react';
import { DataUtil } from '@syncfusion/ej2-data';
import { toast } from 'react-toastify';
import utils from '../../../utils';
import { ComboBoxComponent } from '@syncfusion/ej2-react-dropdowns';
import { NumericTextBoxComponent, TextBoxComponent } from '@syncfusion/ej2-react-inputs';

class CornerStickers extends Component {
    constructor(props) {
        super(props);
        this.state = {
            isLoaded: false, coverages: [], selectedCoverageId: -1, selectedFPNo: "", selectedRTNo: "",
            selectedStartFromCell: 1, isButtonDisabled: false
        };
    }

    static coverageFields = { text: 'CoverageName', value: 'ID' };

    componentDidMount() {
        this.getAllCoverages();
    }

    handleChange(event) {
        this.setState({
            [event.target.name]: event.target.value
        })

        this.generateButtonEnabled();
    }

    onChangeCoverage = (evt) => {
        if (evt.itemData !== null)
            this.setState({ selectedCoverageId: evt.itemData.ID });
        else
            this.setState({ selectedCoverageId: -1 });

        this.generateButtonEnabled();
    }

    handleCornerStickers = async event => {
        window.location = "../RadiographyReports/DummyAddressStickerReport?strFPNo=" + this.state.selectedFPNo
            + "&coverageId=" + this.state.selectedCoverageId
            + "&rtNo=" + this.state.selectedRTNo
            + "&cellNo=" + this.state.selectedStartFromCell;
    }

    render() {
        if (!this.state.isLoaded) {
            return <div>Loading...</div>;
        } else {
            return (
                <div>
                    <CCard>
                        <CCardHeader>
                            Corner Stickers
                        </CCardHeader>
                        <CCardBody>
                            <div className="p-3 preview" >
                                <CRow className="mb-3">
                                    <CCol sm={2}>
                                        <CFormLabel htmlFor="selectedFPNo" className="col-form-label">FP No : </CFormLabel>
                                    </CCol>
                                    <CCol xs="auto">
                                        <TextBoxComponent id="selectedFPNo" name="selectedFPNo" value={this.state.selectedFPNo}
                                            onChange={(event) => this.handleChange(event)} placeholder="Enter FP No" />
                                    </CCol>
                                </CRow>
                                <CRow className="mb-3">
                                    <CCol sm={2}>
                                        <CFormLabel htmlFor="selectedCoverageId" className="col-form-label">Select Coverage : </CFormLabel>
                                    </CCol>
                                    <CCol xs="auto">
                                        <ComboBoxComponent id="selectedCoverageId" name="selectedCoverageId" popupWidth="450px"
                                            dataSource={this.state.coverages} fields={CornerStickers.coverageFields}
                                            change={this.onChangeCoverage.bind(this)} placeholder="Select a Coverage"></ComboBoxComponent>
                                    </CCol>
                                </CRow>
                                <CRow className="mb-3">
                                    <CCol sm={2}>
                                        <CFormLabel htmlFor="selectedRTNo" className="col-form-label">RT No : </CFormLabel>
                                    </CCol>
                                    <CCol xs="auto">
                                        <TextBoxComponent id="selectedRTNo" name="selectedRTNo" value={this.state.selectedRTNo}
                                            onChange={(event) => this.handleChange(event)} placeholder="Enter RT No" />
                                    </CCol>
                                </CRow>
                                <CRow className="mb-3">
                                    <CCol sm={2}>
                                        <CFormLabel htmlFor="selectedStartFromCell" className="col-form-label">Start from cell : </CFormLabel>
                                    </CCol>
                                    <CCol xs="auto">
                                        <NumericTextBoxComponent className='form-control' name="selectedStartFromCell" id='selectedStartFromCell' value={1}
                                            value={this.state.selectedStartFromCell}
                                            onChange={(event) => this.handleChange(event)} format="N" min={1} max={12} />
                                    </CCol>
                                </CRow>
                                <CRow className="mb-3">
                                    <CCol xs="auto">
                                        <CButton type="button" size="sm" color="primary" onClick={this.handleCornerStickers}
                                            disabled={!this.state.isButtonDisabled}>Generate Stickers</CButton>
                                    </CCol>
                                </CRow>
                            </div>
                        </CCardBody>
                    </CCard>
                </div>
            );
        }
    }

    async getAllCoverages() {
        const data = await utils.getAPICall('Coverage/GetAllCoverages');
        this.setState({ coverages: DataUtil.parse.parseJson(data.coverages), isLoaded: true });
    }

    generateButtonEnabled() {
        this.setState({
            isButtonDisabled: (this.state.selectedCoverageId !== -1 && !utils.checkIfValueIsNullOrEmpty(this.state.selectedFPNo) && !utils.checkIfValueIsNullOrEmpty(this.state.selectedRTNo) && !utils.checkIfValueIsNullOrEmpty(this.state.selectedStartFromCell))
        });
    }
}
export default CornerStickers;