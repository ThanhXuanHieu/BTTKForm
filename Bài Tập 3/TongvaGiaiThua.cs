using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Bài_Tập_3
{
    internal class TongvaGiaiThua
    {
        public static int Tong(int n)
        {
            var tong = 0;
            for (int i = 1; i <= n; i++)
            {
                tong = (i * (i + 1)) / 2;
            }
            return tong;
        }
        public static int GiaiThua(int n)
        {
            int giaiThua = 1;
            for (int i = 1; i <= n; i++)
            {
                giaiThua *= i;
            }
            return giaiThua;
        }
    }
}
