using System;
using System.Windows;
using StarChart.Data;

namespace StarChart
{
    public partial class MainWindow : Window
    {
        public StarCollection StarCollection { get; set; }

        public MainWindow()
        {
            InitializeComponent();

            StarCollection = new StarCollection();

            try
            {
                string filePath = System.IO.Path.Combine(
                    AppDomain.CurrentDomain.BaseDirectory,
                    "Data",
                    "bigstarchart.csv"
                );

                StarCollection.LoadFromFile(filePath);
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Error loading star chart: " + ex.Message
                );
            }
        }
    }
}
