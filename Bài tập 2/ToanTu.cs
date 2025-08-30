using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BTWindowForm
{
    internal class ToanTu
    {
        public static void Cong(int a, int b, ref int s)
        {
            s = a + b;
        }
        public static int Tru(int a, int b)
        {
            return a - b;
        }
        public static int Tich(int a, int b)
        {
            return a * b;
        }
        public static float Thuong(int a, int b)
        {
            if (b != 0)
                return (float)a / b;
            else
                throw new DivideByZeroException("Không thể chia cho 0");
        }

    }
}
