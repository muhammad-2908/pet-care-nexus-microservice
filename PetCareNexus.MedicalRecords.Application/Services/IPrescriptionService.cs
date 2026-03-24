// ============================================================================
// Author: Hemant Vijay
// Last Updated: Tuesday, 23-Dec-2025
// Description: Service interface for prescription business logic
//
// This code is part of a practice project based on the '.NET Microservices for
// Azure Developers' course by Rodrigo Díaz Concha on LinkedIn Learning.
// ============================================================================

using PetCareNexus.MedicalRecords.Application.DTOs;

namespace PetCareNexus.MedicalRecords.Application.Services;

/// <summary>
/// Interface defining business logic operations for prescriptions.
/// This is the contract that defines what operations we can perform on prescription data.
/// </summary>
public interface IPrescriptionService
{
    Task<PrescriptionDto?> GetByIdAsync(Guid id);
    Task<IEnumerable<PrescriptionDto>> GetAllAsync();
    Task<IEnumerable<PrescriptionDto>> GetByExaminationIdAsync(Guid examinationId);
    Task<IEnumerable<PrescriptionDto>> GetByStatusAsync(string status);
    Task<PrescriptionDto> CreateAsync(CreatePrescriptionDto createDto);
    Task<PrescriptionDto> UpdateAsync(Guid id, UpdatePrescriptionDto updateDto);
    Task DeleteAsync(Guid id);
}
