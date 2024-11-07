import React, { Component } from 'react';
import { ColumnDirective, ColumnsDirective, Filter, GridComponent, Group, Inject, Toolbar, ForeignKey } from '@syncfusion/ej2-react-grids';
import { Sort, Edit, parentsUntil } from '@syncfusion/ej2-react-grids';
import {
    CRow,
    CCard,
    CCardHeader,
    CCardBody,
    CCol,
    CFormLabel,
    CFormInput,
    CTable,
    CTableRow,
    CTableDataCell,
    CTableBody
} from '@coreui/react';
import { DataUtil, DataManager } from '@syncfusion/ej2-data';
import { DropDownList } from '@syncfusion/ej2-dropdowns';
import { ComboBoxComponent } from '@syncfusion/ej2-react-dropdowns';
import { toast } from 'react-toastify';
import utils from '../../../utils';

class FixedPatternTempalte extends Component {
    constructor(props) {
        super();
        if (props.location.state == undefined) {
            props.history.push({
                pathname: "/foundry-setup/fixed-patterns"
            });
            window.location.reload(false);
        }

        this.state = {
            isLoaded: false, fixedPatternTemplates: [], filmSizes: [], selectedFilmSizeId: -1, fpTemplateRows: [], energyWiseAreas: [], selectedFixedPatternTemplateId: -1,
            coverages: [], selectedCoverageId: -1, selectedFPNo: props.location.state.fpNo, selectedCustomer: props.location.state.customerName,
            selectedCustomerDescription: props.location.state.customerDescription,
            selectedFixedPatternId: props.location.state.fixedPatternId, totalArea: "", selectedRowData: "", selectedRowIndex: 0
        };

        this.filmSizeParams = this.filmSizeDropdown;

        this.numericParams = {
            params: {
                decimals: 0,
                format: "N",
                validateDecimalOnType: true,
                showSpinButton: false
            }
        };

        //#region Grid validation initialisation
        this.validationRules = { required: true };
        this.slNoValidationRule = { required: [this.slNoRequiredValidationFN.bind(this), "Please enter Sl No"], range: [this.slNoDuplicateValidationFN.bind(this), "Sl no has been repeated twice, Correct this before saving"] };
        this.locationValidationRule = { range: [this.locationDuplicateValidationFN.bind(this), "Sl no has been repeated twice, Correct this before saving"] };
        this.segmentValidationRule = { range: [this.segmentDuplicateValidationFN.bind(this), "Multiple rows have the same location and segments. Correct this before saving"] };
        this.thicknessValidationRule = { range: [this.thicknessRegexValidationFN.bind(this), "Enter in the proper format - for e.g. 10-20"] };
        //#endregion
    }

    //#region Grid initialization
    static pageSettings = { pageSize: 10, pageSizes: true };
    static sortSettings = {
        columns: [
            { field: 'SlNo', direction: 'Ascending' }
        ]
    };
    static toolbarOptions = ['Add', 'Edit', 'Delete', 'Update', 'Cancel',
        { text: 'Add 5 Rows', tooltipText: 'Add 5 Rows', prefixIcon: 'e-add', id: 'add5Rows' },
        { text: 'Copy', tooltipText: 'Copy', prefixIcon: 'e-copy', id: 'copy' },
        { text: 'Paste', tooltipText: 'Paste', prefixIcon: 'e-copy', id: 'paste' }];

    static editOptions = {
        allowEditing: true, allowAdding: true, allowDeleting: true, mode: 'Batch', showConfirmDialog: true, showDeleteConfirmDialog: true, newRowPosition: 'Bottom'
    };

    static selectionSettings = { cellSelectionMode: 'Box', type: 'Multiple', mode: 'Cell' };

    static grid: GridComponent;

    //#endregion

    //#region Page dropdowns and change events
    static coverageFields = { text: 'CoverageName', value: 'ID' };

