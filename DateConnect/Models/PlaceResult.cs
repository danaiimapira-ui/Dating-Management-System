namespace DateConnect.Models
{
    public class PlaceResult
    {
        public string Name { get; set; } = "";
        public string Region { get; set; } = "";
        public double Latitude { get; set; }
        public double Longitude { get; set; }

        public string Display
        {
            get
            {
                return Name + ", " + Region;
            }
        }

        public override string ToString()
        {
            return Display;
        }
    }
}
