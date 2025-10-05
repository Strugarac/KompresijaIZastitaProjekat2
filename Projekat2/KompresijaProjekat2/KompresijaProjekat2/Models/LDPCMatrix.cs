using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace KompresijaProjekat2.Models
{
    public class LDPCMatrix
    {

        public  int n { get; set; }
        public  int m { get; set; }
        public  int wr { get; set; }
        public  int wc { get; set; }
        public  int seed { get; set; }
        public int[,] H {  get; set; }

        public LDPCMatrix(int n, int m, int wr, int wc, int seed, int[,] H)
        {
            this.n = n;
            this.m = m;
            this.wr = wr;
            this.wc = wc;
            this.seed = seed;
            this.H = H;
        }

        public void Print()
        {
            int m = H.GetLength(0);
            int n = H.GetLength(1);
            for(int i = 0; i < m; i++)
            {
                for(int j = 0; j < n; j++)
                {
                    Console.Write(H[i, j] + " ");
                }
                Console.WriteLine();
            }
        }
    }
}
