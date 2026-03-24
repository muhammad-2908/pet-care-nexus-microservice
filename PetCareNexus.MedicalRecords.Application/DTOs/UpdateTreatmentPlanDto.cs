// ============================================================================
// Author: Hemant Vijay
// Last Updated: Tuesday, 23-Dec-2025
// Description: DTO for updating an existing treatment plan
//
// This code is part of a practice project based on the '.NET Microservices for
// Azure Developers' course by Rodrigo Díaz Concha on LinkedIn Learning.
// ============================================================================

namespace PetCareNexus.MedicalRecords.Application.DTOs;

/// <summary>
/// Data transfer object for updating an existing treatment plan.
/// This contains fields that can be updated after a treatment plan is created.
/// The examination reference cannot be changed.
/// </summary>
public class UpdateTreatmentPlanDto
{
    /// <summary>
    /// Detailed description of the treatment plan (required)
    /// </summary>
    public string TreatmentDescription { get; set; } = string.Empty;

    /// <summary>
    /// When the treatment plan should begin (optional)
    /// </summary>
    public DateTime? StartDate { get; set; }

    /// <summary>
    /// When the treatment plan should end (optional)
    /// </summary>
    public DateTime? EndDate { get; set; }

    /// <summary>
    /// Current status of the treatment plan (required)
    /// </summary>
    public string Status { get; set; } = "Active";

    /// <summary>
    /// Notes about progress and outcomes (optional)
    /// </summary>
    public string? ProgressNotes { get; set; }

    /// <summary>
    /// When to next review this treatment plan (optional)
    /// </summary>
    public DateTime? NextReviewDate { get; set; }
}
