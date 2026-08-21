namespace DatabaseSyncWorker.Models
{
    // Shape of https://jsonplaceholder.typicode.com/users. Kept private to the worker —
    // it's an external API contract, not part of our own Domain/Application DTOs.
    public sealed class JsonPlaceholderUser
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Username { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public JsonPlaceholderAddress? Address { get; set; }
        public string? Phone { get; set; }
        public string? Website { get; set; }
        public JsonPlaceholderCompany? Company { get; set; }
    }

    public sealed class JsonPlaceholderAddress
    {
        public string? Street { get; set; }
        public string? Suite { get; set; }
        public string? City { get; set; }
        public string? Zipcode { get; set; }
        public JsonPlaceholderGeo? Geo { get; set; }
    }

    public sealed class JsonPlaceholderGeo
    {
        public string? Lat { get; set; }
        public string? Lng { get; set; }
    }

    public sealed class JsonPlaceholderCompany
    {
        public string? Name { get; set; }
        public string? CatchPhrase { get; set; }
        public string? Bs { get; set; }
    }
}
