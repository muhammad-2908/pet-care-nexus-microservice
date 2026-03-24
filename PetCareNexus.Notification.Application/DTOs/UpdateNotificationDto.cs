// ============================================================================
// Author: Hemant Vijay
// Last Updated: Tuesday, 23-Dec-2025
//
// This code is part of a practice project based on the '.NET Microservices for
// Azure Developers' course by Rodrigo Díaz Concha on LinkedIn Learning.
// ============================================================================

namespace PetCareNexus.Notification.Application.DTOs;

public class UpdateNotificationDto
{
    public string Status { get; set; } = string.Empty;
    public DateTime? SentDate { get; set; }
}
