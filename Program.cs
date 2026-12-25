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
        int first = ReadMove();

        board[first] = currentPlayer;

        Console.WriteLine("Клетка занята. Попробуйте выбрать её повторно.");

        int second = ReadMove();

        Console.WriteLine($"Принят ход в клетку {second + 1}.");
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
}