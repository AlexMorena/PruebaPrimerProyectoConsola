using System;
using System.Collections.Generic;
using System.Text;

namespace PruebaPrimerProyectoConsola
{
    internal class Class02DiaSemana
    {
        public static string GetDiaSemana(int dia, int mes, int anyo)
        {
            DateTime fecha = new DateTime(anyo, mes, dia);
            return fecha.DayOfWeek.ToString();
        }
    }
}