    filmSizeDropdown = {
        create: () => {
            this.filmSizeElem = document.createElement('input');
            return this.filmSizeElem;
        },
        destroy: () => {
            this.filmSizeObj.destroy();
        },
        read: () => {
            return this.filmSizeObj.text;
        },
        write: () => {
            this.filmSizeObj = new DropDownList({
                change: () => {
                    this.setState({ selectedFilmSizeId: this.filmSizeObj.value });
                    this.grid.updateCell(this.state.selectedRowIndex, 'FilmSizeID', this.filmSizeObj.value);
                },
                dataSource: new DataManager(this.state.filmSizes),
                fields: { value: 'ID', text: 'Name' },
                floatLabelType: 'Never',
                placeholder: 'Select a Film Size',
                value: this.state.selectedFilmSizeId,
                popupWidth: "150px"
            });
            this.filmSizeObj.appendTo(this.filmSizeElem);
        }
    }
    static filmSizeElem: HTMLElement;
    static filmSizeObj: DropDownList;

    onChangeCoverage = (evt) => {
        if (evt.itemData !== null) {
            this.setState({ selectedCoverageId: evt.itemData.ID });
            //this.enableButtons();
        }
        else {
            this.setState({ selectedCoverageId: -1 });
            // this.disableAllButtons();
        }

        this.getFPTemplateRowsForCoverage(this.state.selectedFixedPatternId, this.state.selectedCoverageId);
    }

    //#endregion

    componentDidMount() {
        this.getAllCoverages();
        this.getAllFilmSizes();
        this.getAllFixedPatternTemplates(this.state.selectedFixedPatternId);
    }

    //#region Custom validation rules for Grid
    slNoRequiredValidationFN(args) {
        switch (args.element.name) {
            case "SlNo":
                if (args.value == "" || args.value == undefined) {
                    return false
                } else { return true }
                break;
        }
    }

    slNoDuplicateValidationFN(args) {
        switch (args.element.name) {
            case "SlNo":
                if (args.value !== "" && args.value !== undefined) {
                    return this.slNoExists(args.element.value);
                } else
                    return false;
                break;
        }
    }

    locationRequiredValidationFN(args) {
        switch (args.element.name) {
            case "Location":
                if (args.value == "" || args.value == undefined) {
                    return false
                } else { return true }
                break;
        }
    }

    locationDuplicateValidationFN(args) {
        switch (args.element.name) {
            case "Location":
                if (args.value !== "" && args.value !== undefined) {
                    var editRow = parentsUntil(args.element, 'e-row');
                    return this.locationOrSegmentExists(args.element.value, editRow.cells[3].textContent);
                } else
                    return false;
                break;
        }
    }

    segmentRequiredValidationFN(args) {
        switch (args.element.name) {
            case "Segment":
                if (args.value == "" || args.value == undefined) {
                    return false
                } else { return true }
                break;
        }
    }

    segmentDuplicateValidationFN(args) {
        switch (args.element.name) {
            case "Segment":
                if (args.value !== "" && args.value !== undefined) {
                    var editRow = parentsUntil(args.element, 'e-row');
                    return this.locationOrSegmentExists(editRow.cells[2].textContent, args.element.value);
                } else
                    return false;
                break;
        }
    }

    thicknessRequiredValidationFN(args) {
        switch (args.element.name) {
            case "ThicknessRange":
                if (args.value == "" || args.value == undefined) {
                    return false
                } else { return true }
                break;
        }
    }

    thicknessRegexValidationFN(args) {
        switch (args.element.name) {
            case "ThicknessRange":
                if (args.value !== "" && args.value !== undefined) {
                    let pattern = /^[0-9 \-]+$/;
                    let result = pattern.test(args.value);
                    return result;
                } else
                    return false;
                break;
        }
    }
    //#endregion

    //#region Grid click events
    cellEdit(args) {
        if (args != null && args != undefined) {
            if (args.columnName == "FilmSizeString") {
                this.setState({ selectedFilmSizeId: args.rowData.FilmSizeID });
            }

            this.setState({ selectedRowData: args.rowData, selectedRowIndex: args.rowIndex });
        }
    }

