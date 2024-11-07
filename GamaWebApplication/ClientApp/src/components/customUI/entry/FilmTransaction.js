import React, { Component } from 'react';
import { ColumnDirective, ColumnsDirective, Filter, GridComponent, Group, Inject, Toolbar } from '@syncfusion/ej2-react-grids';
import { Page, Sort, Edit } from '@syncfusion/ej2-react-grids';
import {
    CRow,
    CCard,
    CCardHeader,
    CCardBody,
    CCol,
    CFormLabel

} from '@coreui/react';
import { DatePickerComponent } from '@syncfusion/ej2-react-calendars';
import { DataUtil, DataManager } from '@syncfusion/ej2-data';
import { DropDownList } from '@syncfusion/ej2-dropdowns';
import { DatePicker } from '@syncfusion/ej2-calendars';
import utils from '../../../utils';
import { toast } from 'react-toastify';

class FilmTransaction extends Component {
    constructor(props) {
        super(props);
        this.state = {
            isLoaded: false, filmTransactions: [], foundries: [], selectedFoundryId: 0, directions: [], selectedDirectionId: 0,
            selectedFromDate: utils.getOldDate(), selectedToDate: utils.getCurrentDate()
        };
        this.validationRules = { required: true };

        this.foundryParams = this.foundryDropdown;
        this.directionParams = this.directionDropdown;

        this.onChangeFromDate = this.onChangeFromDate.bind(this);
        this.onChangeToDate = this.onChangeToDate.bind(this);
    }

    static pageSettings = { pageSize: 10, pageSizes: true };
    static sortSettings = {
        columns: [
            { field: 'FPNo', direction: 'Descending' }
        ]
    };
    static toolbarOptions = ['Add', 'Edit', 'Delete', 'Update', 'Cancel'];
    static editOptions = {
        allowEditing: true, allowAdding: true, allowDeleting: true, mode: 'Dialog', showDeleteConfirmDialog: true
    };

    static formatOption = { type: 'date', format: 'dd-MM-yyyy' };

    foundryDropdown = {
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

    directionDropdown = {
        create: () => {
            this.directionElem = document.createElement('input');
            return this.directionElem;
        },
        destroy: () => {
            this.directionObj.destroy();
        },
        read: () => {
            return this.directionObj.text;
        },
        write: () => {
            this.directionObj = new DropDownList({
                dataSource: new DataManager(this.state.directions),
                fields: { value: 'ID', text: 'Value' },
                floatLabelType: 'Never',
                placeholder: 'Select a Direction',
                value: this.state.selectedDirectionId
            });
            this.directionObj.appendTo(this.directionElem);
        }
    }

    static directionElem: HTMLElement;
    static directionObj: DropDownList;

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
        this.getAllDirections();

        const oldDate = new Date();
        oldDate.setDate(oldDate.getDate() - 15);

        this.getAllFilmTransactions(oldDate.toLocaleDateString(), new Date().toLocaleDateString());
    }

    actionBegin = async args => {
        let result = false;

        if (args.requestType === 'beginEdit') {
            this.setState({ selectedFoundryId: args.rowData.FoundryID, selectedDirectionId: args.rowData.DirectionID });
        }
        else if (args.requestType === 'delete') {
            result = await this.deleteFilmTransaction(args.data[0].ID)
        } else if (args.action === 'add') {
            args.data.FoundryID = this.foundryObj.value;
            args.data.DirectionID = this.directionObj.value;
            result = await this.addFilmTransaction(args.data);
        } else if (args.action === 'edit') {
            args.data.FoundryID = this.foundryObj.value;
            args.data.DirectionID = this.directionObj.value;
            result = await this.updateFilmTransaction(args.data);
        }

        if (result.isSuccess)
            toast.success(result.message);
        else
            toast.error(result.message);
    }

    onChangeFromDate = (evt) => {
        if (typeof evt.target.value !== 'undefined' && evt.target.value !== null) {
            this.setState({ selectedFromDate: utils.getFormattedDate(evt.target.value) });
            this.getAllFilmTransactions(this.state.selectedFromDate, this.state.selectedToDate);
        }
    }

