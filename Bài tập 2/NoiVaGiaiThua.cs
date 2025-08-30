using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Bài_tập_2
{
    internal class NoiVaGiaiThua
    {
        public static void NoiChuoi()
        {
            string Ho = "Hello";
            string Ten = "World";
            string s = Ho + " " + Ten;
            Console.WriteLine("Nối chuỗi: " + s);
        }
        public static long GiaiThua(int n)
        {
            if (n < 0)
            {
                throw new ArgumentException("Số không được âm");
            }
            if (n == 0 || n == 1)
            {
                return 1;
            }
            long gt = 1;
            for (int i = 2; i <= n; i++)
            {
                gt *= i;
            }
            return gt;
        }
    }
}
