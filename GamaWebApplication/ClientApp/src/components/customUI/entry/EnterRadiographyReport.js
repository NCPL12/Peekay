import React, { Component } from 'react';
import { ColumnDirective, ColumnsDirective, Filter, GridComponent, Group, Inject, Toolbar } from '@syncfusion/ej2-react-grids';
import { Sort, Edit, parentsUntil } from '@syncfusion/ej2-react-grids';
import {
    CRow,
    CButton,
    CCard,
    CCardHeader,
    CCardBody,
    CCol,
    CFormLabel,
    CFormInput,
    CTable,
    CTableRow,
    CTableDataCell,
    CFormCheck,
    CTableBody,
    CSpinner
} from '@coreui/react';
import CIcon from '@coreui/icons-react'
import { DataUtil, DataManager, Query } from '@syncfusion/ej2-data';
import { DropDownList } from '@syncfusion/ej2-dropdowns';
import { ComboBoxComponent, AutoCompleteComponent, DropDownListComponent } from '@syncfusion/ej2-react-dropdowns';
import { DatePickerComponent } from '@syncfusion/ej2-react-calendars';
import { toast } from 'react-toastify';
import utils from '../../../utils';
import { DialogUtility } from '@syncfusion/ej2-popups';
import { DialogComponent } from '@syncfusion/ej2-react-popups';
import { CheckBoxComponent } from '@syncfusion/ej2-react-buttons';
import { NumericTextBoxComponent } from '@syncfusion/ej2-react-inputs';

class EnterRadiographyReport extends Component {
    rgReportRows = [];
    DialogObj;
    gridBatchChanges;

    constructor(props) {
        super();
        if (props.location.state == undefined) {
            props.history.push({
                pathname: "/entry/radiography-entry"
            });
            window.location.reload(false);
        }

        this.state = {
            isLoaded: false, filmSizes: [], energies: [], techniques: [], remarks: [], retakeReasons: [], technicians: [], welders: [], reportRowTypes: [],
            procedureRefs: [], acceptanceAsPer: [], specifications: [], shifts: [], rgReport: {}, coverages: [], endCustomers: [],
            selectedFilmSizeId: -1, selectedEnergyId: -1, selectedTechniqueId: -1, selectedRemarkId: -1, selectedRetakeReasonId: -1, selectedTechnicianId: -1, selectedWelderId: -1,
            totalArea: "", energyWiseAreas: [], selectedFPNo: "", selectedCoverageId: -1, selectedRTNo: "", selectedIsDirectlyReshoot: false,
            showProcedureRefDropdown: true, showAcceptanceAsPerDropdown: true, showSpecificationsDropdown: true, selectedRGReportId: props.location.state.rgReportID,
            isButtonDisabled: true, addressStickerTemplates: [],
            userRole: localStorage.getItem('UserRole'), showSpinner: false, selectedRowIndex: 0
        };

        this.validationRules = { required: true };

        //#region Grid dropdowns initialisation
        this.energyParams = this.energyDropdown;
        this.filmSizeParams = this.filmSizeDropdown;
        this.techniqueParams = this.techniqueDropdown;
        this.remarkParams = this.remarkDropdown;
        this.retakeReasonParams = this.retakeReasonDropdown;
        this.technicianParams = this.technicianDropdown;
        this.welderParams = this.welderDropdown;
        this.customAttributes = { class: 'customcss' };
        //#endregion

        this.slNoValidationRule = { required: [this.slNoRequiredValidationFN.bind(this), "Please enter Sl No"], range: [this.slNoDuplicateValidationFN.bind(this), "Sl no has been repeated twice, Correct this before saving"] };
        this.locationValidationRule = { required: [this.locationRequiredValidationFN.bind(this), "Please enter Location"], range: [this.locationDuplicateValidationFN.bind(this), "Sl no has been repeated twice, Correct this before saving"] };
        this.segmentValidationRule = { required: [this.segmentRequiredValidationFN.bind(this), "Please enter Segment"], range: [this.segmentDuplicateValidationFN.bind(this), "Multiple rows have the same location and segments. Correct this before saving"] };
        this.thicknessValidationRule = { range: [this.thicknessRegexValidationFN.bind(this), "Enter in the proper format - for e.g. 10-20"] };

        this.numericParams = {
            params: {
                decimals: 0,
                format: "N",
                validateDecimalOnType: true,
                showSpinButton: false
            }
        };

        this.addressStickerButtons = [{
            buttonModel: {
                content: 'Submit',
                cssClass: 'e-flat',
                isPrimary: true,
            },
            'click': () => {
                this.addressStickerSubmitClick();
            }
        }];
    }

    //#region Grid initialization

    static grid: GridComponent;
    static printAddressStickerInstance: DialogComponent;
    static progressInstance: DialogComponent;
    static pageSettings = { pageSize: 10, pageSizes: true };
    static sortSettings = {
        columns: [
            { field: 'SlNo', direction: 'Ascending' }
        ]
    };
    static toolbarOptions = ['Add', 'Edit', 'Delete', 'Update', 'Cancel',
        { text: 'Copy', tooltipText: 'Copy', prefixIcon: 'e-copy', id: 'copy' },
        { text: 'Paste', tooltipText: 'Paste', prefixIcon: 'e-copy', id: 'paste' }];

    static toolbarOptionsForClerk = ['Add', 'Edit', 'Update', 'Cancel',
        { text: 'Copy', tooltipText: 'Copy', prefixIcon: 'e-copy', id: 'copy' },
        { text: 'Paste', tooltipText: 'Paste', prefixIcon: 'e-copy', id: 'paste' }];

    static editOptions = {
        allowEditing: true, allowAdding: true, allowDeleting: true, mode: 'Batch', showConfirmDialog: true, showDeleteConfirmDialog: true, newRowPosition: 'Bottom'
    };

    //#endregion

    //#region Page dropdowns and change events

    static procedureRefFields = { text: 'Value', value: 'ID' };
    static acceptanceAsPerFields = { text: 'Value', value: 'ID' };
    static specificationsFields = { text: 'Value', value: 'ID' };
    static shiftFields = { text: 'Value', value: 'ID' };
    static coverageFields = { text: 'CoverageName', value: 'ID' };

    onChangeShift = (evt) => {
        if (evt.itemData !== undefined) {
            this.setState({ rgReport: { ...this.state.rgReport, ShiftID: evt.itemData.ID } });
        }
        else {
            this.setState({ rgReport: { ...this.state.rgReport, ShiftID: -1 } });
        }
    }

    onChangeAcceptanceAsPer = (evt) => {
        if (evt.itemData !== undefined) {
            this.setState({ rgReport: { ...this.state.rgReport, AcceptanceAsPer: evt.itemData.Value } });
        }
    }

    onChangeProcedureRef = (evt) => {
        if (evt.itemData !== undefined) {
            this.setState({ rgReport: { ...this.state.rgReport, ProcedureRef: evt.itemData.Value } });
        }
    }

    onChangeSpecification = (evt) => {
        if (evt.itemData !== undefined) {
            this.setState({ rgReport: { ...this.state.rgReport, Specifications: evt.itemData.Value } });
        }
    }

    onChangeReportTemplate = (evt) => {
        if (evt.itemData !== null)
            this.setState({ selectedReportTemplateName: evt.itemData.text });
        else
            this.setState({ selectedReportTemplateName: "" });
    }

    handleChange(event) {
        this.setState({
            rgReport: { ...this.state.rgReport, [event.target.name]: event.target.value }
        });
    }

    handleChangeStaticControl(event) {
        if (event.target.type === "checkbox") {
            this.setState({
                [event.target.name]: event.target.checked
            })
        } else {
            this.setState({
                [event.target.name]: event.target.value
            })
        }
    }

    handleKeyDown(event) {
        if (event.target.name == "HeatNo") {
            if (event.key === " ") {
                event.preventDefault();
            }
        }
    }

