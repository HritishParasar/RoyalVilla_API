namespace RoyalVilla_API.Model.DTO
{
    public class GetAllVillaDTO
    {
        public int Id { get; set; }
        public required string Name { get; set; }
        public string? Detail { get; set; }
        public double Rate { get; set; }
        public int SqrFt { get; set; }
        public int Occupancy { get; set; }
        public string? ImageURL { get; set; }
        public DateTime CreatedDate { get; set; }
        public DateTime? UpdatedDate { get; set; }
    }
}