    beforeBatchSave = async args => {
        let validGrid = this.validateGrid();

        if (validGrid === true) {
            let result = false;

            // Batch changes 
            var batchChanges = args.batchChanges

            var fixedPatternTemplateViewModel = {
                Deleted: batchChanges.deletedRecords,
                Changed: batchChanges.changedRecords,
                Added: batchChanges.addedRecords,
                'FixedPatternID': this.state.selectedFixedPatternId,
                'CoverageID': this.state.selectedCoverageId,
                'ID': this.state.selectedFixedPatternTemplateId
            };

            result = await utils.postAPICall('FixedPatternTemplate/UpdateFixedPatternTemplate', fixedPatternTemplateViewModel);

            if (result.isSuccess) {
                toast.success(result.message);
                this.setState({ fpTemplateRows: result.fPTemplateRows });
                this.updateEnergyWiseArea();
            }
            else
                toast.error(result.message);
        } else {
            args.cancel = true;
        }
    }

    beforeBatchAdd(args) {
        if (this.state.selectedCoverageId > 0) {
            if (args != null && args != undefined) {
                if (JSON.stringify(args.defaultData.SlNo) === "0" || (JSON.stringify(args.defaultData.SlNo) === "{}")) {
                    this.createFirstRow(args);
                }
            }
        } else {
            toast.error("Please select any coverage before adding the rows!!");
            args.cancel = true;
        }
    }

    batchCancel(args) {
        this.getFPTemplateRowsForCoverage(this.state.selectedFixedPatternId, this.state.selectedCoverageId);
    }

    load() {
        let instance = this.grid;
        if (this.grid) {
            instance.element.addEventListener('mouseup', (e) => {
                if (e.target.classList.contains("e-rowcell")) {
                    let index = parseInt(e.target.parentElement.getAttribute("aria-rowindex"));
                    let colindex = parseInt(e.target.getAttribute("aria-colindex"));
                    let field = instance.getColumns()[colindex].field;
                    instance.editModule.editCell(index, field);
                }
            });
        }
    }

    toolbarClick = (args: ClickEventArgs) => {
        if (this.state.selectedCoverageId > 0) {
            if (this.grid && args.item.id.includes('add5Rows')) {
                var nextNumber = this.getNextSerialNumber();
                for (let i = 0; i < 5; i++) {
                    this.grid.addRecord({ SlNo: nextNumber, FilmCount: 1 });
                    nextNumber = (parseInt(nextNumber) + 1);
                }
            } else if (this.grid && args.item.id.includes('paste')) {
                if (this.state.selectedRowData === undefined || this.state.selectedRowData === "") {
                    toast.error("Please select any row to paste!!");
                    args.cancel = true;
                } else {
                    var nextNumber = this.getNextSerialNumber();
                    var rowData = this.getUpdatedSelectedRow();
                    rowData.SlNo = nextNumber;
                    rowData.ID = 0;
                    this.grid.addRecord(rowData);
                }
            } else if (this.grid && args.item.id.includes('copy')) {
                if (this.state.selectedRowData === undefined || this.state.selectedRowData === "") {
                    toast.error("Please select any row to copy!!");
                    args.cancel = true;
                }
            }
        } else {
            toast.error("Please select any coverage before adding/copying the rows!!");
            args.cancel = true;
        }
    }

    rowSelected(args) {
        this.setState({ selectedRowData: args.data, selectedRowIndex: args.rowIndex });
        if (this.grid.getSelectedRecords().length) {
            this.grid.toolbarModule.enableItems(["paste"], true);
        }
    }

    //#endregion

