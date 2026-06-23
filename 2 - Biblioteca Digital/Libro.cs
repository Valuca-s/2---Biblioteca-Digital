using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _2___Biblioteca_Digital
{
    public class Libro : Material, IPrestable
    {
        private bool disponible = true;

        public void Prestar()
        {
            if( disponible != true)//si esta disponible es true sino lanzo excepcion
            {
                throw new InvalidOperationException("el libro no esta diponible");
            }

            disponible = false;
        }

        public void Devolver()
        {
            disponible = true;
        }

        public bool EstaDisponible()
        {
            return disponible;
        }
    }
}
