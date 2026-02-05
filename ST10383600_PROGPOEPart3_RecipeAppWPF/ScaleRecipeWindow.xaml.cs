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
    public partial class ScaleRecipeWindow : Window
    {
        public ScaleRecipeWindow()
        {
            InitializeComponent();
            LoadRecipes();
        }

        private void LoadRecipes()
        {
            RecipeComboBox.ItemsSource = MainWindow.Recipes.Select(r => r.Name);
        }

        private void Scale_Click(object sender, RoutedEventArgs e)
        {
            if (RecipeComboBox.SelectedItem == null)
            {
                MessageBox.Show("Please select a recipe.", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }

            if (!double.TryParse(ScalingFactorTextBox.Text, out double scalingFactor) || scalingFactor <= 0)
            {
                MessageBox.Show("Please enter a valid scaling factor.", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }

            var selectedRecipe = MainWindow.Recipes.FirstOrDefault(r => r.Name == RecipeComboBox.SelectedItem.ToString());

            if (selectedRecipe != null)
            {
                foreach (var ingredient in selectedRecipe.Ingredients)
                {
                    ingredient.Quantity *= scalingFactor;
                    ingredient.Calories = (int)(ingredient.Calories * scalingFactor);
                }

                MessageBox.Show("Recipe scaled successfully.", "Success", MessageBoxButton.OK, MessageBoxImage.Information);
            }

            var mainWindow = new MainWindow();
            mainWindow.Show();
            this.Close();
        }

        private void Back_Click(object sender, RoutedEventArgs e)
        {
            var mainWindow = new MainWindow();
            mainWindow.Show();
            this.Close();
        }

        private void Next_Click(object sender, RoutedEventArgs e)
        {
            var intermediaryWindow = new IntermediaryWindow();
            intermediaryWindow.Show();
            this.Close();
        }
    }

}
