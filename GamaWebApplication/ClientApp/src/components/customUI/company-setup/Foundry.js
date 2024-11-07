import React, { Component } from 'react';
import { ColumnDirective, ColumnsDirective, Filter, GridComponent, Group, Inject, Toolbar } from '@syncfusion/ej2-react-grids';
import { Page, Sort, Edit } from '@syncfusion/ej2-react-grids';
import {
    CRow,
    CCard,
    CCardHeader,
    CCardBody
} from '@coreui/react';
import { DataUtil } from '@syncfusion/ej2-data';
import { DatePicker } from '@syncfusion/ej2-calendars';
import { toast } from 'react-toastify';
import utils from '../../../utils';

class Foundry extends Component {
    constructor(props) {
        super(props);
        this.state = { isLoaded: false, foundries: [] };
        this.validationRules = { required: true };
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

    static formatOption = { type: 'date', format: 'dd-MM-yyyy' };
    static datePickerObj;
    static datepickerTemp = {
        create: () => {
            this.elem = document.createElement('input');
            return this.elem;
        },
        destroy: () => {
            this.datePickerObj.destroy();
        },
        read: () => {
            return this.datePickerObj.value;
        },
        write: (args: { rowData: object, column: Column }) => {
            this.datePickerObj = new DatePicker({
                floatLabelType: 'Never',
                value: new Date(args.rowData[args.column.field])
            });
            this.datePickerObj.appendTo(this.elem);
        }
    };

    componentDidMount() {
        this.getAllFoundries();
    }

    async actionBegin(args) {
        let result = false;

        if (args.requestType === 'delete') {
            result = await this.deleteFoundry(args.data[0].ID)
        } else if (args.action === 'add') {
            result = await this.addFoundry(args.data);
        } else if (args.action === 'edit') {
            result = await this.updateFoundry(args.data);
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
                            Foundries
                        </CCardHeader>
                        <CCardBody>
                            <div className="p-3 preview" >
                                <CRow className="mb-3">
                                    <GridComponent dataSource={this.state.foundries} allowPaging={true} pageSettings={Foundry.pageSettings}
                                        filterSettings={Foundry.filterSettings}
                                        allowSorting={true} sortSettings={Foundry.sortSettings} allowFiltering={true}
                                        actionBegin={this.actionBegin} editSettings={Foundry.editOptions} toolbar={Foundry.toolbarOptions}>
                                        <ColumnsDirective>
                                            <ColumnDirective field='ID' headerText='ID' width='100' textAlign="Right" isPrimaryKey={true} visible={false} />
                                            <ColumnDirective field='FoundryName' validationRules={this.validationRules} headerText='Name' width='100' textAlign="Left" />
                                            <ColumnDirective field='Address' validationRules={this.validationRules} headerText='Address' width='100' textAlign="Left" />
                                            <ColumnDirective field='ReportNumberPrefix' validationRules={this.validationRules} width='100' headerText='Report No. Prefix' textAlign="Left" />
                                            <ColumnDirective field='ReportTemplate' validationRules={this.validationRules} width='100' headerText='Report Template' textAlign="Left" />
                                            <ColumnDirective field='NextResetDate' validationRules={this.validationRules} width='100' headerText='Next Reset Date' textAlign="Left" type='date' edit={Foundry.datepickerTemp} format={Foundry.formatOption} />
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

    async updateFoundry(foundryViewModel) {
        return await utils.postAPICall('Foundry/UpdateFoundry', foundryViewModel);
    }

    async addFoundry(foundryViewModel) {
        return await utils.postAPICall('Foundry/AddFoundry', foundryViewModel);
    }

    async deleteFoundry(foundryID) {
        return await utils.deleteAPICall('Foundry/DeleteFoundry?foundryId=' + foundryID);
    }
}


export default Foundry;