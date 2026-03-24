// ============================================================================
// Author: Hemant Vijay
// Last Updated: Tuesday, 23-Dec-2025
// Description: Service interface for treatment plan business logic
//
// This code is part of a practice project based on the '.NET Microservices for
// Azure Developers' course by Rodrigo Díaz Concha on LinkedIn Learning.
// ============================================================================

using PetCareNexus.MedicalRecords.Application.DTOs;

namespace PetCareNexus.MedicalRecords.Application.Services;

/// <summary>
/// Interface defining business logic operations for treatment plans.
/// This is the contract that defines what operations we can perform on treatment plan data.
/// </summary>
public interface ITreatmentPlanService
{
    Task<TreatmentPlanDto?> GetByIdAsync(Guid id);
    Task<IEnumerable<TreatmentPlanDto>> GetAllAsync();
    Task<IEnumerable<TreatmentPlanDto>> GetByExaminationIdAsync(Guid examinationId);
    Task<IEnumerable<TreatmentPlanDto>> GetByStatusAsync(string status);
    Task<TreatmentPlanDto> CreateAsync(CreateTreatmentPlanDto createDto);
    Task<TreatmentPlanDto> UpdateAsync(Guid id, UpdateTreatmentPlanDto updateDto);
    Task DeleteAsync(Guid id);
}
