namespace event_maker_backend.Contracts.Auth
{
    public record LoginRequest(
        string Email,
        string Password
    );
}
