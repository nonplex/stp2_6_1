using System;
using System.Windows;
using System.Collections.Generic;

namespace stp2_6_1
{
    public partial class MainWindow : Window
    {
        // по зд: Вариант 17. 7. Арифметические операции
        private char[] simvoly = { '+', '-', '*', '/', '%', '^', '=', '!', '?', '&' };

        // переменные для работы алгоритмов
        private int kolichestvo = 0; // счетчик вариантов
        private char[] priznak;      // массив нулей и единиц для подмножеств
        private int[] chisla;        // массив чисел для перестановок
        private int[] tipy;          // массив типов для повторений

        public MainWindow()
        {
            InitializeComponent();
        }

        private void BtnStart_Click(object sender, RoutedEventArgs e)
        {
            // по зд: Вывести варианты в listbox (очищаем список перед новым запуском)
            listbox1.Items.Clear();
            kolichestvo = 0;

            int n = 0, m = 0;
            // по зд: N,M вводятся через textbox
            if (!int.TryParse(textN.Text, out n) && textN.Text != "") n = 0;

            // проверка чтобы не выйти за пределы наших символов
            if (n > simvoly.Length)
            {
                MessageBox.Show("N слишком велико для алфавита.");
                return;
            }

            // по зд: Тип комбинаторного объекта выбирается по радиокнопке
            if (rbPodmnozhestva.IsChecked == true)
            {
                // по зд: 1. Подмножества
                GenPodmnozhestva(n);
            }
            else if (rbPerestanovki.IsChecked == true)
            {
                // по зд: 2. Перестановки
                char[] tekushiy = new char[n];
                for (int i = 0; i < n; i++) tekushiy[i] = simvoly[i]; // берем первые n символов
                GenPerestanovki(tekushiy, 0, n);
            }
            else if (rbSochetaniya.IsChecked == true)
            {
                // по зд: 3. Сочетания
                if (int.TryParse(textM.Text, out m) && m <= n)
                    GenSochetaniya(n, m);
                else
                    MessageBox.Show("M должно быть числом <= N");
            }
            else if (rbRazmesheniya.IsChecked == true)
            {
                // по зд: 4. Размещения
                if (int.TryParse(textM.Text, out m) && m <= n)
                    GenRazmesheniya(n, m);
                else
                    MessageBox.Show("M должно быть числом <= N");
            }
            else if (rbPerestanovkiPovt.IsChecked == true)
            {
                // по зд: 5. Перестановки с повторениями
                // Пояснение: тут M вводится строкой через запятую (например "2,1,1")
                string[] chasti = textM.Text.Split(',');
                List<int> kolichestvaTipov = new List<int>();
                int summa = 0;

                // перебираем куски строки и превращаем в числа
                for (int i = 0; i < chasti.Length; i++)
                {
                    if (int.TryParse(chasti[i].Trim(), out int c))
                    {
                        kolichestvaTipov.Add(c);
                        summa += c;
                    }
                }

                if (summa == n && kolichestvaTipov.Count > 0)
                    GenPerestanovkiPovt(n, kolichestvaTipov.ToArray());
                else
                    MessageBox.Show("Сумма чисел в M должна быть равна N");
            }
            else if (rbSochetaniyaPovt.IsChecked == true)
            {
                // по зд: 6. Сочетания с повторениями
                if (int.TryParse(textM.Text, out m))
                    GenSochetaniyaPovt(n, m);
                else
                    MessageBox.Show("Некорректное M");
            }

            // по зд: вывести общее количество вариантов в текстовом поле
            textKolichestvo.Text = "Количество комбинаций: " + kolichestvo.ToString();
        }

        private void GenPodmnozhestva(int n)
        {
            priznak = new char[n];
            // забиваем массив нулями (это пустое множество)
            for (int i = 0; i < n; i++) priznak[i] = '0';

            bool f = true;
            while (f)
            {
                string s = "";
                // собираем строку: если стоит 1, берем символ
                for (int j = 0; j < n; j++)
                {
                    if (priznak[j] == '1')
                        s += simvoly[j];
                }
                listbox1.Items.Add(s);
                kolichestvo++;

                // ищем первую единичку с конца
                int k = n - 1;
                while (k >= 0 && priznak[k] == '1')
                {
                    k--;
                }

                // если нашли нуль, делаем его единицей, а все что справа - нулями
                if (k >= 0)
                {
                    priznak[k] = '1';
                    for (int i = k + 1; i < n; i++)
                    {
                        priznak[i] = '0';
                    }
                }
                else
                {
                    f = false; // перебрали все варианты
                }
            }
        }

        private void GenPerestanovki(char[] massiv, int k, int n)
        {
            // если дошли до конца, выводим результат
            if (k == n)
            {
                string s = "";
                for (int i = 0; i < n; i++) s += massiv[i];
                listbox1.Items.Add(s);
                kolichestvo++;
            }
            else
            {
                // рекурсия: меняем элементы местами
                for (int j = k; j < n; j++)
                {
                    char vremenno = massiv[k];
                    massiv[k] = massiv[j];
                    massiv[j] = vremenno;

                    GenPerestanovki(massiv, k + 1, n);

                    // возвращаем как было для следующего шага
                    vremenno = massiv[k];
                    massiv[k] = massiv[j];
                    massiv[j] = vremenno;
                }
            }
        }

