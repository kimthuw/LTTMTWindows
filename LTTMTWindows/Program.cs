using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LTTMTWindows
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Employee e = new Employee();
            SaleEmployee s = new SaleEmployee();

            e.Ten = "Nguyen Van A";
            e.Tuoi = 30;

            e.TinhLuong();
            s.TinhLuong();

            e = new SaleEmployee();
            e.TinhLuong();

        }
    }
}
