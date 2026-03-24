// ============================================================================
// Author: Hemant Vijay
// Last Updated: Tuesday, 23-Dec-2025
// Description: Treatment plan entity representing ongoing care plans
//
// This code is part of a practice project based on the '.NET Microservices for
// Azure Developers' course by Rodrigo Díaz Concha on LinkedIn Learning.
// ============================================================================

using PetCareNexus.Shared.Common;

namespace PetCareNexus.MedicalRecords.Domain.Entities;

/// <summary>
/// Represents a treatment plan for ongoing pet care.
/// Treatment plans go beyond just medications and include all aspects of care.
/// They outline what needs to be done, when, and how to monitor progress.
/// </summary>
public class TreatmentPlan : BaseEntity
{
    /// <summary>
    /// Reference to the examination where this treatment plan was created.
    /// Links back to the Examination record.
    /// </summary>
    public Guid ExaminationId { get; set; }

    /// <summary>
    /// Detailed description of the treatment plan.
    /// Includes all interventions, lifestyle changes, diet modifications, etc.
    /// Example: "Weight reduction program: reduce food by 20%, increase exercise to 30 min daily, recheck in 4 weeks"
    /// </summary>
    public string TreatmentDescription { get; set; } = string.Empty;

    /// <summary>
    /// When this treatment plan should begin.
    /// May be different from the examination date if treatment is scheduled for the future.
    /// </summary>
    public DateTime? StartDate { get; set; }

    /// <summary>
    /// When this treatment plan should end or needs reevaluation.
    /// Null for ongoing plans without a defined end date.
    /// </summary>
    public DateTime? EndDate { get; set; }

    /// <summary>
    /// The current status of the treatment plan.
    /// Example: Active (currently following plan), Completed (plan finished), Cancelled (plan discontinued)
    /// </summary>
    public string Status { get; set; } = "Active";

    /// <summary>
    /// Notes about progress, changes to the plan, or outcomes.
    /// Updated over time as the pet progresses through treatment.
    /// Example: "Week 2: Lost 2 lbs, tolerating diet well, continue plan"
    /// </summary>
    public string? ProgressNotes { get; set; }

    /// <summary>
    /// When to next review this treatment plan.
    /// Helps schedule follow-up appointments and ensures plans don't run indefinitely without review.
    /// </summary>
    public DateTime? NextReviewDate { get; set; }

    /// <summary>
    /// Navigation property back to the examination.
    /// Allows Entity Framework to load the examination when needed.
    /// </summary>
    public virtual Examination? Examination { get; set; }
}
