using Animals;

namespace WagonOptimizer
{
    class Program
    {
        static void Main()
        {
            // Testing the wagon optimizer
            List<Animal> test1 = new List<Animal>();
            test1.Add(new Animal("Elephant", "Herbivore", 5));
            test1.Add(new Animal("Horse", "Herbivore", 5));
            test1.Add(new Animal("Sheep", "Herbivore", 3));
            test1.Add(new Animal("Goat", "Herbivore", 3));
            test1.Add(new Animal("Rabbit", "Herbivore", 1));
            test1.Add(new Animal("Mouse", "Herbivore", 1));
            test1.Add(new Animal("Lion", "Carnivore", 5));
            test1.Add(new Animal("Fox", "Carnivore", 1));
            
            List<Wagon> result1 = ArrangeAnimals(test1);
            PrintWagons(result1);
        }
        // Aranging the animals into wagons
        static List<Wagon> ArrangeAnimals(List<Animal> animals)
        {
            List<Wagon> wagons = new List<Wagon>();
            for (int i = 0; i < animals.Count; i++) // Going through every animal
            {
                Animal currentAnimal = animals[i];
                bool animalPlaced = false;

                // Try to place the animal in an existing wagon
                for (int j = 0; j < wagons.Count; j++)
                {
                    Wagon currentWagon = wagons[j];
                    if (currentWagon.CanAdd(currentAnimal))
                    {
                        currentWagon.AddAnimal(currentAnimal);
                        animalPlaced = true;
                        break; // Wagon was found
                    }
                }
                if (animalPlaced == false)
                {
                    Wagon newWagon = new Wagon();
                    newWagon.AddAnimal(currentAnimal);
                    wagons.Add(newWagon);
                }
            }
            return wagons;
        }
        // Printing out all the wagons
        static void PrintWagons(List<Wagon> wagons)
        {
            Console.WriteLine("Number of wagons needed: " + wagons.Count);
            Console.WriteLine();

            for (int i = 0; i < wagons.Count; i++)
            {
                Console.WriteLine("Wagon " + (i + 1) + ":");
                wagons[i].print();
                Console.WriteLine();
            }
        }
    }
}