        private void GenSochetaniya(int n, int m)
        {
            int[] r = new int[m];
            // начальное сочетание 0, 1, 2...
            for (int i = 0; i < m; i++) r[i] = i;

            bool f = true;
            while (f)
            {
                string s = "";
                for (int j = 0; j < m; j++) s += simvoly[r[j]];
                listbox1.Items.Add(s);
                kolichestvo++;

                int ind = m - 1;
                // ищем элемент, который можно увеличить
                while (ind >= 0 && r[ind] == n - m + ind)
                {
                    ind--;
                }

                if (ind >= 0)
                {
                    r[ind]++;
                    // пересчитываем элементы правее
                    for (int j = ind + 1; j < m; j++)
                    {
                        r[j] = r[j - 1] + 1;
                    }
                }
                else
                {
                    f = false;
                }
            }
        }

        private void GenRazmesheniya(int n, int m)
        {
            int[] r = new int[m];
            for (int i = 0; i < m; i++) r[i] = i;

            bool f = true;
            while (f)
            {
                // берем текущее сочетание
                char[] tekushiy = new char[m];
                for (int j = 0; j < m; j++) tekushiy[j] = simvoly[r[j]];

                // и крутим для него все перестановки
                GenPerestanovki(tekushiy, 0, m);

                int ind = m - 1;
                while (ind >= 0 && r[ind] == n - m + ind)
                {
                    ind--;
                }

                if (ind >= 0)
                {
                    r[ind]++;
                    for (int j = ind + 1; j < m; j++)
                    {
                        r[j] = r[j - 1] + 1;
                    }
                }
                else
                {
                    f = false;
                }
            }
        }

        private void GenPerestanovkiPovt(int n, int[] kolichestva)
        {
            int m = kolichestva.Length;
            chisla = new int[n];
            tipy = new int[n];

            int schetchik = 0;
            // заполняем массив типов (например, 2 плюса и 1 минус будет 0, 0, 1)
            for (int i = 0; i < m; i++)
            {
                for (int j = 0; j < kolichestva[i]; j++)
                {
                    tipy[schetchik] = i;
                    schetchik++;
                }
            }

            for (int i = 0; i < n; i++) chisla[i] = i;

            GenPerestChisel(0, n);
        }

        private void GenPerestChisel(int k, int n)
        {
            if (k == n)
            {
                bool flag = true;
                // проверка правильности (чтобы одинаковые элементы не дублировали варианты)
                for (int i = 0; i < n - 1; i++)
                {
                    for (int j = i + 1; j < n; j++)
                    {
                        if (chisla[i] > chisla[j] && tipy[chisla[i]] == tipy[chisla[j]])
                        {
                            flag = false; // неправильная перестановка
                        }
                    }
                }

                if (flag)
                {
                    string s = "";
                    for (int j = 0; j < n; j++)
                    {
                        int indeksTipa = tipy[chisla[j]];
                        s += simvoly[indeksTipa];
                    }
                    listbox1.Items.Add(s);
                    kolichestvo++;
                }
            }
            else
            {
                for (int j = k; j < n; j++)
                {
                    int vremenno = chisla[k];
                    chisla[k] = chisla[j];
                    chisla[j] = vremenno;

                    GenPerestChisel(k + 1, n);

                    vremenno = chisla[k];
                    chisla[k] = chisla[j];
                    chisla[j] = vremenno;
                }
            }
        }

        private void GenSochetaniyaPovt(int n, int m)
        {
            // формула Z = M + N - 1
            int z = m + n - 1;
            int[] r = new int[n];
            for (int i = 0; i < n; i++) r[i] = i;

            bool f = true;
            while (f)
            {
                char[] priznakZ = new char[z];
                for (int i = 0; i < z; i++) priznakZ[i] = '0';
                for (int i = 0; i < n; i++) priznakZ[r[i]] = '1';

                string s = "";
                int indeksTipa = 0;
                // 1 значит берем элемент текущего типа, 0 значит переходим к следующему типу
                for (int i = 0; i < z; i++)
                {
                    if (priznakZ[i] == '1')
                    {
                        s += simvoly[indeksTipa];
                    }
                    else
                    {
                        indeksTipa++;
                    }
                }
                listbox1.Items.Add(s);
                kolichestvo++;

                // сдвигаем единички
                int ind = n - 1;
                while (ind >= 0 && r[ind] == z - n + ind)
                {
                    ind--;
                }

                if (ind >= 0)
                {
                    r[ind]++;
                    for (int j = ind + 1; j < n; j++)
                    {
                        r[j] = r[j - 1] + 1;
                    }
                }
                else
                {
                    f = false;
                }
            }
        }
    }
}