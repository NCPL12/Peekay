import React, { Component } from 'react';
import { ColumnDirective, ColumnsDirective, Filter, GridComponent, Group, Inject, Toolbar } from '@syncfusion/ej2-react-grids';
import { Page, Sort, Edit } from '@syncfusion/ej2-react-grids';
import { CommandModel, CommandClickEventArgs, CommandColumn } from '@syncfusion/ej2-react-grids';
import {
    CRow,
    CButton,
    CCard,
    CCardHeader,
    CCardBody
} from '@coreui/react';
import { DataUtil, DataManager, Query } from '@syncfusion/ej2-data';
import { DropDownList } from '@syncfusion/ej2-dropdowns';
import { toast } from 'react-toastify';
import utils from '../../../utils';

class FixedPattern extends Component {
    constructor(props) {
        super(props);
        this.state = { isLoaded: false, fixedPatterns: [], customers: [], selectedCustomerId: 0, fpNoExists: false };
        this.validationRules = { required: true };

        this.customerParams = this.dropdownTemp;

        this.fpNOValidationRule = {
            required: [this.fpNoRequiredValidationFN.bind(this), "Please enter FP No"], range: [this.fpNoNamingRegexValidationFN.bind(this),
                "FP No can be maximum of ten characters – First two must be alphabet. Remaining can be alphanumeric or special characters."]
        };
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

    dropdownTemp = {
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

    fpNoRequiredValidationFN(args) {
        switch (args.element.name) {
            case "FPNo":
                if (args.value == "" || args.value == undefined) {
                    return false
                } else { return true }
                break;
        }
    }

    fpNoNamingRegexValidationFN(args) {
        switch (args.element.name) {
            case "FPNo":
                if (args.value !== "" && args.value !== undefined) {
                    let pattern = /^[A-Za-z]{2}(?:[A-Za-z0-9_@.,/#&+-]{0,8})?$/;
                    let result = pattern.test(args.value);
                    return result;
                } else
                    return false;
                break;
        }
    }

    async componentDidMount() {
        await this.getAllCustomers();
        await this.getAllFixedPatterns();
    }

    static customerElem: HTMLElement;
    static customerObj: DropDownList;

    actionBegin = async args => {
        let result = false;

        if (args.requestType === 'beginEdit') {
            this.setState({ selectedCustomerId: args.rowData.CustomerID });
        } else if (args.requestType === 'delete') {
            args.cancel = true;
            result = await this.deleteFixedPattern(args.data[0].ID)

            if (result.isSuccess) {
                if (result.deletedFP) {
                    toast.success(result.message, { toastId: "unique-random-text-xAu9C9-" });
                    this.getAllFixedPatterns();
                } else {
                    toast.error('Radiography reports linked to this Fixed pattern exists. Please delete all the reports linked to this Fixed pattern before deleting!', { toastId: "unique-random-text-12s34-" });
                }
            }
            else {
                toast.error(result.message);
            }
        } else if (args.action === 'add' && args.requestType === 'save') {
            args.cancel = true;
            await this.fixedPatternNoExists(0, args.data.FPNo);
            if (!this.state.fpNoExists) {
                args.data.CustomerID = this.customerObj.value;
                result = await this.addFixedPattern(args.data);

                this.grid.closeEdit();

                if (result.isSuccess) {
                    toast.success(result.message);
                }
                else {
                    toast.error(result.message);
                }
            } else {
                toast.error('Another FP with this FP No' + args.data.FPNo + ' Already exists');
            }
        } else if (args.action === 'edit' && args.requestType === 'save') {
            args.cancel = true;
            await this.fixedPatternNoExists(args.data.ID, args.data.FPNo);
            if (!this.state.fpNoExists) {
                args.data.CustomerID = this.customerObj.value;
                result = await this.updateFixedPattern(args.data);

                this.grid.closeEdit();

                if (result.isSuccess)
                    toast.success(result.message);
                else
                    toast.error(result.message);
            } else {
                toast.error('Another FP with this FP No' + args.data.FPNo + ' Already exists');
            }
        } else if ((args.action === 'add' || args.action === 'edit') && args.requestType === 'cancel') {
            this.getAllFixedPatterns();
        }
    }

    commandClick(args: CommandClickEventArgs): void {
        if (this.grid) {
            this.props.history.push({
                pathname: "/foundry-setup/fixed-pattern-template", state: {
                    fixedPatternId: args.rowData.ID, fpNo: args.rowData.FPNo,
                    customerName: args.rowData.CustomerName, customerDescription: args.rowData.Description
                }
            });
        }
    }

    goToTemplatesPopupCommand: CommandModel[] = [
        {
            buttonOption: {
                content: 'Templates', cssClass: 'e-flat', iconCss: 'e-icons e-print'
            }
        }
    ];

    created() {
        this.grid.showSpinner();
    }

    render() {
        this.actionBegin = this.actionBegin.bind(this);
        this.commandClick = this.commandClick.bind(this);
        if (!this.state.isLoaded) {
            return <div>Loading...</div>;
        } else {
            return (
                <div>
                    <CCard>
                        <CCardHeader>
                            Fixed Patterns
                        </CCardHeader>
                        <CCardBody>
                            <div className="p-3 preview" >
                                <CRow className="mb-3">
                                    <GridComponent ref={g => this.grid = g} dataSource={this.state.fixedPatterns} allowPaging={true} pageSettings={FixedPattern.pageSettings}
                                        filterSettings={FixedPattern.filterSettings}
                                        allowSorting={true} sortSettings={FixedPattern.sortSettings} allowFiltering={true}
                                        actionBegin={this.actionBegin} editSettings={FixedPattern.editOptions} toolbar={FixedPattern.toolbarOptions}
                                        commandClick={this.commandClick}>
                                        <ColumnsDirective>
                                            <ColumnDirective field='ID' headerText='ID' width='100' textAlign="Right" IsPrimaryKey={true} visible={false} />
                                            <ColumnDirective field='FPNo' validationRules={this.fpNOValidationRule} headerText='FP No' width='100' textAlign="Left" />
                                            <ColumnDirective field='CustomerName' editType='dropdownedit' validationRules={this.validationRules}
                                                edit={this.customerParams} headerText='Customer' width='100' textAlign="Left" />
                                            <ColumnDirective field='CustomerID' headerText='Customer' width='100' textAlign="Left" visible={false} />
                                            <ColumnDirective field='Description' validationRules={this.validationRules} headerText='Description' width='100' textAlign="Left" />
                                            <ColumnDirective field='ID' width='100' headerText='Templates' textAlign="Left" commands={this.goToTemplatesPopupCommand} />
                                        </ColumnsDirective>
                                        <Inject services={[Page, Sort, Filter, Group, Toolbar, Edit, CommandColumn]} />
                                    </GridComponent>
                                </CRow>
                            </div>
                        </CCardBody>
                    </CCard>
                </div>
            );
        }
    }

    async getAllFixedPatterns() {
        const data = await utils.getAPICall('FixedPattern/GetAllFixedPatterns');
        this.setState({ fixedPatterns: DataUtil.parse.parseJson(data.fixedPatterns), isLoaded: true });
    }

    async getAllCustomers() {
        const data = await utils.getAPICall('Customer/GetAllCustomers');
        this.setState({ customers: DataUtil.parse.parseJson(data.allCustomers), isLoaded: true });
    }

    async updateFixedPattern(fixedPatternViewModel) {
        return await utils.postAPICall('FixedPattern/UpdateFixedPattern', fixedPatternViewModel);
    }

    async addFixedPattern(fixedPatternViewModel) {
        return await utils.postAPICall('FixedPattern/AddFixedPattern', fixedPatternViewModel);
    }

    async deleteFixedPattern(fixedPatternId) {
        return await utils.deleteAPICall('FixedPattern/DeleteFixedPattern?fixedPatternId=' + fixedPatternId);
    }

    async fixedPatternNoExists(fixedPatternId, fpNo) {
        const data = await utils.getAPICall('FixedPattern/FixedPatternExists?fixedPatternId=' + fixedPatternId + '&fpNo=' + fpNo);
        this.setState({ isLoaded: true, fpNoExists: data });
    }
}

export default FixedPattern;