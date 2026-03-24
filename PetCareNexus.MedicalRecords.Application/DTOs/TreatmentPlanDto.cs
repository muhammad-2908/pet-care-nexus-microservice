// ============================================================================
// Author: Hemant Vijay
// Last Updated: Tuesday, 23-Dec-2025
// Description: Data Transfer Object for TreatmentPlan entity
//
// This code is part of a practice project based on the '.NET Microservices for
// Azure Developers' course by Rodrigo Díaz Concha on LinkedIn Learning.
// ============================================================================

namespace PetCareNexus.MedicalRecords.Application.DTOs;

/// <summary>
/// Data transfer object for returning treatment plan information.
/// This is what gets sent to the client (web browser, mobile app, etc.)
/// It contains all the information we want to share about a treatment plan.
/// </summary>
public class TreatmentPlanDto
{
    /// <summary>
    /// Unique identifier for the treatment plan
    /// </summary>
    public Guid Id { get; set; }

    /// <summary>
    /// Reference to the examination
    /// </summary>
    public Guid ExaminationId { get; set; }

    /// <summary>
    /// Detailed description of the treatment plan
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
    /// Current status of the treatment plan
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

    /// <summary>
    /// When this treatment plan record was created
    /// </summary>
    public DateTime CreatedDate { get; set; }

    /// <summary>
    /// When this treatment plan record was last updated (optional)
    /// </summary>
    public DateTime? UpdatedDate { get; set; }
}
