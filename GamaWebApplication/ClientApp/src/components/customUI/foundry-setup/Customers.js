import React, { Component } from 'react';
import { ColumnDirective, ColumnsDirective, Filter, GridComponent, Group, Inject, Toolbar } from '@syncfusion/ej2-react-grids';
import { Page, Sort, Edit } from '@syncfusion/ej2-react-grids';
import {
    CRow,
    CCard,
    CCardHeader,
    CCardBody
} from '@coreui/react';
import { DataUtil, DataManager } from '@syncfusion/ej2-data';
import { DropDownList } from '@syncfusion/ej2-dropdowns';
import { toast } from 'react-toastify';
import utils from '../../../utils';
import { Uploader } from '@syncfusion/ej2-react-inputs';

class Customers extends Component {
    savedLogoId = 0;
    constructor(props) {
        super(props);
        this.state = { isLoaded: false, customers: [], foundries: [], selectedFoundryId: 0, selectedLogoID: 0 };
        this.validationRules = { required: true };

        this.foundryParams = this.dropdownTemp;
        this.logoParams = this.fileUploadTemp;

        this.customerEmailValidationRule = { required: [this.customerEmailRequiredValidationFN.bind(this), "Please enter Email"], range: [this.customerEmailRegexValidationFN.bind(this), "Invalid email. An email must use the format user@company.com."] };
    }

    static pageSettings = { pageSize: 10, pageSizes: true };
    static sortSettings = {
        columns: [
            { field: 'ID', direction: 'Descending' }
        ]
    };
    static toolbarOptions = ['Add', 'Edit', 'Delete', 'Update', 'Cancel'];
    static editOptions = {
        allowEditing: true, allowAdding: true, allowDeleting: true, mode: 'Dialog', showDeleteConfirmDialog: true
    };

    customerEmailRequiredValidationFN(args) {
        switch (args.element.name) {
            case "Email":
                if (args.value == "" || args.value == undefined) {
                    return false
                } else { return true }
                break;
        }
    }

    customerEmailRegexValidationFN(args) {
        switch (args.element.name) {
            case "Email":
                if (args.value !== "" && args.value !== undefined) {
                    let pattern = /^([\w-\.]+)@((\[[0-9]{1,3}\.[0-9]{1,3}\.[0-9]{1,3}\.)|(([\w-]+\.)+))([a-zA-Z]{2,4}|[0-9]{1,3})(\]?)$/;
                    let result = pattern.test(args.value);
                    return result;
                } else
                    return false;
                break;
        }
    }

    dropdownTemp = {
        create: () => {
            this.foundryElem = document.createElement('input');
            return this.foundryElem;
        },
        destroy: () => {
            this.foundryObj.destroy();
        },
        read: () => {
            return this.foundryObj.text;
        },
        write: () => {
            this.foundryObj = new DropDownList({
                dataSource: new DataManager(this.state.foundries),
                fields: { value: 'ID', text: 'FoundryName' },
                floatLabelType: 'Never',
                placeholder: 'Select a Foundry',
                value: this.state.selectedFoundryId
            });
            this.foundryObj.appendTo(this.foundryElem);
        }
    }

    static foundryElem: HTMLElement;
    static foundryObj: DropDownList;

