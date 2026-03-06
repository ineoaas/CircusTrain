using Animals;

namespace WagonOptimizer
{
    public class Wagon
    {
        public List<Animal> Animals;
        public int TotalPoints;
        // Constructor for the Wagon class
        public Wagon()
        {
            Animals = new List<Animal>();
            TotalPoints = 0;
        }
        // Method to add an animal to the wagon
        public bool CanAdd(Animal newAnimal)
        {
            // Is there enough space?
            if (TotalPoints + newAnimal.Points > 10)
            {
                return false;
            }
            // Is it safe to add the new animal?
            for (int i = 0; i < Animals.Count; i++)
            {
                Animal existingAnimal = Animals[i];
                // See if the new animal is a carnivore
                if (newAnimal.Diet == "Carnivore")
                {
                    if (existingAnimal.Diet == "Herbivore")
                    {
                        return false;
                    }
                    // Carnivores will eat any animal smaller than them
                    if (existingAnimal.Points < newAnimal.Points)
                    {
                        return false;
                    }
                }
                // If existing animal is a carnivore, it will eat the new animal if it's smaller
                if (existingAnimal.Diet == "Carnivore")
                {
                    if (newAnimal.Points < existingAnimal.Points)
                    {
                        return false;
                    }
                }
            }
            return true;
        }
        // Method to add an animal to the wagon
        public void AddAnimal(Animal animal)
        {
            Animals.Add(animal);
            TotalPoints = TotalPoints + animal.Points;
        }
        // Printing what's in this wagon
        public void print()
        {
            Console.Write(" Animals: ");
            for (int i = 0; i < Animals.Count; i++)
            {
                Console.Write(Animals[i].Name);
                if (i < Animals.Count - 1) // If its not the last animal
                {
                    Console.Write(", ");
                }
            }
            Console.WriteLine();
            Console.WriteLine(" Total Points: " + TotalPoints + "/10");
        }
    }
}