using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using KompresijaProjekat2.Models;

namespace KompresijaProjekat2.Services
{
    public class GalagerBTester
    {
        private readonly LDPCMatrix Hmat;
        private readonly int n;
        private readonly int m;
        private readonly List<int>[] varToChecks;
        private readonly List<int>[] checkToVars;

        public GalagerBTester(LDPCMatrix H)
        {
            Hmat = H;
            n = H.n;
            m = H.m;

            varToChecks = new List<int>[n];
            checkToVars = new List<int>[m];
            for (int i = 0; i < n; i++) varToChecks[i] = new List<int>();
            for (int i = 0; i < m; i++) checkToVars[i] = new List<int>();

            for (int i = 0; i < m; i++)
                for (int j = 0; j < n; j++)
                {
                    if (H.H[i, j] == 1)
                    {
                        checkToVars[i].Add(j);
                        varToChecks[j].Add(i);
                    }
                }
        }

        public bool GallagerBDecode(int[] received, double thFraction = 0.5, int maxIter = 50)
        {
            int[] est = (int[])received.Clone();

            int[] threshold = new int[n];
            for (int v = 0; v < n; v++)
            {
                threshold[v] = (int)Math.Ceiling(varToChecks[v].Count * thFraction);
            }

            for (int iter = 0; iter < maxIter; iter++)
            {
                if (IsZeroSyndrome(est)) return true;

                var checkToVarMsg = new Dictionary<(int c, int v), int>();

                for (int c = 0; c < m; c++)
                {
                    int total = 0;
                    foreach (var v in checkToVars[c]) total ^= est[v];

                    foreach (var v in checkToVars[c])
                    {
                        int msg = total ^ est[v];
                        checkToVarMsg[(c, v)] = msg;
                    }
                }

                int[] newEst = (int[])est.Clone();
                for (int v = 0; v < n; v++)
                {
                    int disagree = 0;
                    foreach (var c in varToChecks[v])
                    {
                        int msg = checkToVarMsg[(c, v)];
                        if (msg != est[v]) disagree++;
                    }
                    if (disagree >= threshold[v])
                    {
                        newEst[v] = 1 - est[v];
                    }
                }

                if (Enumerable.SequenceEqual(est, newEst)) break;

                est = newEst;
            }

            return IsZeroSyndrome(est);
        }

        private bool IsZeroSyndrome(int[] bits)
        {
            for (int i = 0; i < m; i++)
            {
                int sum = 0;
                foreach (var v in checkToVars[i]) sum ^= bits[v];
                if (sum != 0) return false;
            }
            return true;
        }

        public (int[] error, int weight) FindMinimalFailingError(int maxSearchWeight = 6, double thFraction = 0.5, int maxIter = 50)
        {
            for (int w = 1; w <= maxSearchWeight; w++)
            {
                foreach (var comb in Combinations(n, w))
                {
                    int[] e = new int[n];
                    foreach (var idx in comb) e[idx] = 1;

                    bool success = GallagerBDecode(e, thFraction, maxIter);
                    if (!success)
                    {
                        return (e, w);
                    }
                }
            }
            return (null, -1);
        }

        private static IEnumerable<int[]> Combinations(int n, int k)
        {
            if (k == 0) { yield return new int[0]; yield break; }
            int[] comb = new int[k];
            for (int i = 0; i < k; i++) comb[i] = i;
            while (true)
            {
                yield return (int[])comb.Clone();
                int i;
                for (i = k - 1; i >= 0; i--)
                {
                    if (comb[i] < n - k + i) break;
                }
                if (i < 0) yield break;
                comb[i]++;
                for (int j = i + 1; j < k; j++) comb[j] = comb[j - 1] + 1;
            }
        }
    }
}
