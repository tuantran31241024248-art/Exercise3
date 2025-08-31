using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace exercise3
{
    internal class Program
    {
      
    
        private static void Main(string[] args)
        {
            game_engine();
            dice_game();
        }

        static void game_engine()
        
            {
                Console.OutputEncoding = System.Text.Encoding.UTF8;
                Console.WriteLine("\nChào mừng đến với trò chơi đoán số\n ");
                int quy = 100;
                int sovanthang = 0, sovanthua = 0;
                do
                {
                    if (quy <= 0)
                    {
                        Console.WriteLine("Bạn hết quỹ, trò chơi kết thúc!");
                        break;
                    }
                    Console.WriteLine("Level:\n\tKhó: 4 lần chơi(thắng/thua 4$)\n\tTrung bình: 7 lần chơi(thắng/thua 7$)\n\tDễ: 10 lần chơi(thắng/thua 10$)");
                    Console.Write("Bạn chọn cấp độ nào? [1=Khó ; 2= Trung bình; 3 = Dễ]: ");
                    int level;
                    while (!int.TryParse(Console.ReadLine(), out level) || level < 1 || level > 3)
                    {
                        Console.Write("Vui lòng chọn lại cấp độ hợp lệ [1=Khó ; 2= Trung bình; 3 = Dễ]: ");
                    }
                    int solanchoi;
                    int cuoc;

                    if (level == 1) { solanchoi = 4; cuoc = 4; }
                    else if (level == 2) { solanchoi = 7; cuoc = 7; }
                    else { solanchoi = 10; cuoc = 10; }
                    Random rnd = new Random();
                    int comp_num = rnd.Next(1, 101);
                    bool win = false;
                    for (int i = 0; i < solanchoi; i++)
                    {
                        int user_num;
                        Console.Write($"{i + 1}.Bạn đoán số máy tính đã chọn (1-100): ");
                        string input = Console.ReadLine();
                        if (!int.TryParse(input, out user_num) || user_num < 1 || user_num > 100)
                        {
                            Console.WriteLine("Vui lòng nhập một số hợp lệ từ 1 đến 100."); i--;
                            continue;
                        }
                        if (user_num == comp_num)
                        {
                            Console.WriteLine("Congratulations!! ");
                            win = true;
                            break;
                        }
                        else
                        {
                            if (user_num < comp_num)

                                Console.WriteLine("Số máy tính chọn lớn hơn số bạn nghĩ");

                            else

                                Console.WriteLine("Số máy tính chọn nhỏ hơn số bạn nghĩ");
                        }
                        Console.WriteLine("Bạn còn " + (solanchoi - i - 1) + " lần đoán\n");
                        if (i == solanchoi - 1 && win == false)
                        {
                            Console.WriteLine("Số máy tính chọn là : " + comp_num);
                            Console.WriteLine("Game Over!!");
                        }

                    }
                    if (win)
                    {
                        quy += cuoc;
                        sovanthang++;
                        Console.WriteLine($"Bạn đã thắng! Số tiền hiện tại của bạn là: {quy}$");
                    }
                    else
                    {
                        quy -= cuoc;
                        sovanthua++;
                        Console.WriteLine($"Bạn đã thua! Số tiền hiện tại của bạn là: {quy}$");
                    }
                    Console.WriteLine("\nThống kê : Thắng :{0} | Thua :{1}", sovanthang, sovanthua);
                    Console.WriteLine("Dám chơi nữa không?<c/k>");
                    string tl = Console.ReadLine();
                    if (tl == "k")
                    {
                        Console.WriteLine("Cảm ơn bạn đã chơi trò chơi này");
                        break;
                    }
                } while (true);
            }
        static void dice_game()
        {








     
      
            Console.WriteLine("Chào mừng bạn đến với trò chơi tài xỉu.");
            Console.OutputEncoding = System.Text.Encoding.UTF8;
            int quy = 100;
            do
            {
                if (quy <= 0)
                {
                    Console.WriteLine("Bạn hết quỹ rồi, kết thúc trò chơi");
                    break;
                }

                // máy tính nghĩ ngẫu nhiên 2 con xúc xắc
                Random rnd = new Random();
                int die_1 = rnd.Next(6) + 1;
                int die_2 = rnd.Next(6) + 1;
                int pair_of_dice = die_1 + die_2;

                // hỏi người chơi đoán tài/xỉu/5
                // ...
                // so sánh,....
                Console.WriteLine("Bạn đoán tài, xỉu hay 5, vui lòng nhập \"tai\", \"xiu\" hoặc \"5\": ");
                string guess;
                while (true)
                {
                    guess = Console.ReadLine();
                    if (guess.ToLower().Equals("tai"))
                    {
                        Console.WriteLine("Bạn đã chọn tài");
                        break;
                    }
                    else if (guess.ToLower().Equals("xiu"))
                    {
                        Console.WriteLine("Bạn đã chọn xỉu");
                        break;
                    }
                    else if (guess.ToLower().Equals("5"))
                    {
                        Console.WriteLine("Bạn đã chọn 5");
                        break;
                    }
                    else
                    {
                        Console.WriteLine("Lựa chọn không hợp lệ, vui lòng nhập \"tai\", \"xiu\" hoặc \"5\":");
                    }
                }
                Console.WriteLine("Tổng 2 xúc xắc là: {0} + {1} = {2}", die_1, die_2, pair_of_dice);
                if (guess.ToLower().Equals("tai") && pair_of_dice > 5)
                {
                    Console.WriteLine("Bạn đã thắng");
                    quy += 5;
                }
                else if (guess.ToLower().Equals("xiu") && pair_of_dice < 5)
                {
                    Console.WriteLine("Bạn đã thắng");
                    quy += 5;
                }
                else if (guess.ToLower().Equals("5") && pair_of_dice == 5)
                {
                    Console.WriteLine("Bạn đã thắng");
                    quy += 15;
                }
                else
                {
                    Console.WriteLine("Bạn đã thua");
                    quy -= 5;
                }
                Console.WriteLine("Số dư của bạn là: {0}", quy);

                // hỏi người chơi có tiếp tục
                Console.Write("\nDám chơi nữa không? <c/k>: ");
                string tl = Console.ReadLine();
                if (tl.ToLower().Equals("k"))
                {
                    Console.WriteLine("Bye, hẹn gặp lại");
                    break; // thoát khỏi do..while
                }
            } while (true);

            // report ở đây
        }
    }
}
    
    

