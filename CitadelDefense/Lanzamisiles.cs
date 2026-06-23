using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CitadelDefense
{
    public class Lanzamisiles : Torreta
    {
        public int MunicionRestante { get; set; }

        public Lanzamisiles(string ubicacion, int municionRestante)
            : base(ubicacion)
        {
            MunicionRestante = municionRestante;
        }

        public override string Disparar()
        {
            return $"El lanzamisiles de {Ubicacion} dispara un misil. Munición restante: {MunicionRestante}.";
        }
    }
}