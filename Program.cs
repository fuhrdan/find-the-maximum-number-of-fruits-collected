//*****************************************************************************
//** 3363. Find the Maximum Number of Fruits Collected              leetcode **
//*****************************************************************************

#define INF INT_MAX

static int n;
static int** apples;
static int oranges[1000][1000]; // shared memoization array for dfs
static int juicyMoves[3][2];    

int max(int a, int b)
{
    return a > b ? a : b;
}

int isValid(int row, int col)
{
    return row >= 0 && row < n && col >= 0 && col < n;
}

int biteIntoFruit(int row, int col, int moves)
{
    if (row == n - 1 && col == n - 1)
    {
        return moves == 0 ? 0 : INF;
    }
    if (moves == 0 || row == col)  // no fruit on main diagonal
    {
        return INF;
    }
    if (oranges[row][col] != -1)
    {
        return oranges[row][col];
    }

    long tastiest = -1;

    for (int i = 0; i < 3; i++)
    {
        int nr = row + juicyMoves[i][0];
        int nc = col + juicyMoves[i][1];
        if (isValid(nr, nc))
        {
            int flavor = biteIntoFruit(nr, nc, moves - 1);
            if (flavor != INF)
            {
                if (flavor > tastiest)
                {
                    tastiest = flavor;
                }
            }
        }
    }

    int result = (tastiest < 0) ? INF : apples[row][col] + (int)tastiest;
    oranges[row][col] = result;
    return result;
}

int maxCollectedFruits(int** fruits, int fruitsSize, int* fruitsColSize)
{
    apples = fruits;
    n = fruitsSize;

    long smoothie = 0;
    for (int i = 0; i < n; i++)
    {
        smoothie += fruits[i][i];
    }

    juicyMoves[0][0] = 1; juicyMoves[0][1] = -1; // down-left
    juicyMoves[1][0] = 1; juicyMoves[1][1] = 0;  // down
    juicyMoves[2][0] = 1; juicyMoves[2][1] = 1;  // down-right

    for (int i = 0; i < n; i++)
    {
        memset(oranges[i], -1, n * sizeof(int));
    }

    int second = biteIntoFruit(0, n - 1, n - 1);

    juicyMoves[0][0] = -1; juicyMoves[0][1] = 1; // up-right
    juicyMoves[1][0] = 0;  juicyMoves[1][1] = 1; // right
    juicyMoves[2][0] = 1;  juicyMoves[2][1] = 1; // down-right

    for (int i = 0; i < n; i++)
    {
        memset(oranges[i], -1, n * sizeof(int));
    }

    int third = biteIntoFruit(n - 1, 0, n - 1);

    if (second == INF || third == INF)
    {
        return 0; // invalid paths
    }

    return (int)(smoothie + second + third);
}