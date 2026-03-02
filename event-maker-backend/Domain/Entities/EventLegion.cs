namespace event_maker_backend.Domain.Entities
{
    public class EventLegion
    {
        public Guid EventId { get; set; }
        public Event Event { get; set; } = null!;

        public int LegioesId { get; set; }
        public Legioes Legioes { get; set; } = null!;

        public string? Outros { get; set; }
    }
}
