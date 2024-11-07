import React, { Component } from 'react';
import {
    CForm,
    CRow,
    CFormLabel,
    CCol,
    CFormInput,
    CButton,
    CCard,
    CCardHeader,
    CCardBody,
    CFormFeedback
} from '@coreui/react';
import CIcon from '@coreui/icons-react'
import { toast } from 'react-toastify';
import utils from '../../../utils';
import { UploaderComponent } from '@syncfusion/ej2-react-inputs';

class Company extends Component {
    constructor(props) {
        super(props);
        this.state = {
            isLoaded: false,
            name: '',
            shortName: '',
            address: '',
            email: '',
            webSite: '',
            phoneNo: '',
            id: '',
            validated: false,
            logoID: 0
        };
        this.handleChange = this.handleChange.bind(this);
        this.handleSubmit = this.handleSubmit.bind(this);
        this.handleReset = this.handleReset.bind(this);
    }

    componentDidMount() {
        this.getCompanyDetails();
    }

    handleSubmit = async event => {
        event.preventDefault();
        if (event.currentTarget.checkValidity() === false) {
            event.stopPropagation();
            this.setState({ validated: true });
        } else {
            this.setState({ validated: true });
            const { id, name, shortName, address, email, webSite, phoneNo, logoID } = this.state

            const result = await this.updateCompany({
                id,
                name,
                shortName,
                address,
                email,
                webSite,
                phoneNo,
                logoID
            });

            if (result.isSuccess)
                toast.success(result.message);
            else
                toast.error(result.message);
        }
    }

    handleChange(event) {
        this.setState({
            [event.target.name]: event.target.value
        })
    }

    handleReset = async event => {
        this.getCompanyDetails();
    }

    path: object = {
        removeUrl: 'Company/DeleteLogo',
        saveUrl: 'Company/SubmitLogo'
    }

    removing(args: any): void {
        console.log('BeforeRemove');
        args.filesData[0].name = this.state.logoID;
    }


    onUploadSuccess(args: any): void {
        if (args.operation === 'upload') {
            let result = JSON.parse(args.e.target.response);

            if (result.isSuccess) {
                toast.success(result.message);
                this.setState({
                    logoID: result.logoId
                });
            }
            else
                toast.error(result.message);
        } else if (args.operation === 'remove') {
            let result = JSON.parse(args.e.target.response);

            if (result.isSuccess) {
                toast.success(result.message);
            }
            else
                toast.error(result.message);
        }
    }

    onUploadFailure(args: any): void {
        toast.error('File failed to upload');
    }

    render() {
        if (!this.state.isLoaded) {
            return <div>Loading...</div>;
        } else {
            return (
                <div>
                    <CCard>
                        <CCardHeader>
                            Company Details
                            </CCardHeader>
                        <CCardBody>
                            <div className="p-3 preview" >
                                <CForm className="row g-3 needs-validation"
                                    noValidate
                                    validated={this.state.validated}
                                    onSubmit={this.handleSubmit}>
                                    <CRow className="mb-3">
                                        <CFormLabel htmlFor="name" className="col-sm-2 col-form-label float-right">Name</CFormLabel>
                                        <CCol sm={6}>
                                            <CFormInput type="text" id="name" name="name" value={this.state.name} onChange={(event) => this.handleChange(event)} required />
                                            <CFormFeedback invalid>Please enter company name.</CFormFeedback>
                                        </CCol>
                                    </CRow>
                                    <CRow className="mb-3">
                                        <CFormLabel htmlFor="shortName" className="col-sm-2 col-form-label">Short Name</CFormLabel>
                                        <CCol sm={6}>
                                            <CFormInput type="text" id="shortName" name="shortName" value={this.state.shortName} onChange={this.handleChange} required />
                                            <CFormFeedback invalid>Please enter company short name.</CFormFeedback>
                                        </CCol>
                                    </CRow>
                                    <CRow className="mb-3">
                                        <CFormLabel htmlFor="address" className="col-sm-2 col-form-label">Address</CFormLabel>
                                        <CCol sm={6}>
                                            <CFormInput name="address" type="text" id="address" value={this.state.address} onChange={this.handleChange} required />
                                            <CFormFeedback invalid>Please enter company address.</CFormFeedback>
                                        </CCol>
                                    </CRow>
                                    <CRow className="mb-3">
                                        <CFormLabel htmlFor="email" className="col-sm-2 col-form-label">Email</CFormLabel>
                                        <CCol sm={6}>
                                            <CFormInput type="email" type="text" id="email" name="email" value={this.state.email} onChange={this.handleChange} required />
                                            <CFormFeedback invalid>Please enter company Email.</CFormFeedback>
                                        </CCol>
                                    </CRow>
                                    <CRow className="mb-3">
                                        <CFormLabel htmlFor="webSite" className="col-sm-2 col-form-label">Website</CFormLabel>
                                        <CCol sm={6}>
                                            <CFormInput name="webSite" type="text" id="webSite" value={this.state.webSite} onChange={this.handleChange} required />
                                            <CFormFeedback invalid>Please enter company website.</CFormFeedback>
                                        </CCol>
                                    </CRow>
                                    <CRow className="mb-3">
                                        <CFormLabel htmlFor="phoneNo" className="col-sm-2 col-form-label">Phone</CFormLabel>
                                        <CCol sm={6}>
                                            <CFormInput name="phoneNo" type="text" id="phoneNo" value={this.state.phoneNo} onChange={this.handleChange} required />
                                            <CFormFeedback invalid>Please enter company phone number.</CFormFeedback>
                                        </CCol>
                                    </CRow>
                                    <CRow className="mb-3">
                                        <CFormLabel htmlFor="phoneNo" className="col-sm-2 col-form-label">Logo</CFormLabel>
                                        <CCol sm={6}>
                                            <UploaderComponent id="postedFiles" name="postedFiles" autoUpload={false} asyncSettings={this.path}
                                                success={this.onUploadSuccess = this.onUploadSuccess.bind(this)}
                                                failure={this.onUploadFailure = this.onUploadFailure.bind(this)}
                                                removing={this.removing = this.removing.bind(this)} />
                                        </CCol>
                                    </CRow>
                                    <CRow className="mb-3">
                                        <CCol xs={5}>
                                            <CButton type="submit" size="sm" color="primary"><CIcon name="cil-scrubber" /> Submit</CButton> <CButton type="button" size="sm" color="danger" onClick={this.handleReset}><CIcon name="cil-ban" /> Reset</CButton>
                                        </CCol>
                                    </CRow>

                                </CForm>
                            </div>
                        </CCardBody>
                    </CCard>
                </div>
            );
        }
    }

    async getCompanyDetails() {
        const data = await utils.getAPICall('Company/GetRegisteredCompany');
        this.setState({
            isLoaded: true,
            name: data.companyViewModel.Name,
            shortName: data.companyViewModel.ShortName,
            address: data.companyViewModel.Address,
            email: data.companyViewModel.Email,
            webSite: data.companyViewModel.WebSite,
            phoneNo: data.companyViewModel.PhoneNo,
            id: data.companyViewModel.ID
        });
    }

    async updateCompany(companyViewModel) {
        return await utils.postAPICall('Company/UpdateCompany', companyViewModel);
    }
}

export default Company;