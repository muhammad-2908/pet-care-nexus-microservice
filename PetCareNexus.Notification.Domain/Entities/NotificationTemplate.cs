// ============================================================================
// Author: Hemant Vijay
// Last Updated: Tuesday, 23-Dec-2025
// Description: Notification template entity for reusable message templates
//
// This code is part of a practice project based on the '.NET Microservices for
// Azure Developers' course by Rodrigo Díaz Concha on LinkedIn Learning.
// ============================================================================

using PetCareNexus.Shared.Common;

namespace PetCareNexus.Notification.Domain.Entities;

/// <summary>
/// Represents a reusable template for notifications.
/// Templates contain standard message formats with placeholders for dynamic content.
/// This ensures consistent messaging and makes it easy to update notifications.
/// </summary>
public class NotificationTemplate : BaseEntity
{
    /// <summary>
    /// Name of the template for identification.
    /// Example: "Appointment Reminder - 24 Hours", "Invoice Due Reminder", "Welcome Email"
    /// Helps administrators find and manage templates.
    /// </summary>
    public string TemplateName { get; set; } = string.Empty;

    /// <summary>
    /// Description of what this template is used for.
    /// Example: "Sent 24 hours before scheduled appointments to remind pet owners"
    /// Provides context for when and why to use this template.
    /// </summary>
    public string? Description { get; set; }

    /// <summary>
    /// Type of notification this template is for.
    /// Example: "Email", "SMS", "Both"
    /// Some templates work for multiple channels.
    /// </summary>
    public string NotificationType { get; set; } = "Email";

    /// <summary>
    /// Category this template belongs to.
    /// Example: "AppointmentReminder", "BillingReminder", "Marketing", "SystemAlert"
    /// Helps organize templates by purpose.
    /// </summary>
    public string Category { get; set; } = string.Empty;

    /// <summary>
    /// Subject line template for emails.
    /// Can include placeholders like {PetName}, {AppointmentDate}, etc.
    /// Example: "Reminder: {PetName}'s appointment tomorrow"
    /// Null for SMS templates (no subject).
    /// </summary>
    public string? SubjectTemplate { get; set; }

    /// <summary>
    /// Message body template.
    /// Contains placeholders that get replaced with actual values.
    /// Placeholders use {VariableName} format.
    ///
    /// Example for appointment reminder:
    /// "Dear {OwnerName}, This is a reminder that {PetName} has an appointment
    /// tomorrow at {AppointmentTime} with {VetName}. Please call if you need to reschedule."
    ///
    /// The system replaces {OwnerName} with "John Doe", {PetName} with "Buddy", etc.
    /// </summary>
    public string BodyTemplate { get; set; } = string.Empty;

    /// <summary>
    /// List of available placeholders for this template.
    /// Example: "{OwnerName}, {PetName}, {AppointmentDate}, {AppointmentTime}, {VetName}"
    /// Helps template editors know what variables they can use.
    /// </summary>
    public string? AvailablePlaceholders { get; set; }

    /// <summary>
    /// Whether this template is currently active and available for use.
    /// Inactive templates are not used (perhaps being updated or deprecated).
    /// </summary>
    public bool IsActive { get; set; } = true;

    /// <summary>
    /// Whether this is the default template for its category.
    /// Example: If true and category is "AppointmentReminder",
    ///          this template is used by default for appointment reminders.
    /// </summary>
    public bool IsDefault { get; set; } = false;

    /// <summary>
    /// Which language this template is in.
    /// Example: "en-US", "es-ES"
    /// Allows supporting multiple languages.
    /// </summary>
    public string? Language { get; set; } = "en-US";

    /// <summary>
    /// Version number of this template.
    /// Helps track changes over time.
    /// Example: "1.0", "2.1"
    /// </summary>
    public string? Version { get; set; }

    /// <summary>
    /// When this template was last modified.
    /// Tracked separately from UpdatedDate for template-specific changes.
    /// </summary>
    public DateTime? LastModified { get; set; }

    /// <summary>
    /// Who last modified this template.
    /// Reference to a User in the Identity Service.
    /// </summary>
    public Guid? ModifiedBy { get; set; }

    /// <summary>
    /// Collection of notifications that have used this template.
    /// Helps track template usage and effectiveness.
    /// </summary>
    public virtual ICollection<Notification> Notifications { get; set; } = new List<Notification>();
}
