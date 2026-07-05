using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Linq;
using System.Windows.Forms;


namespace Курсовой_проект
{
    public partial class Form1 : Form
    {
        private string mystemPath = @"mystem.exe";
        private string inputFilePath = @"input.txt";
        private string outputFilePath = @"output.txt";
        private int numberOfPronouns;

        public Form1()
        {
            InitializeComponent();
            this.WindowState = FormWindowState.Maximized; // Устанавливаем состояние окна как "максимизированное"
        }
        
        private void загрузитьФайлToolStripMenuItem_Click(object sender, EventArgs e)
        {
            try
            {
                tbInput.Clear();
                tbStatistic.Clear();
                tbOutPut.Clear();

                OpenFileDialog od = new OpenFileDialog
                {
                    Filter = "Текстовые файлы|*.txt",
                    Title = "Выберите файл с текстом для анализа"
                };

                if (od.ShowDialog() == DialogResult.OK)
                {
                    tbInput.Text = System.IO.File.ReadAllText(od.FileName);
                    File.WriteAllText(inputFilePath, tbInput.Text);

                    System.Diagnostics.Process command = new System.Diagnostics.Process
                    {
                        StartInfo = new System.Diagnostics.ProcessStartInfo
                        {
                            FileName = mystemPath,
                            Arguments = $"-n -e utf-8 \"{inputFilePath}\" \"{outputFilePath}\"",
                            UseShellExecute = false,
                            RedirectStandardOutput = true,
                            CreateNoWindow = true
                        }
                    };
                    command.Start();
                    command.WaitForExit();  // Ждем завершения процесса
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка: " + ex.Message);
            }
        }

        private void bFreq_Click(object sender, EventArgs e)
        {
            tbOutPut.Clear();
            tbNumberOfUnicWords.Clear();
            tbNumberOfPronouns.Clear();

            if (tbInput.Text == string.Empty)
            {
                MessageBox.Show("Пожалуйста, выберите нужный файл с текстом");
                return;
            }

            Dictionary<string, Dictionary<string, int>> tempFreqDic = LemmasWithFormsAndCounts(outputFilePath);

            // Создаём новый словарь, где ключ - лемма, значение - общее количество вхождений всех её форм
            Dictionary<string, int> summedCounts = tempFreqDic.ToDictionary(
                pair => pair.Key,
                pair => pair.Value.Sum(subpair => subpair.Value)
            );

            int numberOfUnicWords = summedCounts.Count;
            tbNumberOfUnicWords.Text += numberOfUnicWords;
            tbNumberOfPronouns.Text += numberOfPronouns;

            // Сортируем новый словарь по количеству вхождений в убывающем порядке
            foreach (var kvp in summedCounts.OrderByDescending(x => x.Value))
            {
                tbOutPut.Text += $"\r\n {kvp.Key} {kvp.Value} \r\n";  // Выводим лемму и общее количество её вхождений
            }

            tempFreqDic.Clear();
            summedCounts.Clear();
        }

        private void bStat_Click(object sender, EventArgs e)
        {
            if (tbInput.Text == "")
            {
                MessageBox.Show("Пожалуйста, выберите нужный файл с текстом");
                return;
            }

            tbStatistic.Clear();

            string[] masSentences = tbInput.Text.Split(new char[] { '.', '!', '?' }, StringSplitOptions.RemoveEmptyEntries);
            string[] masWords = tbInput.Text.Split(new char[] { '.', '!', '?', '-', ',', ':', ' ' }, StringSplitOptions.RemoveEmptyEntries);

            tbStatistic.Text += "\nКоличество предложений в тексте: " + masSentences.Length + "\r\nОбщее количество слов в тексте: " + masWords.Length +
                "\r\nСреднее количество слов в предложении: " + Math.Round((double)masWords.Length / masSentences.Length);
        }

        private void bSearch_Click(object sender, EventArgs e)
        {
            tbSearchingResults.Clear();

            if (tbInput.Text == "")
            {
                MessageBox.Show("Пожалуйста, выберите нужный файл с текстом");
                return;
            }
            if (tbSearch.Text == "")
            {
                MessageBox.Show("Пожалуйста, введите слово для поиска");
                return;
            }

            string searchingWord = tbSearch.Text.ToUpper();

            Dictionary<string, Dictionary<string, int>> FreqDic = LemmasWithFormsAndCounts(outputFilePath);

            bool found = false; // Флаг для проверки - найдено ли слово

            foreach (var lemma in FreqDic)
                if (lemma.Value.ContainsKey(searchingWord))
                {
                    tbSearchingResults.Text += $"Лемма: {lemma.Key}\r\n";
                    foreach (var word in lemma.Value)
                        tbSearchingResults.Text += $"{word.Key}: {word.Value} \r\n";
                    found = true; // Слово найдено
                    break;
                }

            if(!found)
            {
                tbSearchingResults.Text = "Слово не найдено";
                return;
            }

            FreqDic.Clear();
        }

        private HashSet<string> stopWords = new HashSet<string>(StringComparer.OrdinalIgnoreCase) // Не учитываем регистр
        {
            "а", "а вот", "а вот и", "абы", "авось", "авось-либо", "ага", "аж", "ай да", "б", "бишь", "будто", "буквально", "бы", "бывает", "было",
            "ведь", "вероятно", "вишь", "во", "вон", "вообще-то", "вот", "вот-вот", "вроде", "вряд", "вряд ли", "всё", "всё ж таки", "всё-таки",
            "всего", "всего-навсего", "всего-то", "да", "да уж", "давай", "давай-ка", "даже", "дак", "де", "дескать", "едва ли", "едва ли не", "едва ль", "если", "ещё", "ещё бы",
            "ж", "же", "и", "или", "или как", "иль", "именно", "ить", "ишь", "как", "как бы", "лишь", "ль", "мол", "на", "навряд ли", "накось", "накося", "не", "не-а", "небось", "нет",
            "нет-нет", "нету", "нетути", "нетушки", "неуж", "неужели", "неужли", "неужто", "нехай", "нешто", "ни", "никак", "ничего", "ничоси", "ништо", "ништяк", "ну", "ну-ну", "ну-с",
            "пока", "прям", "прямо-таки", "пускай", "пусть", "пущай", "разве", "се", "словно", "так", "так-таки", "таки", "типа", "то-сё", "то-то", "того", "тоже", "только",
            "а-ля", "без", "без ведома", "безо", "безъ", "благодаря", "близ", "близко от", "близь", "в виде", "в зависимости от", "в интересах", "в качестве", "в лице", "в отношении", "в пользу",
            "в преддверии", "в продолжение", "в результате", "в роли", "в связи с", "в силу", "в случае", "в соответствии с", "в течение", "в целях", "в честь", "в/на", "вблизи", "ввиду",
            "вглубь", "вдогон", "вдоль", "вдоль по", "взамен", "включая", "вкруг", "вместо", "вне", "внизу", "внутри", "внутрь", "во имя", "во славу", "вовнутрь", "возле", "вокруг", "вопреки", "вослед",
            "впереди", "вплоть до", "впредь до", "вразрез", "вслед", "вслед за", "вследствие", "встречу", "выключая", "выше", "для", "для-ради", "до", "за", "за вычетом", "за исключением",
            "за счёт", "за-ради", "замест", "заместо", "из", "из-за", "из-под", "из-подо", "изнутри", "изо", "исключая", "исходя из", "касаемо", "касательно", "ко", "кроме", "кругом", "лицом к лицу с", "меж",
            "а именно", "а не то", "а то", "аж", "ажно", "ай", "ак", "ака", "аки", "ако", "але", "али", "аль", "альбо", "ан", "аще", "благо", "благодаря тому что", "благодаря чему", "бо", "буде", "в результате чего", "впрочем",
            "вследствие чего", "где", "где-то", "дабы", "до тех пор пока не", "до тех пор, пока", "докуда", "дотоле", "егда", "едва", "еже", "ежели", "ежель", "зане", "занеже", "зато", "зачем", "значит",
            "ибо", "из-за того, что", "из-за этого", "имже", "инако", "иначе", "инда", "ино", "итак", "кабы", "как бы не", "как и", "как то", "каков", "какой", "ковда", "ковды", "когды", "коли", "коль",
            "который", "либо", "лишь только", "н", "настолько", "не прошло и, как", "нежели", "нижли", "обаче", "однако", "однако же", "одначе", "отколь", "откуда", "откудова", "оттого", "отчего",
            "перед тем как", "покамест", "покаместь", "покеда", "поколева", "поколику", "поколь", "покуль", "покуля", "понеже", "постольку", "пота", "потолику", "почём", "почему", "правда", "преж", "прежде чем",
            "притом", "причём", "равно как", "раз", "ровно", "с тем чтобы", "сколько", "следовательно", "следственно", "словно бы", "столько", "так как", "ти", "то есть", "то ли", "то что", "тож",
            "хоть", "хотя", "чем", "чи", "чтоб", "чтобы", "чуть", "штоб", "штобы", "яко", "якобы", "то", "что", "ах", "но", "нет", "в", "во", "за", "без", "до", "из", "к", "ко", "на", "над", "по", "под", "о", "об", "от", 
            "перед", "при", "через", "с", "у", "и", "ни", "но", "а", "уж", "да",  "же", "ж", "или", "либо", "то", "над", "под", "для", "вблизи", "вглубь", "вдоль", "возле", "около", "вокруг", "впереди",
            "после", "среди", "между", "накануне", "вследствие", "благодаря", "несмотря", "вопреки", "про", "ради", "не", "ли", "бы", "с", "со", "как", "что", "то", "если", "о", "обо", "ну", "ишь",
            "дескать", "бишь", "вишь", "таки"
        };



        private HashSet<string> pronouns = new HashSet<string>(StringComparer.OrdinalIgnoreCase) // Не учитываем регистр
        {
            "я", "ты", "вы", "мы", "он", "она", "они", "оно", "мой", "твой", "ваш", "наш", "её", "его", "их"
        };

        private bool isPronouns(string word)
        {
            return pronouns.Contains(word);
        }

        private bool IsStopWord(string word)
        {
            return stopWords.Contains(word);
        }

        private Dictionary<string, Dictionary<string, int>> LemmasWithFormsAndCounts(string outputFilePath)
        {
            numberOfPronouns = 0;
            Dictionary<string, Dictionary<string, int>> lemmaForms = new Dictionary<string, Dictionary<string, int>>(); // Группировка: Лемма слова - формы слова с их количеством

            using (StreamReader reader = new StreamReader(outputFilePath))
            {
                string line;
                while ((line = reader.ReadLine()) != null)
                {
                    string[] parts = line.ToUpper().Split(new[] { '{', '}' }, StringSplitOptions.RemoveEmptyEntries);

                    if(parts.Length > 1)
                    {
                        string word = parts[0];

                        // Проверка, содержит ли слово цифры
                        if (word.Any(char.IsDigit))
                        {
                            continue; // Пропускаем слова, содержащие цифры
                        }

                        string[] lemmaDetails = parts[1].Split('|'); // Варианты лемм
                        string lemma = lemmaDetails[0]; // Выбираем первый вариант леммы

                        // Проверка на стоп-слово (служебные части речи)
                        if (IsStopWord(lemma))
                            continue; // Пропускаем стоп-слова

                        if (isPronouns(lemma))
                        {
                            numberOfPronouns++;
                            continue; // Пропускаем местоимения
                        }

                        if (!lemmaForms.ContainsKey(lemma)) // Такой леммы еще нет
                        {
                            lemmaForms[lemma] = new Dictionary<string, int>();
                            lemmaForms[lemma][lemma] = 1;
                        }

                        else if (!lemmaForms[lemma].ContainsKey(word)) // Содержит лемму, но не содержит слово
                            lemmaForms[lemma][word] = 1;

                        else if (lemmaForms.ContainsKey(lemma)) // Прибавляем 1 к количеству этой формы слова
                            lemmaForms[lemma][word]++;
                    }
                }
            }

            return lemmaForms;
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void menuStrip1_ItemClicked(object sender, ToolStripItemClickedEventArgs e)
        {

        }
    }
}

