using RecipeManager.Application;
using RecipeManager.Domain.Models;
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

namespace RecipeManager.Presentation
{
    /// <summary>
    /// Interaction logic for RecipeEditWindow.xaml
    /// </summary>
    public partial class RecipeEditWindow : Window
    {
        private readonly Recipe recipe;

        private readonly RecipesService _recipeService;



        public RecipeEditWindow()
        {
            InitializeComponent();
        }

        private void RefreshListbox()
        {
            if (recipe != null)
            {
                Recipe = recipe;
                nameTextBox.Text = recipe.Name;
                preparationTimeTextBox.Text = recipe.PreparationTime.ToString();
                difficultyComboBox.Text = recipe.Difficulty;
                RefreshListBox();
                Title = "Wijzig recept";
            }
            else
            {
                Recipe = new Recipe();
                Title = "Nieuw recept";
            }
        }

        private void addIngredientButton_Click(object sender, RoutedEventArgs e)
        {
            //Met de knop Voeg ingrediënt toe ga je een nieuw ingrediënt toevoegen aan het recept. Lees hiervoor de Textbox uit en voeg deze toe aan de lijst van ingrediënten.

                string newIngredient = ingredientTextBox.Text.Trim();
            RefreshListbox();

        }

        private void removeIngredientButton_Click(object sender, RoutedEventArgs e)
        {
            //De knop Verwijder gaat het geselecteerde ingrediënt verwijderen uit de lijst.TIP: Recipe.Ingredients is een List. Gebruik de gekende methode om een item hieruit te verwijderen.

            if (ingredientsListBox.SelectedItem != null)
            {
                Recipe selectedRecipe = (Recipe)ingredientsListBox.SelectedItem;
                recipe.Ingredients.Remove(selectedRecipe.Name);

            }

        }
    }
}
