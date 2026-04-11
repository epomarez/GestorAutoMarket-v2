/*
    UNED I Cuatrimestre.
    Proyecto 1: Gestor AutoMarket.
    Descripcion: Este es un proyecto en C# desarrollado en Visual Studio 2022, 
    y forma parte del curso de Programación Avanzada en la UNED (Costa Rica).
    Estudiante: Edrey Pomarez.
    Fecha: 21 de Febrero del 2026
 */

namespace GestorAutoMarket_v2.Entidades
{
    public class Cliente : Persona
    {
        public DateTime FechaRegistro { get; set; }
        public bool Activo { get; set; }

        public Cliente(int id, string identificacion, string nombreCompleto,
            DateTime fechaNacimiento, DateTime fechaRegistro) : base(id, identificacion, nombreCompleto, fechaNacimiento)
        {
            this.FechaRegistro = fechaRegistro;
        }
    }
}
