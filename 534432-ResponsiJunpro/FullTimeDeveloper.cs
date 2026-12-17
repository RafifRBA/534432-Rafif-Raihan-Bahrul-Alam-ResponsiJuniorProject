using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _534432_ResponsiJunpro
{
    public class FullTimeDeveloper : Developer
    {
        private const decimal GajiPokok = 5000000m;
        public FullTimeDeveloper(string nama, int idp, int fiturSelesai)
            : base( nama, idp, fiturSelesai)
        {
        }
        public override string StatusKontak => "Full-time";
        public override decimal HitungGaji()
        {
            return GajiPokok + (FiturSelesai * 20_000_000m);
    }
}
