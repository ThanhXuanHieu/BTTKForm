using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Bài_Tập_3
{
    internal class TachvaThuTu
    {
        public static void TachChuoi(string hoten, out string s1, out string s2)
        {
            hoten = hoten.Trim(); 
            int vt = hoten.LastIndexOf(' '); 

            if (vt != -1)
            {
                s1 = hoten.Substring(0, vt);  
                s2 = hoten.Substring(vt + 1); 
            }
            else
            {
                s1 = "";      
                s2 = hoten;   
            }
        }

        public static bool ThuTu(int n1, int n2)
        {
           return n2 == n1 + 1;
        }
    }
}
