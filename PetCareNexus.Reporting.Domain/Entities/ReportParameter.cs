// ============================================================================
// Author: Hemant Vijay
// Last Updated: Tuesday, 23-Dec-2025
// Description: Report parameter entity for report configuration
//
// This code is part of a practice project based on the '.NET Microservices for
// Azure Developers' course by Rodrigo Díaz Concha on LinkedIn Learning.
// ============================================================================

using PetCareNexus.Shared.Common;

namespace PetCareNexus.Reporting.Domain.Entities;

/// <summary>
/// Represents a parameter used to configure and generate a report.
/// Parameters allow customizing reports with filters, date ranges, groupings, etc.
/// This makes reports flexible and reusable for different scenarios.
/// </summary>
public class ReportParameter : BaseEntity
{
    /// <summary>
    /// Reference to the report this parameter belongs to.
    /// Links this parameter back to its parent report.
    /// </summary>
    public Guid ReportId { get; set; }

    /// <summary>
    /// The name of the parameter.
    /// Example: "VeterinarianId", "AppointmentType", "MinimumRevenue", "IncludeCancelled"
    /// This identifies what aspect of the report is being configured.
    /// </summary>
    public string ParameterName { get; set; } = string.Empty;

    /// <summary>
    /// Human-readable label for the parameter.
    /// Example: "Veterinarian", "Appointment Type", "Minimum Revenue", "Include Cancelled Appointments"
    /// This is what users see in the report configuration UI.
    /// </summary>
    public string ParameterLabel { get; set; } = string.Empty;

    /// <summary>
    /// The value for this parameter.
    /// Stored as string but can represent different types (dates, numbers, booleans, IDs).
    /// Example: "2025-12-01" (date), "500.00" (number), "true" (boolean),
    ///          "11111111-1111-1111-1111-111111111111" (GUID)
    /// </summary>
    public string? ParameterValue { get; set; }

    /// <summary>
    /// The data type of this parameter.
    /// Example: "String", "Integer", "Decimal", "DateTime", "Boolean", "Guid"
    /// Helps the system interpret and validate ParameterValue correctly.
    /// </summary>
    public string ParameterType { get; set; } = "String";

    /// <summary>
    /// Whether this parameter is required for the report to run.
    /// Required parameters must have a value before generation.
    /// Example: true for date ranges in time-based reports,
    ///          false for optional filters like "Include Cancelled"
    /// </summary>
    public bool IsRequired { get; set; } = false;

    /// <summary>
    /// Default value for this parameter if none is provided.
    /// Example: "30" for "Days to include" parameter
    /// Used when users don't specify a value for optional parameters.
    /// </summary>
    public string? DefaultValue { get; set; }

    /// <summary>
    /// Description or help text for this parameter.
    /// Explains what the parameter does and what values are acceptable.
    /// Example: "Select the veterinarian to filter the report by.
    ///          Leave blank to include all veterinarians."
    /// </summary>
    public string? Description { get; set; }

    /// <summary>
    /// Display order for this parameter in the UI.
    /// Lower numbers appear first.
    /// Example: 1, 2, 3, etc.
    /// Ensures parameters are shown in a logical order.
    /// </summary>
    public int DisplayOrder { get; set; }

    /// <summary>
    /// Validation rules for this parameter.
    /// Example: "MinValue:0", "MaxLength:100", "RegEx:^[0-9]{5}$"
    /// Ensures parameter values are valid before report generation.
    /// </summary>
    public string? ValidationRules { get; set; }

    /// <summary>
    /// For dropdown/select parameters, the available options.
    /// Stored as JSON or comma-separated values.
    /// Example: "Checkup,Surgery,Emergency,Vaccination" for AppointmentType
    ///          "Dr. Smith|111...,Dr. Jones|222..." for VeterinarianId with names and IDs
    /// </summary>
    public string? AvailableOptions { get; set; }

    /// <summary>
    /// Navigation property back to the report.
    /// Allows Entity Framework to load the parent report when needed.
    /// </summary>
    public virtual Report? Report { get; set; }
}
