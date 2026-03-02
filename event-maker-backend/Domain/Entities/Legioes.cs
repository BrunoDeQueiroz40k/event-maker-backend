using event_maker_backend.Domain.Enum;

namespace event_maker_backend.Domain.Entities
{
    public class Legioes
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public Faction Faction { get; set; }
    }
}
