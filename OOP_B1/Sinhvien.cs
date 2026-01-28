using System;

namespace OOP_B1
{
    internal class Sinhvien
    {
        string msv = "";
        string hoten = "";
        int tuoi = 0;

        public Sinhvien(string _msv, string _hoten, int _tuoi)
        {
            msv = _msv;
            hoten = _hoten;
            tuoi = _tuoi;
        }

        public Sinhvien() : this("2305HTTA001", "Nguyen Van An", 20) { }

        public Sinhvien(string _msv) : this(_msv, "", 0) { }

        public Sinhvien(int _tuoi) : this("", "", _tuoi) { }

        public void DisplaySV()
        {
            Console.WriteLine("Ma sinh vien: " + msv);
            Console.WriteLine("Ho ten:      " + hoten);
            Console.WriteLine("Tuoi:        " + tuoi);
            Console.WriteLine("-------------------------");
        }

        public void DisplayHoten()
        {
            Console.WriteLine("Ho ten: " + hoten);
        }

        public void ChangeHoten(string _newName)
        {
            hoten = _newName;
        }

        public int GetSVTuoi()
        {
            return tuoi;
        }
    }
}