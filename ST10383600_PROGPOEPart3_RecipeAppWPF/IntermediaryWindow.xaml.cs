using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;

namespace ST10383600_PROGPOEPart3_RecipeAppWPF
{
    public partial class IntermediaryWindow : Window
    {
        public IntermediaryWindow()
        {
            InitializeComponent();
        }

        private void DisplayAllRecipes_Click(object sender, RoutedEventArgs e)
        {
            var recipeListWindow = new RecipeListWindow();
            recipeListWindow.Show();
            this.Close();
        }

        private void SelectAnotherOption_Click(object sender, RoutedEventArgs e)
        {
            var mainWindow = new MainWindow();
            mainWindow.Show();
            this.Close();
        }
    }
}