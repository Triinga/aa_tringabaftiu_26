using System.Numerics;
using System.Text;

public static class Dp
{
    private static long calls = 0;

    public static void ResetCalls() => calls = 0;

    public static long GetCalls() => calls;

    public static long CoinRowRec(int[] c, int? n = null)
    {
        int k = n ?? c.Length;
        calls++;
        if (k == 0) return 0;
        if (k == 1) return c[0];
        return Math.Max(c[k - 1] + CoinRowRec(c, k - 2), CoinRowRec(c, k - 1));
    }

    public static long CoinRowMemo(int[] c)
    {
        var memo = new Dictionary<int, long>();
        long F(int n)
        {
            calls++;
            if (memo.TryGetValue(n, out var stored)) return stored;
            long v;
            if (n == 0) v = 0;
            else if (n == 1) v = c[0];
            else v = Math.Max(c[n - 1] + F(n - 2), F(n - 1));
            memo[n] = v;
            return v;
        }
        return F(c.Length);
    }

    private static readonly Dictionary<int, long> memo = new();

    public static long CoinRowMemo2(int[] c)
    {
        long F(int n)
        {
            calls++;
            if (memo.TryGetValue(n, out var stored)) return stored;
            long v;
            if (n == 0) v = 0;
            else if (n == 1) v = c[0];
            else v = Math.Max(c[n - 1] + F(n - 2), F(n - 1));
            memo[n] = v;
            return v;
        }
        return F(c.Length);
    }

    public static CoinRowResult CoinRow(int[] c)
    {
        int n = c.Length;
        var F = new long[n + 1];
        F[0] = 0;
        if (n >= 1) F[1] = c[0];
        for (int i = 2; i <= n; i++)
            F[i] = Math.Max(c[i - 1] + F[i - 2], F[i - 1]);

        var picked = new List<int>();
        int k = n;
        while (k >= 1)
        {
            if (F[k] != F[k - 1])
            {
                picked.Add(k - 1);
                k -= 2;
            }
            else
            {
                k -= 1;
            }
        }
        picked.Reverse();
        return new CoinRowResult(F[n], picked.ToArray());
    }

    public static int[]? ChangeMaking(int[] D, int n)
    {
        var F = new double[n + 1];
        var last = new int[n + 1];
        Array.Fill(F, double.PositiveInfinity);
        F[0] = 0;
        for (int x = 1; x <= n; x++)
        {
            foreach (int d in D)
            {
                if (d <= x && F[x - d] + 1 < F[x])
                {
                    F[x] = F[x - d] + 1;
                    last[x] = d;
                }
            }
        }
        if (double.IsPositiveInfinity(F[n])) return null;

        var coins = new List<int>();
        for (int x = n; x > 0; x -= last[x])
            coins.Add(last[x]);
        return coins.ToArray();
    }

    public static BigInteger CountWays(int[] D, int n)
    {
        var W = new BigInteger[n + 1];
        W[0] = 1;
        foreach (int d in D)
            for (int x = d; x <= n; x++)
                W[x] += W[x - d];
        return W[n];
    }

    public static CoinCollectingResult? CoinCollecting(string[] board)
    {
        int rows = board.Length;
        int cols = board[0].Length;
        var F = new double[rows, cols];
        for (int i = 0; i < rows; i++)
            for (int j = 0; j < cols; j++)
                F[i, j] = double.NegativeInfinity;

        for (int i = 0; i < rows; i++)
        {
            for (int j = 0; j < cols; j++)
            {
                if (board[i][j] == '#') continue;
                int coin = board[i][j] == 'o' ? 1 : 0;
                if (i == 0 && j == 0)
                {
                    F[i, j] = coin;
                    continue;
                }
                double up = i > 0 ? F[i - 1, j] : double.NegativeInfinity;
                double left = j > 0 ? F[i, j - 1] : double.NegativeInfinity;
                F[i, j] = Math.Max(up, left) + coin;
            }
        }
        if (double.IsNegativeInfinity(F[rows - 1, cols - 1])) return null;

        var path = new StringBuilder();
        int r = rows - 1, s = cols - 1;
        while (r > 0 || s > 0)
        {
            double up = r > 0 ? F[r - 1, s] : double.NegativeInfinity;
            double left = s > 0 ? F[r, s - 1] : double.NegativeInfinity;
            if (up >= left)
            {
                path.Insert(0, 'D');
                r--;
            }
            else
            {
                path.Insert(0, 'R');
                s--;
            }
        }
        return new CoinCollectingResult((int)F[rows - 1, cols - 1], path.ToString());
    }
}

public record CoinRowResult(long Value, int[] Picked)
{
    public override string ToString() => $"{{ value: {Value}, picked: [{string.Join(", ", Picked)}] }}";
}

public record CoinCollectingResult(int Max, string Path)
{
    public override string ToString() => $"{{ max: {Max}, path: '{Path}' }}";
}
