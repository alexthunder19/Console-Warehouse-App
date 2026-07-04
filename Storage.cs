using System;
using System.Collections.Generic;
using System.Linq;
using System.Globalization;

class Program
{
    // Создаем ОДИН РАЗ на уровне класса. 
    // static — чтобы его видели статичные функции (как Main).
    // readonly — защита, чтобы случайно не стереть его в коде.
    private static readonly Random _rnd = new Random();

    //нужны для перерисовки окна, если его уменьшат
    private static readonly int _windowWidth = Console.WindowWidth;
    private static readonly int _windowHeight = Console.WindowHeight;

    static void Main()
    {
        Console.WriteLine("2. Склад");
        Console.WriteLine("___________________________________");

        // Создаём словарь storage
        Dictionary<string, int> storage = new Dictionary<string, int>();
        string[] things = new string[20] { "Смартфон", "Матрас", "Наушники", "Кресло", "Монитор", "Мышь", "Клавиатура", "Колонки", "Подушка", "Вентилятор", "Стол", "Блок питания", "Стул", "Табуретка", "Микрофон", "Настольная лампа", "Полка", "Вэб камера", "Джойстик", "Одеяло" };
        //string[] groceries = new string[20] { "Хлеба кусок", "Пакет молока", "Печенинка", "Сыра 100 г", "Мороженка", "Мышь", "Клавиатура", "Колонки", "Подушка", "Вентилятор", "Стол", "Блок питания", "Стул", "Табуретка", "Микрофон", "Настольная лампа", "Полка", "Вэб камера", "Джойстик", "Одеяло" };

        //Случайно перемешиваем исходный массив (Алгоритм Фишера-Йетса)
        for (int i = 0; i < things.Length - 1; i++)
        {
            // Выбираем случайный индекс ТОЛЬКО из оставшейся (еще не перемешанной) части массива!
            // То есть от текущего индекса i до самого конца
            int j = _rnd.Next(i, things.Length);

            // Меняем элементы places[i] и places[j] местами через временную переменную
            string temp = things[i];
            things[i] = things[j];
            things[j] = temp;
        }        

        //заполняем Словарь 5..8 элементами с value 1...299
        int maxCount = _rnd.Next(5, 9);
        for (int i = 0; i < maxCount; i++)
        {
            storage.Add(things[i], _rnd.Next(1, 300));
        }

        // Локальная функция для очистки меню
        void DeleteMenu()
        {
            WindowRestore();
            //стираем меню
            Console.SetCursorPosition(0, Console.CursorTop - 3);
            Console.Write(new string(' ', Console.WindowWidth * 3));
            Console.SetCursorPosition(0, Console.CursorTop - 3);            
        }
        // Локальная функция для показа только меню
        void ShowMenu()
        {
            Console.ForegroundColor = ConsoleColor.DarkGray;
            Console.WriteLine("+    Добавить / Обновить товар ");
            Console.WriteLine("-    Списать (продать) товар ");
            Console.WriteLine("4    Выйти из программы ");
            Console.ResetColor();
        }
        // Локальная функция для показа меню и содержимого
        void ShowStorage()
        {
            WindowRestore();
            Console.WriteLine("            склад:          ");
            if (storage.Count == 0)
                Console.WriteLine("склад пуст :(" + "\n");
            else
            {
                foreach (KeyValuePair<string, int> pair in storage)
                {
                    // У каждой пары есть свойства Key и Value
                    Console.WriteLine($"{pair.Key + ":",-23}{pair.Value,6} шт.");
                }
                Console.WriteLine();
            }

            ShowMenu();
        }        

        bool isStorageEmptyMessage = false; //(флаг) сообщение что склад пуст показано?
        ShowStorage();


        while (true) //////////пользователь работает
        {
            WindowRestore();
            char key = Console.ReadKey(true).KeyChar;


            if (key == '+') //******************добавить товар**********************************************
            {
                DeleteMenu(); //стираем меню
                isStorageEmptyMessage = false; //сообщение что склад пуст не показано

                //добавляем
                string str = InputStringWithHints("название для добавления (либо Стрелку вниз)", things, 20);

                if (storage.ContainsKey(str)) 
                    Console.WriteLine($"\"{str}\" уже есть на складе. Значит добавим к ним.");

                int count = InputNumberInt("количество товара", 0, 10000);

                if (count == 0)
                {
                    if (storage.ContainsKey(str)) //есть ли товар в словаре storage?
                        Console.WriteLine("маловато конечно добавил..." + "\n");
                    else
                        Console.WriteLine("ничё и не добавил..." + "\n");
                }
                else
                {
                    if (storage.ContainsKey(str))
                        storage[str] += count; //приплюсуем к элементу Словаря
                    else
                        storage[str] = count;  //добавим в Словарь
                    Console.WriteLine($"добавлены {count} \"{str}\"" + "\n");
                }
                ShowStorage();
            }


            else if (key == '-') //******************списать товар******************************************
            {
                DeleteMenu(); //стираем меню
                if (storage.Count == 0)
                {
                    if (!isStorageEmptyMessage)
                        Console.WriteLine("нечего списывать, лучше добавь" + "\n");
                    isStorageEmptyMessage = true;
                    ShowMenu();
                    continue;
                }
                
                string str = InputStringWithHints("название для списания (либо Стрелку вниз)", storage.Keys.ToArray(), 20);

                //товара нет в словаре storage?
                if (!storage.ContainsKey(str))
                {
                    Console.WriteLine($"\"{str}\" на складе нет.." + "\n");
                    ShowStorage();
                    continue;
                }

                int count = InputNumberInt("количество товара", 0);

                if (count == 0)
                    Console.WriteLine("ничего не списали...");
                else
                {
                    storage[str] -= count; //вычтем у элемента Словаря 
                    if (storage[str] <= 0)
                    {
                        Console.Write($"\"{str}\" полностью списаны!");
                        string dopText = storage[str] < 0 ? $" Немного не хватило даже ({storage[str] * -1} шт.)" : "";
                        Console.Write(dopText);

                        storage.Remove(str);
                        Console.WriteLine();
                    }
                    else Console.WriteLine($"списаны {count} \"{str}\"");
                }
                Console.WriteLine();
                ShowStorage();
            }


            else if (key == '4') //******************выход**************************************************
            {
                WindowRestore();
                Console.WriteLine("\n" + "        пока! ");
                System.Threading.Thread.Sleep(1400);
                break;
            }            
        }
    }

