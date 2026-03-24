// ============================================================================
// Author: Hemant Vijay
// Last Updated: Tuesday, 23-Dec-2025
// Description: Report entity representing generated business reports
//
// This code is part of a practice project based on the '.NET Microservices for
// Azure Developers' course by Rodrigo Díaz Concha on LinkedIn Learning.
// ============================================================================

using PetCareNexus.Shared.Common;

namespace PetCareNexus.Reporting.Domain.Entities;

/// <summary>
/// Represents a generated business report.
/// Reports provide insights into clinic operations, financials, and patient data.
/// This entity tracks what reports were generated, when, and stores their results.
/// </summary>
public class Report : BaseEntity
{
    /// <summary>
    /// The name or title of the report.
    /// Example: "Monthly Revenue Report - December 2025", "Patient Visit Statistics"
    /// </summary>
    public string ReportName { get; set; } = string.Empty;

    /// <summary>
    /// Type of report being generated.
    /// Example: "AppointmentStatistics", "FinancialReport", "PatientDemographics",
    ///          "InventoryReport", "VeterinarianPerformance", "CustomReport"
    /// Different types have different data sources and formats.
    /// </summary>
    public string ReportType { get; set; } = string.Empty;

    /// <summary>
    /// Optional description of what this report contains.
    /// Example: "Monthly breakdown of all revenue sources including services, products, and payments"
    /// </summary>
    public string? Description { get; set; }

    /// <summary>
    /// Start date for the reporting period.
    /// Example: 2025-12-01 for a December report
    /// Null for reports that don't use date ranges.
    /// </summary>
    public DateTime? StartDate { get; set; }

    /// <summary>
    /// End date for the reporting period.
    /// Example: 2025-12-31 for a December report
    /// Null for reports that don't use date ranges.
    /// </summary>
    public DateTime? EndDate { get; set; }

    /// <summary>
    /// Reference to the user who requested or generated this report.
    /// Links to a User in the Identity Service.
    /// </summary>
    public Guid? GeneratedBy { get; set; }

    /// <summary>
    /// When the report was generated.
    /// </summary>
    public DateTime GeneratedDate { get; set; }

    /// <summary>
    /// Current status of the report generation.
    /// Example: "Pending" (queued for generation),
    ///          "Processing" (currently being generated),
    ///          "Completed" (successfully generated),
    ///          "Failed" (generation failed),
    ///          "Cancelled" (cancelled before completion)
    /// </summary>
    public string Status { get; set; } = "Pending";

    /// <summary>
    /// The output format of the generated report.
    /// Example: "PDF", "Excel", "CSV", "JSON"
    /// Different formats serve different purposes (PDF for printing, Excel for analysis, etc.)
    /// </summary>
    public string OutputFormat { get; set; } = "PDF";

    /// <summary>
    /// File path or URL where the generated report is stored.
    /// Example: "/reports/2025/12/monthly-revenue-2025-12.pdf"
    /// Null if report hasn't been generated yet or failed.
    /// </summary>
    public string? FilePath { get; set; }

    /// <summary>
    /// Size of the generated file in bytes.
    /// Example: 524288 (512 KB)
    /// Helps monitor storage usage and download sizes.
    /// </summary>
    public long? FileSize { get; set; }

    /// <summary>
    /// How long the report took to generate in seconds.
    /// Example: 5.23 seconds
    /// Useful for performance monitoring and optimization.
    /// </summary>
    public double? GenerationTimeSeconds { get; set; }

    /// <summary>
    /// Error message if report generation failed.
    /// Example: "Database connection timeout", "Insufficient data for date range"
    /// Helps troubleshoot failed reports.
    /// </summary>
    public string? ErrorMessage { get; set; }

    /// <summary>
    /// Summary statistics or key findings from the report.
    /// Example: "Total Revenue: $45,320.50, Total Appointments: 234, Average per appointment: $193.68"
    /// Provides quick insights without opening the full report.
    /// </summary>
    public string? SummaryData { get; set; }

    /// <summary>
    /// Whether this report should run automatically on a schedule.
    /// Example: true for monthly financial reports, false for one-time custom reports
    /// </summary>
    public bool IsScheduled { get; set; } = false;

    /// <summary>
    /// Frequency for scheduled reports.
    /// Example: "Daily", "Weekly", "Monthly", "Quarterly", "Annually"
    /// Null for non-scheduled reports.
    /// </summary>
    public string? ScheduleFrequency { get; set; }

    /// <summary>
    /// When this report is scheduled to run next.
    /// Example: 2026-01-01 00:00:00 (for monthly reports)
    /// Updated after each successful generation.
    /// </summary>
    public DateTime? NextRunDate { get; set; }

    /// <summary>
    /// Email addresses to send the report to automatically.
    /// Example: "admin@clinic.com,manager@clinic.com"
    /// Comma-separated list for scheduled reports.
    /// </summary>
    public string? EmailRecipients { get; set; }

    /// <summary>
    /// Collection of parameters used to generate this report.
    /// Reports can have various parameters (filters, groupings, etc.)
    /// </summary>
    public virtual ICollection<ReportParameter> Parameters { get; set; } = new List<ReportParameter>();

    /// <summary>
    /// Number of times this report has been downloaded or viewed.
    /// Helps track which reports are most valuable.
    /// </summary>
    public int ViewCount { get; set; } = 0;

    /// <summary>
    /// When this report expires and can be archived or deleted.
    /// Example: 90 days after generation
    /// Helps manage storage by removing old reports.
    /// </summary>
    public DateTime? ExpirationDate { get; set; }
}
