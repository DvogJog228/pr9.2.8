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


namespace pr9._2._8
{
    public partial class Form1 : Form
    {
        
        public Form1()
        {
            InitializeComponent();
        }

        

        private void btnLoad_Click(object sender, EventArgs e)
        {
            if (openFileDialog1.ShowDialog() != DialogResult.OK) return;

            Queue<Employee> queueYoung = new Queue<Employee>();
            Queue<Employee> queueOld = new Queue<Employee>();

            try
            {
                foreach (string line in File.ReadAllLines(openFileDialog1.FileName))
                {
                    if (string.IsNullOrWhiteSpace(line) || line.StartsWith("Фамилия")) continue;

                    var parts = line.Split(';');

                    var emp = new Employee
                    {
                        LastName = parts[0],
                        firstName = parts[1],
                        Patronymic = parts[2],
                        Gender = parts[3],
                        Age = int.Parse(parts[4]),
                        Salary = decimal.Parse(parts[5])
                    };

                    if (emp.Age < 30)
                        queueYoung.Enqueue(emp);
                    else
                        queueOld.Enqueue(emp);
                }

                var result = queueYoung.Concat(queueOld).ToList();
                dataGridView1.DataSource = result;
            }
            catch(Exception ex)
            {
                MessageBox.Show($"Ошибка чтения файла: {ex.Message}");
            }

        }
        

        
    }
}
