using System;
using System.Collections.Generic;
using System.Linq; 
using ClinicaSalud.Models; 

class PatientService
{
    // Método principal para registrar
    public static void RegisterPatient(List<Patient> list)
    {
        try 
        {
            Console.WriteLine("\n--- Registration ---");
            Console.Write("Owner ID: ");
            // Uso try-parse para el ID, pero los campos de abajo probarán el catch
            if (!int.TryParse(Console.ReadLine(), out int id)) return;

            Patient owner = list.FirstOrDefault(p => p.Id == id);
            
            if (owner == null)
            {
                Console.WriteLine("New owner! Enter info:");
                Console.Write("Owner Name: "); string n = Console.ReadLine() ?? "";
                Console.Write("Age: "); int a = int.Parse(Console.ReadLine() ?? "0");
                Console.Write("Address: "); string addr = Console.ReadLine() ?? "";
                Console.Write("Phone: "); string ph = Console.ReadLine() ?? "";
                
                owner = new Patient(id, n, a, addr, ph);
                list.Add(owner); 
                owner.Register(); 
            }
            else
            {
                Console.WriteLine($"Owner found: {owner.Name}. Adding a new pet...");
            }

            Console.WriteLine("\n Pet Data ");
            Console.Write("Pet Name: "); string pName = Console.ReadLine() ?? "";
            Console.Write("Species (dog/cat): "); string spec = Console.ReadLine() ?? "";
            Console.Write("Breed: "); string br = Console.ReadLine() ?? "";
            
            //  Si el usuario ingresa texto aquí, el catch de FormatException lo atrapará
            Console.Write("Age: "); int pAge = int.Parse(Console.ReadLine() ?? "0");
            Console.Write("Symptom: "); string symp = Console.ReadLine() ?? "";

            Pet pet = new Pet(pName, pAge, spec, br, symp);
            pet.Owner = owner;
            owner.Pets.Add(pet); 
            
            pet.Register(); 
            pet.MakeSound(); 
        }
        catch (FormatException)
        {
            // Registro de error Logging esto ayuda 
            //  a saber que el usuario falló en la entrada de datos.
            Console.WriteLine("[ERROR LOG]: Invalid number format entered in registration.");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"[ERROR LOG]: Unexpected error: {ex.Message}");
        }
        finally
        {
            // El bloque finally siempre se ejecuta para confirmar el fin del proceso
            Console.WriteLine(" Registration process ended ");
        }
    }

    // Muestra todos los dueños y cada uno, sus mascotas
    public static void ListAll(List<Patient> list)
    {
        if (list.Count == 0) { Console.WriteLine("The list is empty."); return; }
        foreach (var o in list)
        {
            o.ShowInfo(); 
            foreach (var p in o.Pets) p.ShowInfo(); 
        }
    }

    // Busca una mascota usando la excepción personalizada 
    public static void SearchPet(List<Patient> list)
    {
        try
        {
            Console.Write("Enter pet name to search: ");
            string name = Console.ReadLine()?.ToLower() ?? "";
            
            var pet = list.SelectMany(o => o.Pets).FirstOrDefault(p => p.Name.ToLower() == name);
            
            if (pet == null)
            {
                //  Lanzamos nuestra excepción propia si no hay resultados
                throw new MascotaNoEncontradaException($"The pet '{name}' was not found in the database.");
            }

            Console.WriteLine($"Found! {pet.Name} belongs to Owner: {pet.Owner.Name}");
        }
        catch (MascotaNoEncontradaException ex)
        {
            Console.WriteLine($"[CLINIC ALERT]: {ex.Message}");
        }
    }

    public static void PracticeDictionary(List<Patient> list)
    {
        if (list.Count == 0) { Console.WriteLine("No owners to add."); return; }
        var dict = list.ToDictionary(p => p.Id, p => p);
        Console.WriteLine("Dictionary updated.");
    }

    public static void ShowLinqFilters(List<Patient> list)
    {
        var dogs = list.SelectMany(o => o.Pets).Where(p => p.Species.ToLower() == "dog");
        if (!dogs.Any()) { Console.WriteLine("No dogs found."); return; }
        foreach (var d in dogs) Console.WriteLine($"Dog: {d.Name}, Age: {d.Age}");
    }

    public static void ShowStats(List<Patient> list)
    {
        int totalPets = list.Sum(o => o.Pets.Count);
        Console.WriteLine($"Total owners: {list.Count}");
        Console.WriteLine($"Total pets in clinic: {totalPets}");
    }

    public static void UpdateSymptom(List<Patient> list)
    {
        Console.Write("Pet name: ");
        string name = Console.ReadLine()?.ToLower() ?? "";
        foreach (var o in list)
        {
            foreach (var p in o.Pets)
            {
                if (p.Name.ToLower() == name) 
                { 
                    Console.Write("New Symptom: "); 
                    p.Symptom = Console.ReadLine() ?? ""; 
                    Console.WriteLine("Updated.");
                    return;
                }
            }
        }
        Console.WriteLine("Pet not found.");
    }

    public static void RemovePet(List<Patient> list)
    {
        Console.Write("Name of pet to remove: ");
        string name = Console.ReadLine()?.ToLower() ?? "";
        foreach (var o in list)
        {
            var p = o.Pets.FirstOrDefault(x => x.Name.ToLower() == name);
            if (p != null) 
            { 
                o.Pets.Remove(p); 
                Console.WriteLine("Pet removed."); 
                return; 
            }
        }
        Console.WriteLine("Pet not found.");
    }

    //  Uso de la interfaz INotificable para enviar avisos al dueño
    public static void NotifyOwner(List<Patient> list)
    {
        Console.Write("Enter Owner ID to notify: ");
        if (int.TryParse(Console.ReadLine(), out int id))
        {
            var owner = list.FirstOrDefault(o => o.Id == id);
            if (owner != null)
            {
                owner.SendNotification("Your pet has a scheduled check-up tomorrow.");
            }
            else Console.WriteLine("Owner not found.");
        }
    }

    public static void AssignService(List<Patient> list)
    {
        Console.Write("Pet name: ");
        string name = Console.ReadLine()?.ToLower() ?? "";
      
        var pet = list.SelectMany(o => o.Pets).FirstOrDefault(p => p.Name.ToLower() == name);
        if (pet != null)
        {
            Console.WriteLine("1. Consultation | 2. Vaccination");
            string opt = Console.ReadLine() ?? "";
            VeterinaryService s = opt == "1" ? new GeneralConsultation() : new Vaccination();
            s.Attend(); 
        }
        else Console.WriteLine("Pet not found.");
    }
}


