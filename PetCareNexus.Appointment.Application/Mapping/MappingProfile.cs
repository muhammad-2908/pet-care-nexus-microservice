// ============================================================================
// Author: Hemant Vijay
// Last Updated: Tuesday, 23-Dec-2025
// Description: AutoMapper profile for Appointment and VeterinarianSchedule entity mappings
//
// This code is part of a practice project based on the '.NET Microservices for
// Azure Developers' course by Rodrigo Díaz Concha on LinkedIn Learning.
// ============================================================================

using AutoMapper;
using PetCareNexus.Appointment.Application.DTOs;
using PetCareNexus.Appointment.Domain.Entities;

namespace PetCareNexus.Appointment.Application.Mapping;

/// <summary>
/// AutoMapper configuration for mapping between entities and DTOs.
/// This defines how to convert database entities to DTOs (for sending to clients)
/// and DTOs to entities (for saving to database).
/// Think of it as a translator between our internal objects and external data formats.
/// </summary>
public class MappingProfile : Profile
{
    /// <summary>
    /// Configures all mappings for Appointment and VeterinarianSchedule-related objects.
    /// </summary>
    public MappingProfile()
    {
        // ===== Appointment Mappings =====

        // Mapping from Appointment entity to AppointmentDto (for reading data)
        // AutoMapper automatically maps properties with matching names
        CreateMap<Domain.Entities.Appointment, AppointmentDto>();

        // Mapping from CreateAppointmentDto to Appointment entity (for creating new appointments)
        CreateMap<CreateAppointmentDto, Domain.Entities.Appointment>()
            .ForMember(dest => dest.Id, opt => opt.Ignore()) // ID is auto-generated
            .ForMember(dest => dest.Status, opt => opt.MapFrom(src => "Scheduled")) // Default status
            .ForMember(dest => dest.ConfirmedDate, opt => opt.Ignore()) // Set later if needed
            .ForMember(dest => dest.CancelledDate, opt => opt.Ignore())
            .ForMember(dest => dest.CancellationReason, opt => opt.Ignore())
            .ForMember(dest => dest.CreatedDate, opt => opt.Ignore()) // Set by DbContext
            .ForMember(dest => dest.UpdatedDate, opt => opt.Ignore())
            .ForMember(dest => dest.CreatedBy, opt => opt.Ignore())
            .ForMember(dest => dest.UpdatedBy, opt => opt.Ignore());

        // Mapping from UpdateAppointmentDto to Appointment entity (for updating existing appointments)
        CreateMap<UpdateAppointmentDto, Domain.Entities.Appointment>()
            .ForMember(dest => dest.Id, opt => opt.Ignore()) // Don't change ID
            .ForMember(dest => dest.PetId, opt => opt.Ignore()) // Don't change pet
            .ForMember(dest => dest.OwnerId, opt => opt.Ignore()) // Don't change owner
            .ForMember(dest => dest.VeterinarianId, opt => opt.Ignore()) // Don't change vet
            .ForMember(dest => dest.CreatedDate, opt => opt.Ignore()) // Don't change creation date
            .ForMember(dest => dest.UpdatedDate, opt => opt.Ignore()) // Set by DbContext
            .ForMember(dest => dest.CreatedBy, opt => opt.Ignore()) // Don't change creator
            .ForMember(dest => dest.UpdatedBy, opt => opt.Ignore()); // Set by service if needed

        // ===== VeterinarianSchedule Mappings =====

        // Mapping from VeterinarianSchedule entity to VeterinarianScheduleDto (for reading data)
        CreateMap<VeterinarianSchedule, VeterinarianScheduleDto>();

        // Mapping from CreateVeterinarianScheduleDto to VeterinarianSchedule entity (for creating new schedules)
        CreateMap<CreateVeterinarianScheduleDto, VeterinarianSchedule>()
            .ForMember(dest => dest.Id, opt => opt.Ignore()) // ID is auto-generated
            .ForMember(dest => dest.IsAvailable, opt => opt.MapFrom(src => true)) // New schedules are available by default
            .ForMember(dest => dest.CreatedDate, opt => opt.Ignore()) // Set by DbContext
            .ForMember(dest => dest.UpdatedDate, opt => opt.Ignore())
            .ForMember(dest => dest.CreatedBy, opt => opt.Ignore())
            .ForMember(dest => dest.UpdatedBy, opt => opt.Ignore());

        // Mapping from UpdateVeterinarianScheduleDto to VeterinarianSchedule entity (for updating existing schedules)
        CreateMap<UpdateVeterinarianScheduleDto, VeterinarianSchedule>()
            .ForMember(dest => dest.Id, opt => opt.Ignore()) // Don't change ID
            .ForMember(dest => dest.VeterinarianId, opt => opt.Ignore()) // Don't change veterinarian
            .ForMember(dest => dest.DayOfWeek, opt => opt.Ignore()) // Don't change day of week
            .ForMember(dest => dest.CreatedDate, opt => opt.Ignore()) // Don't change creation date
            .ForMember(dest => dest.UpdatedDate, opt => opt.Ignore()) // Set by DbContext
            .ForMember(dest => dest.CreatedBy, opt => opt.Ignore()) // Don't change creator
            .ForMember(dest => dest.UpdatedBy, opt => opt.Ignore()); // Set by service if needed
    }
}
