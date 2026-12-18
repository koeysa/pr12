//***************************************************************************************************************
//* Практическая работа № 12                                                                                    *
//* Выполнила: Скороходова К.С., группа 2 ИСП                                                                   *
//* Задание: составить программу с созданием своих собственных функций                                          *
//***************************************************************************************************************
using System;
namespace PR12
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.BackgroundColor = ConsoleColor.Gray;
            Console.Title = "Практическая работа № 12";
            Console.ForegroundColor = ConsoleColor.White;
            bool repeatProgram = false;

            do
            {
                Console.Clear();
                Console.ForegroundColor = ConsoleColor.Green;
                Console.WriteLine("Здравствуйте!");
                Console.ForegroundColor = ConsoleColor.Black;

                bool isValidInput = false;
                while (!isValidInput)
                {
                    try
                    {
                        Console.ForegroundColor = ConsoleColor.Black;
                        Console.Write("\nВведите строку (в конце должна быть точка): ");
                        string input = Console.ReadLine();
                        int wordCount = CountWords(input); //передача параметра
                        Console.WriteLine($"\nКоличество слов в строке: {wordCount}");
                        isValidInput = true;
                    }
                    catch (ArgumentException aex)
                    {
                        HandleError(aex);
                    }
                    catch (FormatException fex)
                    {
                        HandleError(fex);
                    }
                    catch (IndexOutOfRangeException ioorex)
                    {
                        HandleError(ioorex);
                    }
                    catch (Exception ex)
                    {
                        HandleError(ex);
                    }
                }

                string inlet; // что пользователь ввел

                do
                {
                    Console.ForegroundColor = ConsoleColor.Black;
                    Console.WriteLine("\nХотите повторить? Если хотите - введите 'да', иначе - 'нет' ");

                    inlet = Console.ReadLine();

                    if (inlet != "да" && inlet != "нет")//если то, что ввел ни да, ни нет
                    {
                        Console.ForegroundColor = ConsoleColor.Red;
                        Console.WriteLine("\nОшибка! Некорректный ввод. Пожалуйста, введите свой ответ повторно");
                        Console.ForegroundColor = ConsoleColor.Black;
                    }

                } while (inlet != "да" && inlet != "нет");

                if (inlet == "да")

                    repeatProgram = true;

                else

                    repeatProgram = false;

            } while (repeatProgram);

            Console.ForegroundColor = ConsoleColor.Black;
            Console.WriteLine("\nПрограмма завершена");
            Console.ReadKey();
        }
        static int CountWords(string text) //формальный параметр (счет слов)
        {
            if (String.IsNullOrEmpty(text))//проверка на пустую строку
                throw new ArgumentException("Строка не должна быть пустой! ");

            text = text.Trim();//убрать лишние пробелы

            if (text == ".")
                throw new ArgumentException("Вы ввели только точку!");

            if (!text.EndsWith("."))
                throw new ArgumentException("Строка должна заканчиваться точкой! ");

            string cleanText = text.Substring(0, text.Length - 1);//убирает точку

            for (int i = 0; i < cleanText.Length; i++)
            {
                char symbol = cleanText[i];
                if (!Char.IsLetter(symbol) && symbol != ' ' && symbol != ',' && symbol != '*')
                {
                    throw new ArgumentException("Строка должна содержать только буквы!");
                }
            }

            string[] words = cleanText.Split(new char[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);//разрезает строчку там, где есть пробелы

            return words.Length;//возвращение реального количества слов

        }
        static void HandleError(Exception ex)
        {
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine("\n0шибка: " + ex.Message);
            Console.ForegroundColor = ConsoleColor.Black;
        }
    }
}
