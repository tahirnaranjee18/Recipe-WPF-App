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
    public partial class RecipeListWindow : Window
    {
        public RecipeListWindow()
        {
            InitializeComponent();
            LoadRecipes();
        }

        private void LoadRecipes(string foodGroup = "All")
        {
            var recipesToDisplay = MainWindow.Recipes;

            if (foodGroup != "All")
            {
                recipesToDisplay = recipesToDisplay
                    .Where(r => r.Ingredients.Any(i => i.FoodGroup == foodGroup))
                    .ToList();
            }

            RecipeListView.ItemsSource = recipesToDisplay.Select(r => new
            {
                r.Name,
                IngredientsSummary = string.Join(", ", r.Ingredients.Select(i => $"{i.Quantity} {i.Unit} {i.Name}")),
                StepsSummary = string.Join(". ", r.Steps),
                TotalCalories = r.Ingredients.Sum(i => i.Calories)
            }).ToList();
        }

        private void FoodGroupComboBox_SelectionChanged(object sender, System.Windows.Controls.SelectionChangedEventArgs e)
        {
            var selectedFoodGroup = (FoodGroupComboBox.SelectedItem as System.Windows.Controls.ComboBoxItem)?.Content.ToString();
            LoadRecipes(selectedFoodGroup);
        }

        private void Back_Click(object sender, RoutedEventArgs e)
        {
            var mainWindow = new MainWindow();
            mainWindow.Show();
            this.Close();
        }
    }
}
