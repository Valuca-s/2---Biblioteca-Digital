using _2___Biblioteca_Digital;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _2___Biblioteca_Digital
{
    public abstract class Material
    {
        public string Titulo { get; set; }

        public string Autor { get; set; }

        public int Ano { get; set; }

        public string ToString()
        {
            return $"{Titulo} - {Autor} - {Ano}";
        }
    }
}
