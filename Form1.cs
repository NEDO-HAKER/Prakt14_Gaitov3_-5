using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.IO;

namespace Prakt14_Gaitov_3_5
{
    public partial class Prakt13 : Form
    {
        Queue<string> elements = new Queue<string>();
        Queue<string> people = new Queue<string>();
        Queue<string> people_info_1 = new Queue<string>();
        Queue<string> people_info_2 = new Queue<string>();
        public Prakt13()
        {
            InitializeComponent();
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {
            
        }

        private void button1_Click(object sender, EventArgs e)
        {
            try
            {
                if (textBox1.Text != "")
                {
                    int n = Convert.ToInt32(textBox1.Text);
                    if (n >= 1)
                    {
                        for (int i = 1; i <= n; i++)
                        {
                            elements.Enqueue(Convert.ToString(i));
                        }
                    }
                    else
                    {
                        for (int i = 1; i >= n; i--)
                        {
                            elements.Enqueue(Convert.ToString(i));
                        }
                    }

                    listBox1.Items.AddRange(elements.ToArray());
                }
                else MessageBox.Show("Заполните поле", "Ошибка");
            }
            catch
            {
                MessageBox.Show("Некорректный ввод", "Ошибка");
            }
        }

        private void listBox1_SelectedIndexChanged(object sender, EventArgs e)
        {

        }
        private void listBox2_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void button2_Click(object sender, EventArgs e)
        {
            string ex_line = "";
            string name_file = textBox2.Text;
            if (textBox2.Text != "")
            {
                if (File.Exists(name_file))
                {
                    using (StreamReader str = new StreamReader(name_file))
                    {
                        string line;
                        while ((line = str.ReadLine()) != null)
                        {
                            foreach (string el in line.Split(' '))
                            {
                                people.Enqueue(el);
                            }
                        }
                    }
                    string[] people_info = new string[people.Count];
                    for (int i = 0; i < people.Count; i++)
                    {
                        people_info[i] = people.ElementAt(i);
                    }
                    for (int i = 3; i < people_info.Length; i = i + 5)
                    {
                        if (Convert.ToInt32(people_info[i]) < 40)
                        {
                            listBox2.Items.Add(people_info[i - 3]);
                            listBox2.Items.Add(people_info[i - 2]);
                            listBox2.Items.Add(people_info[i - 1]);
                            listBox2.Items.Add("возраст: " + people_info[i]);
                            listBox2.Items.Add("вес: " + people_info[i + 1]);
                            ex_line += people_info[i];
                            listBox2.Items.Add(" ");
                        }
                    }
                    for (int i = 3; i < people_info.Length; i = i + 5)
                    {
                        if (!ex_line.Contains(people_info[i]))
                        {
                            listBox2.Items.Add(people_info[i - 3]);
                            listBox2.Items.Add(people_info[i - 2]);
                            listBox2.Items.Add(people_info[i - 1]);
                            listBox2.Items.Add("возраст: " + people_info[i]);
                            listBox2.Items.Add("вес: " + people_info[i + 1]);
                            listBox2.Items.Add(" ");
                        }
                    }
                }
                else MessageBox.Show("Файл не найден", "Ошибка");
            }
            else MessageBox.Show("Заполните поле", "Ошибка");
        }

        private void button3_Click(object sender, EventArgs e)
        {
            string name_file_1 = textBox3.Text;
            string name_file_2 = textBox4.Text;
            if (textBox3.Text != "" && textBox4.Text != "")
            {
                if (File.Exists(name_file_1) && File.Exists(name_file_2))
                {
                    using (StreamReader str = new StreamReader(name_file_1))
                    {
                        string line;
                        while ((line = str.ReadLine()) != null)
                        {
                            people_info_1.Enqueue(line);
                        }
                    }
                    string[] people_info1 = new string[people_info_1.Count];
                    for (int i = 0; i < people_info_1.Count; i++)
                    {
                        people_info1[i] = people_info_1.ElementAt(i);
                    }
                    using (StreamReader str = new StreamReader(name_file_2))
                    {
                        string line;
                        while ((line = str.ReadLine()) != null)
                        {
                            people_info_2.Enqueue(line);
                        }
                    }
                    string[] people_info2 = new string[people_info_2.Count];
                    for (int i = 0; i < people_info_2.Count; i++)
                    {
                        people_info2[i] = people_info_2.ElementAt(i);
                    }
                    Array.Sort(people_info2, people_info1);
                    for (int i = 0; i < people_info_2.Count; i++)
                    {
                        listBox3.Items.Add(people_info1[i] + " " + people_info2[i]);
                    }
                }
                else MessageBox.Show("Файл не найден", "Ошибка");
            }
            else MessageBox.Show("Заполните поле", "Ошибка");
        }
    }
}
