namespace RecipeManager.Domain.Models
{
    public class Recipe
    {
        public Guid Number { get; set; }
        public string Name { get; set; }
        public int PreparationTime { get; set; }
        public string Difficulty { get; set; }
        public List<string> Ingredients { get; set; }

        public Recipe(int preparationtime, Guid number, string name, string difficulty)//regels in stellen
        {


            if (preparationtime < 1 || preparationtime >= 180)
                throw new ArgumentException("Voorbereidingstijd moet tussen 1 en 180 minuten liggen.");


            //hier wijze we de waarden toe in de get sets hier boven
            PreparationTime = preparationtime;
            Name = name;
            Difficulty = difficulty;
        }

        public override string ToString()
        {
            return $"{Name} ({PreparationTime} min, {Difficulty})";
        }

    }
}
