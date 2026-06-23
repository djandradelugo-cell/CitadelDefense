using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CitadelDefense
{
    public class Torreta
    {
        private string _ubicacion;

        public string Ubicacion
        {
            get { return _ubicacion; }
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                {
                    _ubicacion = "Ubicación no asignada";
                }
                else
                {
                    _ubicacion = value;
                }
            }
        }

        public Torreta(string ubicacion)
        {
            Ubicacion = ubicacion;
        }

        public virtual string Disparar()
        {
            return $"La torreta ubicada en {Ubicacion} realiza un disparo estándar.";
        }
    }
}