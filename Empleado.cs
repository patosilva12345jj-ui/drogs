using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WpfApp2
{
    class Empleado
    {
        //propiedades
        public string Nombre { get; set; }
        public double Salario { get; set; }
        //constructores
        public Empleado()
        {
            Nombre = "no definido";
            Salario = 0;

        }
        public Empleado(string nom, double sal)
        {
            Nombre = nom;
            Salario = sal;

        }
        //funcionalidad
        public string verDatos()
        {

            return ("empleado: " + Nombre + "\nsu Salario: " + Salario);

        }
    }
}
