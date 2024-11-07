import React, { Component } from 'react';
import { ColumnDirective, ColumnsDirective, Filter, GridComponent, Group, Inject, Toolbar } from '@syncfusion/ej2-react-grids';
import { Page, Sort, Edit } from '@syncfusion/ej2-react-grids';
import {
    CRow,
    CCard,
    CCardHeader,
    CCardBody,
} from '@coreui/react';
import { DataUtil, DataManager } from '@syncfusion/ej2-data';
import { DropDownList } from '@syncfusion/ej2-dropdowns';
import { toast } from 'react-toastify';
import utils from '../../../utils';

class Users extends Component {
    constructor(props) {
        super(props);
        this.state = { isLoaded: false, customers: [], foundries: [], roles: [], users: [], selectedFoundryId: 0, selectedCustomerId: 0, selectedRoleId: 0 };
        this.validationRules = { required: true };

        this.foundryParams = this.foundryDropdownTemp;
        this.customerParams = this.customerDropdownTemp;
        this.rolesParams = this.rolesDropdownTemp;

        this.foundryValidationRule = { required: [this.foundryRequiredValidationFN.bind(this), "Please select foundry"] };
        this.customerValidationRule = { required: [this.customerRequiredValidationFN.bind(this), "Please select customer"] };
        this.confirmPasswordValidationRules = { required: [this.confirmPasswordRequiredValidationFN.bind(this), "Please enter Confirm Password"], range: [this.confirmPasswordMatchingValidationFN.bind(this), "Password and confirm password do not match"] };

        this.passwordParams = { params: { type: 'password' } };
    }

    static pageSettings = { pageSize: 10, pageSizes: true };
    static sortSettings = {
        columns: [
            { field: 'UserName', direction: 'Descending' }
        ]
    };
    static toolbarOptions = ['Add', 'Edit', 'Delete', 'Update', 'Cancel'];
    static editOptions = {
        allowEditing: true, allowAdding: true, allowDeleting: true, mode: 'Dialog', showDeleteConfirmDialog: true
    };

