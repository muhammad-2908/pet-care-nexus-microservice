// ============================================================================
// Author: Hemant Vijay
// Last Updated: Tuesday, 23-Dec-2025
// Description: Data Transfer Object for Diagnosis entity
//
// This code is part of a practice project based on the '.NET Microservices for
// Azure Developers' course by Rodrigo Díaz Concha on LinkedIn Learning.
// ============================================================================

namespace PetCareNexus.MedicalRecords.Application.DTOs;

/// <summary>
/// Data transfer object for returning diagnosis information.
/// This is what gets sent to the client (web browser, mobile app, etc.)
/// It contains all the information we want to share about a diagnosis.
/// </summary>
public class DiagnosisDto
{
    /// <summary>
    /// Unique identifier for the diagnosis
    /// </summary>
    public Guid Id { get; set; }

    /// <summary>
    /// Reference to the examination
    /// </summary>
    public Guid ExaminationId { get; set; }

    /// <summary>
    /// Medical code for the diagnosis (optional)
    /// </summary>
    public string? DiagnosisCode { get; set; }

    /// <summary>
    /// Human-readable description of the diagnosis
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

    /// <summary>
    /// When this diagnosis record was created
    /// </summary>
    public DateTime CreatedDate { get; set; }

    /// <summary>
    /// When this diagnosis record was last updated (optional)
    /// </summary>
    public DateTime? UpdatedDate { get; set; }
}
