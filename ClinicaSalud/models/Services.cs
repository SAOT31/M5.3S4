using System;

namespace ClinicaSalud.Models
{
    //  Se eligió Interfaz para el registro porque tanto humanos (Patient) 
    // como animales (Pet) se registran, pero no comparten la misma raíz biológica.
    public interface IRegisterable
    {
        void Register();
    }
    
    
    public interface IAtendible
    {
        void Attend();
    }

    
    // No todos los objetos del sistema necesitan ser notificados, así evitamos herencia innecesaria.
    public interface INotificable
    {
        void SendNotification(string message);
    }

    //  Excepción personalizada para errores específicos del negocio.
    // Esto es mejor que un error genérico porque nos dice exactamente qué falta.
    public class MascotaNoEncontradaException : Exception
    {
        public MascotaNoEncontradaException(string message) : base(message) { }
    }

    // Clase abstracta: sigue siendo útil para servicios que sí comparten una base veterinaria.
    public abstract class VeterinaryService : IAtendible
    {
        public abstract void Attend();
    }

    public class GeneralConsultation : VeterinaryService
    {
        public override void Attend() { Console.WriteLine("Attending general consultation."); }
    }

    public class Vaccination : VeterinaryService
    {
        public override void Attend() { Console.WriteLine("Applying vaccination."); }
    }
}