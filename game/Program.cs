using System;

namespace game
{
    class Program
    {
        static void Main(string[] args)
        {
            Random  random = new Random();
            bool playAgain = true;
            String player;
            String computer;
            String answer;

            while (playAgain)
            {
                player = "";
                computer = "";
                answer = "";
                while (player != "ROCK" && player != "PAPER" && player != "SCISSORS" )
                {
                    Console.Write("Enter ROCK, PAPER or SCISSORS: ");
                    player = Console.ReadLine();
                    player = player.ToUpper();
                }
                
                
                switch (random.Next(1,4))
                {
                    case 1:
                        computer = "ROCK";
                        break;
                    case 2:
                        computer = "PAPER";
                        break;
                    case 3:
                        computer = "SCISSORS";
                        break;
                    
                }
                Console.WriteLine("You chose " + player);
                Console.WriteLine("Computer" + computer);

                switch (player)
                {
                    case "ROCK":
                        if (computer == "ROCK")
                        {
                            Console.WriteLine("It is a draw");
                        }
                        else if (computer == "PAPER")
                        {
                            Console.WriteLine("You loose");
                        }
                        else
                        {
                            Console.WriteLine("You Win");
                        }
                        break;
                    case "PAPER":
                        if (computer == "ROCK")
                        {
                            Console.WriteLine("You Win!");
                        }
                        else if (computer == "PAPER")
                        {
                            Console.WriteLine("It is a draw");
                        }
                        else
                        {
                            Console.WriteLine("You loose");
                        }
                        break;
                    case "SCISSORS":
                        if (computer == "ROCK")
                        {
                            Console.WriteLine("You loose!");
                        }
                        else if (computer == "PAPER")
                        {
                            Console.WriteLine("You win");
                        }
                        else
                        {
                            Console.WriteLine("it is a draw");
                        }
                        break; 
                    
                }
               Console.WriteLine("Do you want to play again? Y/N: ");
               answer = Console.ReadLine();
               answer = answer.ToUpper();

               if (answer == "Y")
               {
                   playAgain = true;
               }
               else
               {
                   playAgain = false;
               }
 
            }
            Console.WriteLine("Thank For Playing");

            Console.ReadKey();

        }
    }
}