    render() {
        if (!this.state.isLoaded) {
            return <div>Loading...</div>;
        } else {
            return (
                <div>
                    <CCard>
                        <CCardHeader>
                            Fixed Pattern Templates
                        </CCardHeader>
                        <CCardBody>
                            <div className="p-3 preview" >
                                <CRow>
                                    <CCol lg="auto">
                                        <CFormLabel htmlFor="fpNo" className="col-form-label">FP No : </CFormLabel>
                                    </CCol>
                                    <CCol>
                                        <CFormInput type="text" id="staticfpNo" value={this.state.selectedFPNo} readOnly plainText />
                                    </CCol>
                                </CRow>
                                <CRow>
                                    <CCol lg="auto">
                                        <CFormLabel htmlFor="customer" className="col-form-label">Customer : </CFormLabel>
                                    </CCol>
                                    <CCol>
                                        <CFormInput type="text" id="staticCustomer" value={this.state.selectedCustomer} readOnly plainText />
                                    </CCol>
                                </CRow>
                                <CRow>
                                    <CCol lg="auto">
                                        <CFormLabel htmlFor="customerDescription" className="col-form-label">Description : </CFormLabel>
                                    </CCol>
                                    <CCol>
                                        <CFormInput type="text" id="staticCustomerDescription" value={this.state.selectedCustomerDescription} readOnly plainText />
                                    </CCol>
                                </CRow>
                                <CRow>
                                    <CCol lg="auto" className="float-right">
                                        <CFormLabel htmlFor="selectedCoverage" className="col-form-label">Coverage : </CFormLabel>
                                    </CCol>
                                    <CCol lg="auto">
                                        <ComboBoxComponent
                                            dataSource={this.state.coverages} fields={FixedPatternTempalte.coverageFields} popupWidth="450px"
                                            change={this.onChangeCoverage.bind(this)} placeholder="Select a Coverage"></ComboBoxComponent>
                                    </CCol>
                                </CRow>
                                <CRow className="mb-3">
                                    <GridComponent ref={g => this.grid = g} dataSource={this.state.fpTemplateRows} allowPaging={false} pageSettings={FixedPatternTempalte.pageSettings}
                                        filterSettings={FixedPatternTempalte.filterSettings} beforeBatchSave={this.beforeBatchSave.bind(this)}
                                        allowSorting={true} sortSettings={FixedPatternTempalte.sortSettings} allowFiltering={true} cellEdit={this.cellEdit.bind(this)}
                                        editSettings={FixedPatternTempalte.editOptions} toolbar={FixedPatternTempalte.toolbarOptions} beforeBatchAdd={this.beforeBatchAdd.bind(this)}
                                        toolbarClick={this.toolbarClick} rowSelected={this.rowSelected.bind(this)}
                                        batchCancel={this.batchCancel.bind(this)} selectionSettings={this.selectionSettings} enableAutoFill={true} created={this.load.bind(this)}
                                        gridLines={"Both"} rowHeight="30" height="350" allowTextWrap={true} textWrapSettings={{ wrapMode: 'Header' }} width="75%">
                                        <ColumnsDirective>
                                            <ColumnDirective field='ID' headerText='ID' textAlign="Right" isPrimaryKey={true} visible={false} />
                                            <ColumnDirective field='SlNo' headerText='SlNo' textAlign="Left" editType='numericedit' format="N" edit={this.numericParams} width="90" />
                                            <ColumnDirective field='Location' headerText='Location' textAlign="Left" width="110" />
                                            <ColumnDirective field='Segment' headerText='Segment' textAlign="Left" width="115" />
                                            <ColumnDirective field='ThicknessRange' headerText='Thickness' textAlign="Left" validationRules={this.thicknessValidationRule} width="115" />
                                            <ColumnDirective field='SFD' headerText='SFD' textAlign="Left" editType='numericedit' format="N" edit={this.numericParams} width="80" />
                                            <ColumnDirective field='Designation' headerText='Designation' textAlign="Left" width="125" />
                                            <ColumnDirective field='Sensitivity' headerText='Sensitivity' textAlign="Left" width="115" />
                                            <ColumnDirective field='Density' headerText='Density' textAlign="Left" width="115" />
                                            <ColumnDirective field='FilmSizeString' editType='dropdownedit' width='150'
                                                edit={this.filmSizeParams} headerText='Film Size' textAlign="Left" />
                                            <ColumnDirective field='FilmSizeID' headerText='Film Size' textAlign="Left" visible={false}  />
                                            <ColumnDirective field='FilmCount' headerText='Film Count' textAlign="Left" editType='numericedit' format="N" edit={this.numericParams} defaultValue={1} width="120" />
                                        </ColumnsDirective>
                                        <Inject services={[Sort, Filter, Group, Toolbar, ForeignKey, Edit]} />
                                    </GridComponent>
                                </CRow>
                                <CRow className="mb-3">
                                    <CCol sm={2} className="float-right">
                                        <CFormLabel htmlFor="fpNo" className="col-form-label">Total Area of  films Submitted : </CFormLabel>
                                    </CCol>
                                    <CCol sm={2}>
                                        <CFormInput type="text" id="totalArea" value={this.state.totalArea} readOnly plainText />
                                    </CCol>
                                </CRow>
                                <CRow className="mb-3">
                                    <CCol sm={2}>
                                        <CTable className="table table-bordered">
                                            <CTableBody>
                                                {this.state.energyWiseAreas.map((val, key) => {
                                                    return (
                                                        <CTableRow key={key}>
                                                            <CTableDataCell>{val[0]}</CTableDataCell>
                                                            <CTableDataCell>{val[1]}</CTableDataCell>
                                                            <CTableDataCell>{val[2]}</CTableDataCell>
                                                        </CTableRow>
                                                    )
                                                })}
                                            </CTableBody>
                                        </CTable>
                                    </CCol>
                                </CRow>
                            </div>
                        </CCardBody>
                    </CCard>
                </div>
            );
        }
    }

