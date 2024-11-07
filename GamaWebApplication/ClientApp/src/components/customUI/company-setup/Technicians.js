import React, { Component } from 'react';
import { ColumnDirective, ColumnsDirective, Filter, GridComponent, Group, Inject, Toolbar } from '@syncfusion/ej2-react-grids';
import { Page, Sort, Edit } from '@syncfusion/ej2-react-grids';
import {
    CRow,
    CCard,
    CCardHeader,
    CCardBody,
} from '@coreui/react';
import { DataUtil } from '@syncfusion/ej2-data';
import { ToastContainer, toast } from 'react-toastify';
import utils from '../../../utils';

class Technicians extends Component {
    constructor(props) {
        super(props);
        this.state = { isLoaded: false, technicians: [] };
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

    componentDidMount() {
        this.getAllTechnicans();
    }

    async actionBegin(args) {
        let result = false;

        if (args.requestType === 'delete') {
            result = await this.deleteTechnician(args.data[0].ID)
        } else if (args.action === 'add') {
            result = await this.addTechnician(args.data);
        } else if (args.action === 'edit') {
            result = await this.updateTechnician(args.data);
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
                            Technicians
                        </CCardHeader>
                        <CCardBody>
                            <div className="p-3 preview" >
                                <CRow className="mb-3">
                                    <GridComponent dataSource={this.state.technicians} allowPaging={true} pageSettings={Technicians.pageSettings}
                                        filterSettings={Technicians.filterSettings}
                                        allowSorting={true} sortSettings={Technicians.sortSettings} allowFiltering={true}
                                        actionBegin={this.actionBegin} editSettings={Technicians.editOptions} toolbar={Technicians.toolbarOptions}>
                                        <ColumnsDirective>
                                            <ColumnDirective field='ID' headerText='ID' width='100' textAlign="Right" isPrimaryKey={true} visible={false} />
                                            <ColumnDirective field='Name' validationRules={this.validationRules} headerText='Name' width='100' textAlign="Left" />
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

    async getAllTechnicans() {
        const data = await utils.getAPICall('Technician/GetAllTechnicians');
        this.setState({ technicians: DataUtil.parse.parseJson(data.allTechnicians), isLoaded: true });
    }

    async updateTechnician(technicainViewModel) {
        return await utils.postAPICall('Technician/UpdateTechnician', technicainViewModel);
    }

    async addTechnician(technicainViewModel) {
        return await utils.postAPICall('Technician/AddTechnician', technicainViewModel);
    }

    async deleteTechnician(technicianId) {
        return await utils.deleteAPICall('Technician/DeleteTechnician?technicianId=' + technicianId);
    }
}

export default Technicians;