using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace StoreLab
{
    internal class UserInput
    {
        string name;
        Point point;
        int height = 38;
        TextBox textBox;
        Label label;


        public UserInput(string name, Point point)
        {
            this.name = name;
            this.point = point;
            Label lb = new Label();
            lb.Location = new Point(point.X, point.Y);
            lb.Text = name + ":";
            lb.Size = new Size(80, 20);
            this.label = lb;

            TextBox tb = new TextBox();
            tb.Location = new Point(point.X + 85, point.Y);
            tb.Size = new Size(150, 20);
            this.textBox = tb;
        }

        public UserInput(string name, Label lab, TextBox textb)
        {
            this.name = name;
            this.label = lab;
            this.textBox = textb;
        }

        public void addToForm(Form form)
        {
            form.Controls.Add(label);
            form.Controls.Add(textBox);
            label.Show();
            textBox.Show();
        }

        public string GetValue()
        {
            return textBox.Text;
        }
    }
}