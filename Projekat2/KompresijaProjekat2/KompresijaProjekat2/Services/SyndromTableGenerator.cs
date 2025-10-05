using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using KompresijaProjekat2.Models;

namespace KompresijaProjekat2.Services
{
    public class SyndromTableGenerator
    {
        private readonly LDPCMatrix H;

        public SyndromTableGenerator(LDPCMatrix H)
        {
            this.H = H;
        }

        private int[] ComputeSyndrome(int[] e)
        {
            int m = H.m;
            int n = H.n;
            int[] s = new int[m];

            for (int i = 0; i < m; i++)
            {
                int sum = 0;
                for (int j = 0; j < n; j++)
                {
                    sum ^= (H.H[i, j] & e[j]);
                }
                s[i] = sum;
            }
            return s;
        }

        private void GenerateErrors(int start, int n, int weight, List<int[]> result, int[] current)
        {
            if (weight == 0)
            {
                result.Add((int[])current.Clone());
                return;
            }

            for (int i = start; i < n; i++)
            {
                current[i] = 1;
                GenerateErrors(i + 1, n, weight - 1, result, current);
                current[i] = 0;
            }
        }

        public Dictionary<string, int[]> GenerateSyndromeTable(int maxWeight = 5)
        {
            var table = new Dictionary<string, int[]>(StringComparer.Ordinal);
            int n = H.n;

            for (int w = 1; w <= maxWeight; w++)
            {
                var errors = new List<int[]>();
                GenerateErrors(0, n, w, errors, new int[n]);

                foreach (var e in errors)
                {
                    var s = ComputeSyndrome(e);
                    string key = string.Join("", s);

                    if (!table.ContainsKey(key))
                        table[key] = e;
                }
            }

            return table;
        }

        private int Weight(int[] v) => v.Sum();

        public int FindCodeDistance(Dictionary<string, int[]> table)
        {
            string zeroSyndrome = new string('0', H.m);
            if (table.TryGetValue(zeroSyndrome, out var e))
            {
                return Weight(e);
            }
            return -1;
        }

        public void PrintTable(Dictionary<string, int[]> table)
        {
            Console.WriteLine("Syndrome Table (syndrome -> error vector):\n");
            foreach (var kvp in table.OrderBy(t => t.Key))
            {
                string s = kvp.Key;
                string e = string.Join("", kvp.Value);
                Console.WriteLine($"{s} -> {e}");
            }
        }

    }
}
