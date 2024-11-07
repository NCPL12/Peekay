import React, { Component } from 'react';
import { ColumnDirective, ColumnsDirective, Filter, GridComponent, Group, Inject, Toolbar } from '@syncfusion/ej2-react-grids';
import { Page, Sort, Edit, IEditCell } from '@syncfusion/ej2-react-grids';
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

class ThicknessEnergy extends Component {
    constructor(props) {
        super(props);
        this.state = { isLoaded: false, thicknessRangeToEnergies: [], energies: [], selectedRowEnergyId: 0 };
        this.validationRules = { required: true };

        this.energyParams = this.dropdownTemp;
        this.numericParams = this.numericTemp;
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
            this.energyElem = document.createElement('input');
            return this.energyElem;
        },
        destroy: () => {
            this.energyObj.destroy();
        },
        read: () => {
            return this.energyObj.text;
        },
        write: () => {
            this.energyObj = new DropDownList({
                dataSource: new DataManager(this.state.energies),
                fields: { value: 'ID', text: 'Name' },
                floatLabelType: 'Never',
                placeholder: 'Select a Energy',
                value: this.state.selectedRowEnergyId
            });
            this.energyObj.appendTo(this.energyElem);
        }
    }

    numericTemp: IEditCell = {
        params: {
            decimals: 0,
            format: "N",
            validateDecimalOnType: true,
            showSpinButton: false
        }
    };

    static energyElem: HTMLElement;
    static energyObj: DropDownList;

    componentDidMount() {
        this.getAllEnergies();
        this.getAllThicknessRangeForEnergies();
    }

    async actionBegin(args) {
        let result = false;

        if (args.requestType === 'beginEdit') {
            this.setState({ selectedRowEnergyId: args.rowData.EnergyID });
        }
        else if (args.requestType === 'delete') {
            result = await this.deleteThicknessRangeForEnergy(args.data[0].ID)
        } else if (args.action === 'add') {
            args.data.EnergyID = this.energyObj.value;
            result = await this.addThicknessRangeForEnergy(args.data);
        } else if (args.action === 'edit') {
            args.data.EnergyID = this.energyObj.value;
            result = await this.updateThicknessRangeForEnergy(args.data);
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
                            Map Thickness to Energy Type
                        </CCardHeader>
                        <CCardBody>
                            <div className="p-3 preview" >
                                <CRow className="mb-3">
                                    <GridComponent dataSource={this.state.thicknessRangeToEnergies} allowPaging={true} pageSettings={ThicknessEnergy.pageSettings}
                                        filterSettings={ThicknessEnergy.filterSettings}
                                        allowSorting={true} sortSettings={ThicknessEnergy.sortSettings} allowFiltering={true}
                                        actionBegin={this.actionBegin} editSettings={ThicknessEnergy.editOptions} toolbar={ThicknessEnergy.toolbarOptions}>
                                        <ColumnsDirective>
                                            <ColumnDirective field='ID' headerText='ID' width='100' textAlign="Right" isPrimaryKey={true} visible={false} />
                                            <ColumnDirective field='ThicknessFrom' validationRules={this.validationRules} editType='numericedit'
                                                edit={this.numericParams} headerText='Thickness From' width='100' textAlign="Left" />
                                            <ColumnDirective field='ThicknessTo' validationRules={this.validationRules} editType='numericedit'
                                                edit={this.numericParams} headerText='Thickness To' width='100' textAlign="Left" />
                                            <ColumnDirective field='EnergyName' editType='dropdownedit' validationRules={this.validationRules}
                                                edit={this.energyParams} headerText='Energy' width='100' textAlign="Left" />
                                            <ColumnDirective field='EnergyID' headerText='EnergyID' width='100' textAlign="Right" visible={false} />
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

    async getAllThicknessRangeForEnergies() {
        const data = await utils.getAPICall('ThicknessRangeForEnergy/GetAllThicknessRangeForEnergies');
        this.setState({ thicknessRangeToEnergies: DataUtil.parse.parseJson(data.allThicknessRangeForEnergies), isLoaded: true });
    }

    async updateThicknessRangeForEnergy(thicknessRangeForEnergyViewModel) {
        return await utils.postAPICall('ThicknessRangeForEnergy/UpdateThicknessRangeForEnergy', thicknessRangeForEnergyViewModel);
    }

    async addThicknessRangeForEnergy(thicknessRangeForEnergyViewModel) {
        return await utils.postAPICall('ThicknessRangeForEnergy/AddThicknessRangeForEnergy', thicknessRangeForEnergyViewModel);
    }

    async deleteThicknessRangeForEnergy(thicknessRangeForEnergyId) {
        return await utils.deleteAPICall('ThicknessRangeForEnergy/DeleteThicknessRangeForEnergy?thicknessRangeForEnergyId=' + thicknessRangeForEnergyId);
    }
}

export default ThicknessEnergy;