class Program
{
    static void Main()
    {
        List<Patient> owners = new List<Patient>(); 
        bool running = true;

        while (running)
        {
            Console.WriteLine("\n CLINIC MENU ");
            Console.WriteLine("1. Register Pet & Owner");
            Console.WriteLine("2. List All Records");
            Console.WriteLine("3. Search Pet (Custom Exception)");
            Console.WriteLine("4. Send Notification (Interfaces)");
            Console.WriteLine("5. Dictionary Practice");
            Console.WriteLine("6. LINQ Filters (Dogs)");
            Console.WriteLine("7. Statistics & Reports");
            Console.WriteLine("8. Update Pet Symptom");
            Console.WriteLine("9. Remove Pet from System");
            Console.WriteLine("10. Assign Veterinary Service");
            Console.WriteLine("11. Exit System");
            Console.Write("Option: "); 

            string c = Console.ReadLine() ?? "";
            
            switch (c)
            {
                case "1": PatientService.RegisterPatient(owners); break;
                case "2": PatientService.ListAll(owners); break;
                case "3": PatientService.SearchPet(owners); break;
                case "4": PatientService.NotifyOwner(owners); break;
                case "5": PatientService.PracticeDictionary(owners); break;
                case "6": PatientService.ShowLinqFilters(owners); break; 
                case "7": PatientService.ShowStats(owners); break;
                case "8": PatientService.UpdateSymptom(owners); break;
                case "9": PatientService.RemovePet(owners); break;
                case "10": PatientService.AssignService(owners); break;
                case "11": 
                    Console.WriteLine("Closing system. Goodbye!");
                    running = false; 
                    break;
                default:
                    Console.WriteLine("Invalid option, please try again.");
                    break;
            }
        }
    }
}