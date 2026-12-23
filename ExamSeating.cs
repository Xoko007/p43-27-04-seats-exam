static class ExamSeating
{
    // Условие: README.md, пункт 3.
    public static int[,] Arrange(int rows, int cols, int teams)
    {
        int[,] seats = new int[rows, cols];
        int student = 0;
        for (int r = 0; r < rows; r++)
        {
            for (int c = 0; c < cols; c++)
            {
                if ((r + c) % 2 != 0 || student >= teams * 2)
                    continue;
                seats[r, c] = student / 2 + 1;
                student++;
            }
        }
        return seats;
    }
}
