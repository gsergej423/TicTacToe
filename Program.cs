using System;

class Program
{
    static void ResetGame()
    {
        Array.Fill(board, ' ');

        currentPlayer = 'X';
    }

    static bool IsDraw()
    {
        foreach (char cell in board)
        {
            if (cell == ' ')
            {
                return false;
            }
        }

        return true;
    }

    static bool HasWon(char player)
    {
        return

            // Горизонтальные линии
            (board[0] == player && board[1] == player && board[2] == player) ||
            (board[3] == player && board[4] == player && board[5] == player) ||
            (board[6] == player && board[7] == player && board[8] == player) ||

            // Вертикальные линии
            (board[0] == player && board[3] == player && board[6] == player) ||
            (board[1] == player && board[4] == player && board[7] == player) ||
            (board[2] == player && board[5] == player && board[8] == player) ||

            // Диагональные линии
            (board[0] == player && board[4] == player && board[8] == player) ||
            (board[2] == player && board[4] == player && board[6] == player);
    }

    static char[] board =
    {
        ' ', ' ', ' ',
        ' ', ' ', ' ',
        ' ', ' ', ' '
    };

    static char currentPlayer = 'X';

    static void Main()
    {
        while (true)
        {
            ResetGame();

            PlayGame();

            Console.Write("Сыграть ещё раз? (д/н): ");

            string? answer = Console.ReadLine();

            if (!string.Equals(
                answer?.Trim(),
                "д",
                StringComparison.OrdinalIgnoreCase))
            {
                break;
            }
        }

        Console.WriteLine("Спасибо за игру!");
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
        while (true)
        {
            DrawBoard();

            int index = ReadMove();

            board[index] = currentPlayer;

            if (HasWon(currentPlayer))
            {
                DrawBoard();
                Console.WriteLine($"Победил игрок {currentPlayer}!");
                return;
            }

            if (IsDraw())
            {
                DrawBoard();
                Console.WriteLine("Ничья!");
                return;
            }

            currentPlayer = currentPlayer == 'X' ? 'O' : 'X';
        }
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