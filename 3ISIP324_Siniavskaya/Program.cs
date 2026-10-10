using System;
using System.Collections.Generic; //обобщённые типы, которые могут работать с разными типами данных
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _3ISIP324_Siniavskaya
{
    internal class Program
    {
        static void Main(string[] args)
        {
            List<string> history = new List<string>();
            string text = "";

            while (text.Length < 100)
            {
                Console.WriteLine("Введите текст минимум из 100 символов:");
                text = Console.ReadLine();

                if (text.Length < 100)
                {
                    Console.WriteLine("Текст слишком короткий. Попробуйте ещё раз.");
                }
            }

            Console.WriteLine("Текст принят!");
            Console.WriteLine("Количество символов: " + text.Length);
            history.Add("");
            history.Add("Первый текст: " + text);
            history.Add("Количество символов: " + text.Length);

            string[] np = text.Split(' ');
            string choice = "";

            do
            {
                Console.WriteLine();
                Console.WriteLine("Выберите действие:");
                Console.WriteLine(" 1. Показать количество слов");
                Console.WriteLine(" 2. Показать самое короткое слово");
                Console.WriteLine(" 3. Показать самое длинное слово");
                Console.WriteLine(" 4. Показать количество предложений");
                Console.WriteLine(" 5. Подсчитать гласные и согласные");
                Console.WriteLine(" 6. Показать частоту букв");
                Console.WriteLine(" 7. Показать историю");
                Console.WriteLine(" 8. Ввести новый текст");
                Console.WriteLine(" 0. Выход");

                choice = Console.ReadLine();

                switch (choice)
                {
                    case "1":
                        int wordsum = 0;
                        for (int i = 0; i < np.Length; i++)
                        {
                            if (np[i] != "")
                            {
                                wordsum++;
                            }
                        }
                        Console.WriteLine("Количество слов: " + wordsum);
                        history.Add("Количество слов: " + wordsum);
                        break;
                    case "2":
                        string shortw = "";
                        for (int i = 0; i < np.Length; i++)
                        {
                            if (np[i] != "")
                            {
                                if (shortw == "")
                                {
                                    shortw = np[i];
                                }
                                else if (np[i].Length < shortw.Length)
                                {
                                    shortw = np[i];
                                }
                            }
                        }
                        if (shortw != "")
                        {
                            Console.WriteLine("Самое короткое слово: " + shortw);
                            history.Add("Самое короткое слово: " + shortw);
                        }
                        else
                        {
                            Console.WriteLine("В тексте нет слов.");
                        }
                        break;
                    case "3":
                        string longw = "";
                        for (int i = 0; i < np.Length; i++)
                        {
                            if (np[i] != "")
                            {
                                if (longw == "")
                                {
                                    longw = np[i];
                                }
                                else if (np[i].Length > longw.Length)
                                {
                                    longw = np[i];
                                }
                            }
                        }
                        if (longw != "")
                        {
                            Console.WriteLine("Самое длинное слово: " + longw);
                            history.Add("Самое длинное слово: " + longw);
                        }
                        else
                        {
                            Console.WriteLine("В тексте нет слов.");
                        }
                        break;
                    case "4":
                        int sentenceCount = 0;
                        for (int i = 0; i < text.Length; i++)
                        {
                            if (text[i] == '.' || text[i] == '!' || text[i] == '?')
                            {
                                sentenceCount++;
                            }
                        }
                        Console.WriteLine("Количество предложений: " + sentenceCount);
                        history.Add("Количество предложений: " + sentenceCount);
                        break;
                    case "5":
                        int glas = 0;
                        int soglas = 0;

                        for (int i = 0; i < text.Length; i++)
                        {
                            char letter = char.ToLower(text[i]);

                            if (letter == 'а' || letter == 'е' || letter == 'ё' ||
                                letter == 'и' || letter == 'о' || letter == 'у' ||
                                letter == 'ы' || letter == 'э' || letter == 'ю' ||
                                letter == 'я')
                            {
                                glas++;
                            }
                            else if (letter == 'б' || letter == 'в' || letter == 'г' ||
                                     letter == 'д' || letter == 'ж' || letter == 'з' ||
                                     letter == 'й' || letter == 'к' || letter == 'л' ||
                                     letter == 'м' || letter == 'н' || letter == 'п' ||
                                     letter == 'р' || letter == 'с' || letter == 'т' ||
                                     letter == 'ф' || letter == 'х' || letter == 'ц' ||
                                     letter == 'ч' || letter == 'ш' || letter == 'щ')
                            {
                                soglas++;
                            }
                        }
                        Console.WriteLine("Количество гласных: " + glas);
                        Console.WriteLine("Количество согласных: " + soglas);
                        history.Add("Количество гласных: " + glas);
                        history.Add("Количество согласных: " + soglas);
                        break;
                    case "6":
                        for (int i = 0; i < text.Length; i++)
                        {
                            char letter = char.ToLower(text[i]);
                            int count = 0;
                            bool prov = false;

                            if (letter == 'а' || letter == 'б' || letter == 'в' ||
                                letter == 'г' || letter == 'д' || letter == 'е' ||
                                letter == 'ё' || letter == 'ж' || letter == 'з' ||
                                letter == 'и' || letter == 'й' || letter == 'к' ||
                                letter == 'л' || letter == 'м' || letter == 'н' ||
                                letter == 'о' || letter == 'п' || letter == 'р' ||
                                letter == 'с' || letter == 'т' || letter == 'у' ||
                                letter == 'ф' || letter == 'х' || letter == 'ц' ||
                                letter == 'ч' || letter == 'ш' || letter == 'щ' ||
                                letter == 'ы' || letter == 'э' || letter == 'ю' ||
                                letter == 'я')
                            {
                                for (int j = 0; j < i; j++)
                                {
                                    if (char.ToLower(text[j]) == letter)
                                    {
                                        prov = true;
                                    }
                                }

                                if (prov == false)
                                {
                                    for (int j = 0; j < text.Length; j++)
                                    {
                                        if (char.ToLower(text[j]) == letter)
                                        {
                                            count++;
                                        }
                                    }

                                    Console.WriteLine(letter + " — " + count);
                                    history.Add(letter + " — " + count);
                                }
                            }
                        }
                        break;
                    case "7":
                        for (int i = 0; i < history.Count; i++)
                        {
                            Console.WriteLine(history[i]);
                        }
                        break;

                    case "8":
                        text = "";

                        while (text.Length < 100)
                        {
                            Console.WriteLine("Введите новый текст минимум из 100 символов:");
                            text = Console.ReadLine();

                            if (text.Length < 100)
                            {
                                Console.WriteLine("Текст слишком короткий. Попробуйте ещё раз.");
                            }
                        }

                        Console.WriteLine("Новый текст принят!");
                        Console.WriteLine("Количество символов: " + text.Length);
                        history.Add("");
                        history.Add("Новый текст: " + text);
                        history.Add("Количество символов: " + text.Length);

                        np = text.Split(' ');
                        break;

                    case "0":
                        Console.WriteLine("Выход из программы.");
                        break;
                    default:
                        Console.WriteLine("Такого пункта нет.");
                        break;
                }
            } while (choice != "0");



        }
    }
}
