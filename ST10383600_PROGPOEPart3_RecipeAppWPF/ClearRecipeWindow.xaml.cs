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
    public partial class ClearRecipeWindow : Window
    {
        public ClearRecipeWindow()
        {
            InitializeComponent();
            LoadRecipes();
        }

        private void LoadRecipes()
        {
            RecipeComboBox.ItemsSource = MainWindow.Recipes.Select(r => r.Name);
        }

        private void Clear_Click(object sender, RoutedEventArgs e)
        {
            var selectedRecipeName = RecipeComboBox.SelectedItem as string;

            var recipe = MainWindow.Recipes.FirstOrDefault(r => r.Name == selectedRecipeName);

            if (recipe != null)
            {
                MainWindow.Recipes.Remove(recipe);
                MessageBox.Show("Recipe cleared successfully.", "Success", MessageBoxButton.OK, MessageBoxImage.Information);
            }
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