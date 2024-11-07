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
import { toast } from 'react-toastify';
import utils from '../../../utils';

class Welder extends Component {
    constructor(props) {
        super(props);
        this.state = { isLoaded: false, welders: [] };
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
        this.getAllWelders();
    }

    async actionBegin(args) {
        let result = false;

        if (args.requestType === 'delete') {
            result = await this.deleteWelder(args.data[0].ID)
        } else if (args.action === 'add') {
            result = await this.addWelder(args.data);
        } else if (args.action === 'edit') {
            result = await this.updateWelder(args.data);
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
                            Welders
                        </CCardHeader>
                        <CCardBody>
                            <div className="p-3 preview" >
                                <CRow className="mb-3">
                                    <GridComponent dataSource={this.state.welders} allowPaging={true} pageSettings={Welder.pageSettings}
                                        filterSettings={Welder.filterSettings}
                                        allowSorting={true} sortSettings={Welder.sortSettings} allowFiltering={true}
                                        actionBegin={this.actionBegin} editSettings={Welder.editOptions} toolbar={Welder.toolbarOptions}>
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

    async getAllWelders() {
        const data = await utils.getAPICall('Welder/GetAllWelders');
        this.setState({ welders: DataUtil.parse.parseJson(data.allWelders), isLoaded: true });
    }

    async updateWelder(welderViewModel) {
        return await utils.postAPICall('Welder/UpdateWelder', welderViewModel);
    }

    async addWelder(welderViewModel) {
        return await utils.postAPICall('Welder/AddWelder', welderViewModel);
    }

    async deleteWelder(welderID) {
        return await utils.deleteAPICall('Welder/DeleteWelder?welderId=' + welderID);
    }
}

export default Welder;