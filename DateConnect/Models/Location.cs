namespace DateConnect.Models
{
    public class Location
    {
        public int LocationID { get; set; }
        public string Name { get; set; } = "";
        public string District { get; set; } = "";
        public decimal Latitude { get; set; }
        public decimal Longitude { get; set; }
    }
}
