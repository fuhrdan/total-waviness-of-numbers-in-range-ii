//*****************************************************************************
//** 3753. Total Waviness of Numbers in Range II                    leetcode **
//*****************************************************************************

typedef struct
{
    long long count;
    long long sum;
} DPResult;

static char digits[20];
static int len;

static DPResult memo[20][3][11][11];
static char seen[20][3][11][11];

static DPResult dfs(int pos,
                    int tight,
                    int state,
                    int prev2,
                    int prev1)
{
    DPResult retval;
    retval.count = 0;
    retval.sum = 0;

    if (pos == len)
    {
        retval.count = 1;
        return retval;
    }

    if (!tight && seen[pos][state][prev2][prev1])
    {
        return memo[pos][state][prev2][prev1];
    }

    int limit = tight ? (digits[pos] - '0') : 9;

    for (int d = 0; d <= limit; d++)
    {
        int nextTight = tight && (d == limit);

        if (state == 0)
        {
            if (d == 0)
            {
                DPResult child = dfs(pos + 1,
                                     nextTight,
                                     0,
                                     10,
                                     10);

                retval.count += child.count;
                retval.sum += child.sum;
            }
            else
            {
                DPResult child = dfs(pos + 1,
                                     nextTight,
                                     1,
                                     10,
                                     d);

                retval.count += child.count;
                retval.sum += child.sum;
            }
        }
        else if (state == 1)
        {
            DPResult child = dfs(pos + 1,
                                 nextTight,
                                 2,
                                 prev1,
                                 d);

            retval.count += child.count;
            retval.sum += child.sum;
        }
        else
        {
            int contribution = 0;

            if ((prev1 > prev2 && prev1 > d) ||
                (prev1 < prev2 && prev1 < d))
            {
                contribution = 1;
            }

            DPResult child = dfs(pos + 1,
                                 nextTight,
                                 2,
                                 prev1,
                                 d);

            retval.count += child.count;
            retval.sum += child.sum +
                          child.count * (long long)contribution;
        }
    }

    if (!tight)
    {
        seen[pos][state][prev2][prev1] = 1;
        memo[pos][state][prev2][prev1] = retval;
    }

    return retval;
}

static long long solve(long long n)
{
    if (n <= 0)
    {
        return 0;
    }

    sprintf(digits, "%lld", n);
    len = (int)strlen(digits);

    memset(seen, 0, sizeof(seen));

    DPResult result = dfs(0, 1, 0, 10, 10);

    return result.sum;
}

long long totalWaviness(long long num1, long long num2)
{
    return solve(num2) - solve(num1 - 1);
}