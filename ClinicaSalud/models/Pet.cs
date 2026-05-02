using System;

namespace ClinicaSalud.Models
{
    // La mascota hereda de Animal y firma el contrato IRegisterable.
    // Esto asegura que tanto dueños como mascotas tengan un proceso de registro.
    public class Pet : Animal, IRegisterable
    {
        public string Breed { get; set; } 
        public Patient Owner { get; set; } // Enlace al dueño para la relación 1 a muchos
        public string Symptom { get; set; }

        // Paso los datos a la clase base Animal
        public Pet(string name, int age, string species, string breed, string symptom)
            : base(name, age, species)
        {
            Breed = breed;
            Symptom = symptom;
        }

        // Polimorfismo: personalizo el sonido según la especie
        public override void MakeSound()
        {
            if (Species.ToLower() == "dog") Console.WriteLine("Woof!");
            else if (Species.ToLower() == "cat") Console.WriteLine("Meow!");
            else Console.WriteLine("Animal sound...");
        }

        // Muestro la info de la mascota de forma resumida
        public void ShowInfo()
        {
            Console.WriteLine($" - Pet: {Name} ({Species}), Breed: {Breed}, Age: {Age}, Symptom: {Symptom}");
        }

        // Implementación obligatoria de la interfaz
        public void Register()
        {
            Console.WriteLine($"Pet {Name} registered successfully in the clinic database.");
        }
    }
}