    async getAllFixedPatternTemplates(fixedPatternId) {
        const data = await utils.getAPICall('FixedPatternTemplate/GetAllFixedPatternTemplates?fixedPatternId=' + fixedPatternId);
        this.setState({ fixedPatternTemplates: DataUtil.parse.parseJson(data.fixedPatternTemplates), isLoaded: true });
    }

    async getAllFilmSizes() {
        const data = await utils.getAPICall('FilmSize/GetAllFilmSizes');
        await this.setStateSync({ filmSizes: DataUtil.parse.parseJson(data.allFilmSizes), isLoaded: true });
    }

    setStateSync(state) {
        return new Promise(resolve => {
            this.setState(state, resolve)
        })
    }

    async getAllCoverages() {
        this.setState({ coverages: await utils.getAllCoverages(), isLoaded: true });
    }

    async updateFixedPatternTemplate(fixedPatternViewModel) {
        return await utils.postAPICall('FixedPatternTemplate/UpdateFixedPattern', fixedPatternViewModel);
    }

    async addFixedPatternTemplate(fixedPatternViewModel) {
        return await utils.postAPICall('FixedPatternTemplate/AddFixedPattern', fixedPatternViewModel);
    }

    async deleteFixedPatternTemplate(fixedPatternId) {
        return await utils.deleteAPICall('FixedPatternTemplate/DeleteFixedPattern?fixedPatternId=' + fixedPatternId);
    }

    async getFPTemplateRowsForCoverage(fixedPatternId, coverageId) {
        const data = await utils.getAPICall('FixedPatternTemplate/GetFPTemplateRowsForCoverage?fixedPatternId=' + fixedPatternId + "&coverageId=" + coverageId);
        this.setState({ fpTemplateRows: DataUtil.parse.parseJson(data.fpTemplateRows), isLoaded: true, selectedFixedPatternTemplateId: data.fpTemplateRows.length > 0 ? data.fpTemplateRows[0].FixedPatternTemplateID : -1 });

        this.updateEnergyWiseArea()
    }

    async updateEnergyWiseArea() {
        const data = await utils.postAPICall('FixedPatternTemplate/UpdateEnergyWiseArea', this.state.fpTemplateRows);
        this.setState({ isLoaded: true, energyWiseAreas: DataUtil.parse.parseJson(data.energyWiseAreas), totalArea: data.totalArea });
    }

