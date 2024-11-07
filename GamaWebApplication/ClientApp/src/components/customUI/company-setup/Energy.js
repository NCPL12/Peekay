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
import { toast } from 'react-toastify';
import utils from '../../../utils';

class Energy extends Component {
    constructor(props) {
        super(props);
        this.state = { isLoaded: false, energies: [] };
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
        this.getAllEnergies();
    }

    async actionBegin(args) {
        let result = false;

        if (args.requestType === 'delete') {
            result = await this.deleteEnergy(args.data[0].ID)
        } else if (args.action === 'add') {
            result = await this.addEnergy(args.data);
        } else if (args.action === 'edit') {
            result = await this.updateEnergy(args.data);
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
                            Energy Types
                        </CCardHeader>
                        <CCardBody>
                            <div className="p-3 preview" >
                                <CRow className="mb-3">
                                    <GridComponent dataSource={this.state.energies} allowPaging={true} pageSettings={Energy.pageSettings}
                                        filterSettings={Energy.filterSettings}
                                        allowSorting={true} sortSettings={Energy.sortSettings} allowFiltering={true}
                                        actionBegin={this.actionBegin} editSettings={Energy.editOptions} toolbar={Energy.toolbarOptions}>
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

    async getAllEnergies() {
        const data = await utils.getAPICall('Energy/GetAllEnergies');
        this.setState({ energies: DataUtil.parse.parseJson(data.energies), isLoaded: true });
    }

    async updateEnergy(energyViewModel) {
        return await utils.postAPICall('Energy/UpdateEnergy', energyViewModel);
    }

    async addEnergy(energyViewModel) {
        return await utils.postAPICall('Energy/AddEnergy', energyViewModel);
    }

    async deleteEnergy(energyID) {
        return await utils.deleteAPICall('Energy/DeleteEnergy?energyId=' + energyID);
    }
}

export default Energy;