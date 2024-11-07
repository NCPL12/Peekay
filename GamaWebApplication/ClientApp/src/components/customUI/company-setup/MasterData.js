import React, { Component } from 'react';
import { ColumnDirective, ColumnsDirective, Filter, GridComponent, Group, Inject, Toolbar } from '@syncfusion/ej2-react-grids';
import { Page, Sort, Edit } from '@syncfusion/ej2-react-grids';
import {
    CRow,
    CCard,
    CCardHeader,
    CCardBody,
    CNav,
    CNavItem,
    CNavLink,
    CTabContent,
    CTabPane
} from '@coreui/react';
import { DataUtil } from '@syncfusion/ej2-data';
import { toast } from 'react-toastify';
import utils from '../../../utils';

class MasterData extends Component {
    constructor(props) {
        super(props);
        this.state = { isLoaded: false, acceptancesAsPer: [], procedureRefs: [], specifications: [], observations: [], retakeReasons: [], activeKey: 1 };
        this.validationRules = { required: true };
    }

    static pageSettings = { pageSize: 10, pageSizes: true };
    static sortSettings = {
        columns: [
            { field: 'ID', direction: 'ascending' }
        ]
    };
    static toolbarOptions = ['Add', 'Edit', 'Delete', 'Update', 'Cancel'];
    static editOptions = {
        allowEditing: true, allowAdding: true, allowDeleting: true, mode: 'Dialog', showDeleteConfirmDialog: true
    };

    componentDidMount() {
        this.getAllAcceptanceAsPer();
        this.getAllObservations();
        this.getAllProcedureReferences();
        this.getAllSpecifications();
        this.getAllRetakeReasons();
    }