    getNextSerialNumber() {
        if (this.state.fpTemplateRows.length > 0 || this.grid.getBatchChanges().changedRecords.length > 0 || this.grid.getBatchChanges().addedRecords.length > 0) {
            var maxSLNoFromFPTemplateRows = 0;
            if (this.state.fpTemplateRows.length > 0 && this.grid.getBatchChanges().changedRecords.length > 0) {
                var localFPTemplateRows = JSON.parse(JSON.stringify(this.state.fpTemplateRows));
                this.grid.getBatchChanges().changedRecords.forEach((item) => {
                    if (item.ID !== undefined) {
                        localFPTemplateRows = localFPTemplateRows.filter(row => row.ID !== item.ID);
                    }
                });

                maxSLNoFromFPTemplateRows = localFPTemplateRows.length > 0 ? Math.max.apply(Math, localFPTemplateRows.map(function (o) { return o.SlNo + 1; })) : 0;
            } else {
                maxSLNoFromFPTemplateRows = this.state.fpTemplateRows.length > 0 ? Math.max.apply(Math, this.state.fpTemplateRows.map(function (o) { return o.SlNo + 1; })) : 0;
            }

            var maxSLNoFromChangedGridRows = this.grid.getBatchChanges().changedRecords.length > 0 ? Math.max.apply(Math, this.grid.getBatchChanges().changedRecords.map(function (o) { return o.SlNo + 1; })) : 0;
            var maxSLNoFromAddedGridRows = this.grid.getBatchChanges().addedRecords.length > 0 ? Math.max.apply(Math, this.grid.getBatchChanges().addedRecords.map(function (o) { return o.SlNo + 1; })) : 0;

            return Math.max.apply(Math, [maxSLNoFromFPTemplateRows, maxSLNoFromChangedGridRows, maxSLNoFromAddedGridRows]);
        }
        else {
            return 1;
        }
    }

    createFirstRow(args) {
        if (args != null && args != undefined) {
            args.defaultData.Density = null;
            args.defaultData.Designation = null;
            args.defaultData.FilmCount = 1;
            args.defaultData.FilmSizeID = 0;
            args.defaultData.FilmSizeString = null;
            args.defaultData.ID = 0;
            args.defaultData.Location = null;
            args.defaultData.SFD = 0;
            args.defaultData.Segment = null;
            args.defaultData.Sensitivity = null;
            args.defaultData.SlNo = this.getNextSerialNumber();
            args.defaultData.ThicknessRange = null;
        }
    }

    slNoExists(slNo) {
        if (this.grid.getBatchChanges().changedRecords.length > 0 || this.grid.getBatchChanges().addedRecords.length > 0) {
            var isExistInChangedRecords = this.grid.getBatchChanges().changedRecords.length > 0 ? this.grid.getBatchChanges().changedRecords.some(row => row.SlNo === slNo && row.SlNo !== this.state.selectedRowData.SlNo) : false;
            var isExistInAddedRecords = this.grid.getBatchChanges().addedRecords.length > 0 ? this.grid.getBatchChanges().addedRecords.some(row => row.SlNo === slNo && row.SlNo !== this.state.selectedRowData.SlNo) : false;
            if (isExistInChangedRecords || isExistInAddedRecords) {
                return false;
            }
            else {
                return true;
            }
        }
        else {
            return true;
        }
    }

    locationOrSegmentExists(location, segment) {
        if (this.grid.getBatchChanges().changedRecords.length > 0 || this.grid.getBatchChanges().addedRecords.length > 0) {
            var isExistInChangedRecords = this.grid.getBatchChanges().changedRecords.length > 0 ? this.grid.getBatchChanges().changedRecords.some(row => row.Location === location && row.Segment === segment && row.SlNo !== this.state.selectedRowData.SlNo) : false;
            var isExistInAddedRecords = this.grid.getBatchChanges().addedRecords.length > 0 ? this.grid.getBatchChanges().addedRecords.some(row => row.Location === location && row.Segment === segment && row.SlNo !== this.state.selectedRowData.SlNo) : false;
            if (isExistInChangedRecords || isExistInAddedRecords) {
                return false;
            }
            else {
                return true;
            }
        }
        else {
            return true;
        }
    }