    static int InputNumberInt(string inputName, int min = -2147483648, int max = 2147483646)
    {
        int number;
        Console.Write($"введи {inputName}: ");

        while (true)
        {
            WindowRestore();
            int startingCursorTop = Console.CursorTop; // Запоминаем, где начинается строка ввода
            string str = Console.ReadLine();

            // проверка на null (Ctrl+Z)
            if (str == null)
            {
                ClearUserErrors(startingCursorTop, inputName, "   чё за х...? ", 1700);
                continue; // Возврат в начало цикла для нового ввода
            }

            //если чистый enter, то Рандом
            if (str.Length == 0)
            {                
                if (max == int.MaxValue)  
                    max = int.MaxValue - 1;  //чтобы не переполнить рандом
                number = _rnd.Next(min, max + 1);                
                ClearUserErrors(startingCursorTop, inputName, "", 0);
                Console.Write(number + "\n");
                break;
            }

            // Если одни пробелы       
            if (string.IsNullOrWhiteSpace(str))
            {
                ClearUserErrors(startingCursorTop, inputName, "   -введи чё-нибудь, или нажми Enter-");
                continue; // Возврат в начало цикла для нового ввода
            }

            //Чистим строку            
            str = str.Replace(" ", "");
            
            // Узнаём, какой разделитель используется в текущей Windows (точка или запятая)
            string currentSeparator = CultureInfo.CurrentCulture.NumberFormat.NumberDecimalSeparator;
            if (currentSeparator == ",")           
                str = str.Replace(".", ",");            
            else if (currentSeparator == ".")
                str = str.Replace(",", ".");

            // Проверка на то, что введено вообще число
            if (!double.TryParse(str, out double parsedDouble))
            {                
                ClearUserErrors(startingCursorTop, inputName, $"     -Это не число!-");
                continue; // Возврат в начало цикла для нового ввода
            }

            if (parsedDouble > int.MaxValue || parsedDouble < int.MinValue)
            {
                ClearUserErrors(startingCursorTop, inputName, $"    Сдурел? Чё такое длинное? Введи нормальное");
                continue; // Возврат в начало цикла для нового ввода
            }

            // Проверка на то, что введено именно целое число
            if (parsedDouble % 1 != 0)
            {
                ClearUserErrors(startingCursorTop, inputName, $"    -Неeт! Введи ЦЕЛОЕ число-");                
                continue; // Возврат в начало цикла для нового ввода
            }
            number = (int)parsedDouble;

            // Проверка на попадание в диапазон
            if (number < min || number > max)
            {
                ClearUserErrors(startingCursorTop, inputName, $"   Число должно быть в пределах: ({min}...{max})", 2300);                
                continue; // Возврат в начало цикла для нового ввода
            }

            ClearUserErrors(startingCursorTop, inputName, "", 0);
            Console.Write(number + "\n");
            break;
        }

        return number;
    }
    static string InputString(string inputName, string[] random, int max = 60)
    {
        string str;
        Console.Write($"введи {inputName}: ");        

        while (true)
        {
            WindowRestore();
            int startingCursorTop = Console.CursorTop; // Запоминаем, где начинается строка ввода
            str = Console.ReadLine();

            // проверка на null (Ctrl+Z)
            if (str == null)
            {
                ClearUserErrors(startingCursorTop, inputName, "   чё за х...? ", 1700);
                continue; // Возврат в начало цикла для нового ввода
            }            

            //если чистый enter, то Рандом
            if (str.Length == 0)
            {
                // если массив забыли заполнить или он пустой
                if (random == null || random.Length == 0)
                {
                    str = $"Объект {_rnd.Next(1, 1000)}";
                }
                else
                {
                    int number = _rnd.Next(0, random.Length);
                    str = random[number];                    
                }
                ClearUserErrors(startingCursorTop, inputName, "", 0);
                Console.Write(str + "\n");
                break;
            }

            // Если одни пробелы       
            if (string.IsNullOrWhiteSpace(str))
            {
                ClearUserErrors(startingCursorTop, inputName, "   -введи чё-нибудь, или нажми Enter-");
                continue; // Возврат в начало цикла для нового ввода
            }

            //Чистим строку
            str = str.Trim();
            //только первая буква заглавная
            str = str.ToLower();
            str = str.Substring(0, 1).ToUpper() + str.Substring(1);
            //разбиваем строку по пробелам, игнорируя пустые элементы
            string[] words = str.Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);
            //сшиваем слова обратно, разделяя их ОДНИМ пробелом
            str = string.Join(" ", words);

            if (str.Length > max)
            {                
                ClearUserErrors(startingCursorTop, inputName, $"   -название не больше {max} символов!-");                
                continue; // Возврат в начало цикла для нового ввода
            }
            if (!str.Any(char.IsLetter))
            {                
                ClearUserErrors(startingCursorTop, inputName, $"   -буквы тоже должны быть в названии!-");
                continue; // Возврат в начало цикла для нового ввода
            }
            
            ClearUserErrors(startingCursorTop, inputName, "", 0);
            Console.Write(str + "\n");
            break;
        }        
        return str;
    }
    static string InputStringWithHints(string inputName, string[] hints, int max = 60)
    {
        string str = "";
        string userStr = ""; // хранит ТОЛЬКО то, что вбито руками
        int hintsIndex = -1; // Индекс подсказки
        int startingCursorTop = Console.CursorTop; // Запоминаем, где начинается строка ввода
        Console.Write($"введи {inputName}: ");

        // ЦИКЛ 2: Посимвольный ввод и сборка строки
        while (true)
        {
            // ЦИКЛ 1: Сбор букв до нажатия Enter
            while (true)
            {
                WindowRestore();
                var keyInfo = Console.ReadKey(true);

                // нажат ENTER — завершаем ввод
                if (keyInfo.Key == ConsoleKey.Enter)
                {
                    Console.WriteLine(); // Переводим каретку на новую строку, как обычный ReadLine
                    break;
                }

                // нажата СТРЕЛКА ВНИЗ — листаем подсказки
                else if (keyInfo.Key == ConsoleKey.DownArrow)
                {
                    if (hints == null || hints.Length == 0) continue;

                    // Листаем индекс по кругу
                    //hintsIndex++;
                    //if (hintsIndex >= hints.Length) hintsIndex = 0;

                    hintsIndex = FindBestHints(userStr, hints, hintsIndex);                    

                    // Стираем старый ввод с экрана
                    ClearUserErrors(startingCursorTop, inputName, "", 0);

                    // Подставляем значение из массива
                    str = hints[hintsIndex];

                    // Печатаем новую подсказку
                    Console.Write(str);
                }

                // нажат BACKSPACE — удаляем символ
                else if (keyInfo.Key == ConsoleKey.Backspace)
                {
                    if (str.Length > 0)
                    {
                        // Если на экране была длинная подсказка, а пользователь нажал Backspace,
                        // логично стереть подсказку и вернуться к тому, что он вводил руками
                        if (str != userStr)
                        {
                            str = userStr;
                        }

                        // Стираем один настоящий символ
                        if (str.Length > 0)
                        {
                            str = str.Substring(0, str.Length - 1);
                            userStr = str; // Синхронизируем запрос
                        }

                        // Перерисовываем экран через ClearUserErrors, чтобы убрать хвост подсказки
                        ClearUserErrors(startingCursorTop, inputName, "", 0);
                        Console.Write(str);
                    }
                }

                // нажата обычная буква или знак — печатаем
                else if (!char.IsControl(keyInfo.KeyChar))
                {
                    // Если до этого стояла автоподсказка, и пользователь нажал букву,
                    // он продолжает вводить СВОЙ текст, а не дописывает подсказку
                    if (str != userStr)
                    {
                        str = userStr;
                    }

                    str += keyInfo.KeyChar;
                    userStr = str; // Запоминаем, что это ввёл именно пользователь

                    Console.Write(keyInfo.KeyChar);
                }
            }

            //ЦИКЛ 2: Валидация строки
            
            //если чистый enter, то Рандом
            if (str.Length == 0)
            {
                // если массив забыли заполнить или он пустой
                if (hints == null || hints.Length == 0)
                {
                    str = $"Объект {_rnd.Next(1, 1000)}";
                }
                else
                {
                    int number = _rnd.Next(0, hints.Length);
                    str = hints[number];
                }
                ClearUserErrors(startingCursorTop, inputName, "", 0);
                Console.Write(str + "\n");
                break;
            }

            // Если одни пробелы       
            if (string.IsNullOrWhiteSpace(str))
            {
                ClearUserErrors(startingCursorTop, inputName, "   введи чё-нибудь, или нажми Enter или Стрелку вниз");
                str = "";
                continue; // Возврат в начало цикла для нового ввода
            }

            //Чистим строку
            str = str.Trim();
            //только первая буква заглавная
            str = str.ToLower();
            str = str.Substring(0, 1).ToUpper() + str.Substring(1);
            //разбиваем строку по пробелам, игнорируя пустые элементы
            string[] words = str.Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);
            //сшиваем слова обратно, разделяя их ОДНИМ пробелом
            str = string.Join(" ", words);

            if (str.Length > max)
            {
                ClearUserErrors(startingCursorTop, inputName, $"   -название не больше {max} символов!-");
                str = "";
                continue; // Возврат в начало цикла для нового ввода
            }
            if (!str.Any(char.IsLetter))
            {
                ClearUserErrors(startingCursorTop, inputName, $"   -буквы тоже должны быть в названии!-");
                str = "";
                continue; // Возврат в начало цикла для нового ввода
            }

            ClearUserErrors(startingCursorTop, inputName, "", 0);
            Console.Write(str + "\n");
            break;
        }

        return str;
    }

    // функция для очистки ВСЕХ неверных данных введённых пользователем и вывода временного сообщения об ошибке
    static void ClearUserErrors(int startingCursorTop, string inputName, string errorMessage = "   -Неверно! Читай внимательнее!-", int pauseTime = 1900)
    {
        WindowRestore();        

        // Проходим снизу вверх от текущей позиции до начальной
        for (int i = Console.CursorTop; i >= startingCursorTop; i--)
        {
            Console.SetCursorPosition(0, i);
            Console.Write(new string(' ', Console.WindowWidth)); // Очищаем всю строку целиком
        }
        Console.SetCursorPosition(0, startingCursorTop); // Возвращаем курсор в начало для новой попытки        

        Console.Write($"введи {inputName}: ");
        int lengt1 = $"введи {inputName}: ".Length;

        if (pauseTime > 0)
        {            
            Console.Write(errorMessage);
            int lengt2 = errorMessage.Length;
            Console.SetCursorPosition(lengt1, Console.CursorTop);
            System.Threading.Thread.Sleep(pauseTime);
            Console.Write(new string(' ', lengt2));
            Console.SetCursorPosition(lengt1, Console.CursorTop);
        }        
    }
    static void WindowRestore() //нужно для перерисовки окна, если его уменьшат
    {
        bool sizeChanged = false; // Флаг: изменил ли пользователь размер?
        if (Console.WindowWidth < _windowWidth)
        {
            Console.WindowWidth = _windowWidth;
            sizeChanged = true;
        }
        if (Console.WindowHeight < _windowHeight)
        {
            Console.WindowHeight = _windowHeight;
            sizeChanged = true;
        }

        if (sizeChanged) // Если размер восстанавливали — принудительно возвращаем экран наверх
        {
            try
            {
                int top = Console.CursorTop - (_windowHeight - 7); //идеальный верх = текущая позиция курсора - (высота окна - 7)
                if (top < 0) top = 0; // Защита сверху: если текст короткий, скроллим в самый верх (в 0)

                if (top > (Console.BufferHeight - _windowHeight)) // Защита снизу: нельзя скроллить глубже, чем позволяет размер буфера
                    top = Console.BufferHeight - _windowHeight;

                // Скроллим ползунок в координаты
                Console.SetWindowPosition(0, top);
            }
            catch
            {
                // Защита: иногда Windows не успевает перерисовать окно,
                // этот пустой catch не даст программе вылететь
            }
        }

    }
    static string CleanForSearch(string str)
    {
        if (string.IsNullOrEmpty(str)) return "";
        // Оставляем только буквы и цифры, переводим в нижний регистр
        return new string(str.Where(char.IsLetterOrDigit).ToArray()).ToLower();
    }
    static int FindBestHints(string str, string[] hints, int currentIndex)
    {
        string strClean = CleanForSearch(str);

        // Если пользователь ничего не ввёл, просто двигаемся к следующему элементу массива по кругу (в случае превышения индекс = 0)
        if (string.IsNullOrEmpty(strClean))
        {
            return (currentIndex + 1) % hints.Length;
        }

        // Собираем ИНДЕКСЫ всех слов, которые начинаются на наш запрос
        List<int> matchedIndices = new List<int>();
        for (int i = 0; i < hints.Length; i++)
        {
            string hintClean = CleanForSearch(hints[i]);
            if (hintClean.StartsWith(strClean)) // Ищем совпадение С НАЧАЛА СЛОВА
            {
                matchedIndices.Add(i);
            }
        }

        // Если нашли подходящие слова (например, для "ст" это будут индексы Стола и Стула)
        if (matchedIndices.Count > 0)
        {
            // Ищем, есть ли среди найденных индексов тот, который идёт ПОСЛЕ текущего currentIndex
            foreach (int index in matchedIndices)
            {
                if (index > currentIndex)
                {
                    return index; // Возвращаем первое подходящее слово впереди
                }
            }

            // Если мы уже стояли на самом последнем подходящем слове (или currentIndex был вообще в другом месте),
            // то сбрасываемся на САМОЕ ПЕРВОЕ слово из нашего отфильтрованного списка (зацикливаем поиск)
            return matchedIndices[0];
        }

        // Если совпадений вообще нет, просто листаем весь массив дальше по кругу (в случае превышения индекс = 0)
        return (currentIndex + 1) % hints.Length;        
    }


}

