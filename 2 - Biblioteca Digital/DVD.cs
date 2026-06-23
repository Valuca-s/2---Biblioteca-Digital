using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _2___Biblioteca_Digital
{
    public class DVD : Material, IPrestable
    {
        bool disponible = true;
        public void Prestar()
        {
            if (!disponible)
            {
                throw new InvalidOperationException("El DVD no esta disponible");
            }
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
