using System;
using System.Text;

namespace OOP_B1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = Encoding.UTF8;

            Sinhvien[] sinhvien = new Sinhvien[50];

            int i = 0;
            string msv, ten;
            int tuoi;

            Console.WriteLine("--- NHAP THONG TIN SINH VIEN ---");

            do
            {
                Console.WriteLine("Nhap thong tin sinh vien thu " + (i + 1));

                Console.Write("Nhap ma sv: ");
                msv = Console.ReadLine();

                Console.Write("Nhap ten sv: ");
                ten = Console.ReadLine();

                Console.Write("Nhap tuoi sv: ");
                tuoi = Int32.Parse(Console.ReadLine());

                sinhvien[i] = new Sinhvien(msv, ten, tuoi);

                i++;

            } while (i < 2);

            Console.WriteLine("\n--- HIEN THI DANH SACH SINH VIEN ---");

            for (int j = 0; j < 2; j++)
            {
                sinhvien[j].DisplaySV();
            }

            Console.ReadLine();
        }
    }
}