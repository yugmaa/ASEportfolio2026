namespace StarChart.Models
{
    /// <summary>
    /// Represents an individual star and its astronomical data.
    /// </summary>
    public class Star
    {
        public int Id { get; set; }
        public int? Hip { get; set; }
        public string ProperName { get; set; } = "";
        public double RightAscension { get; set; }
        public double Declination { get; set; }
        public double Distance { get; set; }
        public double Magnitude { get; set; }
        public string SpectralType { get; set; } = "";
        public double ColorIndex { get; set; }
        public double X { get; set; }
        public double Y { get; set; }
        public double Z { get; set; }

        public string CatalogueName
        {
            get
            {
                if (!string.IsNullOrWhiteSpace(ProperName))
                    return ProperName;

                return "ASE-" + Id.ToString("D6");
            }
        }
    }
}
