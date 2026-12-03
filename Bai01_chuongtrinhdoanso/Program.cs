using System;

class Program
{
    static void Main()
    {
        Console.OutputEncoding = System.Text.Encoding.UTF8;

        Console.WriteLine("=== CHƯƠNG TRÌNH ĐOÁN SỐ ===");

        // Phát sinh số ngẫu nhiên từ 100 đến 999
        Random random = new Random();
        int targetNumber = random.Next(100, 1000);
        string targetString = targetNumber.ToString();

        // Khai báo biến
        int attempt = 1;
        int MAX_GUESS = 7;
        string feedback = "";

        // Vòng lặp đoán số
        while (feedback != "+++" && attempt <= MAX_GUESS)
        {
            Console.Write($"Lần đoán thứ {attempt}: ");
            string guess = Console.ReadLine();

            // Kiểm tra dữ liệu nhập
            if (guess.Length != 3 ||
                !int.TryParse(guess, out int number) ||
                number < 100 || number > 999)
            {
                Console.WriteLine("Vui lòng nhập số có 3 chữ số!");
                continue;
            }

            // Lấy phản hồi từ máy tính
            feedback = GetFeedback(targetString, guess);

            Console.WriteLine($"Phản hồi từ máy tính: {feedback}");

            attempt++;
        }

        // Thông báo kết quả
        if (feedback == "+++")
        {
            Console.WriteLine(
                $"Người chơi đã đoán đúng sau {attempt - 1} lần. Trò chơi kết thúc!"
            );
        }
        else
        {
            Console.WriteLine(
                $"Người chơi đã đoán hết 7 lần. Trò chơi kết thúc! Số cần đoán là: {targetNumber}"
            );
        }

        Console.ReadLine();
    }

    // Hàm GetFeedback
    static string GetFeedback(string target, string guess)
    {
        string feedback = "";

        for (int i = 0; i < target.Length; i++)
        {
            if (target[i] == guess[i])
            {
                feedback += "+";
            }
            else if (target.Contains(guess[i].ToString()))
            {
                feedback += "?";
            }
        }

        return feedback;
    }
}
