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
    public partial class RecipeDetailsWindow : Window
    {
        private string _recipeName;

        public RecipeDetailsWindow(string recipeName)
        {
            InitializeComponent();
            _recipeName = recipeName;
        }

        private void Next_Click(object sender, RoutedEventArgs e)
        {
            if (!int.TryParse(NumberOfIngredientsTextBox.Text, out int numberOfIngredients) || numberOfIngredients <= 0)
            {
                MessageBox.Show("Please enter a valid number of ingredients.", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }

            if (!int.TryParse(NumberOfStepsTextBox.Text, out int numberOfSteps) || numberOfSteps <= 0)
            {
                MessageBox.Show("Please enter a valid number of steps.", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }

            var ingredientDetailsWindow = new IngredientDetailsWindow(_recipeName, numberOfIngredients, numberOfSteps);
            ingredientDetailsWindow.Show();
            this.Close();
        }

        private void Back_Click(object sender, RoutedEventArgs e)
        {
            var recipeEntryWindow = new RecipeEntryWindow();
            recipeEntryWindow.Show();
            this.Close();
        }
    }
}

