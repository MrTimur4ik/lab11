using System;

class Program
{
    class Animal
    {
        public string food;
        public string location;

        public Animal() 
        {
            food = "еда";
            location = "местонахождение";
        }

        public virtual void makeNoise() 
        {
            Console.WriteLine("Вы издали звук");
        }
        public virtual void eat()
        {
            Console.WriteLine("Вы покормили животное");
        }
        public void sleep() 
        {
            Console.WriteLine("Животное спит");
        }
    }

    class Horse : Animal 
    {
        public string speedkmh;
        public string health;
        public Horse()
        {
            health = "very nice";
            speedkmh = "20";
            food = "морковь";
            location = "загон";
        }
        public override void makeNoise()
        {
            Console.WriteLine("игого");
        }
        public override void eat()
        {
            Console.WriteLine("Вы покормили лошадь");
        }
    }

    class Dog : Animal
    {
        public string poroda;
        public string name;
        public Dog()
        {
            poroda = "дворняга";
            name = "рекс";
            food = "кость";
            location = "будка";
        }
        public override void makeNoise()
        {
            Console.WriteLine("гав");
        }
        public override void eat()
        {
            Console.WriteLine("Вы покормили собаку");
        }
    }

    class Cat : Animal
    {
        public string favouritefood;
        public string height;
        public Cat()
        {
            favouritefood = "рыба";
            height = "0.8";
            food = "рыба";
            location = "дом";
        }
        public override void makeNoise()
        {
            Console.WriteLine("мяу");
        }
        public override void eat()
        {
            Console.WriteLine("Вы покормили кота");
        }
    }

    class Veterinar 
    {
        public static void treatAnimal(Animal animal)
        {
            Console.WriteLine($"Еда: {animal.food}");
            Console.WriteLine($"Местонахождение: {animal.location}");
        }
    }

    static void Main(string[] args)
    {
        Console.WriteLine("Введите животное из представленного списка: cat, dog, horse, для вывода его еды и местонахождения");
        string a = Console.ReadLine(); 

        Animal animal = null; 

        
        if (a == "dog")
        {
            animal = new Dog();
            Console.WriteLine("Информация о собаке:");
        }
        else if (a == "cat")
        {
            animal = new Cat();
            Console.WriteLine("Информация о коте:");
        }
        else if (a == "horse")
        {
            animal = new Horse();
            Console.WriteLine("Информация о лошади:");
        }
        else
        {
            Console.WriteLine("Неизвестное животное");
            return; 
        }

        
        Veterinar.treatAnimal(animal);

    }
}