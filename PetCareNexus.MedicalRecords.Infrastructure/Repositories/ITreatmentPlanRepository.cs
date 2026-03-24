// ============================================================================
// Author: Hemant Vijay
// Last Updated: Tuesday, 23-Dec-2025
// Description: Repository interface for TreatmentPlan entity data access
//
// This code is part of a practice project based on the '.NET Microservices for
// Azure Developers' course by Rodrigo Díaz Concha on LinkedIn Learning.
// ============================================================================

using PetCareNexus.MedicalRecords.Domain.Entities;

namespace PetCareNexus.MedicalRecords.Infrastructure.Repositories;

/// <summary>
/// Interface defining all data access operations for treatment plans.
/// This contract ensures that any implementation provides all necessary database operations.
/// Think of it as a menu of all the ways we can interact with treatment plan data.
/// </summary>
public interface ITreatmentPlanRepository
{
    /// <summary>
    /// Retrieves a single treatment plan by its unique ID.
    /// Returns null if no treatment plan with that ID exists.
    /// </summary>
    /// <param name="id">The unique identifier of the treatment plan</param>
    /// <returns>The treatment plan if found, otherwise null</returns>
    Task<TreatmentPlan?> GetByIdAsync(Guid id);

    /// <summary>
    /// Gets all treatment plans in the system.
    /// </summary>
    /// <returns>List of all treatment plans</returns>
    Task<IEnumerable<TreatmentPlan>> GetAllAsync();

    /// <summary>
    /// Gets all treatment plans for a specific examination.
    /// Useful for viewing all treatment plans created during a single visit.
    /// </summary>
    /// <param name="examinationId">The ID of the examination</param>
    /// <returns>List of treatment plans for the specified examination</returns>
    Task<IEnumerable<TreatmentPlan>> GetByExaminationIdAsync(Guid examinationId);

    /// <summary>
    /// Gets treatment plans by their status (Active, Completed, Cancelled).
    /// Useful for tracking ongoing treatments or reviewing completed plans.
    /// </summary>
    /// <param name="status">The status to filter by</param>
    /// <returns>List of treatment plans with the specified status</returns>
    Task<IEnumerable<TreatmentPlan>> GetByStatusAsync(string status);

    /// <summary>
    /// Gets treatment plans that need review within a specific date range.
    /// Useful for scheduling follow-up appointments.
    /// </summary>
    /// <param name="startDate">Start of the date range</param>
    /// <param name="endDate">End of the date range</param>
    /// <returns>List of treatment plans needing review within the date range</returns>
    Task<IEnumerable<TreatmentPlan>> GetNeedingReviewInRangeAsync(DateTime startDate, DateTime endDate);

    /// <summary>
    /// Adds a new treatment plan to the database.
    /// </summary>
    /// <param name="treatmentPlan">The treatment plan to add</param>
    /// <returns>The newly created treatment plan with ID assigned</returns>
    Task<TreatmentPlan> AddAsync(TreatmentPlan treatmentPlan);

    /// <summary>
    /// Updates an existing treatment plan's information.
    /// </summary>
    /// <param name="treatmentPlan">The treatment plan with updated information</param>
    /// <returns>The updated treatment plan</returns>
    Task<TreatmentPlan> UpdateAsync(TreatmentPlan treatmentPlan);

    /// <summary>
    /// Permanently deletes a treatment plan from the database.
    /// Use with caution - this cannot be undone.
    /// </summary>
    /// <param name="id">The ID of the treatment plan to delete</param>
    Task DeleteAsync(Guid id);
}
