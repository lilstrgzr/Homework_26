using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace StoreLab
{
    public partial class Form1 : Form
    {
        DBWorker dBWorker = null;
        List<UserInput> lstUserInput = new List<UserInput>();
        private int currentY = 100; // Начальная позиция Y

        public Form1()
        {
            InitializeComponent();

        }

        private void btnInit_Click(object sender, EventArgs e)
        {
            if (dBWorker == null)
            {
                // Собираем данные из всех добавленных полей
                object[] fieldValues = new object[lstUserInput.Count];
                for (int i = 0; i < lstUserInput.Count; i++)
                {
                    fieldValues[i] = lstUserInput[i].GetValue();
                }

                dBWorker = new DBWorker(tbDBName.Text);
                dBWorker.initDB_sqlite(fieldValues);
                tbSQLQuery.Text = dBWorker.Query_sandbox;
            }
            else
            {
                MessageBox.Show($"{tbDBName.Text} уже создан");
            }
        }

        private void btnQueryToClipboard_Click(object sender, EventArgs e)
        {
            Clipboard.SetText(tbSQLQuery.Text);
        }

        private void btnDropTable_Click(object sender, EventArgs e)
        {
            dBWorker.DropTable();
            tbSQLQuery.Text = dBWorker.Query_sandbox;
        }

        private void btnAddControl_Click(object sender, EventArgs e)
        {
            // Создаем новую метку и текстовое поле
            string fieldName = $"Поле {lstUserInput.Count + 1}";
            Point newPoint = new Point(20, currentY);

            UserInput userInput = new UserInput(fieldName, newPoint);
            lstUserInput.Add(userInput);
            userInput.addToForm(this);

            // Увеличиваем Y для следующего элемента
            currentY += 30;
        }
    }
}