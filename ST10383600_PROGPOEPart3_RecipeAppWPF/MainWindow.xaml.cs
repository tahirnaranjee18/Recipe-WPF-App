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
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace ST10383600_PROGPOEPart3_RecipeAppWPF
{
    public partial class MainWindow : Window
    {
        public static List<Recipe> Recipes { get; set; } = new List<Recipe>();

        public MainWindow()
        {
            InitializeComponent();
        }

        private void EnterRecipe_Click(object sender, RoutedEventArgs e)
        {
            var recipeEntryWindow = new RecipeEntryWindow();
            recipeEntryWindow.Show();
            this.Close();
        }

        private void DisplayAllRecipes_Click(object sender, RoutedEventArgs e)
        {
            var recipeListWindow = new RecipeListWindow();
            recipeListWindow.Show();
            this.Close();
        }

        private void ScaleRecipe_Click(object sender, RoutedEventArgs e)
        {
            var scaleRecipeWindow = new ScaleRecipeWindow();
            scaleRecipeWindow.Show();
            this.Close();
        }

        private void ResetQuantities_Click(object sender, RoutedEventArgs e)
        {
            var resetRecipeWindow = new ResetRecipeWindow();
            resetRecipeWindow.Show();
            this.Close();
        }

        private void ClearRecipe_Click(object sender, RoutedEventArgs e)
        {
            var clearRecipeWindow = new ClearRecipeWindow();
            clearRecipeWindow.Show();
            this.Close();
        }

        private void Exit_Click(object sender, RoutedEventArgs e)
        {
            var exitConfirmationWindow = new ExitConfirmationWindow();
            exitConfirmationWindow.Show();
        }
    }
}

