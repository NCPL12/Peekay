using AutoMapper;
using Gama_Model.ViewModel;
using Gama_WebAPI.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Gama_WebAPI.Mappings
{
    public class AutoMapperProfile: Profile
    {
        public AutoMapperProfile()
        {
            CreateMap<CompanyViewModel, Company>();
            CreateMap<Company, CompanyViewModel>();
            CreateMap<Foundry, FoundryViewModel>();
            CreateMap<FoundryViewModel, Foundry>();
            CreateMap<Coverage, CoverageViewModel>();
            CreateMap<CoverageViewModel, Coverage>();
            CreateMap<AcceptanceAsPer, AcceptanceAsPerViewModel>();
            CreateMap<AcceptanceAsPerViewModel, AcceptanceAsPer>();
            CreateMap<Customer, CustomerViewModel>();
            CreateMap<CustomerViewModel, Customer>();
            CreateMap<Energy, EnergyViewModel>();
            CreateMap<EnergyViewModel, Energy>();
            CreateMap<FilmSize, FilmSizeViewModel>();
            CreateMap<FilmSizeViewModel, FilmSize>();
            CreateMap<Observation, ObservationViewModel>();
            CreateMap<ObservationViewModel, Observation>();
            CreateMap<ProcedureReference, ProcedureReferenceViewModel>();
            CreateMap<ProcedureReferenceViewModel, ProcedureReference>();
            CreateMap<RetakeReason, RetakeReasonViewModel>();
            CreateMap<RetakeReasonViewModel, RetakeReason>();
            CreateMap<Specification, SpecificationViewModel>();
            CreateMap<SpecificationViewModel, Specification>();
            CreateMap<ThicknessRangeForEnergy, ThicknessRangeForEnergyViewModel>();
            CreateMap<ThicknessRangeForEnergyViewModel, ThicknessRangeForEnergy>();
            CreateMap<Welder, WelderViewModel>();
            CreateMap<WelderViewModel, Welder>();
            CreateMap<Technician, TechnicianViewModel>();
            CreateMap<TechnicianViewModel, Technician>();
            CreateMap<Change, ChangeViewModel>();
            CreateMap<ChangeViewModel, Change>();
            CreateMap<RGReport, RGReportViewModel>();
            CreateMap<RGReportViewModel, RGReport>();
            CreateMap<RGReportRow, RGReportRowViewModel>();
            CreateMap<RGReportRowViewModel, RGReportRow>();
            CreateMap<FixedPattern, FixedPatternViewModel>();
            CreateMap<FixedPatternViewModel, FixedPattern>();            
            CreateMap<Shift, ShiftViewModel>();
            CreateMap<ShiftViewModel, Shift>();
            CreateMap<RGStatus, RGStatusViewModel>();
            CreateMap<RGStatusViewModel, RGStatus>();
            CreateMap<FilmTransaction, FilmTransactionViewModel>();
            CreateMap<FilmTransactionViewModel, FilmTransaction>();
            CreateMap<Direction, DirectionViewModel>();
            CreateMap<DirectionViewModel, Direction>();
            CreateMap<FixedPatternTemplate, FixedPatternTemplateViewModel>();
            CreateMap<FixedPatternTemplateViewModel, FixedPatternTemplate>();
            CreateMap<FPTemplateRow, FPTemplateRowViewModel>();
            CreateMap<FPTemplateRowViewModel, FPTemplateRow>();
            CreateMap<Shift, ShiftViewModel>();
            CreateMap<ShiftViewModel, Shift>();
            CreateMap<Remark, RemarkViewModel>();
            CreateMap<RemarkViewModel, Remark>();
            CreateMap<RGReportRowType, RGReportRowTypeViewModel>();
            CreateMap<RGReportRowTypeViewModel, RGReportRowType>();
            CreateMap<UploadedFile, UploadedFileViewModel>();
            CreateMap<UploadedFileViewModel, UploadedFile>();
            CreateMap<FinalRTReport, FinalRTReportViewModel>();
            CreateMap<FinalRTReportViewModel, FinalRTReport>();
            CreateMap<FinalRTReportRow, FinalRTReportRowViewModel>();
            CreateMap<FinalRTReportRowViewModel, FinalRTReportRow>();
            CreateMap<UserViewModel, User>();
            CreateMap<User, UserViewModel>();
            CreateMap<Role, RoleViewModel>();
            CreateMap<RoleViewModel, Role>();
            CreateMap<UserRoleMapping, UserRoleMappingViewModel>();
            CreateMap<UserRoleMappingViewModel, UserRoleMapping>();
        }
    }
}
