namespace RoyalVilla_API.Model
{
    public class LogInResponse
    {
        public string token { get; set; } = default!;

        public object data { get; set; } = default!;
    }
}
