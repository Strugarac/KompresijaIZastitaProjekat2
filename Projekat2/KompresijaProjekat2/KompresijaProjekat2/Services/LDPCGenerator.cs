using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using KompresijaProjekat2.Models;

namespace KompresijaProjekat2.Services
{
    public class LDPCGenerator
    {

        public LDPCMatrix Generate(int n, int m, int wr, int wc, int seed)
        {
            int[,] H = new int[m, n];

            int rows = m / wc;

            for(int i = 0; i < rows; i++)
            {
                for(int j = 0; j < wr; j++)
                {
                    int col = i * wr + j;
                    if(col < n)
                    {
                        H[i, col] = 1;
                    }
                }
            }

            Random rand = new Random(seed);
            for (int g = 1; g < wc; g++)
            {
                int rowStart = g * rows;

                int[] perm = Enumerable.Range(0, n).OrderBy(x => rand.Next()).ToArray();

                for (int i = 0; i < rows; i++)
                {
                    int sourceRow = i;
                    int targetRow = rowStart + i;

                    for (int j = 0; j < n; j++)
                    {
                        H[targetRow, j] = H[sourceRow, perm[j]];
                    }
                }
            }

            return new LDPCMatrix(n,m,wr,wc,seed, H);
        }
    }
}
