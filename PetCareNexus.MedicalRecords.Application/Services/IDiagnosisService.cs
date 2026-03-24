// ============================================================================
// Author: Hemant Vijay
// Last Updated: Tuesday, 23-Dec-2025
// Description: Service interface for diagnosis business logic
//
// This code is part of a practice project based on the '.NET Microservices for
// Azure Developers' course by Rodrigo Díaz Concha on LinkedIn Learning.
// ============================================================================

using PetCareNexus.MedicalRecords.Application.DTOs;

namespace PetCareNexus.MedicalRecords.Application.Services;

/// <summary>
/// Interface defining business logic operations for diagnoses.
/// This is the contract that defines what operations we can perform on diagnosis data.
/// </summary>
public interface IDiagnosisService
{
    Task<DiagnosisDto?> GetByIdAsync(Guid id);
    Task<IEnumerable<DiagnosisDto>> GetAllAsync();
    Task<IEnumerable<DiagnosisDto>> GetByExaminationIdAsync(Guid examinationId);
    Task<DiagnosisDto> CreateAsync(CreateDiagnosisDto createDto);
    Task<DiagnosisDto> UpdateAsync(Guid id, UpdateDiagnosisDto updateDto);
    Task DeleteAsync(Guid id);
}
