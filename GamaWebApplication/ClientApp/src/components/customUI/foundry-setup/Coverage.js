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

class Coverage extends Component {
    constructor(props) {
        super(props);
        this.state = { isLoaded: false, coverages: [] };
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
        this.getAllCoverages();
    }

    async actionBegin(args) {
        let result = false;

        if (args.requestType === 'delete') {
            result = await this.deleteCoverage(args.data[0].ID)
        } else if (args.action === 'add') {
            result = await this.addCoverage(args.data);
        } else if (args.action === 'edit') {
            result = await this.updateCoverage(args.data);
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
                            Coverages
                        </CCardHeader>
                        <CCardBody>
                            <div className="p-3 preview" >
                                <CRow className="mb-3">
                                    <GridComponent dataSource={this.state.coverages} allowPaging={true} pageSettings={Coverage.pageSettings}
                                        filterSettings={Coverage.filterSettings}
                                        allowSorting={true} sortSettings={Coverage.sortSettings} allowFiltering={true}
                                        actionBegin={this.actionBegin} editSettings={Coverage.editOptions} toolbar={Coverage.toolbarOptions}>
                                        <ColumnsDirective>
                                            <ColumnDirective field='ID' headerText='ID' width='100' textAlign="Right" isPrimaryKey={true} visible={false} />
                                            <ColumnDirective field='CoverageName' validationRules={this.validationRules} headerText='Name' width='100' textAlign="Left" />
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

    async getAllCoverages() {
        const data = await utils.getAPICall('Coverage/GetAllCoverages');
        this.setState({ coverages: DataUtil.parse.parseJson(data.coverages), isLoaded: true });
    }

    async updateCoverage(coverageViewModel) {
        return await utils.postAPICall('Coverage/UpdateCoverage', coverageViewModel);
    }

    async addCoverage(coverageViewModel) {
        return await utils.postAPICall('Coverage/AddCoverage', coverageViewModel);
    }

    async deleteCoverage(coverageID) {
        return await utils.deleteAPICall('Coverage/DeleteCoverage?coverageId=' + coverageID);
    }
}
export default Coverage;