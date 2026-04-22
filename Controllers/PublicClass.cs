namespace MyMessages
{
    public record Message
    {
        public required string Code { get; init; }
        public DateTime Timestamp { get; init; }
        public Guid Id { get; init; }
    }
}
