namespace event_maker_backend.Contracts.Auth
{
    public record RegisterRequest(
        string Name,
        string Email,
        string Password
    );
}
