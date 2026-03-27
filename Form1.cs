using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace pr15_makeeva
{
    public partial class Form1 : Form
    {
        string txt2;
        public Form1()
        {

            InitializeComponent();
            listBox1.Items.Clear();
            List<Student> students = Student.GetVceStudents();
            if (students.Count == 0)
            {
                listBox1.Items.Add("Список студентов пуст");
            }
            else
            {
                foreach (Student student in students)
                {
                    listBox1.Items.Add(student.ToString());
                }
            }
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {
            
        }

        private void maskedTextBox1_MaskInputRejected(object sender, MaskInputRejectedEventArgs e)
        {

        }


        //создание студента+проверка на вернное введение данных
        private void button1_Click(object sender, EventArgs e)
        {
            string famil = textBox1.Text;
            DateTime data = dateTimePicker1.Value;
            string nomer = maskedTextBox1.Text;

            int ouuubka=0;
            string vce = $"Фамилия студента: {famil}, дата рождения: {dateTimePicker1.Text}, номер телефона: {maskedTextBox1.Text}";
            if (textBox1.Text == "")
            {
                MessageBox.Show("Ошибка! Вы не ввели фамилию студента", "Ошибка");
            }
            else
            {
                for (int q = 0; q < famil.Length; q++)
                {
                    char w = famil[q];
                    int code = (int)w;
                    if (!(code >= 1040 && code <= 1071 || code >= 1072 && code <= 1103 || code == 1025 || code == 1105))
                    {
                        ouuubka++;
                    } 
                }
                if (ouuubka!=0)
                {
                    MessageBox.Show("Ошибка,Вы ввели лишние символы(фамилия может быть только из русских букв)");
                }
                else
                {
                    txt2 = maskedTextBox1.Text;
                    if (dateTimePicker1.Value.Year <= 1970)
                    {
                        MessageBox.Show("Студент не проходит по возрасту");
                    }
                    else
                    {
                        if (txt2.Length != 17)
                        {
                            MessageBox.Show("Вы не полностью заполнили поле с номером телефона");
                        }
                        else
                        {
                            Student.AddStudent(famil, data, nomer);
                            textBox1.Clear();
                            maskedTextBox1.Clear();
                            dateTimePicker1.Value = DateTime.Now;
                            listBox1.Items.Clear();
                            List<Student> VceStudents = Student.GetVceStudents();
                            if (VceStudents.Count == 0)
                            {
                                listBox1.Items.Add("Список студентов пуст");
                            }
                            else
                            {
                                foreach (Student student in VceStudents)
                                {
                                    listBox1.Items.Add(student.ToString());
                                }
                            }
                        }
                    }
                }
                
            }
        }

        //удаление студента
        private void button2_Click(object sender, EventArgs e)
        {
            if (listBox1.SelectedItem != null)
            {
                string selectedStudent = listBox1.SelectedItem.ToString();
                string famil = selectedStudent.Split('|')[0].Trim();

                if (Student.YdalitPoFamil(famil))
                {
                    listBox1.Items.Clear();
                    List<Student> VceStudents = Student.GetVceStudents();
                    if (VceStudents.Count == 0)
                    {
                        listBox1.Items.Add("Список студентов пуст");
                    }
                    else
                    {
                        foreach (Student student in VceStudents)
                        {
                            listBox1.Items.Add(student.ToString());
                        }
                    }
                }
                else
                {
                    MessageBox.Show("Ошибка при удалении студента", "Ошибка");
                }
            }
            else
            {
                MessageBox.Show("Выберите студента для удаления");
            }
        }


        //сортировка по фамилии
        private void button3_Click(object sender, EventArgs e)
        {
            if (Student.GetStudentsCount() > 0)
            {
                Student.SortPoFamil();

                listBox1.Items.Clear();
                List<Student> VceStudents = Student.GetVceStudents();
                if (VceStudents.Count == 0)
                {
                    listBox1.Items.Add("Список студентов пуст");
                }
                else
                {
                    foreach (Student student in VceStudents)
                    {
                        listBox1.Items.Add(student.ToString());
                    }
                }
            }
            else
            {
                MessageBox.Show("Нету студентов для сортировки", "Ошибка");
            }
        }
    }
}
