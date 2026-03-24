// ============================================================================
// Author: Hemant Vijay
// Last Updated: Tuesday, 23-Dec-2025
// Description: AutoMapper profile for MedicalRecords entity mappings
//
// This code is part of a practice project based on the '.NET Microservices for
// Azure Developers' course by Rodrigo Díaz Concha on LinkedIn Learning.
// ============================================================================

using AutoMapper;
using PetCareNexus.MedicalRecords.Application.DTOs;
using PetCareNexus.MedicalRecords.Domain.Entities;

namespace PetCareNexus.MedicalRecords.Application.Mapping;

/// <summary>
/// AutoMapper configuration for mapping between MedicalRecords entities and DTOs.
/// This defines how to convert database entities to DTOs (for sending to clients)
/// and DTOs to entities (for saving to database).
/// Think of it as a translator between our internal objects and external data formats.
/// </summary>
public class MappingProfile : Profile
{
    /// <summary>
    /// Configures all mappings for MedicalRecords-related objects.
    /// </summary>
    public MappingProfile()
    {
        // ===== EXAMINATION MAPPINGS =====

        // Mapping from Examination entity to ExaminationDto (for reading data)
        CreateMap<Examination, ExaminationDto>();

        // Mapping from CreateExaminationDto to Examination entity (for creating new examinations)
        CreateMap<CreateExaminationDto, Examination>()
            .ForMember(dest => dest.Id, opt => opt.Ignore()) // ID is auto-generated
            .ForMember(dest => dest.Diagnoses, opt => opt.Ignore()) // Collections handled separately
            .ForMember(dest => dest.Prescriptions, opt => opt.Ignore())
            .ForMember(dest => dest.TreatmentPlans, opt => opt.Ignore())
            .ForMember(dest => dest.CreatedDate, opt => opt.Ignore()) // Set by DbContext
            .ForMember(dest => dest.UpdatedDate, opt => opt.Ignore())
            .ForMember(dest => dest.CreatedBy, opt => opt.Ignore())
            .ForMember(dest => dest.UpdatedBy, opt => opt.Ignore());

        // Mapping from UpdateExaminationDto to Examination entity (for updating existing examinations)
        CreateMap<UpdateExaminationDto, Examination>()
            .ForMember(dest => dest.Id, opt => opt.Ignore()) // Don't change ID
            .ForMember(dest => dest.AppointmentId, opt => opt.Ignore()) // Don't change appointment reference
            .ForMember(dest => dest.PetId, opt => opt.Ignore()) // Don't change pet reference
            .ForMember(dest => dest.VeterinarianId, opt => opt.Ignore()) // Don't change veterinarian reference
            .ForMember(dest => dest.Diagnoses, opt => opt.Ignore()) // Collections handled separately
            .ForMember(dest => dest.Prescriptions, opt => opt.Ignore())
            .ForMember(dest => dest.TreatmentPlans, opt => opt.Ignore())
            .ForMember(dest => dest.CreatedDate, opt => opt.Ignore()) // Don't change creation date
            .ForMember(dest => dest.UpdatedDate, opt => opt.Ignore()) // Set by DbContext
            .ForMember(dest => dest.CreatedBy, opt => opt.Ignore()) // Don't change creator
            .ForMember(dest => dest.UpdatedBy, opt => opt.Ignore()); // Set by service if needed

        // ===== DIAGNOSIS MAPPINGS =====

        // Mapping from Diagnosis entity to DiagnosisDto (for reading data)
        CreateMap<Diagnosis, DiagnosisDto>();

        // Mapping from CreateDiagnosisDto to Diagnosis entity (for creating new diagnoses)
        CreateMap<CreateDiagnosisDto, Diagnosis>()
            .ForMember(dest => dest.Id, opt => opt.Ignore()) // ID is auto-generated
            .ForMember(dest => dest.Examination, opt => opt.Ignore()) // Navigation property
            .ForMember(dest => dest.CreatedDate, opt => opt.Ignore()) // Set by DbContext
            .ForMember(dest => dest.UpdatedDate, opt => opt.Ignore())
            .ForMember(dest => dest.CreatedBy, opt => opt.Ignore())
            .ForMember(dest => dest.UpdatedBy, opt => opt.Ignore());

        // Mapping from UpdateDiagnosisDto to Diagnosis entity (for updating existing diagnoses)
        CreateMap<UpdateDiagnosisDto, Diagnosis>()
            .ForMember(dest => dest.Id, opt => opt.Ignore()) // Don't change ID
            .ForMember(dest => dest.ExaminationId, opt => opt.Ignore()) // Don't change examination reference
            .ForMember(dest => dest.Examination, opt => opt.Ignore()) // Navigation property
            .ForMember(dest => dest.CreatedDate, opt => opt.Ignore()) // Don't change creation date
            .ForMember(dest => dest.UpdatedDate, opt => opt.Ignore()) // Set by DbContext
            .ForMember(dest => dest.CreatedBy, opt => opt.Ignore()) // Don't change creator
            .ForMember(dest => dest.UpdatedBy, opt => opt.Ignore()); // Set by service if needed

        // ===== PRESCRIPTION MAPPINGS =====

        // Mapping from Prescription entity to PrescriptionDto (for reading data)
        CreateMap<Prescription, PrescriptionDto>();

        // Mapping from CreatePrescriptionDto to Prescription entity (for creating new prescriptions)
        CreateMap<CreatePrescriptionDto, Prescription>()
            .ForMember(dest => dest.Id, opt => opt.Ignore()) // ID is auto-generated
            .ForMember(dest => dest.Status, opt => opt.MapFrom(src => "Active")) // Default status
            .ForMember(dest => dest.Examination, opt => opt.Ignore()) // Navigation property
            .ForMember(dest => dest.CreatedDate, opt => opt.Ignore()) // Set by DbContext
            .ForMember(dest => dest.UpdatedDate, opt => opt.Ignore())
            .ForMember(dest => dest.CreatedBy, opt => opt.Ignore())
            .ForMember(dest => dest.UpdatedBy, opt => opt.Ignore());

        // Mapping from UpdatePrescriptionDto to Prescription entity (for updating existing prescriptions)
        CreateMap<UpdatePrescriptionDto, Prescription>()
            .ForMember(dest => dest.Id, opt => opt.Ignore()) // Don't change ID
            .ForMember(dest => dest.ExaminationId, opt => opt.Ignore()) // Don't change examination reference
            .ForMember(dest => dest.MedicationName, opt => opt.Ignore()) // Don't change medication name
            .ForMember(dest => dest.PrescribedDate, opt => opt.Ignore()) // Don't change prescribed date
            .ForMember(dest => dest.Examination, opt => opt.Ignore()) // Navigation property
            .ForMember(dest => dest.CreatedDate, opt => opt.Ignore()) // Don't change creation date
            .ForMember(dest => dest.UpdatedDate, opt => opt.Ignore()) // Set by DbContext
            .ForMember(dest => dest.CreatedBy, opt => opt.Ignore()) // Don't change creator
            .ForMember(dest => dest.UpdatedBy, opt => opt.Ignore()); // Set by service if needed

        // ===== TREATMENT PLAN MAPPINGS =====

        // Mapping from TreatmentPlan entity to TreatmentPlanDto (for reading data)
        CreateMap<TreatmentPlan, TreatmentPlanDto>();

        // Mapping from CreateTreatmentPlanDto to TreatmentPlan entity (for creating new treatment plans)
        CreateMap<CreateTreatmentPlanDto, TreatmentPlan>()
            .ForMember(dest => dest.Id, opt => opt.Ignore()) // ID is auto-generated
            .ForMember(dest => dest.Status, opt => opt.MapFrom(src => "Active")) // Default status
            .ForMember(dest => dest.Examination, opt => opt.Ignore()) // Navigation property
            .ForMember(dest => dest.CreatedDate, opt => opt.Ignore()) // Set by DbContext
            .ForMember(dest => dest.UpdatedDate, opt => opt.Ignore())
            .ForMember(dest => dest.CreatedBy, opt => opt.Ignore())
            .ForMember(dest => dest.UpdatedBy, opt => opt.Ignore());

        // Mapping from UpdateTreatmentPlanDto to TreatmentPlan entity (for updating existing treatment plans)
        CreateMap<UpdateTreatmentPlanDto, TreatmentPlan>()
            .ForMember(dest => dest.Id, opt => opt.Ignore()) // Don't change ID
            .ForMember(dest => dest.ExaminationId, opt => opt.Ignore()) // Don't change examination reference
            .ForMember(dest => dest.Examination, opt => opt.Ignore()) // Navigation property
            .ForMember(dest => dest.CreatedDate, opt => opt.Ignore()) // Don't change creation date
            .ForMember(dest => dest.UpdatedDate, opt => opt.Ignore()) // Set by DbContext
            .ForMember(dest => dest.CreatedBy, opt => opt.Ignore()) // Don't change creator
            .ForMember(dest => dest.UpdatedBy, opt => opt.Ignore()); // Set by service if needed
    }
}
