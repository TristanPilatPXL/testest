using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using RecipeManager.Domain.Models;
using RecipeManager.Infrastructure;
using System.Threading.Tasks;

namespace RecipeManager.Application
{
    public class RecipesService
    {
        private readonly RecipeJsonRepository _repository;//juiste repo kiezen waar json actief is oops

        public RecipesService(RecipeJsonRepository todoJsonRepository)
        {
            _repository = new RecipeJsonRepository();
        }

        public List<Recipe> GetRecipes()
        {
            return _repository.GetAll();
        }

        public void AddSRecipe(Recipe recipe)
        {

            //Een recept met moeilijkheidsgraad "Moeilijk" moet minstens 3 ingrediënten hebben. Indien dit niet zo is maak je een InvalidDataException met een gepaste melding.Gebruikt de Add van de repository

             if (recipe.Difficulty == "Moeilijk" && recipe.Ingredients.Count < 3)
                throw new InvalidDataException("Een recept met moeilijkheidsgraad 'Moeilijk' moet minstens 3 ingrediënten hebben.");

            _repository.Add(recipe);


        }

        public void DeleteRecipe(Recipe recipe)
        {

            _repository.Delete(recipe);
        }

        public void UpdateRecipe(Recipe recipe)
        {

            _repository.Update(recipe);
        }

        public void SaveRecipe(string path)
        {

            _repository.Save(path);
        }
    }
    
}