    onChangeToDate = (evt) => {
        if (typeof evt.target.value !== 'undefined' && evt.target.value !== null) {
            this.setState({ selectedToDate: utils.getFormattedDate(evt.target.value) });
            this.getAllFilmTransactions(this.state.selectedFromDate, this.state.selectedToDate);
        }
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
                            Film Transactions
                        </CCardHeader>
                        <CCardBody>
                            <div className="p-3 preview" >
                                <CRow className="mb-3">
                                    <CCol xs="auto">
                                        <CFormLabel htmlFor="fromDate" className="col-form-label">From : </CFormLabel>
                                    </CCol>
                                    <CCol xs="auto">
                                        <DatePickerComponent id="fromDate" placeholder="Select From Date" allowEdit={false} value={this.state.selectedFromDate} format='dd-MM-yyyy' onChange={this.onChangeFromDate} ></DatePickerComponent>
                                    </CCol>
                                    <CCol xs="auto">
                                        <CFormLabel htmlFor="ToDate" className="col-form-label">To : </CFormLabel>
                                    </CCol>
                                    <CCol xs="auto">
                                        <DatePickerComponent id="toDate" placeholder="Select To Date" allowEdit={false} format='dd-MM-yyyy' value={this.state.selectedToDate} onChange={this.onChangeToDate}></DatePickerComponent>
                                    </CCol>
                                </CRow>
                                <CRow className="mb-3">
                                    <GridComponent ref={g => this.grid = g} dataSource={this.state.filmTransactions} allowPaging={true} pageSettings={FilmTransaction.pageSettings}
                                        filterSettings={FilmTransaction.filterSettings}
                                        allowSorting={true} sortSettings={FilmTransaction.sortSettings} allowFiltering={true}
                                        actionBegin={this.actionBegin} editSettings={FilmTransaction.editOptions} toolbar={FilmTransaction.toolbarOptions}>
                                        <ColumnsDirective>
                                            <ColumnDirective field='ID' headerText='ID' width='100' textAlign="Right" isPrimaryKey={true} visible={false} />
                                            <ColumnDirective field='Date' validationRules={this.validationRules} headerText='Date' width='100' textAlign="Left" format={FilmTransaction.formatOption} edit={FilmTransaction.datepickerTemp} />
                                            <ColumnDirective field='ChallanNo' validationRules={this.validationRules} headerText='Challan No' width='100' textAlign="Left" />
                                            <ColumnDirective field='DirectionName' editType='dropdownedit' validationRules={this.validationRules}
                                                edit={this.directionParams} headerText='Direction' width='100' textAlign="Left" />
                                            <ColumnDirective field='DirectionID' headerText='Direction' width='100' textAlign="Left" visible={false} />
                                            <ColumnDirective field='Area' validationRules={this.validationRules} headerText='Area' width='100' textAlign="Left" />
                                            <ColumnDirective field='FoundryName' editType='dropdownedit' validationRules={this.validationRules}
                                                edit={this.foundryParams} headerText='Foundry' width='100' textAlign="Left" />
                                            <ColumnDirective field='FoundryID' headerText='Foundry' width='100' textAlign="Left" visible={false} />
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

    async getAllFilmTransactions(fromDate, toDate) {
        const data = await utils.getAPICall('FilmTransaction/GetAllFilmTransactionsByDate?fromDate=' + utils.getAPIFormattedDate(fromDate) + '&toDate=' + utils.getAPIFormattedDate(toDate));
        this.setState({ filmTransactions: DataUtil.parse.parseJson(data.filmTransactions), isLoaded: true });
    }

    async getAllFoundries() {
        const data = await utils.getAPICall('Foundry/GetAllFoundries');
        this.setState({ foundries: DataUtil.parse.parseJson(data.foundries), isLoaded: true });
    }

    async getAllDirections() {
        const data = await utils.getAPICall('FilmTransaction/GetAllDirections');
        this.setState({ directions: DataUtil.parse.parseJson(data.directions), isLoaded: true });
    }

    async updateFilmTransaction(filmTransactionViewModel) {
        return await utils.postAPICall('FilmTransaction/UpdateFilmTransaction', filmTransactionViewModel);
    }

    async addFilmTransaction(filmTransactionViewModel) {
        return await utils.postAPICall('FilmTransaction/AddFilmTransaction', filmTransactionViewModel);
    }

    async deleteFilmTransaction(filmTransactionId) {
        return await utils.deleteAPICall('FilmTransaction/DeleteFilmTransaction?filmTransactionId=' + filmTransactionId);
    }
}


export default FilmTransaction;