    getUpdatedSelectedRow() {
        var selectedRowData = JSON.parse(JSON.stringify(this.state.selectedRowData));

        if (this.state.fpTemplateRows.length > 0 && this.grid.getBatchChanges().changedRecords.length > 0) {

            this.grid.getBatchChanges().changedRecords.forEach((item) => {
                if (item.ID > 0 && item.ID === this.state.selectedRowData.ID) {
                    selectedRowData = JSON.parse(JSON.stringify(item));
                    return selectedRowData;
                }
            });

            return selectedRowData;
        }

        return selectedRowData;
    }

    validateGrid() {
        var validGrid = true;
        if (this.state.fpTemplateRows.length > 0 || this.grid.getBatchChanges().changedRecords.length > 0 || this.grid.getBatchChanges().addedRecords.length > 0) {
            var localFPTemplateRows = new Array(), finalFPTemplateRows = new Array();
            if (this.state.fpTemplateRows.length > 0) {
                localFPTemplateRows = JSON.parse(JSON.stringify(this.state.fpTemplateRows));
            }

            if (this.state.fpTemplateRows.length > 0 && this.grid.getBatchChanges().changedRecords.length > 0) {
                this.grid.getBatchChanges().changedRecords.forEach((item) => {
                    if (item.ID !== undefined) {
                        localFPTemplateRows = localFPTemplateRows.filter(row => row.ID !== item.ID);
                    }
                });
            }

            finalFPTemplateRows = [...localFPTemplateRows, ...this.grid.getBatchChanges().changedRecords, ...this.grid.getBatchChanges().addedRecords];

            for (let item of finalFPTemplateRows) {
                //sl no should be unique
                var duplicateRow = finalFPTemplateRows.filter(row => row.SlNo === item.SlNo && row !== item);
                if (duplicateRow.length > 0) {
                    toast.error("Sl no " + item.SlNo + " has been repeated twice, Correct this before saving");
                    validGrid = false;
                    return validGrid;
                }

                //Location + segment uniqueness validation validation
                var conflictingRow = finalFPTemplateRows.filter(p => p.SlNo !== item.SlNo && p.Location === item.Location && p.Segment === item.Segment);
                if (conflictingRow.length > 0) {
                    toast.error("Rows with Sl No " + item.SlNo + " and " + conflictingRow[0].SlNo + " have the same location and segments. Correct this before saving");
                    validGrid = false;
                    return validGrid;
                }

                //Film size is required
                if (item.FilmSizeString === "" || item.FilmSizeString === undefined || item.FilmSizeString === null) {
                    toast.error("Film Size is required for Sl No " + item.SlNo + ". Correct this before saving");
                    validGrid = false;
                    return validGrid;
                }

                //Thickness is required
                if (item.ThicknessRange === "" || item.ThicknessRange === undefined || item.ThicknessRange === null) {
                    toast.error("Thickness is required for Sl No " + item.SlNo + ". Correct this before saving");
                    validGrid = false;
                    return validGrid;
                }

                //Thickness valid format
                if (item.ThicknessRange !== "" && item.ThicknessRange !== undefined && item.ThicknessRange !== null) {
                    let pattern = /^[0-9 \-]+$/;
                    let result = pattern.test(item.ThicknessRange);
                    if (!result) {
                        toast.error("Thickness not valid for Sl No " + item.SlNo + ". Enter in the proper format - for e.g. 10-20. Correct this before saving");
                        validGrid = false;
                        return validGrid;
                    }
                }

            };
        }

        return validGrid;
    }
}

export default FixedPatternTempalte;