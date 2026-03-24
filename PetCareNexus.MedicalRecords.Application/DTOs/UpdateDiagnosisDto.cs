// ============================================================================
// Author: Hemant Vijay
// Last Updated: Tuesday, 23-Dec-2025
// Description: DTO for updating an existing diagnosis
//
// This code is part of a practice project based on the '.NET Microservices for
// Azure Developers' course by Rodrigo Díaz Concha on LinkedIn Learning.
// ============================================================================

namespace PetCareNexus.MedicalRecords.Application.DTOs;

/// <summary>
/// Data transfer object for updating an existing diagnosis.
/// This contains fields that can be updated after a diagnosis is created.
/// The examination reference cannot be changed.
/// </summary>
public class UpdateDiagnosisDto
{
    /// <summary>
    /// Medical code for the diagnosis (optional)
    /// </summary>
    public string? DiagnosisCode { get; set; }

    /// <summary>
    /// Human-readable description of the diagnosis (required)
    /// </summary>
    public string DiagnosisDescription { get; set; } = string.Empty;

    /// <summary>
    /// Severity of the condition (optional)
    /// </summary>
    public string? Severity { get; set; }

    /// <summary>
    /// Additional notes (optional)
    /// </summary>
    public string? Notes { get; set; }
}
