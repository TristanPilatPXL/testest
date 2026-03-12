using Microsoft.Win32;
using RecipeManager.Application;
using RecipeManager.Domain.Models;
using RecipeManager.Infrastructure;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace RecipeManager.Presentation
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        private readonly RecipesService _recipeService;


        public MainWindow()
        {
            InitializeComponent();

            RecipeJsonRepository jsonRepository = new RecipeJsonRepository();
            _recipeService = new RecipesService(jsonRepository);
        }

        private void LoadJsonButton_Click(object sender, RoutedEventArgs e)
        {

            OpenFileDialog dialog = new OpenFileDialog();
            dialog.Filter = "Text files (*.json)|*.json|All files (*.*)|*.*";

            if (dialog.ShowDialog() == true)
            {
                string filePath = dialog.FileName;
                string content = File.ReadAllText(filePath);
                FillListbox();
            }


        }

        private void FillListbox()
        {
            List<Recipe> recipes = _recipeService.GetRecipes();
            RecipesListBox.ItemsSource = recipes;

            if (recipes.Count == 0)
            {
                SaveJsonButton.IsEnabled = false;
                ExportCsvButton.IsEnabled = false;
            }
            else
            {
                SaveJsonButton.IsEnabled = true;
                ExportCsvButton.IsEnabled = true;

            }

            if(recipesListBox.SelectedItem!= null)
            {
                Recipe selectedRecipe = (Recipe)RecipesListBox.SelectedItem;
                RecipeDetailsWindow detailsWindow = new RecipeDetailsWindow(selectedRecipe);
                detailsWindow.ShowDialog();
            }



        }

        private void SaveJsonButton_Click(object sender, RoutedEventArgs e)
        {

            SaveFileDialog dialog = new SaveFileDialog();
            dialog.Filter = "SaveRecipes (*.json)|*.json|All files (*.*)|*.*";
            dialog.FileName = "SaveRecipes.txt";

            if (dialog.ShowDialog() == true)
            {
                string filePath = dialog.FileName;
                File.WriteAllText(filePath, textBox.Text);
            }
        }

        private void DeleteRecipeButton_Click(object sender, RoutedEventArgs e)
        {
            var todo = recipesListBox.SelectedItem as TodoItem;


            try
            {
                MessageBox.Show("Bent u zeker dat u het recept 'pannekoeken' wilt verwijderen?", MessageBoxButton.YesNo, MessageBoxImage.Warning);

                // Haal de geselecteerde appointment op uit de ListBox
                TodoItem selected = todosListBox.SelectedItem as TodoItem
                    ?? throw new InvalidOperationException("Selecteer een afspraak om te annuleren.");



                _recipeService.DeleteRecipe(selected);
                RefreshTodos();
            }
            catch (ArgumentException ex)
            {
                MessageBox.Show(ex.Message, "Invalid input", MessageBoxButton.OK, MessageBoxImage.Warning);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Unexpected error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
    }
}