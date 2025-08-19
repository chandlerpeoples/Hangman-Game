using System;
using System.Threading;

namespace mis221_snowman_lab_chandlerpeoples
{
    class Program
    {
        static void Main(string[] args)
        {
            Welcome();
            DisplayMenu();
            int userChoice = GetChoice();
            MenuRoute(userChoice);
        }

        static void Welcome()
        {
            Console.Write("\nWelcome to the Snowman game! The subject today is COUNTRIES.\nGuess the correct letters to spell the word and win!\nHowever, if you pick too many wrong letters, you lose!\n");
            Console.Write("\nPress any key to continue.\n");
            Console.ReadKey();
            Console.Clear();
            Console.WriteLine("You will now be directed to the main menu.\n");
            Thread.Sleep(2000);

        }

        static void DisplayMenu()
        {
            Console.WriteLine("\nPlease enter your choice by number: \n1. Start Game\n2. Current Session Record\n3. Exit.");
        }

        static int GetChoice()
        {
            return int.Parse(Console.ReadLine());
        }

        static void MenuRoute(int userChoice)
        {
            
            int userWins = 0;
            int userLosses = 0;

             if(userChoice == 3)
            {
                Option3();
            }

            while(userChoice != 3)
            {
                
                switch (userChoice)
                {
               case 1:
                    SnowmanGame(ref userWins, ref userLosses);
                    break;
               case 2:
                    SessionRecord(ref userWins, ref userLosses);
                    break;     
               default:
               BadUserChoice(userChoice);
               break;
                }  
        
                DisplayMenu();
                userChoice = GetChoice();
                if(userChoice == 3)
                {
                Option3();
                }
            } 
        }

        static int SnowmanGame(ref int userWins, ref int userLosses)
        {
            Console.Write("\nRemember, the subject today is COUNTRIES.\n");
            string[] wordList = {"NORWAY", "UGANDA", "PAKISTAN", "ARGENTINA", "ICELAND", "KAZAKHSTAN", "MONGOLIA", "NETHERLANDS", "PORTUGAL", "SRI LANKA", "VENEZUELA", "MADAGASCAR", "DOMINICAN REPUBLIC", "COSTA RICA", "CAPE VERDE", "BELGIUM", "CAMEROON", "UNITED STATES", "PANAMA", "SOUTH KOREA", "ETHIOPIA", "PARAGUAY", "FIJI", "BELIZE", "BANGLADESH"};
            Random randomNumber = new Random();
            int wordNum;
            wordNum = randomNumber.Next(25);
            //Console.WriteLine($"\nWord is {wordList[wordNum]} and the number was {wordNum}\n");

            string randomWord = wordList[wordNum];
            char[] word = new char[randomWord.Length];
            int badGuesses=0;
            
            

            for(int i = 0; i < randomWord.Length; i++)
            {
                if(randomWord[i] == ' ')
                {
                    word[i] = ' ';
                }
                else
                {
                word[i] = '_';   
                }
                
            }
            
            for(int i = 0; i < randomWord.Length; i++)
            {
                Console.Write(word[i] + " ");
            }

            while(badGuesses < 7)
            {
                Console.WriteLine($"\nWrong guesses: {badGuesses}/7");
                Console.WriteLine("Please enter your guess.");
                char playerGuess = char.Parse(Console.ReadLine().ToUpper());
                Console.WriteLine($"You've chosen {playerGuess}, press any key to continue.");
                Console.ReadKey();
                Console.Clear();
                int found = 0;

                for(int i = 0; i < randomWord.Length; i++)
                {
                if(playerGuess == randomWord[i])
                {
                    found++;
                word[i] = playerGuess;  
                }

                int count = 0;
                for(int j = 0; j < randomWord.Length; j++)
                {
                    if(word[j] == '_')
                    {
                        count++;
                    }
                }

                if(count == 0)
                {
                    Console.WriteLine($"You win! The word was {randomWord}.");
                    Thread.Sleep(1000);
                    Console.WriteLine("You will now return to menu.");
                    Thread.Sleep(2000);
                    userWins = userWins + 1;
                    return userWins;
                }
                
                }
            if(found == 0)
            {
                badGuesses++;
            }
            
            for(int i = 0; i < randomWord.Length; i++)
            {
                Console.Write(word[i] + " ");
            }

            }
            
            if(badGuesses == 7)
            {
                Console.WriteLine($"\nYou lose! The word was {randomWord}.");
                Thread.Sleep(1000);
                Console.WriteLine("You will now return to menu.");
                Thread.Sleep(2000);
                userLosses = userLosses + 1;
                return userLosses;
            }
            // userLosses = userLosses + 1;
             return userLosses;
        }

        static void SessionRecord(ref int userWins, ref int userLosses)
        {
            Console.WriteLine($"\nWins: {userWins}\nLosses: {userLosses}\n");
        }

        static void Option3()
        {
            Console.WriteLine("Thank you for using our program!");
            Environment.Exit(0);
        }

        static void BadUserChoice(int userChoice)
        {
            Console.WriteLine($"\n{userChoice} is not a valid choice, choose again.\n");
        }
    }
}
