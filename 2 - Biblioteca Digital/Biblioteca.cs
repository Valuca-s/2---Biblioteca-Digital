using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization.Formatters;
using System.Text;
using System.Threading.Tasks;

namespace _2___Biblioteca_Digital
{
    public class Biblioteca
    {
        public List<Material> materiales = new List<Material>();

        public void AgregarMaterial(Material material)
        {
            materiales.Add(material);
            Console.WriteLine("se aniadio con exito");
        }

        public void MostrarMaterial()
        {
            foreach (Material material in materiales)
            {
                Console.WriteLine(material);
            }
        }

        public Material BuscarMaterial(string titulo)
        {
            foreach (Material material in materiales)
            {
                if (material.Titulo == titulo)
                {
                    return material;
                }
            }

            return null;
        }
    }
}
