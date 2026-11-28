
using System.Collections.ObjectModel;
using StarChart.Models;
using StarChart.Services;

namespace StarChart.Data
{
    /// <summary>
    /// Manages the collection of stars loaded into the application.
    /// </summary>
    public class StarCollection
    {
        private readonly StarDataService dataService =
            new StarDataService();

        public ObservableCollection<Star> Stars { get; set; }
            = new ObservableCollection<Star>();

        /// <summary>
        /// Loads stars from the specified CSV file.
        /// </summary>
        /// <param name="filePath">The location of the CSV file.</param>
        public void LoadFromFile(string filePath)
        {
            Stars.Clear();

            var loadedStars = dataService.LoadStars(filePath);

            foreach (Star star in loadedStars)
            {
                Stars.Add(star);
            }
        }
    }
}
