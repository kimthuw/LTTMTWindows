using System;
using System.Collections.Generic;
using System.Data.SqlTypes;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LTTMTWindows
{
    internal class Employee
    {
        private String ten;
        private int tuoi;

        public string Ten { get => ten; set => ten = value; }
        public int Tuoi { get => tuoi; set => tuoi = value; }

        public virtual void TinhLuong()
          {
            Console.WriteLine("Tinh luong cho nhan vien.");
          }
        public override string ToString()
        {
            return $"Ten: {Ten}, Tuoi: {Tuoi}";
        }
    }
}
