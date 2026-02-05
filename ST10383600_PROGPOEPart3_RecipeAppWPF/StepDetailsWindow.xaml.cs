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
    public partial class StepDetailsWindow : Window
    {
        private string _recipeName;
        private List<Ingredient> _ingredients;
        private int _numberOfSteps;
        private int _currentStepIndex = 0;
        private List<string> _steps = new List<string>();

        public StepDetailsWindow(string recipeName, List<Ingredient> ingredients, int numberOfSteps)
        {
            InitializeComponent();
            _recipeName = recipeName;
            _ingredients = ingredients;
            _numberOfSteps = numberOfSteps;
            UpdateLabels();
        }

        private void UpdateLabels()
        {
            StepDescriptionLabel.Content = $"Enter Step {_currentStepIndex + 1} Description:";
        }

        private void Next_Click(object sender, RoutedEventArgs e)
        {
            _steps.Add(StepDescriptionTextBox.Text);

            _currentStepIndex++;

            if (_currentStepIndex < _numberOfSteps)
            {
                StepDescriptionTextBox.Clear();
                StepDescriptionTextBox.Focus();
                UpdateLabels();
            }
            else
            {
                var recipe = new Recipe
                {
                    Name = _recipeName,
                    Ingredients = _ingredients,
                    Steps = _steps
                };

                MainWindow.Recipes.Add(recipe);

                if (recipe.Ingredients.Sum(i => i.Calories) > 300)
                {
                    MessageBox.Show("Warning: This recipe exceeds 300 calories.", "Warning", MessageBoxButton.OK, MessageBoxImage.Warning);
                }

                var intermediaryWindow = new IntermediaryWindow();
                intermediaryWindow.Show();
                this.Close();
            }
        }

        private void Back_Click(object sender, RoutedEventArgs e)
        {
            var ingredientDetailsWindow = new IngredientDetailsWindow(_recipeName, _ingredients.Count, _numberOfSteps);
            ingredientDetailsWindow.Show();
            this.Close();
        }
    }

}
