using System;
using System.Collections.Generic;
using System.Globalization;
using Microsoft.VisualBasic.FileIO;
using StarChart.Models;

namespace StarChart.Services
{
    /// <summary>
    /// Reads star records from the CSV dataset and converts them into Star objects.
    /// </summary>
    public class StarDataService
    {
        /// <summary>
        /// Loads and returns the star records from the specified CSV file.
        /// </summary>
        /// <param name="filePath">The path to the CSV dataset.</param>
        /// <returns>A list containing the loaded stars.</returns>
        public List<Star> LoadStars(string filePath)
        {
            List<Star> stars = new List<Star>();

            using (TextFieldParser parser = new TextFieldParser(filePath))
            {
                parser.TextFieldType = FieldType.Delimited;
                parser.SetDelimiters(",");
                parser.HasFieldsEnclosedInQuotes = true;

                // Skip the CSV header row
                parser.ReadFields();

                while (!parser.EndOfData)
                {
                    string[]? fields = parser.ReadFields();

                    if (fields == null || fields.Length < 20)
                        continue;
                    if (!int.TryParse(fields[0], out int starId))
                        continue;

                    Star star = new Star
                    {
                        Id = starId,
                        Hip = ParseNullableInt(fields[1]),
                        ProperName = fields[6],
                        RightAscension = ParseDouble(fields[7]),
                        Declination = ParseDouble(fields[8]),
                        Distance = ParseDouble(fields[9]),
                        Magnitude = ParseDouble(fields[13]),
                        SpectralType = fields[15],
                        ColorIndex = ParseDouble(fields[16]),
                        X = ParseDouble(fields[17]),
                        Y = ParseDouble(fields[18]),
                        Z = ParseDouble(fields[19])
                    };

                    stars.Add(star);
                }
            }

            return stars;
        }


        private int? ParseNullableInt(string value)
        {
            if (int.TryParse(value, out int result))
                return result;

            return null;
        }
        private double ParseDouble(string value)
        {
            if (double.TryParse(
                value,
                NumberStyles.Float,
                CultureInfo.InvariantCulture,
                out double result))
            {
                return result;
            }

            return 0;
        }
    }
}