    foundryDropdownTemp = {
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
                change: () => {
                    this.getAllCustomersByFoundry(this.foundryObj.value);
                },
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

    customerDropdownTemp = {
        create: () => {
            this.customerElem = document.createElement('input');
            return this.customerElem;
        },
        destroy: () => {
            this.customerObj.destroy();
        },
        read: () => {
            return this.customerObj.text;
        },
        write: () => {
            this.customerObj = new DropDownList({
                dataSource: new DataManager(this.state.customers),
                fields: { value: 'ID', text: 'CustomerName' },
                floatLabelType: 'Never',
                placeholder: 'Select a Customer',
                value: this.state.selectedCustomerId
            });
            this.customerObj.appendTo(this.customerElem);
        }
    }

    static customerElem: HTMLElement;
    static customerObj: DropDownList;

    rolesDropdownTemp = {
        create: () => {
            this.rolesElem = document.createElement('input');
            return this.rolesElem;
        },
        destroy: () => {
            this.rolesObj.destroy();
        },
        read: () => {
            return this.rolesObj.text;
        },
        write: () => {
            this.rolesObj = new DropDownList({
                dataSource: new DataManager(this.state.roles),
                fields: { value: 'RoleId', text: 'RoleName' },
                floatLabelType: 'Never',
                placeholder: 'Select a Role',
                value: this.state.selectedRoleId
            });
            this.rolesObj.appendTo(this.rolesElem);
        }
    }

    static rolesElem: HTMLElement;
    static rolesObj: DropDownList;

    foundryRequiredValidationFN(args) {
        switch (args.element.name) {
            case "FoundryName":
                if (this.rolesObj.text !== 'Admin' && this.rolesObj.text !== 'Managing Director') {
                    if (args.value === "" || args.value === undefined || args.value === "0") {
                        return false;
                    } else {
                        return true;
                    }
                } else {
                    return true;
                }
                break;
        }
    }

    customerRequiredValidationFN(args) {
        switch (args.element.name) {
            case "CustomerName":
                if (this.rolesObj.text === 'Customer') {
                    if (args.value === "" || args.value === undefined || args.value === "0") {
                        return false;
                    } else {
                        return true;
                    }
                } else {
                    return true;
                }
                break;
        }
    }

    confirmPasswordRequiredValidationFN(args) {
        switch (args.element.name) {
            case "ConfirmPassword":
                if ((args.value === "" || args.value === undefined) && this.grid.columns[2].edit.obj.value !== "") {
                    return false
                } else { return true }
                break;
        }
    }

    confirmPasswordMatchingValidationFN(args) {
        switch (args.element.name) {
            case "ConfirmPassword":
                return this.grid.columns[2].edit.obj.value === args.value;
                break;
        }
    }

    componentDidMount() {
        this.getAllFoundries();
        this.getAllCustomers();
        this.getAllUsers();
        this.getAllRoles();
    }

    async actionBegin(args) {
        let result = false;

        if (args.requestType === 'beginEdit' || args.requestType === 'add') {
            this.grid.columns[2].visible = true;
            this.grid.columns[3].visible = true;

            this.setState({ selectedFoundryId: args.rowData.FoundryId, selectedCustomerId: args.rowData.CustomerId, selectedRoleId: args.rowData.UserRoleMappings !== undefined ? args.rowData.UserRoleMappings[0].RoleId : 0 });
        } else if (args.requestType === 'delete') {
            result = await this.deleteUser(args.data[0].UserId)
        } else if (args.action === 'add') {
            args.data.FoundryId = this.foundryObj.value;
            args.data.CustomerId = this.customerObj.value;
            args.data.RoleId = this.rolesObj.value;
            result = await this.addUser(args.data);
        } else if (args.action === 'edit') {
            args.data.FoundryId = this.foundryObj.value;
            args.data.CustomerId = this.customerObj.value;
            args.data.RoleId = this.rolesObj.value;
            result = await this.updateUser(args.data);
        }

        if (result.isSuccess) {
            toast.success(result.message);
            this.getAllUsers();
        }
        else
            toast.error(result.message);
    }

    async actionComplete(args) {
        if (args.requestType === 'beginEdit' || args.requestType === 'add') {
            this.grid.columns[2].visible = false;
            this.grid.columns[3].visible = false;
        }
    }

    render() {
        this.actionBegin = this.actionBegin.bind(this);
        this.actionComplete = this.actionComplete.bind(this);
        if (!this.state.isLoaded) {
            return <div>Loading...</div>;
        } else {
            return (
                <div>
                    <CCard>
                        <CCardHeader>
                            Users
                        </CCardHeader>
                        <CCardBody>
                            <div className="p-3 preview" >
                                <CRow className="mb-3">
                                    <GridComponent ref={g => this.grid = g} dataSource={this.state.users} allowPaging={true} pageSettings={Users.pageSettings}
                                        filterSettings={Users.filterSettings} actionComplete={this.actionComplete}
                                        allowSorting={true} sortSettings={Users.sortSettings} allowFiltering={true}
                                        actionBegin={this.actionBegin} editSettings={Users.editOptions} toolbar={Users.toolbarOptions}>
                                        <ColumnsDirective>
                                            <ColumnDirective field='UserId' headerText='UserId' width='100' textAlign="Right" isPrimaryKey={true} visible={false} />
                                            <ColumnDirective field='UserName' validationRules={this.validationRules} headerText='User Name' width='100' textAlign="Left" />
                                            <ColumnDirective field='Password' headerText='Password' width='100' textAlign="Left" visible={false} edit={this.passwordParams} />
                                            <ColumnDirective field='ConfirmPassword' validationRules={this.confirmPasswordValidationRules} headerText='ConfirmPassword' width='100' textAlign="Left" visible={false} edit={this.passwordParams} />
                                            <ColumnDirective field='FriendlyName' validationRules={this.validationRules} headerText='Friendly Name' width='100' textAlign="Left" />
                                            <ColumnDirective field='RoleName' editType='dropdownedit' validationRules={this.validationRules}
                                                edit={this.rolesParams} headerText='Role' width='100' textAlign="Left" />
                                            <ColumnDirective field='RoleId' headerText='RoleId' width='100' textAlign="Left" visible={false} />
                                            <ColumnDirective field='FoundryName' editType='dropdownedit' validationRules={this.foundryValidationRule}
                                                edit={this.foundryParams} headerText='Foundry' width='100' textAlign="Left" />
                                            <ColumnDirective field='FoundryID' headerText='Foundry' width='100' textAlign="Left" visible={false} />
                                            <ColumnDirective field='CustomerName' editType='dropdownedit' validationRules={this.customerValidationRule}
                                                edit={this.customerParams} headerText='Customer Company' width='100' textAlign="Left" />
                                            <ColumnDirective field='CustomerId' headerText='CustomerId' width='100' textAlign="Left" visible={false} />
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

    async getAllRoles() {
        const data = await utils.getAPICall('UserManager/GetAllRoles');
        this.setState({ roles: DataUtil.parse.parseJson(data.allRoles), isLoaded: true });
    }

    async getAllUsers() {
        const data = await utils.getAPICall('UserManager/GetAllUsers');
        this.setState({ users: DataUtil.parse.parseJson(data.allUsers), isLoaded: true });
    }

    async updateUser(userViewModel) {
        return await utils.postAPICall('UserManager/UpdateUser', userViewModel);
    }

    async addUser(userViewModel) {
        return await utils.postAPICall('UserManager/AddUser', userViewModel);
    }

    async deleteUser(userId) {
        return await utils.deleteAPICall('UserManager/DeleteUser?userId=' + userId);
    }

    async getAllCustomersByFoundry(foundryId) {
        const data = await utils.getAPICall('Customer/GetAllCustomersByFoundry?foundryId=' + foundryId);
        this.setState({ customers: DataUtil.parse.parseJson(data.allCustomers), isLoaded: true });
    }
}

export default Users;