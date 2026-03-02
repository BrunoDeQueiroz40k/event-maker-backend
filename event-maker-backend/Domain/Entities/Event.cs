using event_maker_backend.Domain.Enum;

namespace event_maker_backend.Domain.Entities
{
    public class Event
    {
        public Guid Id { get; set; } = Guid.NewGuid();
        public string Titulo { get; set; } = string.Empty;
        public string? Descricao { get; set; } = string.Empty;

        public string? MapLink { get; set; }
        public string? AvatarLink { get; set; }
        public AvatarClass AvatarClass { get; set; }

        // Organizador / Supervisor
        public Guid OrganizadorId { get; set; }
        public User Organizador { get; set; } = null!;
        public Guid? SupervisorId { get; set; }
        public User? Supervisor { get; set; }

        public List<EventLegion> EventLegions { get; set; } = new();

    }
}