    handleEndCustomerNameChange(event) {
        this.setState({
            rgReport: { ...this.state.rgReport, [event.element.ej2_instances[0].name]: event.value }
        });
    }

    onChangeCoverage = (evt) => {
        if (evt.itemData !== null)
            this.setState({ selectedCoverageId: evt.itemData.CoverageName });
        else
            this.setState({ selectedCoverageId: -1 });
    }

    //#endregion

    //#region Grid dropdowns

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
                popupWidth: "100px"
            });
            this.filmSizeObj.appendTo(this.filmSizeElem);
        }
    }

    energyDropdown = {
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
                change: () => {
                    this.setState({ selectedEnergyId: this.energyObj.value });
                    this.grid.updateCell(this.state.selectedRowIndex, 'EnergyID', this.state.selectedEnergyId);

                    //Update the source based on change of energy
                    this.updateSourceBasedOnEnergy();
                },
                dataSource: new DataManager(this.state.energies),
                fields: { value: 'ID', text: 'Name' },
                floatLabelType: 'Never',
                placeholder: 'Select an Energy',
                value: this.state.selectedEnergyId,
                popupWidth: "100px"
            });
            this.energyObj.appendTo(this.energyElem);
        }
    }

    techniqueDropdown = {
        create: () => {
            this.techniqueElem = document.createElement('input');
            return this.techniqueElem;
        },
        destroy: () => {
            this.techniqueObj.destroy();
        },
        read: () => {
            return this.techniqueObj.text;
        },
        write: () => {
            this.techniqueObj = new DropDownList({
                change: () => {
                    this.setState({ selectedTechniqueId: this.techniqueObj.value });
                },
                dataSource: new DataManager(this.state.techniques),
                fields: { value: 'ID', text: 'Value' },
                floatLabelType: 'Never',
                placeholder: 'Select a Technique',
                text: this.state.selectedTechniqueId,
                popupWidth: "100px"
            });
            this.techniqueObj.appendTo(this.techniqueElem);
        }
    }

    remarkDropdown = {
        create: () => {
            this.remarkElem = document.createElement('input');
            return this.remarkElem;
        },
        destroy: () => {
            this.remarkObj.destroy();
        },
        read: () => {
            return this.remarkObj.text;
        },
        write: () => {
            this.remarkObj = new DropDownList({
                change: () => {
                    this.setState({ selectedRemarkId: this.remarkObj.value });
                    this.grid.updateCell(this.state.selectedRowIndex, 'RemarkID', this.state.selectedRemarkId);

                    if (this.remarkObj.text !== "RETAKE") {
                        this.grid.updateCell(this.state.selectedRowIndex, 'RetakeReasonText', "");
                        this.grid.updateCell(this.state.selectedRowIndex, 'RetakeReasonID', 0);
                    } else {
                        this.grid.updateCell(this.state.selectedRowIndex, 'RetakeReasonText', this.state.retakeReasons[0].Value);
                        this.grid.updateCell(this.state.selectedRowIndex, 'RetakeReasonID', this.state.retakeReasons[0].ID);
                        this.setState({ selectedRetakeReasonId: this.state.retakeReasons[0].ID });
                    }

                },
                dataSource: new DataManager(this.state.remarks),
                fields: { value: 'ID', text: 'Value' },
                floatLabelType: 'Never',
                placeholder: 'Select a Remark',
                value: this.state.selectedRemarkId,
                popupWidth: "150px"
            });
            this.remarkObj.appendTo(this.remarkElem);
        }
    }

    retakeReasonDropdown = {
        create: () => {
            this.retakeReasonsElem = document.createElement('input');
            return this.retakeReasonsElem;
        },
        destroy: () => {
            this.retakeReasonsObj.destroy();
        },
        read: () => {
            return this.retakeReasonsObj.text;
        },
        write: () => {
            this.retakeReasonsObj = new DropDownList({
                change: () => {
                    this.setState({ selectedRetakeReasonId: this.retakeReasonsObj.value });
                    this.grid.updateCell(this.state.selectedRowIndex, 'RetakeReasonID', this.state.selectedRetakeReasonId);
                },
                dataSource: new DataManager(this.state.retakeReasons),
                fields: { value: 'ID', text: 'Value' },
                floatLabelType: 'Never',
                placeholder: 'Select a Retake Reason',
                value: this.state.selectedRetakeReasonId,
                popupWidth: "200px"
            });
            this.retakeReasonsObj.appendTo(this.retakeReasonsElem);
        }
    }

    technicianDropdown = {
        create: () => {
            this.technicianElem = document.createElement('input');
            return this.technicianElem;
        },
        destroy: () => {
            this.technicianObj.destroy();
        },
        read: () => {
            return this.technicianObj.text;
        },
        write: () => {
            this.technicianObj = new DropDownList({
                change: () => {
                    this.setState({ selectedTechnicianId: this.technicianObj.value });
                    this.grid.updateCell(this.state.selectedRowIndex, 'TechnicianID', this.state.selectedTechnicianId);
                },
                dataSource: new DataManager(this.state.technicians),
                fields: { value: 'ID', text: 'Name' },
                floatLabelType: 'Never',
                placeholder: 'Select a Technician',
                value: this.state.selectedTechnicianId,
                popupWidth: "150px"
            });
            this.technicianObj.appendTo(this.technicianElem);
        }
    }

    welderDropdown = {
        create: () => {
            this.welderElem = document.createElement('input');
            return this.welderElem;
        },
        destroy: () => {
            this.welderObj.destroy();
        },
        read: () => {
            return this.welderObj.text;
        },
        write: () => {
            this.welderObj = new DropDownList({
                change: () => {
                    this.setState({ selectedWelderId: this.welderObj.value });
                    this.grid.updateCell(this.state.selectedRowIndex, 'WelderID', this.state.selectedWelderId);
                },
                dataSource: new DataManager(this.state.welders),
                fields: { value: 'ID', text: 'Name' },
                floatLabelType: 'Never',
                placeholder: 'Select a Welder',
                value: this.state.selectedWelderId,
                popupWidth: "200px"
            });
            this.welderObj.appendTo(this.welderElem);
        }
    }

    static energyElem: HTMLElement;
    static energyObj: DropDownList;

    static filmSizeElem: HTMLElement;
    static filmSizeObj: DropDownList;

    static techniqueElem: HTMLElement;
    static techniqueObj: DropDownList;

    static remarkElem: HTMLElement;
    static remarkObj: DropDownList;

    static retakeReasonElem: HTMLElement;
    static retakeReasonObj: DropDownList;

    static technicianElem: HTMLElement;
    static technicianObj: DropDownList;

    static welderElem: HTMLElement;
    static welderObj: DropDownList;

    //#endregion

    componentDidMount() {

        this.getAllAcceptanceAsPer();
        this.getAllEnergies();
        this.getAllFilmSizes();
        this.getAllProcedureReferences();
        this.getAllRemarks();
        this.getAllRetakeReasons();
        this.getAllShifts();
        this.getAllSpecifications();
        this.getAllTechnicans();
        this.getAllTechniques();
        this.getAllWelders();
        this.getAllCoverages();
        this.getEndCustomerNames();
        this.getAllRGReportRowTypes();
        this.getAllAddressStickerTemplates();

        this.loadEmptyForm();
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
                    var isExist = this.grid.dataSource.some(row => row.SlNo == args.element.value && row.SlNo != this.state.selectedRowData.SlNo);
                    if (isExist) {
                        return false;
                    }
                    else {
                        return true;
                    }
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
                    var isExist = this.grid.dataSource.some(row => row.Location == args.element.value && row.Segment == editRow.cells[3].textContent && row.SlNo != this.state.selectedRowData.SlNo);
                    if (isExist) {
                        return false;
                    }
                    else { return true; }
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
                    var isExist = this.grid.dataSource.some(row => row.Location == editRow.cells[2].textContent && row.Segment == args.element.value && row.SlNo != this.state.selectedRowData.SlNo);
                    if (isExist) {
                        return false;
                    }
                    else { return true; }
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

    beforeBatchSave = async args => {
        let validGrid = this.validateGrid();

        if (validGrid === true) {
            // Batch changes 
            var batchChanges = args.batchChanges;

            this.setState({
                rgReport: {
                    ...this.state.rgReport, Added: batchChanges.addedRecords, Changed: batchChanges.changedRecords,
                    Deleted: batchChanges.deletedRecords
                }
            });

            if (batchChanges.deletedRecords !== undefined) {
                //Update source and souce size based on energy
                this.updateSourceBasedOnEnergy();

                //Update evaluation as per
                this.updateEvaluationAsPer();
            }

            this.gridBatchChanges = JSON.parse(JSON.stringify(batchChanges));
        } else {
            args.cancel = true;
        }
    }

    cellEdit(args) {
        if (args != null && args != undefined) {
            if (args.columnName == "FilmSizeString") {
                this.setState({ selectedFilmSizeId: args.rowData.FilmSizeID });
            } else if (args.columnName === "RetakeReasonText") {
                this.setState({ selectedRetakeReasonId: args.rowData.RetakeReasonID });

                if (args.rowData.RemarkText !== "RETAKE") {
                    args.cancel = true;
                }
            } else if (args.columnName === "RemarkText") {
                this.setState({ selectedRemarkId: args.rowData.RemarkID });
            } else if (args.columnName === "EnergyText") {
                this.setState({ selectedEnergyId: args.rowData.EnergyID });
            } else if (args.columnName === "TechnicianText") {
                this.setState({ selectedTechnicianId: args.rowData.TechnicianID });
            } else if (args.columnName === "WelderText") {
                this.setState({ selectedWelderId: args.rowData.WelderID });
            } else if (args.columnName === "Technique") {
                this.setState({ selectedTechniqueId: args.rowData.Technique });
            }

            this.setState({ selectedRowData: args.rowData });
        }
    }

    cellSaved(args) {
        if (args != null && args != undefined) {
            if (args.columnName == "ThicknessRange") {
                //Update evaluation as per based on thickness
                this.updateEvaluationAsPer();
            }
        }
    }

    beforeBatchAdd(args) {
        if (args != null && args != undefined) {
            if (JSON.stringify(args.defaultData.SlNo) === "0" || (JSON.stringify(args.defaultData.SlNo) === "{}")) {
                this.createFirstRow(args);
            }
        }
    }

    batchCancel(args) {
        this.setState({ rgReport: { ...this.state.rgReport, RGReportRows: JSON.parse(JSON.stringify(this.rgReportRows)) } });
    }

    toolbarClick = (args: ClickEventArgs) => {
        if (this.grid && args.item.id.includes('paste')) {
            if (this.state.selectedRowData === undefined || this.state.selectedRowData === "") {
                toast.error("Please select any row to paste!!");
                args.cancel = true;
            } else {
                var nextNumber = this.getNextSerialNumber();
                var rowData = this.getUpdatedSelectedRow();
                rowData.SlNo = nextNumber;
                rowData.ID = 0;
                rowData.RowTypeID = this.state.reportRowTypes.filter(reportRowType => reportRowType.Value === "FRESH")[0].ID;
                this.grid.addRecord(rowData);
            }
        } else if (this.grid && args.item.id.includes('copy')) {
            if (this.state.selectedRowData === undefined || this.state.selectedRowData === "") {
                toast.error("Please select any row to copy!!");
                args.cancel = true;
            }
        }
    }

    rowSelected(args) {
        this.setState({ selectedRowData: args.data, selectedRowIndex: args.rowIndex });
        if (this.grid.getSelectedRecords().length) {
            this.grid.toolbarModule.enableItems(["paste"], true);
        }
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

    //#endregion

    handleCreateFetch = async event => {
        if (this.state.selectedCoverageId === -1 || this.state.selectedFPNo === "" || this.state.selectedRTNo === "" || this.state.selectedFPNo === undefined || this.state.selectedRTNo === undefined) {
            toast.error("Please fill FP No, Coverage and RT No before fetching");
        } else {
            let result = await this.getNewRGReport(this.state.selectedFPNo, this.state.selectedCoverageId, this.state.selectedRTNo, this.state.selectedIsDirectlyReshoot);
            if (result.isSuccess) {
                this.updateEnergyWiseArea();
                this.updateDropdowns();
                this.updateSourceBasedOnEnergy();
                this.updateEvaluationAsPer();
            } else {
                toast.error("Wrong Inputs Or RT No Already Completed\n\nCheck and try again");
            }
        }
    }

    handleCancel = async event => {
        this.props.history.push({
            pathname: "/entry/radiography-entry"
        });
    }

    handleSave = async event => {
        let validGrid = this.validateGrid();
        if (validGrid === true) {
            this.setState({ showSpinner: true });
            if (this.state.rgReport.ID > 0) {
                let validationResult = false;
                validationResult = await this.validateBeforeUpdatingTheReport();
                if (validationResult.isSuccess) {
                    this.DialogObj = DialogUtility.confirm({
                        animationSettings: { effect: 'Zoom' },
                        cancelButton: { text: 'Cancel', click: this.cancelClick.bind(this) },
                        closeOnEscape: true,
                        content: validationResult.saveMessage,
                        okButton: { text: 'OK', click: this.okClick.bind(this) },
                        showCloseIcon: true,
                        title: ' Confirmation Dialog',
                        position: { X: 'center', Y: 'center' }
                    });
                } else {
                    toast.error(validationResult.message);
                }
            } else {
                toast.error("Please Fetch or Create report before saving the empty report!");
            }
        }
    }

    okClick = async event => {
        this.DialogObj.hide();
        let result = false;
        this.progressInstance.show();

        //Update the object after cancel. This is getting cleared. Might be the bug but will check with the provider
        if (this.gridBatchChanges != undefined) {
            await this.setStateSync({
                rgReport: {
                    ...this.state.rgReport, Added: this.gridBatchChanges.addedRecords, Changed: this.gridBatchChanges.changedRecords,
                    Deleted: this.gridBatchChanges.deletedRecords
                }
            });
        }
        result = await this.updateRGReport(this.state.rgReport);

        if (result.isSuccess) {
            toast.success(result.message);
            this.updateEnergyWiseArea();
            this.updatedReportStatus();
            this.progressInstance.hide();
            this.printAddressStickerInstance.show();
        }
        else
            toast.error(result.message);

        this.setState({ showSpinner: false });
        this.progressInstance.hide();
    }

    cancelClick() {
        this.DialogObj.hide();

        //Update the object after cancel. This is getting cleared. Might be the bug but will check with the provider
        if (this.gridBatchChanges != undefined) {
            this.setState({
                rgReport: {
                    ...this.state.rgReport, Added: this.gridBatchChanges.addedRecords, Changed: this.gridBatchChanges.changedRecords,
                    Deleted: this.gridBatchChanges.deletedRecords
                }
            });
        }

        this.setState({ showSpinner: false });
    }

    //#region Address Stickers
    addressStickerContent() {
        return (<form>
            <div className='form-group'>
                <label>Print Address Stickers:</label>&nbsp;
                <CheckBoxComponent className='form-control' name="printAddressSticker" id='printAddressSticker' checked={false} ref={n => this.printAddressStickerCheckbox = n} />
            </div>
            <div className='form-group'>
                &nbsp;
                </div>
            <div className='form-group'>
                <label>Sticker Template:</label>
                <ComboBoxComponent id="selectedStickerTemplateName" name="selectedStickerTemplateName" popupWidth="450px"
                    ref={d => this.stickerTemplateDropdown = d} dataSource={this.state.addressStickerTemplates}
                    placeholder="Select a Sticker Template"></ComboBoxComponent>
            </div>
            <div className='form-group'>
                &nbsp;
                </div>
            <div className='form-group'>
                <label>Start From Cell:</label>
                <NumericTextBoxComponent className='form-control' name="startFromCell" id='startFromCell' value={1} ref={c => this.startFromCellInput = c} format="N" min={1} max={12} />
            </div>
        </form>);
    }

    addressStickerSubmitClick() {
        if (this.printAddressStickerCheckbox.checked) {
            if (this.stickerTemplateDropdown.value !== null && this.startFromCellInput.value !== null) {
                this.printAddressStickerInstance.hide();
                window.location = "../RadiographyReports/PrintAddressStickers?reportTemplateName=" + this.stickerTemplateDropdown.value
                    + "&reportNo=" + this.state.rgReport.ReportNo
                    + "&cellNo=" + this.startFromCellInput.value
                    + "&reportId=" + this.state.rgReport.ID;
            } else {
                toast.error('Please select a address sticker template');
            }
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
                            Enter Radiography Report
                        </CCardHeader>
                        <CCardBody>
                            <div className="p-3 preview" >
                                <CRow className="mb-3">
                                        <CCol xs="auto">
                                            <CFormLabel htmlFor="selectedFPNo" className="col-form-label">FP No : </CFormLabel>
                                        </CCol>
                                        <CCol xs="auto">
                                            <CFormInput type="text" id="selectedFPNo" name="selectedFPNo" value={this.state.selectedFPNo}
                                                onChange={(event) => this.handleChangeStaticControl(event)} />
                                        </CCol>
                                    <CCol xs="auto">
                                        <CFormLabel htmlFor="selectedCoverageId" className="col-form-label">Select Coverage : </CFormLabel>
                                    </CCol>
                                    <CCol xs="auto">
                                        <ComboBoxComponent id="selectedCoverageId" name="selectedCoverageId" popupWidth="450px"
                                            dataSource={this.state.coverages} fields={EnterRadiographyReport.coverageFields}
                                            change={this.onChangeCoverage.bind(this)} placeholder="Select a Coverage"></ComboBoxComponent>
                                    </CCol>
                                    <CCol xs="auto">
                                        <CFormLabel htmlFor="selectedRTNo" className="col-form-label">RT No : </CFormLabel>
                                    </CCol>
                                    <CCol xs="auto">
                                        <CFormInput type="text" id="selectedRTNo" name="selectedRTNo" value={this.state.selectedRTNo}
                                            onChange={(event) => this.handleChangeStaticControl(event)} />
                                    </CCol>
                                    <CCol xs="auto">
                                        <CFormCheck type="checkbox" id="selectedIsDirectlyReshoot" name="selectedIsDirectlyReshoot" label="Is Directly Reshoot ? "
                                            value={this.state.selectedIsDirectlyReshoot} onChange={(event) => this.handleChangeStaticControl(event)} />
                                    </CCol>
                                    <CCol xs="auto">
                                        <CButton type="button" size="sm" color="primary" onClick={this.handleCreateFetch} disabled={this.state.isButtonDisabled}>Create/Fetch</CButton>
                                    </CCol>
                                </CRow>
                                <div>
                                    <CRow className="mb-3">
                                        <CCol sm={2} className="float-right">
                                            <CFormLabel htmlFor="fpNo" className="col-form-label">FP No : </CFormLabel>
                                        </CCol>
                                        <CCol sm={4}>
                                            <CFormInput type="text" id="staticfpNo" value={this.state.rgReport.FixedPattern != undefined ? this.state.rgReport.FixedPattern.FPNo : ""}
                                                readOnly plainText />
                                        </CCol>
                                        <CCol sm={2} className="float-right">
                                            <CFormLabel htmlFor="fpDescription" className="col-form-label">Description : </CFormLabel>
                                        </CCol>
                                        <CCol sm={4}>
                                            <CFormInput type="text" id="staticFPDescription" value={this.state.rgReport.FixedPattern != undefined ? this.state.rgReport.FixedPattern.Description : ""}
                                                readOnly plainText />
                                        </CCol>
                                    </CRow>
                                    <CRow className="mb-3">
                                        <CCol sm={2} className="float-right">
                                            <CFormLabel htmlFor="customer" className="col-form-label">Customer </CFormLabel>
                                        </CCol>
                                        <CCol sm={4}>
                                            <CFormInput type="text" id="staticCustomer" value={this.state.rgReport.FixedPattern != undefined ? this.state.rgReport.FixedPattern.Customer.CustomerName : ""}
                                                readOnly plainText />
                                        </CCol>
                                        <CCol sm={2} className="float-right">
                                            <CFormLabel htmlFor="rtNo" className="col-form-label">RT No </CFormLabel>
                                        </CCol>
                                        <CCol sm={4}>
                                            <CFormInput type="text" id="staticRTNo" name="staticRTNo" value={this.state.rgReport != undefined ? this.state.rgReport.RTNo : ""} readOnly plainText />
                                        </CCol>
                                    </CRow>
                                    <CRow className="mb-3">
                                        <CCol sm={2} className="float-right">
                                            <CFormLabel htmlFor="coverage" className="col-form-label">Coverage </CFormLabel>
                                        </CCol>
                                        <CCol sm={4}>
                                            <CFormInput type="text" id="staticCoverage" name="staticCoverage" value={this.state.rgReport.Coverage != undefined ? this.state.rgReport.Coverage.CoverageName : ""}
                                                readOnly={true} plainText />
                                        </CCol>
                                        <CCol sm={2} className="float-right">
                                            <CFormLabel htmlFor="source" className="col-form-label">Source </CFormLabel>
                                        </CCol>
                                        <CCol sm={4}>
                                            <CFormInput type="text" id="Source" name="Source" value={this.state.rgReport != undefined ? this.state.rgReport.Source : ""}
                                                onChange={(event) => this.handleChange(event)} />
                                        </CCol>
                                    </CRow>
                                    <CRow className="mb-3">
                                        <CCol sm={2} className="float-right">
                                            <CFormLabel htmlFor="leadScreen" className="col-form-label">Lead Screen (Front) </CFormLabel>
                                        </CCol>
                                        <CCol sm={4}>
                                            <CFormInput type="text" id="LeadScreen" name="LeadScreen" value={this.state.rgReport != undefined ? this.state.rgReport.LeadScreen : ""}
                                                onChange={(event) => this.handleChange(event)} />
                                        </CCol>
                                        <CCol sm={2} className="float-right">
                                            <CFormLabel htmlFor="leadScreenBack" className="col-form-label">Lead Screen (Back) </CFormLabel>
                                        </CCol>
                                        <CCol sm={4}>
                                            <CFormInput type="text" id="LeadScreenBack" name="LeadScreenBack" value={this.state.rgReport != undefined ? this.state.rgReport.LeadScreenBack : ""}
                                                onChange={(event) => this.handleChange(event)} />
                                        </CCol>
                                    </CRow>
                                    <CRow className="mb-3">
                                        <CCol sm={2} className="float-right">
                                            <CFormLabel htmlFor="strength" className="col-form-label">Source Strength </CFormLabel>
                                        </CCol>
                                        <CCol sm={4}>
                                            <CFormInput type="text" id="Strength" name="Strength" value={this.state.rgReport != undefined ? this.state.rgReport.Strength : ""}
                                                onChange={(event) => this.handleChange(event)} />
                                        </CCol>
                                        <CCol sm={2} className="float-right">
                                            <CFormLabel htmlFor="sourceSize" className="col-form-label">Source Size </CFormLabel>
                                        </CCol>
                                        <CCol sm={4}>
                                            <CFormInput type="text" id="SourceSize" name="SourceSize" value={this.state.rgReport != undefined ? this.state.rgReport.SourceSize : ""}
                                                onChange={(event) => this.handleChange(event)} />
                                        </CCol>
                                    </CRow>
                                    <CRow className="mb-3">
                                        <CCol sm={2} className="float-right">
                                            <CFormLabel htmlFor="reportNo" className="col-form-label">Report No </CFormLabel>
                                        </CCol>
                                        <CCol sm={4}>
                                            <CFormInput type="text" id="ReportNo" name="ReportNo" value={this.state.rgReport != undefined ? this.state.rgReport.ReportNo : ""}
                                                onChange={(event) => this.handleChange(event)} />
                                        </CCol>
                                        <CCol sm={2} className="float-right">
                                            <CFormLabel htmlFor="film" className="col-form-label">Film </CFormLabel>
                                        </CCol>
                                        <CCol sm={4}>
                                            <CFormInput type="text" id="Film" name="Film" value={this.state.rgReport != undefined ? this.state.rgReport.Film : ""}
                                                onChange={(event) => this.handleChange(event)} />
                                        </CCol>
                                    </CRow>
                                    <CRow className="mb-3">
                                        <CCol sm={2} className="float-right">
                                            <CFormLabel htmlFor="dateOfTest" className="col-form-label">Date Of Test </CFormLabel>
                                        </CCol>
                                        <CCol sm={4}>
                                            <DatePickerComponent id="DateOfTest" name="DateOfTest" value={this.state.rgReport != undefined ? this.state.rgReport.DateOfTest : ""} format='dd-MM-yyyy'
                                                onChange={(event) => this.handleChange(event)} allowEdit={false}></DatePickerComponent>
                                        </CCol>
                                        {/*
                                        <CCol sm={2} className="float-right">
                                            <CFormLabel htmlFor="shift" className="col-form-label">Shift </CFormLabel>
                                        </CCol>
                                        <CCol sm={4}>
                                            <DropDownListComponent
                                                dataSource={this.state.shifts} fields={EnterRadiographyReport.shiftFields} value={this.state.rgReport.Shift != undefined ? this.state.rgReport.Shift.ID : ""}
                                                change={this.onChangeShift.bind(this)} placeholder="Select a Shift"></DropDownListComponent>
                                        </CCol>*/}
                                    </CRow>
                                    <CRow className="mb-3">
                                        <CCol sm={2} className="float-right">
                                            <CFormLabel htmlFor="reportData" className="col-form-label">Report Date </CFormLabel>
                                        </CCol>
                                        <CCol sm={4}>
                                            <DatePickerComponent id="ReportDate" name="ReportDate" value={this.state.rgReport != undefined ? this.state.rgReport.ReportDate : ""} format='dd-MM-yyyy'
                                                onChange={(event) => this.handleChange(event)} allowEdit={false}></DatePickerComponent>
                                        </CCol>
                                        <CCol sm={2} className="float-right">
                                            <CFormLabel htmlFor="heatNo" className="col-form-label">Heat No </CFormLabel>
                                        </CCol>
                                        <CCol sm={4}>
                                            <CFormInput type="text" id="HeatNo" name="HeatNo" value={this.state.rgReport != undefined ? this.state.rgReport.HeatNo : ""}
                                                onChange={(event) => this.handleChange(event)} onKeyDown={(event) => this.handleKeyDown(event)} />
                                        </CCol>
                                    </CRow>
                                    <CRow className="mb-3">
                                        <CCol sm={2} className="float-right">
                                            <CFormLabel htmlFor="evaluationAsPer" className="col-form-label">Evaluation As Per </CFormLabel>
                                        </CCol>
                                        <CCol sm={4}>
                                            <CFormInput type="text" id="EvaluationAsPer" name="EvaluationAsPer" value={this.state.rgReport != undefined ? this.state.rgReport.EvaluationAsPer : ""}
                                                readOnly plainText />
                                        </CCol>
                                        <CCol sm={2} className="float-right">
                                            <CFormLabel htmlFor="procedureRef" className="col-form-label">Procedure Ref </CFormLabel>
                                        </CCol>
                                        <CCol sm={4}>
                                            {this.state.showProcedureRefDropdown ?
                                                <DropDownListComponent id="cmbProcedureRef"
                                                    dataSource={this.state.procedureRefs} fields={EnterRadiographyReport.procedureRefFields}
                                                    text={this.state.rgReport != undefined ? this.state.rgReport.ProcedureRef : ""}
                                                    change={this.onChangeProcedureRef.bind(this)} placeholder="Select a Procedure Ref"></DropDownListComponent> :
                                                <CFormInput type="text" id="txtProcedureRef" name="ProcedureRef" value={this.state.rgReport != undefined ? this.state.rgReport.ProcedureRef : ""}
                                                    onChange={(event) => this.handleChange(event)} />
                                            }
                                        </CCol>
                                    </CRow>
                                    <CRow className="mb-3">
                                        <CCol sm={2} className="float-right">
                                            <CFormLabel htmlFor="acceptanceAsPer" className="col-form-label">Acceptance As Per </CFormLabel>
                                        </CCol>
                                        <CCol sm={4}>
                                            {this.state.showAcceptanceAsPerDropdown ?
                                                <DropDownListComponent id="cmbAcceptanceAsPer"
                                                    dataSource={this.state.acceptanceAsPer} fields={EnterRadiographyReport.acceptanceAsPerFields}
                                                    text={this.state.rgReport != undefined ? this.state.rgReport.AcceptanceAsPer : ""}
                                                    change={this.onChangeAcceptanceAsPer.bind(this)} placeholder="Select a Acceptance As Per"></DropDownListComponent> :
                                                <CFormInput type="text" id="txtAcceptanceAsPer" name="AcceptanceAsPer" value={this.state.rgReport != undefined ? this.state.rgReport.AcceptanceAsPer : ""}
                                                    onChange={(event) => this.handleChange(event)} />
                                            }
                                        </CCol>
                                        <CCol sm={2} className="float-right">
                                            <CFormLabel htmlFor="specifications" className="col-form-label">Specifications </CFormLabel>
                                        </CCol>
                                        <CCol sm={4}>
                                            {this.state.showSpecificationsDropdown ?
                                                <DropDownListComponent id="cmbSpecifications"
                                                    dataSource={this.state.specifications} fields={EnterRadiographyReport.specificationsFields}
                                                    text={this.state.rgReport != undefined ? this.state.rgReport.Specifications : ""}
                                                    change={this.onChangeSpecification.bind(this)} placeholder="Select a Specification"></DropDownListComponent> :
                                                <CFormInput type="text" id="txtSpecifications" name="Specifications" value={this.state.rgReport != undefined ? this.state.rgReport.Specifications : ""}
                                                    onChange={(event) => this.handleChange(event)} />
                                            }
                                        </CCol>
                                    </CRow>
                                    <CRow className="mb-3">
                                        <CCol sm={2} className="float-right">
                                            <CFormLabel htmlFor="endCustomerName" className="col-form-label">End Customer Name </CFormLabel>
                                        </CCol>
                                        <CCol sm={4}>
                                            <AutoCompleteComponent id="EndCustomerName" name="EndCustomerName" dataSource={this.state.endCustomers}
                                                value={this.state.rgReport != undefined ? this.state.rgReport.EndCustomerName : ""}
                                                change={(event) => this.handleEndCustomerNameChange(event)} />
                                        </CCol>
                                        <CCol sm={2} className="float-right">
                                            <CFormLabel htmlFor="drawingNo" className="col-form-label">Drawing No </CFormLabel>
                                        </CCol>
                                        <CCol sm={4}>
                                            <CFormInput type="text" id="DrawingNo" name="DrawingNo" value={this.state.rgReport != undefined ? this.state.rgReport.DrawingNo : ""}
                                                onChange={(event) => this.handleChange(event)} />
                                        </CCol>
                                    </CRow>
                                    <CRow className="mb-3">
                                        <CCol sm={2} className="float-right">
                                            <CFormLabel htmlFor="viewing" className="col-form-label">Viewing </CFormLabel>
                                        </CCol>
                                        <CCol sm={4}>
                                            <CFormInput type="text" id="Viewing" name="Viewing"
                                                value={this.state.rgReport != undefined ? this.state.rgReport.Viewing : ""} readOnly plainText />
                                        </CCol>
                                        <CCol sm={2} className="float-right">
                                            <CFormLabel htmlFor="status" className="col-form-label">Status </CFormLabel>
                                        </CCol>
                                        <CCol sm={4}>
                                            <CFormInput type="text" id="StatusID" name="StatusID"
                                                value={this.state.rgReport != undefined ? this.state.rgReport.StatusText : ""} readOnly plainText />
                                        </CCol>
                                    </CRow>
                                    <CRow className="mb-3">
                                        <CCol sm={2}>
                                            &nbsp;
                                        </CCol>
                                    </CRow>
                                </div>
                                <div id='dialog-target'>
                                    {
                                        /*<ColumnDirective field='WelderText' editType='dropdownedit' edit={this.welderParams} headerText='Welder' textAlign="Left" />
                                    <ColumnDirective field='WelderID' headerText='Welder' textAlign="Left" visible={false} />
                                    */
                                    }
                                    <CRow className="mb-3">
                                        <GridComponent ref={g => this.grid = g} dataSource={this.state.rgReport.RGReportRows != undefined ? this.state.rgReport.RGReportRows : []} allowPaging={false}
                                            pageSettings={EnterRadiographyReport.pageSettings}
                                            filterSettings={EnterRadiographyReport.filterSettings} beforeBatchSave={this.beforeBatchSave.bind(this)} cellSaved={this.cellSaved.bind(this)}
                                            allowSorting={true} sortSettings={EnterRadiographyReport.sortSettings} allowFiltering={true} cellEdit={this.cellEdit.bind(this)}
                                            editSettings={EnterRadiographyReport.editOptions}
                                            toolbar={this.state.userRole === "Clerk" ? EnterRadiographyReport.toolbarOptionsForClerk : EnterRadiographyReport.toolbarOptions}
                                            beforeBatchAdd={this.beforeBatchAdd.bind(this)} gridLines={"Both"} rowHeight="30"
                                            toolbarClick={this.toolbarClick} rowSelected={this.rowSelected.bind(this)} created={this.load.bind(this)}
                                            batchCancel={this.batchCancel.bind(this)} height="350" allowTextWrap={true} textWrapSettings={{ wrapMode: 'Header' }}>
                                            <ColumnsDirective>
                                                <ColumnDirective field='ID' headerText='ID' textAlign="Right" isPrimaryKey={true} visible={false} />
                                                <ColumnDirective field='SlNo' headerText='SlNo' textAlign="Left" editType='numericedit' format="N" edit={this.numericParams} customAttributes={this.customAttributes} />
                                                <ColumnDirective field='Location' headerText='Location' textAlign="Left" customAttributes={this.customAttributes}/>
                                                <ColumnDirective field='Segment' headerText='Segment' textAlign="Left" customAttributes={this.customAttributes}/>
                                                <ColumnDirective field='ThicknessRange' validationRules={this.thicknessValidationRule} headerText='Thickness' textAlign="Left" customAttributes={this.customAttributes}/>
                                                <ColumnDirective field='EnergyText' editType='dropdownedit' edit={this.energyParams} headerText='Energy' textAlign="Left" customAttributes={this.customAttributes}/>
                                                <ColumnDirective field='EnergyID' headerText='Energy' textAlign="Left" visible={false} />
                                                <ColumnDirective field='SFD' headerText='SFD' textAlign="Left" editType='numericedit' format="N" edit={this.numericParams} customAttributes={this.customAttributes}/>
                                                <ColumnDirective field='Designation' headerText='Designation' textAlign="Left" customAttributes={this.customAttributes}/>
                                                <ColumnDirective field='Sensitivity' headerText='Sensitivity' textAlign="Left" customAttributes={this.customAttributes}/>
                                                <ColumnDirective field='Density' headerText='Density' textAlign="Left" customAttributes={this.customAttributes}/>
                                                <ColumnDirective field='FilmSizeString' editType='dropdownedit' edit={this.filmSizeParams} headerText='Film Size' textAlign="Left" customAttributes={this.customAttributes}/>
                                                <ColumnDirective field='FilmSizeID' headerText='Film Size' textAlign="Left" visible={false} />
                                                <ColumnDirective field='FilmCount' headerText='Film Count' textAlign="Left" editType='numericedit' format="N" edit={this.numericParams} defaultValue={1} customAttributes={this.customAttributes}/>
                                                <ColumnDirective field='Technique' editType='dropdownedit' edit={this.techniqueParams} headerText='Technique' textAlign="Left" customAttributes={this.customAttributes}/>
                                                <ColumnDirective field='Observations' headerText='Observation' textAlign="Left" customAttributes={this.customAttributes}/>
                                                <ColumnDirective field='RemarkText' editType='dropdownedit' edit={this.remarkParams} headerText='Remark' textAlign="Left" width="120" customAttributes={this.customAttributes}/>
                                                <ColumnDirective field='RemarkID' headerText='Remark' textAlign="Left" visible={false} />
                                                <ColumnDirective field='RetakeReasonText' editType='dropdownedit' edit={this.retakeReasonParams} headerText='Retake Reason' width="130" textAlign="Left" customAttributes={this.customAttributes}/>
                                                <ColumnDirective field='RetakeReasonID' headerText='Retake Reason' textAlign="Left" visible={false} />
                                                <ColumnDirective field='TechnicianText' editType='dropdownedit' edit={this.technicianParams} headerText='Technician' textAlign="Left" customAttributes={this.customAttributes}/>
                                                <ColumnDirective field='TechnicianID' headerText='Technician' textAlign="Left" visible={false} />
                                                <ColumnDirective field='RowTypeID' headerText='Row Type' textAlign="Left" visible={false} />
                                                <ColumnDirective field='FPSLNo' headerText='FPSLNo' textAlign="Left" visible={false} />
                                            </ColumnsDirective>
                                            <Inject services={[Sort, Filter, Group, Toolbar, Edit]} />
                                        </GridComponent>
                                    </CRow>
                                    <CRow className="mb-3">
                                        <CCol sm={2} className="float-right">
                                            <CFormLabel htmlFor="totalAreaOfFilmSubmitted" className="col-form-label">Total Area of films Submitted : </CFormLabel>
                                        </CCol>
                                        <CCol sm={2}>
                                            <CFormInput type="text" id="totalArea" value={this.state.totalArea} readOnly plainText />
                                        </CCol>
                                    </CRow>
                                    <CRow className="mb-3">
                                        <CCol sm={4}>
                                            <CTable className="table table-bordered">
                                                <CTableBody>
                                                    {this.state.energyWiseAreas.map((val, key) => {
                                                        return (
                                                            <CTableRow key={key}>
                                                                <CTableDataCell>{val[0]}</CTableDataCell>
                                                                <CTableDataCell>{val[1]}</CTableDataCell>
                                                                <CTableDataCell>{val[2]}</CTableDataCell>
                                                                <CTableDataCell>{val[3]}</CTableDataCell>
                                                            </CTableRow>
                                                        )
                                                    })}
                                                </CTableBody>
                                            </CTable>
                                        </CCol>
                                    </CRow>
                                    <CRow className="mb-3">
                                        <CCol sm={2}>
                                            &nbsp;
                                    </CCol>
                                    </CRow>
                                    <CRow className="mb-3">
                                        <CCol sm={4}>
                                            <CButton type="button" size="sm" color="primary" onClick={this.handleSave}>{this.state.showSpinner && < CSpinner component="span" size="sm" variant="grow" aria-hidden="true" />} Save Report</CButton> <CButton type="button" size="sm" color="danger" onClick={this.handleCancel}><CIcon icon="cil-ban" /> Cancel </CButton>
                                        </CCol>
                                    </CRow>
                                </div>
                                <DialogComponent isModal={true} id='dialog' width='400px' target='#dialog-target' header='Print Address Stickers' visible={false} closeOnEscape={false} showCloseIcon={true}
                                    buttons={this.addressStickerButtons} ref={dialog => this.printAddressStickerInstance = dialog}
                                    position={{ X: 'center', Y: 'center' }} >
                                    <div>{this.addressStickerContent()}</div>
                                </DialogComponent>

                                <DialogComponent isModal={true} id='progressDialog' width='200px' target='#dialog-target' header='Saving the Report' visible={false} closeOnEscape={false} showCloseIcon={false}
                                    ref={dialog => this.progressInstance = dialog}
                                    position={{ X: 'center', Y: 'center' }} >
                                    <div class="d-flex justify-content-center"><CSpinner /></div>
                                </DialogComponent>
                            </div>
                        </CCardBody>
                    </CCard>
                </div>
            );
        }
    }

    //#region Dropdown binding
    async getAllEnergies() {
        const data = await utils.getAPICall('Energy/GetAllEnergies');
        this.setState({ energies: DataUtil.parse.parseJson(data.energies), isLoaded: false });
    }

    async getAllFilmSizes() {
        const data = await utils.getAPICall('FilmSize/GetAllFilmSizes');
        this.setState({ filmSizes: DataUtil.parse.parseJson(data.allFilmSizes), isLoaded: false });
    }

    async getAllTechniques() {
        const data = await utils.getAPICall('EnterRadiographyReport/GetAllTechniques');
        this.setState({ techniques: DataUtil.parse.parseJson(data.allTechniques), isLoaded: false });
    }

    async getAllRemarks() {
        const data = await utils.getAPICall('EnterRadiographyReport/GetAllRemarks');
        this.setState({ remarks: DataUtil.parse.parseJson(data.allRemarks), isLoaded: false });
    }

    async getAllRetakeReasons() {
        this.setState({ retakeReasons: DataUtil.parse.parseJson(await utils.getAllRetakeReasons()), isLoaded: false });
    }

    async getAllTechnicans() {
        const data = await utils.getAPICall('Technician/GetAllTechnicians');
        this.setState({ technicians: DataUtil.parse.parseJson(data.allTechnicians), isLoaded: false });
    }

    async getAllWelders() {
        const data = await utils.getAPICall('Welder/GetAllWelders');
        this.setState({ welders: DataUtil.parse.parseJson(data.allWelders), isLoaded: false });
    }

    async getAllSpecifications() {
        const data = await utils.getAPICall('MasterData/GetAllSpecifications');
        this.setState({ specifications: DataUtil.parse.parseJson(data.allSpecifications), isLoaded: false });
    }

    async getAllAcceptanceAsPer() {
        const data = await utils.getAPICall('MasterData/GetAllAcceptanceAsPer');
        this.setState({ acceptanceAsPer: DataUtil.parse.parseJson(data.allAcceptanceAsPer), isLoaded: false });
    }

    async getAllProcedureReferences() {
        const data = await utils.getAPICall('MasterData/GetAllProcedureReferences');
        this.setState({ procedureRefs: DataUtil.parse.parseJson(data.allProcedureReferences), isLoaded: false });
    }

    async getAllShifts() {
        const data = await utils.getAPICall('EnterRadiographyReport/GetAllShifts');
        this.setState({ shifts: DataUtil.parse.parseJson(data.allShifts), isLoaded: false });
    }

    async getAllCoverages() {
        this.setState({ coverages: await utils.getAllCoverages(), isLoaded: false });
    }

    async getEndCustomerNames() {
        const data = await utils.getAPICall('EnterRadiographyReport/GetEndCustomerNames');
        this.setState({ endCustomers: DataUtil.parse.parseJson(data.endCustomerNames), isLoaded: false });
    }

    async getAllRGReportRowTypes() {
        const data = await utils.getAPICall('EnterRadiographyReport/GetAllRGReportRowTypes');
        this.setState({ reportRowTypes: DataUtil.parse.parseJson(data.allReportRowTypes), isLoaded: false });
    }

    async getAllAddressStickerTemplates() {
        const data = await utils.getAPICall('EnterRadiographyReport/AddressStickerTemplatesList');
        this.setState({ addressStickerTemplates: DataUtil.parse.parseJson(data.addressStickerTemplates), isLoaded: false });
    }
    //#endregion

    async loadEmptyForm() {
        const data = await utils.getAPICall('EnterRadiographyReport/GetNewEmptyRGReport?rgReportId=' + this.state.selectedRGReportId);
        this.setState({ isLoaded: true, rgReport: DataUtil.parse.parseJson(data.rgReport) });

        this.updateEnergyWiseArea();
        this.updateEvaluationAsPer();

        if (this.state.selectedRGReportId === -1) {
            this.setState({ isButtonDisabled: false });
        } else {
            this.setState({ isButtonDisabled: true });
        }

        this.rgReportRows = JSON.parse(JSON.stringify(this.state.rgReport.RGReportRows));
    }

    async getNewRGReport(fpNo, covergaeId, rtNo, isDirectlyReshoot) {
        const data = await utils.getAPICall('EnterRadiographyReport/GetNewRGReport?strFPNo=' + fpNo + '&strCoverage=' + covergaeId.replace("&", "%26").replace("+", "%2B")+ "&rtNo=" + rtNo + "&isDirectlyReshoot=" + isDirectlyReshoot);
        this.setState({ isLoaded: true, rgReport: DataUtil.parse.parseJson(data.rgReport) });

        return data;
    }

    async updateEnergyWiseArea() {
        const data = await utils.postAPICall('EnterRadiographyReport/UpdateEnergyWiseArea', this.state.rgReport.RGReportRows);
        this.setState({ isLoaded: true, energyWiseAreas: DataUtil.parse.parseJson(data.energyWiseAreas), totalArea: data.totalArea });
    }

    async updateSourceBasedOnEnergy() {
        var batchChanges = this.grid.element.ej2_instances[0].getBatchChanges();
        await this.setStateSync({
            rgReport: {
                ...this.state.rgReport, Added: batchChanges.addedRecords, Changed: batchChanges.changedRecords,
                Deleted: batchChanges.deletedRecords
            }
        })

        this.state.rgReport.IsFilmSizeInCms = this.state.selectedIsDirectlyReshoot;
        const data = await utils.postAPICall('EnterRadiographyReport/UpdateSourceBasedOnEnergy', this.state.rgReport);
        if (data.rgReportViewModel != undefined) {
            this.setState({
                rgReport: {
                    ...this.state.rgReport, Source: data.rgReportViewModel.Source, SourceSize: data.rgReportViewModel.SourceSize,
                    LeadScreen: data.rgReportViewModel.LeadScreen, LeadScreenBack: data.rgReportViewModel.LeadScreenBack
                }
            });
        }
    }

    updateDropdowns() {
        //Procedure Refs
        if (this.state.procedureRefs != undefined && this.state.procedureRefs.length > 0) {
            if (this.state.rgReport != undefined && this.state.rgReport.ProcedureRef != undefined) {
                if (this.state.procedureRefs.some(procedureRef => procedureRef.value === this.state.rgReport.ProcedureRef)) {
                    this.setState({ showProcedureRefDropdown: true });
                } else {
                    this.setState({ showProcedureRefDropdown: false });
                }
            } else {
                this.setState({ showProcedureRefDropdown: true });
            }
        } else {
            this.setState({ showProcedureRefDropdown: true });
        }

        //Acceptance As Per
        if (this.state.acceptanceAsPer != undefined && this.state.acceptanceAsPer.length > 0) {
            if (this.state.rgReport != undefined && this.state.rgReport.AcceptanceAsPer != undefined) {
                if (this.state.acceptanceAsPer.some(acceptance => acceptance.value === this.state.rgReport.AcceptanceAsPer)) {
                    this.setState({ showAcceptanceAsPerDropdown: true });
                } else {
                    this.setState({ showAcceptanceAsPerDropdown: false });
                }
            } else {
                this.setState({ showAcceptanceAsPerDropdown: true });
            }
        } else {
            this.setState({ showAcceptanceAsPerDropdown: true });
        }

        //Specifications
        if (this.state.specifications != undefined && this.state.specifications.length > 0) {
            if (this.state.rgReport != undefined && this.state.rgReport.Specifications != undefined) {
                if (this.state.specifications.some(specification => specification.value === this.state.rgReport.Specifications)) {
                    this.setState({ showSpecificationsDropdown: true });
                } else {
                    this.setState({ showSpecificationsDropdown: false });
                }
            } else {
                this.setState({ showSpecificationsDropdown: true });
            }
        } else {
            this.setState({ showSpecificationsDropdown: true });
        }
    }

    async updateRGReport(rgReport) {
        rgReport.DateOfTest = utils.getAPIFormattedDateWithDateFormat(rgReport.DateOfTest);
        rgReport.ReportDate = utils.getAPIFormattedDateWithDateFormat(rgReport.ReportDate);
        return await utils.postAPICall('EnterRadiographyReport/UpdateRGReport', rgReport);
    }

    async updateEvaluationAsPer() {
        var batchChanges = this.grid.element.ej2_instances[0].getBatchChanges();
        await this.setStateSync({
            rgReport: {
                ...this.state.rgReport, Added: batchChanges.addedRecords, Changed: batchChanges.changedRecords,
                Deleted: batchChanges.deletedRecords
            }
        });

        const data = await utils.postAPICall('EnterRadiographyReport/UpdateEvaluationAsPer', this.state.rgReport);
        if (data.rgReportViewModel != undefined) {
            this.setState({ rgReport: { ...this.state.rgReport, EvaluationAsPer: data.rgReportViewModel.EvaluationAsPer } });
        }
    }

    async validateBeforeUpdatingTheReport() {
        var batchChanges = this.grid.getBatchChanges();
        await this.setStateSync({
            rgReport: {
                ...this.state.rgReport, Added: batchChanges.addedRecords, Changed: batchChanges.changedRecords,
                Deleted: batchChanges.deletedRecords
            }
        });

        const data = await utils.postAPICall('EnterRadiographyReport/ValidateBeforeUpdatingTheReport', this.state.rgReport);
        if (data.rgReportViewModel != undefined) {
            this.setState({ rgReport: { ...this.state.rgReport, StatusID: data.rgReportViewModel.StatusID, Viewing: data.rgReportViewModel.Viewing } });
        }

        return data;
    }

    setStateSync(state) {
        return new Promise(resolve => {
            this.setState(state, resolve)
        })
    }

    async updatedReportStatus() {
        const data = await utils.postAPICall('EnterRadiographyReport/UpdatedReportStatus', this.state.rgReport);
        if (data.rgReportViewModel != undefined) {
            this.setState({ rgReport: { ...this.state.rgReport, StatusText: data.rgReportViewModel.StatusText } });
        }
    }

    createFirstRow(args) {
        if (args != null && args != undefined) {
            args.defaultData.Density = null;
            args.defaultData.Designation = null;
            args.defaultData.EnergyID = 0;
            args.defaultData.EnergyText = null;
            args.defaultData.FPSLNo = this.getNextSerialNumber();
            args.defaultData.FilmCount = 1;
            args.defaultData.FilmSizeID = 0;
            args.defaultData.FilmSizeString = null;
            args.defaultData.ID = 0;
            args.defaultData.Location = null;
            args.defaultData.Observations = null;
            args.defaultData.RemarkID = 0;
            args.defaultData.RemarkText = null;
            args.defaultData.RetakeReasonID = 0;
            args.defaultData.RetakeReasonText = null;
            args.defaultData.RowTypeID = this.state.reportRowTypes.filter(reportRowType => reportRowType.Value === "FRESH")[0].ID;
            args.defaultData.SFD = 0;
            args.defaultData.Segment = null;
            args.defaultData.Sensitivity = null;
            args.defaultData.SlNo = this.getNextSerialNumber();
            args.defaultData.TechnicianText = null;
            args.defaultData.TechnicianID = 0;
            args.defaultData.Technique = null;
            args.defaultData.ThicknessRange = null;
            args.defaultData.WelderID = 0;
            args.defaultData.WelderText = null;
        }
    }

    getNextSerialNumber() {
        if (this.state.rgReport.RGReportRows.length > 0 || this.grid.getBatchChanges().changedRecords.length > 0 || this.grid.getBatchChanges().addedRecords.length > 0) {
            var maxSLNoFromRGReportRows = 0;
            if (this.state.rgReport.RGReportRows.length > 0 && this.grid.getBatchChanges().changedRecords.length > 0) {
                var localRGReportRows = JSON.parse(JSON.stringify(this.state.rgReport.RGReportRows));
                this.grid.getBatchChanges().changedRecords.forEach((item) => {
                    if (item.ID !== undefined) {
                        localRGReportRows = localRGReportRows.filter(row => row.ID !== item.ID);
                    }
                });

                maxSLNoFromRGReportRows = localRGReportRows.length > 0 ? Math.max.apply(Math, localRGReportRows.map(function (o) { return o.SlNo + 1; })) : 0;
            } else {
                maxSLNoFromRGReportRows = this.state.rgReport.RGReportRows.length > 0 ? Math.max.apply(Math, this.state.rgReport.RGReportRows.map(function (o) { return o.SlNo + 1; })) : 0;
            }

            var maxSLNoFromChangedGridRows = this.grid.getBatchChanges().changedRecords.length > 0 ? Math.max.apply(Math, this.grid.getBatchChanges().changedRecords.map(function (o) { return o.SlNo + 1; })) : 0;
            var maxSLNoFromAddedGridRows = this.grid.getBatchChanges().addedRecords.length > 0 ? Math.max.apply(Math, this.grid.getBatchChanges().addedRecords.map(function (o) { return o.SlNo + 1; })) : 0;

            return Math.max.apply(Math, [maxSLNoFromRGReportRows, maxSLNoFromChangedGridRows, maxSLNoFromAddedGridRows]);
        }
        else {
            return 1;
        }
    }

    getUpdatedSelectedRow() {
        var selectedRowData = JSON.parse(JSON.stringify(this.state.selectedRowData));

        if (this.state.rgReport.RGReportRows.length > 0 && this.grid.getBatchChanges().changedRecords.length > 0) {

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
        if (this.state.rgReport.RGReportRows.length > 0 || this.grid.getBatchChanges().changedRecords.length > 0 || this.grid.getBatchChanges().addedRecords.length > 0) {
            var localRGReportRows = new Array(), finalRGReportRows = new Array();
            if (this.state.rgReport.RGReportRows.length > 0) {
                localRGReportRows = JSON.parse(JSON.stringify(this.state.rgReport.RGReportRows));
            }

            if (this.state.rgReport.RGReportRows.length > 0 && this.grid.getBatchChanges().changedRecords.length > 0) {
                this.grid.getBatchChanges().changedRecords.forEach((item) => {
                    if (item.ID !== undefined) {
                        localRGReportRows = localRGReportRows.filter(row => row.ID !== item.ID);
                    }
                });
            }

            finalRGReportRows = [...localRGReportRows, ...this.grid.getBatchChanges().changedRecords, ...this.grid.getBatchChanges().addedRecords];

            for (let item of finalRGReportRows) {
                //sl no should be unique
                var duplicateRow = finalRGReportRows.filter(row => row.SlNo === item.SlNo && row !== item);
                if (duplicateRow.length > 0) {
                    toast.error("Sl no " + item.SlNo + " has been repeated twice, Correct this before saving");
                    validGrid = false;
                    return validGrid;
                }

                //Location + segment uniqueness validation validation
                var conflictingRow = finalRGReportRows.filter(p => p.SlNo !== item.SlNo && p.Location === item.Location && p.Segment === item.Segment);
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

export default EnterRadiographyReport;