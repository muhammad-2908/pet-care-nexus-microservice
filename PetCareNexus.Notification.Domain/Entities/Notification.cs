// ============================================================================
// Author: Hemant Vijay
// Last Updated: Tuesday, 23-Dec-2025
// Description: Notification entity representing system notifications
//
// This code is part of a practice project based on the '.NET Microservices for
// Azure Developers' course by Rodrigo Díaz Concha on LinkedIn Learning.
// ============================================================================

using PetCareNexus.Shared.Common;

namespace PetCareNexus.Notification.Domain.Entities;

/// <summary>
/// Represents a notification to be sent to a user or pet owner.
/// Notifications can be emails, SMS, or push notifications.
/// This service manages the queue, delivery, and tracking of all communications.
/// </summary>
public class Notification : BaseEntity
{
    /// <summary>
    /// Reference to the recipient user or pet owner.
    /// Could link to Identity Service (User) or PetOwner Service (PetOwner).
    /// Null if sending to an email address not in our system.
    /// </summary>
    public Guid? RecipientId { get; set; }

    /// <summary>
    /// Email address to send to.
    /// Required for email notifications.
    /// Example: "john.doe@email.com"
    /// </summary>
    public string? RecipientEmail { get; set; }

    /// <summary>
    /// Phone number for SMS notifications.
    /// Required for SMS notifications.
    /// Example: "(555) 123-4567"
    /// </summary>
    public string? RecipientPhone { get; set; }

    /// <summary>
    /// Name of the recipient (for personalization).
    /// Example: "John Doe"
    /// Used in email greetings: "Dear John Doe"
    /// </summary>
    public string? RecipientName { get; set; }

    /// <summary>
    /// Type of notification being sent.
    /// Example: "Email", "SMS", "Push", "InApp"
    /// Different types use different delivery channels.
    /// </summary>
    public string NotificationType { get; set; } = "Email";

    /// <summary>
    /// Category or purpose of the notification.
    /// Example: "AppointmentReminder", "BillingReminder", "VaccinationDue",
    ///          "TestResults", "AccountCreated", "PasswordReset"
    /// Helps organize and track different notification purposes.
    /// </summary>
    public string Category { get; set; } = string.Empty;

    /// <summary>
    /// Subject line for emails.
    /// Example: "Appointment Reminder - Tomorrow at 2:00 PM"
    /// Ignored for SMS (no subject line).
    /// </summary>
    public string? Subject { get; set; }

    /// <summary>
    /// The message body content.
    /// For emails: can be HTML or plain text
    /// For SMS: plain text only (limited characters)
    /// Example: "This is a reminder that Buddy has an appointment tomorrow at 2:00 PM with Dr. Smith."
    /// </summary>
    public string Message { get; set; } = string.Empty;

    /// <summary>
    /// Current status of the notification.
    /// Example: "Pending" (queued for sending),
    ///          "Sending" (currently being sent),
    ///          "Sent" (successfully delivered),
    ///          "Failed" (delivery failed),
    ///          "Cancelled" (cancelled before sending)
    /// </summary>
    public string Status { get; set; } = "Pending";

    /// <summary>
    /// How important or urgent this notification is.
    /// Example: "Low", "Normal", "High", "Urgent"
    /// High priority notifications are sent immediately, low priority can be batched.
    /// </summary>
    public string Priority { get; set; } = "Normal";

    /// <summary>
    /// When to send this notification.
    /// Allows scheduling notifications for the future.
    /// Example: Send appointment reminders 24 hours before appointment
    /// Null means send immediately.
    /// </summary>
    public DateTime? ScheduledFor { get; set; }

    /// <summary>
    /// When the notification was actually sent.
    /// Null if not yet sent.
    /// </summary>
    public DateTime? SentDate { get; set; }

    /// <summary>
    /// How many times we've tried to send this notification.
    /// We retry failed notifications a certain number of times before giving up.
    /// Example: 0 (not sent yet), 1 (first attempt), 2 (first retry), etc.
    /// </summary>
    public int SendAttempts { get; set; } = 0;

    /// <summary>
    /// Maximum number of retry attempts allowed.
    /// Example: 3 (try 3 times before marking as failed)
    /// After this many failures, we stop trying and mark it as failed permanently.
    /// </summary>
    public int MaxRetries { get; set; } = 3;

    /// <summary>
    /// Error message if sending failed.
    /// Example: "SMTP server connection failed", "Invalid email address", "SMS delivery failed"
    /// Helps diagnose why notifications aren't being delivered.
    /// </summary>
    public string? ErrorMessage { get; set; }

    /// <summary>
    /// Reference to the template used for this notification.
    /// Links to a NotificationTemplate record.
    /// Null if this is a one-off notification not using a template.
    /// </summary>
    public Guid? TemplateId { get; set; }

    /// <summary>
    /// Reference to related entity this notification is about.
    /// Example: AppointmentId for appointment reminders, InvoiceId for billing reminders
    /// Helps track which notifications were sent for which records.
    /// </summary>
    public Guid? RelatedEntityId { get; set; }

    /// <summary>
    /// What type of entity the RelatedEntityId refers to.
    /// Example: "Appointment", "Invoice", "Examination"
    /// Tells us which service/table the ID links to.
    /// </summary>
    public string? RelatedEntityType { get; set; }

    /// <summary>
    /// Navigation property to the template (if used).
    /// Allows Entity Framework to load template details when needed.
    /// </summary>
    public virtual NotificationTemplate? Template { get; set; }
}
