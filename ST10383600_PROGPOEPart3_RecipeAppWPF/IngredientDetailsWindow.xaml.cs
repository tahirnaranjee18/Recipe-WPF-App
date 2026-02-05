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
    public partial class IngredientDetailsWindow : Window
    {
        private string _recipeName;
        private int _numberOfIngredients;
        private int _numberOfSteps;
        private int _currentIngredientIndex = 0;
        private List<Ingredient> _ingredients = new List<Ingredient>();

        public IngredientDetailsWindow(string recipeName, int numberOfIngredients, int numberOfSteps)
        {
            InitializeComponent();
            _recipeName = recipeName;
            _numberOfIngredients = numberOfIngredients;
            _numberOfSteps = numberOfSteps;
            UpdateLabels();
        }

        private void UpdateLabels()
        {
            IngredientNameLabel.Content = $"Enter Ingredient {_currentIngredientIndex + 1} Name:";
            IngredientQuantityLabel.Content = $"Enter Ingredient {_currentIngredientIndex + 1} Quantity:";
            IngredientUnitLabel.Content = $"Enter Ingredient {_currentIngredientIndex + 1} Unit of Measurement:";
            IngredientCaloriesLabel.Content = $"Enter Ingredient {_currentIngredientIndex + 1} Calories:";
            IngredientFoodGroupLabel.Content = $"Enter Ingredient {_currentIngredientIndex + 1} Food Group:";
        }

        private void Next_Click(object sender, RoutedEventArgs e)
        {
            var ingredient = new Ingredient
            {
                Name = IngredientNameTextBox.Text,
                Quantity = double.Parse(IngredientQuantityTextBox.Text),
                OriginalQuantity = double.Parse(IngredientQuantityTextBox.Text),
                Unit = IngredientUnitTextBox.Text,
                Calories = int.Parse(IngredientCaloriesTextBox.Text),
                OriginalCalories = int.Parse(IngredientCaloriesTextBox.Text),
                FoodGroup = (FoodGroupComboBox.SelectedItem as ComboBoxItem)?.Content.ToString()
            };
            _ingredients.Add(ingredient);

            _currentIngredientIndex++;

            if (_currentIngredientIndex < _numberOfIngredients)
            {
                IngredientNameTextBox.Clear();
                IngredientQuantityTextBox.Clear();
                IngredientUnitTextBox.Clear();
                IngredientCaloriesTextBox.Clear();
                FoodGroupComboBox.SelectedIndex = -1;
                IngredientNameTextBox.Focus();
                UpdateLabels();
            }
            else
            {
                var stepDetailsWindow = new StepDetailsWindow(_recipeName, _ingredients, _numberOfSteps);
                stepDetailsWindow.Show();
                this.Close();
            }
        }

        private void Back_Click(object sender, RoutedEventArgs e)
        {
            var recipeDetailsWindow = new RecipeDetailsWindow(_recipeName);
            recipeDetailsWindow.Show();
            this.Close();
        }
    }
}

