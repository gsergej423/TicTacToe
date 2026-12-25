using System;

class Program
{
    static char[] board =
    {
        ' ', ' ', ' ',
        ' ', ' ', ' ',
        ' ', ' ', ' '
    };

    static char currentPlayer = 'X';

    static void Main()
    {
        PlayGame();
    }

    static int ReadMove()
    {
        while (true)
        {
            Console.Write($"Игрок {currentPlayer}, выберите клетку (1-9): ");

            string? input = Console.ReadLine();

            if (!int.TryParse(input, out int number) ||
                number < 1 || number > 9)
            {
                Console.WriteLine("Ошибка! Введите число от 1 до 9.");
                continue;
            }

            int index = number - 1;

            if (board[index] != ' ')
            {
                Console.WriteLine("Эта клетка уже занята!");
                continue;
            }

            return index;
        }
    }

    static void PlayGame()
    {
        while (!Array.TrueForAll(board, cell => cell != ' '))
        {
            DrawBoard();

            int index = ReadMove();

            board[index] = currentPlayer;

            if (!Array.TrueForAll(board, cell => cell != ' '))
            {
                currentPlayer = currentPlayer == 'X' ? 'O' : 'X';
            }
        }

        DrawBoard();

        Console.WriteLine("Раунд завершён.");
    }

    static void DrawBoard()
    {
        Console.WriteLine();

        for (int row = 0; row < 3; row++)
        {
            int start = row * 3;

            Console.WriteLine(
                $" {GetCell(start)} | {GetCell(start + 1)} | {GetCell(start + 2)} ");

            if (row < 2)
            {
                Console.WriteLine("---+---+---");
            }
        }

        Console.WriteLine();
    }

    static char GetCell(int index)
    {
        return board[index] == ' '
            ? (char)('1' + index)
            : board[index];
    }
}