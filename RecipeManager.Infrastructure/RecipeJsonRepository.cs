using RecipeManager.Domain.Models;
using System.Diagnostics;
using System.Text.Json;


namespace RecipeManager.Infrastructure
{
    public class RecipeJsonRepository
    {
        private readonly string _dataFolder;
        private readonly string _filePath;

        public RecipeJsonRepository()//check of folder en bestand bestaat zo nee dan maak het aan
        {
            _dataFolder = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Recept");
            _filePath = Path.Combine(_dataFolder, "recepten.json");

            if (!Directory.Exists(_dataFolder))
                Directory.CreateDirectory(_dataFolder);

            // ✅ Schrijf "[]" (lege JSON array) in plaats van een leeg bestand
            if (!File.Exists(_filePath))
                File.WriteAllText(_filePath, "[]");
        }

        public List<Recipe> GetAll()//leest het bestand
        {
            string json = File.ReadAllText(_filePath);//hier maken we duidleijk welk bestand het moet lezen
            return JsonSerializer.Deserialize<List<Recipe>>(json) ?? new List<Recipe>();//hier zetten we json tekst terug om naar c# objecten

        }

        public void Add(Recipe recipe)
        {
            try
            {
                List<Recipe> recipes = Get();   // Lees bestaande data
                recipes.Add(recipe);
                recipes.Guid.NewGuid();
                string json = JsonSerializer.Serialize(recipes, new JsonSerializerOptions { WriteIndented = true });// hier zetten we c# objecten om naar json
                File.WriteAllText(_filePath, json); // Sla alles op
            }
            catch (Exception ex)
            {
                Debug.WriteLine("[RecipeJsonRepository] Error writing file: " + ex);
                throw;
            }
        }

        public void Update(Recipe recipe)
        {
            // Stap 1: Lees alle bestaande appointments uit het JSON bestand
            List<Recipe> recipes = Get();

            // Stap 2: Zoek de index van de appointment met dezelfde titel
            // FindIndex geeft -1 terug als er niks gevonden wordt
            int index = recipes.FindIndex(r => r.Id == recipe.Id);

            // Stap 3: Als de appointment niet bestaat, gooi een foutmelding
            if (index == -1)
                throw new InvalidOperationException("Appointment niet gevonden.");

            // Stap 4: Vervang de oude appointment door de nieuwe op dezelfde positie
            recipes[index] = recipe;

            // Stap 5: Zet de bijgewerkte lijst terug om naar JSON
            string json = JsonSerializer.Serialize(recipes);

            // Stap 6: Overschrijf het bestand met de nieuwe lijst (met de geüpdatete versie)
            File.WriteAllText(_filePath, json);
        }

        public void Delete(Recipe recipe)
        {
            // Stap 1: Lees alle bestaande appointments uit het JSON bestand
            List<Recipe> recipes = Get();


            // Stap 2: Zoek de appointment die overeenkomt met de meegegeven titel
            // FirstOrDefault geeft null terug als er niks gevonden wordt
            Recipe toCancel = recipes.FirstOrDefault(a =>
                a.Title.Equals(recipe.Title, StringComparison.OrdinalIgnoreCase));


            // Stap 3: Als de appointment niet bestaat, gooi een foutmelding
            if (toCancel == null)
                throw new InvalidOperationException("Appointment niet gevonden.");


            // Stap 4: Verwijder de gevonden appointment uit de lijst
            recipes.Remove(toCancel);


            // Stap 5: Zet de bijgewerkte lijst terug om naar JSON
            string json = JsonSerializer.Serialize(recipes);


            // Stap 6: Overschrijf het bestand met de nieuwe lijst (zonder de verwijderde)
            File.WriteAllText(_filePath, json);
        }

        public void Save(string jsonFile)
        {
            //Serializeer de lijst van recepten in een JSON string en schrijf deze vervolgens weg naar het bestand uit de parameter jsonFile.

        }
    }
}