    async actionBegin(args) {
        let result = false;

        if (args.requestType === 'delete') {
            switch (args.tr[0].parentNode.parentNode.id) {
                case "grdAcceptanceAsPer_content_table":
                    result = await this.deleteAcceptanceAsPer(args.data[0].ID);
                    break;
                case "grdProcedureRef_content_table":
                    result = await this.deleteProcedureReference(args.data[0].ID);
                    break;
                case "grdSpecification_content_table":
                    result = await this.deleteSpecification(args.data[0].ID);
                    break;
                case "grdObservation_content_table":
                    result = await this.deleteObservation(args.data[0].ID);
                    break;
                case "grdRetakeReason_content_table":
                    result = await this.deleteRetakeReason(args.data[0].ID);
                    break;
            }

        } else if (args.action === 'add') {
            switch (args.form.id) {
                case "grdAcceptanceAsPerEditForm":
                    result = await this.addAcceptanceAsPer(args.data);
                    break;
                case "grdProcedureRefEditForm":
                    result = await this.addProcedureReference(args.data);
                    break;
                case "grdSpecificationEditForm":
                    result = await this.AddSpecification(args.data);
                    break;
                case "grdObservationEditForm":
                    result = await this.addObservation(args.data);
                    break;
                case "grdRetakeReasonEditForm":
                    result = await this.addRetakeReason(args.data);
                    break;
            }
        } else if (args.action === 'edit') {
            switch (args.form.id) {
                case "grdAcceptanceAsPerEditForm":
                    result = await this.updateAcceptanceAsPer(args.data);
                    break;
                case "grdProcedureRefEditForm":
                    result = await this.updateProcedureReference(args.data);
                    break;
                case "grdSpecificationEditForm":
                    result = await this.updateSpecification(args.data);
                    break;
                case "grdObservationEditForm":
                    result = await this.updateObservation(args.data);
                    break;
                case "grdRetakeReasonEditForm":
                    result = await this.updateRetakeReason(args.data);
                    break;
            }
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
                            Master Data Entry
                        </CCardHeader>
                        <CCardBody>
                            <div className="p-3 preview" >
                                <CNav variant="tabs" role="tablist">
                                    <CNavItem>
                                        <CNavLink href="javascript:void(0);" active={this.state.activeKey === 1} onClick={() => this.setState({ activeKey: 1 })}>
                                            Acceptance as per
                                        </CNavLink>
                                    </CNavItem>
                                    <CNavItem>
                                        <CNavLink href="javascript:void(0);" active={this.state.activeKey === 2} onClick={() => this.setState({ activeKey: 2 })}>
                                            Procedure Ref
                                        </CNavLink>
                                    </CNavItem>
                                    <CNavItem>
                                        <CNavLink href="javascript:void(0);" active={this.state.activeKey === 3} onClick={() => this.setState({ activeKey: 3 })}>
                                            Specification
                                        </CNavLink>
                                    </CNavItem>
                                    <CNavItem>
                                        <CNavLink href="javascript:void(0);" active={this.state.activeKey === 4} onClick={() => this.setState({ activeKey: 4 })}>
                                            Observations
                                        </CNavLink>
                                    </CNavItem>
                                    <CNavItem>
                                        <CNavLink href="javascript:void(0);" active={this.state.activeKey === 5} onClick={() => this.setState({ activeKey: 5 })}>
                                            Retake Reasons
                                        </CNavLink>
                                    </CNavItem>
                                </CNav>
                                <CTabContent>
                                    <CTabPane role="tabpanel" aria-labelledby="acceptanceAsPer-tab" visible={this.state.activeKey === 1}>
                                        <CRow className="mb-3">
                                            <GridComponent id="grdAcceptanceAsPer" name="grdAcceptanceAsPer" dataSource={this.state.acceptancesAsPer} allowPaging={true} pageSettings={MasterData.pageSettings}
                                                filterSettings={MasterData.filterSettings}
                                                allowSorting={true} sortSettings={MasterData.sortSettings} allowFiltering={true}
                                                actionBegin={this.actionBegin} editSettings={MasterData.editOptions} toolbar={MasterData.toolbarOptions}>
                                                <ColumnsDirective>
                                                    <ColumnDirective field='ID' headerText='ID' width='100' textAlign="Right" isPrimaryKey={true} visible={false} />
                                                    <ColumnDirective field='Value' validationRules={this.validationRules} headerText='Name' width='100' textAlign="Left" />
                                                </ColumnsDirective>
                                                <Inject services={[Page, Sort, Filter, Group, Toolbar, Edit]} />
                                            </GridComponent>
                                        </CRow>
                                    </CTabPane>
                                    <CTabPane role="tabpanel" aria-labelledby="procedureRef-tab" visible={this.state.activeKey === 2}>
                                        <CRow className="mb-3">
                                            <GridComponent id="grdProcedureRef" name="grdProcedureRef" dataSource={this.state.procedureRefs} allowPaging={true} pageSettings={MasterData.pageSettings}
                                                filterSettings={MasterData.filterSettings}
                                                allowSorting={true} sortSettings={MasterData.sortSettings} allowFiltering={true}
                                                actionBegin={this.actionBegin} editSettings={MasterData.editOptions} toolbar={MasterData.toolbarOptions}>
                                                <ColumnsDirective>
                                                    <ColumnDirective field='ID' headerText='ID' width='100' textAlign="Right" isPrimaryKey={true} visible={false} />
                                                    <ColumnDirective field='Value' validationRules={this.validationRules} headerText='Name' width='100' textAlign="Left" />
                                                </ColumnsDirective>
                                                <Inject services={[Page, Sort, Filter, Group, Toolbar, Edit]} />
                                            </GridComponent>
                                        </CRow>
                                    </CTabPane>
                                    <CTabPane role="tabpanel" aria-labelledby="specification-tab" visible={this.state.activeKey === 3}>
                                        <CRow className="mb-3">
                                            <GridComponent id="grdSpecification" name="grdSpecification" dataSource={this.state.specifications} allowPaging={true} pageSettings={MasterData.pageSettings}
                                                filterSettings={MasterData.filterSettings}
                                                allowSorting={true} sortSettings={MasterData.sortSettings} allowFiltering={true}
                                                actionBegin={this.actionBegin} editSettings={MasterData.editOptions} toolbar={MasterData.toolbarOptions}>
                                                <ColumnsDirective>
                                                    <ColumnDirective field='ID' headerText='ID' width='100' textAlign="Right" isPrimaryKey={true} visible={false} />
                                                    <ColumnDirective field='Value' validationRules={this.validationRules} headerText='Name' width='100' textAlign="Left" />
                                                </ColumnsDirective>
                                                <Inject services={[Page, Sort, Filter, Group, Toolbar, Edit]} />
                                            </GridComponent>
                                        </CRow>
                                    </CTabPane>
                                    <CTabPane role="tabpanel" aria-labelledby="observation-tab" visible={this.state.activeKey === 4}>
                                        <CRow className="mb-3">
                                            <GridComponent id="grdObservation" name="grdObservation" dataSource={this.state.observations} allowPaging={true} pageSettings={MasterData.pageSettings}
                                                filterSettings={MasterData.filterSettings}
                                                allowSorting={true} sortSettings={MasterData.sortSettings} allowFiltering={true}
                                                actionBegin={this.actionBegin} editSettings={MasterData.editOptions} toolbar={MasterData.toolbarOptions}>
                                                <ColumnsDirective>
                                                    <ColumnDirective field='ID' headerText='ID' width='100' textAlign="Right" isPrimaryKey={true} visible={false} />
                                                    <ColumnDirective field='Value' validationRules={this.validationRules} headerText='Name' width='100' textAlign="Left" />
                                                </ColumnsDirective>
                                                <Inject services={[Page, Sort, Filter, Group, Toolbar, Edit]} />
                                            </GridComponent>
                                        </CRow>
                                    </CTabPane>
                                    <CTabPane role="tabpanel" aria-labelledby="retakeReason-tab" visible={this.state.activeKey === 5}>
                                        <CRow className="mb-3">
                                            <GridComponent id="grdRetakeReason" name="grdRetakeReason" dataSource={this.state.retakeReasons} allowPaging={true} pageSettings={MasterData.pageSettings}
                                                filterSettings={MasterData.filterSettings}
                                                allowSorting={true} sortSettings={MasterData.sortSettings} allowFiltering={true}
                                                actionBegin={this.actionBegin} editSettings={MasterData.editOptions} toolbar={MasterData.toolbarOptions}>
                                                <ColumnsDirective>
                                                    <ColumnDirective field='ID' headerText='ID' width='100' textAlign="Right" isPrimaryKey={true} visible={false} />
                                                    <ColumnDirective field='Value' validationRules={this.validationRules} headerText='Name' width='100' textAlign="Left" />
                                                </ColumnsDirective>
                                                <Inject services={[Page, Sort, Filter, Group, Toolbar, Edit]} />
                                            </GridComponent>
                                        </CRow>
                                    </CTabPane>
                                </CTabContent>
                            </div>
                        </CCardBody>
                    </CCard>
                </div>
            );
        }
    }

    // #region Acceptance As Per
    async getAllAcceptanceAsPer() {
        const data = await utils.getAPICall('MasterData/GetAllAcceptanceAsPer');
        this.setState({ acceptancesAsPer: DataUtil.parse.parseJson(data.allAcceptanceAsPer), isLoaded: true });
    }

    async updateAcceptanceAsPer(acceptanceAsPerViewModel) {
        return await utils.postAPICall('MasterData/UpdateAcceptanceAsPer', acceptanceAsPerViewModel);
    }

    async addAcceptanceAsPer(acceptanceAsPerViewModel) {
        return await utils.postAPICall('MasterData/AddAcceptanceAsPer', acceptanceAsPerViewModel);
    }

    async deleteAcceptanceAsPer(acceptanceAsPerId) {
        return await utils.deleteAPICall('MasterData/DeleteAcceptanceAsPer?acceptanceAsPerId=' + acceptanceAsPerId);
    }
    // #endregion

    // #region Observations
    async getAllObservations() {
        const data = await utils.getAPICall('MasterData/GetAllObservations');
        this.setState({ observations: DataUtil.parse.parseJson(data.allObservations), isLoaded: true });
    }

    async updateObservation(observationViewModel) {
        return await utils.postAPICall('MasterData/UpdateObservation', observationViewModel);
    }

    async addObservation(observationViewModel) {
        return await utils.postAPICall('MasterData/AddObservation', observationViewModel);
    }

    async deleteObservation(observationId) {
        return await utils.deleteAPICall('MasterData/DeleteObservation?observationId=' + observationId);
    }
    // #endregion

    // #region Procedure Reference
    async getAllProcedureReferences() {
        const data = await utils.getAPICall('MasterData/GetAllProcedureReferences');
        this.setState({ procedureRefs: DataUtil.parse.parseJson(data.allProcedureReferences), isLoaded: true });
    }

    async updateProcedureReference(procedureReferenceViewModel) {
        return await utils.postAPICall('MasterData/UpdateProcedureReference', procedureReferenceViewModel);
    }

    async addProcedureReference(procedureReferenceViewModel) {
        return await utils.postAPICall('MasterData/AddProcedureReference', procedureReferenceViewModel);
    }

    async deleteProcedureReference(procedureReferenceId) {
        return await utils.deleteAPICall('MasterData/DeleteProcedureReference?procedureReferenceId=' + procedureReferenceId);
    }
    // #endregion

    // #region Specifications
    async getAllSpecifications() {
        const data = await utils.getAPICall('MasterData/GetAllSpecifications');
        this.setState({ specifications: DataUtil.parse.parseJson(data.allSpecifications), isLoaded: true });
    }

    async updateSpecification(specificationViewModel) {
        return await utils.postAPICall('MasterData/UpdateSpecification', specificationViewModel);
    }

    async AddSpecification(specificationViewModel) {
        return await utils.postAPICall('MasterData/AddSpecification', specificationViewModel);
    }

    async deleteSpecification(specificationId) {
        return await utils.deleteAPICall('MasterData/DeleteSpecification?specificationId=' + specificationId);
    }
    // #endregion

    // #region Retake Reason
    async getAllRetakeReasons() {
        const data = await utils.getAPICall('MasterData/GetAllRetakeReasons');
        this.setState({ retakeReasons: DataUtil.parse.parseJson(data.allRetakeReasons), isLoaded: true });
    }

    async updateRetakeReason(retakeReasonViewModel) {
        return await utils.postAPICall('MasterData/UpdateRetakeReason', retakeReasonViewModel);
    }

    async addRetakeReason(retakeReasonViewModel) {
        return await utils.postAPICall('MasterData/AddRetakeReason', retakeReasonViewModel);
    }

    async deleteRetakeReason(retakeReasonId) {
        return await utils.deleteAPICall('MasterData/DeleteRetakeReason?retakeReasonId=' + retakeReasonId);
    }
    // #endregion
}
export default MasterData;