    fileUploadTemp = {
        //defining the cell edit template for the image column 
        create: () => {
            this.fileUploadElem = document.createElement('input');
            return this.fileUploadElem;
        },
        read: () => {
            return this.fileUploadObj.filesData.length > 0 ? this.fileUploadObj.filesData[0].name : "";
        },
        destroy: () => {
            this.fileUploadObj.destroy();
        },
        write: () => {
            this.fileUploadObj = new Uploader({
                id: "postedFiles",
                name: "postedFiles",
                autoUpload: false,
                asyncSettings: {
                    saveUrl: 'Company/SubmitLogo',
                    removeUrl: 'Company/DeleteLogo'
                },
                success: (args) => {
                    if (args.operation === 'upload') {
                        let result = JSON.parse(args.e.target.response);

                        if (result.isSuccess) {
                            toast.success(result.message);
                            this.savedLogoId = result.logoId;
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
                },
                failure: () => {
                    toast.error('File failed to upload');
                },
                removing: (args) => {
                    args.filesData[0].name = this.state.selectedLogoID;
                }
            });
            this.fileUploadObj.appendTo(this.fileUploadElem);
        }
    }

    static fileUploadElem: HTMLElement;
    static fileUploadObj: Uploader;

    componentDidMount() {
        this.getAllFoundries();
        this.getAllCustomers();
    }

    async actionBegin(args) {
        let result = false;

        if (args.requestType === 'beginEdit') {
            this.setState({ selectedFoundryId: args.rowData.FoundryID, selectedLogoID: args.rowData.LogoID });
        } else if (args.requestType === 'delete') {
            result = await this.deleteCustomer(args.data[0].ID)
        } else if (args.action === 'add') {
            args.data.FoundryID = this.foundryObj.value;
            args.data.LogoID = this.savedLogoId;
            result = await this.addCustomer(args.data);
        } else if (args.action === 'edit') {
            args.data.FoundryID = this.foundryObj.value;
            args.data.LogoID = this.savedLogoId;
            result = await this.updateCustomer(args.data);
        }

        if (result.isSuccess)
            toast.success(result.message);
        else
            toast.error(result.message);
    }

    render() {
        this.actionBegin = this.actionBegin.bind(this);
        if (!this.state.isLoaded) {
            return <div>Loading...</div>;
        } else {
            return (
                <div>
                    <CCard>
                        <CCardHeader>
                            Customers
                        </CCardHeader>
                        <CCardBody>
                            <div className="p-3 preview" >
                                <CRow className="mb-3">
                                    <GridComponent dataSource={this.state.customers} allowPaging={true} pageSettings={Customers.pageSettings}
                                        filterSettings={Customers.filterSettings}
                                        allowSorting={true} sortSettings={Customers.sortSettings} allowFiltering={true}
                                        actionBegin={this.actionBegin} editSettings={Customers.editOptions} toolbar={Customers.toolbarOptions}>
                                        <ColumnsDirective>
                                            <ColumnDirective field='ID' headerText='ID' width='100' textAlign="Right" isPrimaryKey={true} visible={false} />
                                            <ColumnDirective field='CustomerName' validationRules={this.validationRules} headerText='Name' width='100' textAlign="Left" />
                                            <ColumnDirective field='ShortName' validationRules={this.validationRules} headerText='Short Name' width='100' textAlign="Left" />
                                            <ColumnDirective field='Address' validationRules={this.validationRules} headerText='Address' width='100' textAlign="Left" />
                                            <ColumnDirective field='Email' validationRules={this.customerEmailValidationRule} headerText='Email' width='100' textAlign="Left" />
                                            <ColumnDirective field='WebSite' validationRules={this.validationRules} headerText='WebSite' width='100' textAlign="Left" />
                                            <ColumnDirective field='PhoneNo' validationRules={this.validationRules} headerText='Phone' width='100' textAlign="Left" />
                                            <ColumnDirective field='FoundryName' editType='dropdownedit' validationRules={this.validationRules}
                                                edit={this.foundryParams} headerText='Foundry' width='100' textAlign="Left" />
                                            <ColumnDirective field='FoundryID' headerText='Foundry' width='100' textAlign="Left" visible={false} />
                                            <ColumnDirective field='LogoID' headerText='LogoID' width='100' textAlign="Left" visible={false} />
                                            <ColumnDirective field="postedFiles" name='postedFiles' headerText='Logo' width='100' textAlign="Left" edit={this.logoParams} />
                                        </ColumnsDirective>
                                        <Inject services={[Page, Sort, Filter, Group, Toolbar, Edit]} />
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
        const data = await utils.getAPICall('Foundry/GetAllFoundries');
        this.setState({ foundries: DataUtil.parse.parseJson(data.foundries), isLoaded: true });
    }

    async getAllCustomers() {
        const data = await utils.getAPICall('Customer/GetAllCustomers');
        this.setState({ customers: DataUtil.parse.parseJson(data.allCustomers), isLoaded: true });
    }

    async updateCustomer(customerViewModel) {
        return await utils.postAPICall('Customer/UpdateCustomer', customerViewModel);
    }

    async addCustomer(customerViewModel) {
        return await utils.postAPICall('Customer/AddCustomer', customerViewModel);
    }

    async deleteCustomer(customerId) {
        return await utils.deleteAPICall('Customer/DeleteCustomer?customerId=' + customerId);
    }
}

export default Customers;