// ============================================================================
// Author: Hemant Vijay
// Last Updated: Tuesday, 23-Dec-2025
// Description: DTO for creating a new Medication
//
// This code is part of a practice project based on the '.NET Microservices for
// Azure Developers' course by Rodrigo Díaz Concha on LinkedIn Learning.
// ============================================================================

namespace PetCareNexus.Inventory.Application.DTOs;

public class CreateMedicationDto
{
    public string MedicationName { get; set; } = string.Empty;
    public string Manufacturer { get; set; } = string.Empty;
    public string? SKU { get; set; }
    public decimal UnitPrice { get; set; }
    public int QuantityInStock { get; set; }
    public int ReorderLevel { get; set; }
    public DateTime? ExpirationDate { get; set; }
    public string? StorageLocation { get; set; }
    public bool RequiresPrescription { get; set; } = true;
}
