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
import { NumericTextBox } from '@syncfusion/ej2-inputs';
import { toast } from 'react-toastify';
import utils from '../../../utils';

class FilmSizes extends Component {
    constructor(props) {
        super(props);
        this.state = { isLoaded: false, filmSizes: [] };
        this.validationRules = { required: true };

        this.widthParams = this.widthTemp;
        this.lengthParams = this.lengthTemp;
        this.widthInCmsParams = this.widthInCmsTemp;
        this.lengthInCmsParams = this.lengthInCmsTemp;
    }

    static pageSettings = { pageSize: 10, pageSizes: true };
    static sortSettings = {
        columns: [
            { field: 'ID', direction: 'Descending' }
        ]
    };
    static toolbarOptions = ['Add', 'Edit', 'Delete', 'Update', 'Cancel'];
    static editOptions = {
        allowEditing: true, allowAdding: true, allowDeleting: true, mode: 'Normal', showDeleteConfirmDialog: true
    };

    componentDidMount() {
        this.getAllFilmSizes();
    }

    widthTemp: IEditCell = {
        create: () => {
            this.widthElem = document.createElement('input');
            return this.widthElem;
        },
        read: () => {
            return this.widthObj.value;
        },
        destroy: () => {
            this.widthObj.destroy();
        },
        write: args => {
            this.widthObj = new NumericTextBox({
                value: args.rowData[args.column.field],
                change: function (args) {
                    var formEle = this.gridInstance.element.querySelector('form').ej2_instances[0];
                    var totalAreaFieldEle = formEle.getInputElement('Area');
                    totalAreaFieldEle.value = this.widthObj.value * this.lengthObj.value;
                }.bind(this),
                showSpinButton: false
            });
            this.widthObj.appendTo(this.widthElem);
        }
    };

    lengthTemp: object = {
        create: () => {
            this.lengthElem = document.createElement('input');
            return this.lengthElem;
        },
        read: () => {
            return this.lengthObj.value;
        },
        destroy: () => {
            this.lengthObj.destroy();
        },
        write: args => {
            this.lengthObj = new NumericTextBox({
                value: args.rowData[args.column.field],
                change: function (args) {
                    var formEle = this.gridInstance.element.querySelector('form').ej2_instances[0];
                    var totalAreaFieldEle = formEle.getInputElement('Area');
                    totalAreaFieldEle.value = this.lengthObj.value * this.widthObj.value;
                }.bind(this),
                showSpinButton: false
            });
            this.lengthObj.appendTo(this.lengthElem);
        }
    };

    widthInCmsTemp: IEditCell = {
        create: () => {
            this.widthInCmsElem = document.createElement('input');
            return this.widthInCmsElem;
        },
        read: () => {
            return this.widthInCmsObj.value;
        },
        destroy: () => {
            this.widthInCmsObj.destroy();
        },
        write: args => {
            this.widthInCmsObj = new NumericTextBox({
                value: args.rowData[args.column.field],
                change: function (args) {
                    var formEle = this.gridInstance.element.querySelector('form').ej2_instances[0];
                    var totalAreaFieldEle = formEle.getInputElement('AreaInCms');
                    totalAreaFieldEle.value = this.widthInCmsObj.value * this.lengthObj.value;
                }.bind(this),
                showSpinButton: false
            });
            this.widthInCmsObj.appendTo(this.widthInCmsElem);
        }
    };

    lengthInCmsTemp: object = {
        create: () => {
            this.lengthInCmsElem = document.createElement('input');
            return this.lengthInCmsElem;
        },
        read: () => {
            return this.lengthInCmsObj.value;
        },
        destroy: () => {
            this.lengthInCmsObj.destroy();
        },
        write: args => {
            this.lengthInCmsObj = new NumericTextBox({
                value: args.rowData[args.column.field],
                change: function (args) {
                    var formEle = this.gridInstance.element.querySelector('form').ej2_instances[0];
                    var totalAreaFieldEle = formEle.getInputElement('AreaInCms');
                    totalAreaFieldEle.value = this.lengthInCmsObj.value * this.widthInCmsObj.value;
                }.bind(this),
                showSpinButton: false
            });
            this.lengthInCmsObj.appendTo(this.lengthInCmsElem);
        }
    };

    async actionBegin(args) {
        let result = false;

        if (args.requestType === 'delete') {
            result = await this.deleteFilmSize(args.data[0].ID)
        } else if (args.action === 'add') {
            result = await this.addFilmSize(args.data);
        } else if (args.action === 'edit') {
            result = await this.updateFilmSize(args.data);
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
                            Film Sizes
                        </CCardHeader>
                        <CCardBody>
                            <div className="p-3 preview" >
                                <CRow className="mb-3">
                                    <GridComponent dataSource={this.state.filmSizes} allowPaging={true} pageSettings={FilmSizes.pageSettings}
                                        filterSettings={FilmSizes.filterSettings} ref={g => this.gridInstance = g}
                                        allowSorting={true} sortSettings={FilmSizes.sortSettings} allowFiltering={true}
                                        actionBegin={this.actionBegin} editSettings={FilmSizes.editOptions} toolbar={FilmSizes.toolbarOptions}>
                                        <ColumnsDirective>
                                            <ColumnDirective field='ID' headerText='ID' width='100' textAlign="Right" isPrimaryKey={true} visible={false} />
                                            <ColumnDirective field='Width' validationRules={this.validationRules} editType='numericedit' edit={this.widthParams} format="N2"
                                                headerText='Width' width='100' textAlign="Right" />
                                            <ColumnDirective field='Length' validationRules={this.validationRules} editType='numericedit' edit={this.lengthParams} format="N2"
                                                headerText='Length' width='100' textAlign="Right" />
                                            <ColumnDirective field='Area' headerText='Area' width='100' textAlign="Right" allowEditing={false} format="N2" textAlign="Right" />
                                            <ColumnDirective field='WidthInCms' validationRules={this.validationRules} editType='numericedit' edit={this.widthInCmsParams} format="N2"
                                                headerText='Width In Cms' width='100' textAlign="Right" />
                                            <ColumnDirective field='LengthInCms' validationRules={this.validationRules} editType='numericedit' edit={this.lengthInCmsParams} format="N2"
                                                headerText='Length In Cms' width='100' textAlign="Right" />
                                            <ColumnDirective field='AreaInCms' headerText='Area In Cms' width='100' textAlign="Right" allowEditing={false} format="N2" textAlign="Right" />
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

    async getAllFilmSizes() {
        const data = await utils.getAPICall('FilmSize/GetAllFilmSizes');
        this.setState({ filmSizes: DataUtil.parse.parseJson(data.allFilmSizes), isLoaded: true });
    }

    async updateFilmSize(filmSizeViewModel) {
        return await utils.postAPICall('FilmSize/UpdateFilmSize', filmSizeViewModel);
    }

    async addFilmSize(filmSizeViewModel) {
        return await utils.postAPICall('FilmSize/AddFilmSize', filmSizeViewModel);
    }

    async deleteFilmSize(filmSizeId) {
        return await utils.deleteAPICall('FilmSize/DeleteFilmSize?filmSizeId=' + filmSizeId);
    }
}

export default FilmSizes;