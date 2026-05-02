using System;
using System.Collections.Generic;

namespace ClinicaSalud.Models
{
    // Aquí demostramos que una clase puede cumplir varios contratos a la vez.
    // Patient es registrable en la base de datos y también puede recibir avisos.
    public class Patient : IRegisterable, INotificable
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public int Age { get; set; }
        public string Address { get; set; }

       
        private string _phoneNumber;
        public string PhoneNumber
        {
            get { return _phoneNumber; }
            set { _phoneNumber = value; }
        }

        
        public List<Pet> Pets { get; set; }

        public Patient(int id, string name, int age, string address, string phoneNumber)
        {
            Id = id;
            Name = name;
            Age = age;
            Address = address;
            PhoneNumber = phoneNumber; 
            // Inicializo la lista para evitar errores de "null" al agregar mascotas
            Pets = new List<Pet>(); 
        }

        // Muestro la información básica del dueño
        public void ShowInfo()
        {
            Console.WriteLine($"OWNER: {Name} (ID: {Id}), Address: {Address}, Phone: {PhoneNumber}");
        }

        // Implementación de IRegistrable
        public void Register()
        {
            Console.WriteLine($"Owner {Name} registered successfully in the system.");
        }

        // Implementación de INotificable para cumplir con el envío de alertas.
        public void SendNotification(string message)
        {
            Console.WriteLine($"[NOTIFICATION to {Name}]: {message}");
        }
    }
}