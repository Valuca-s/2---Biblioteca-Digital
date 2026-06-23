using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _2___Biblioteca_Digital
{
    public interface IPrestable
    {
        void Prestar();

        void Devolver();

        bool EstaDisponible();
    }
}
