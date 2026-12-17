using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _534432_ResponsiJunpro
{
    public abstract class Developer
    {
        private string _nama = "";
        private int _fitur;
        public string Nama
        {
            get { return _nama; }
            set { _nama = value; }
        }
        public int FiturSelesai
        {
            get => _fitur;

            set { 
                _fitur = value; 
            }
        }
        protectedDeveloper(int id, string nama, string statusKontrak, string namaProyek, int fiturSelesai, int jumlahBug)
        {
            Id = id;
            Nama = nama;
            StatusKontrak = statusKontrak;
            NamaProyek = namaProyek;
            FiturSelesai = fiturSelesai;
            JumlahBug = jumlahBug;
        }
        public abstract double HitungPerforma();
    }
}
