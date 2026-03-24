// ============================================================================
// Author: Hemant Vijay
// Last Updated: Tuesday, 23-Dec-2025
// Description: DTO for creating a new diagnosis
//
// This code is part of a practice project based on the '.NET Microservices for
// Azure Developers' course by Rodrigo Díaz Concha on LinkedIn Learning.
// ============================================================================

namespace PetCareNexus.MedicalRecords.Application.DTOs;

/// <summary>
/// Data transfer object for creating a new diagnosis.
/// This contains only the fields that the client needs to provide when creating a diagnosis.
/// Fields like ID and timestamps are generated automatically.
/// </summary>
public class CreateDiagnosisDto
{
    /// <summary>
    /// Reference to the examination (required)
    /// </summary>
    public Guid ExaminationId { get; set; }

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
