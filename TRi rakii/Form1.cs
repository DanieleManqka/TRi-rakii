using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using TRi_rakii.Controller;
using TRi_rakii.Model;

namespace TRi_rakii
{
    public partial class Form1 : Form
    {
        private ControllerResturant controller=new ControllerResturant();
        public Form1()
        {
            InitializeComponent();
        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {

        }

        private void button2_Click(object sender, EventArgs e)
        {
            button2.Visible = false;
            button3.Visible = true;
            label3.Visible = true;
            label4.Visible = true;
            label5.Visible = true;
            label6.Visible = true;
            label7.Visible = true;
            button3.Visible = true;
        }

        private void button1_Click(object sender, EventArgs e)
        {
            button1.Visible = false;
            label8.Visible = true;
            label9.Visible = true;
            label10.Visible = true;
            label11.Visible = true;
            label12.Visible = true;
           label13.Visible = true;
           textBox1.Visible = true;
            textBox2.Visible = true;
            textBox3.Visible = true;
            textBox4.Visible = true;
            textBox5.Visible = true;
            textBox6.Visible = true;

        }

        private void button3_Click(object sender, EventArgs e)
        {

            button2.Visible = true;
            label3.Visible = false;
            label4.Visible = false;
            label5.Visible = false;
            label6.Visible = false;
            label7.Visible = false;
            button3.Visible = false;
          
        }

        private void button4_Click(object sender, EventArgs e)
        {
            groupBox1.Visible = true;
        }

        private void pictureBox1_Click_1(object sender, EventArgs e)
        {

        }

        private void groupBox1_Enter(object sender, EventArgs e)
        {
           
        }

        private void radioButton3_CheckedChanged(object sender, EventArgs e)
        {

        }

        private void button5_Click(object sender, EventArgs e)
        {
           
            button5.Visible = false;
            label8.Visible = false;
            label9.Visible = false;
            label10.Visible = false;
            label11.Visible = false;
            label12.Visible = false;
            label13.Visible = false;
            textBox1.Visible =false;
            textBox2.Visible = false;
            textBox3.Visible = false;
            textBox4.Visible = false;
            textBox5.Visible = false;
            textBox6.Visible = false;
            listBox1.Visible = true;
            groupBox1.Visible = false;
            button4.Visible = false;
            string name = textBox1.Text;
            string lastname = textBox2.Text;
            string number = textBox3.Text;
            int guests = int.Parse(textBox4.Text);
            string time = textBox5.Text;
            string bonus = textBox6.Text;
            string result;
            result = controller.AddClients(name, lastname, number, guests, time, bonus);
            textBox1.Clear();
            textBox2.Clear();
            textBox3.Clear();
            textBox4.Clear();
            textBox5.Clear();
            textBox6.Clear();
            listBox1.Items.Add("\n");
            listBox1.Items.Add("\n");
            if (radioButton1.Checked)
            {
                listBox1.Items.Add(result);
                listBox1.Items.Add("Овчарска салата – Агнешка дроб сарма – Млечен крем с мед");
                listBox1.Items.Add($"Цената за всички куверти ще бъде {guests * 40}");
            }
            else if (radioButton2.Checked)
            {
                listBox1.Items.Add(result);
                listBox1.Items.Add("Салата Бай Ганьо – Свински джулан – Тиквеник");
                listBox1.Items.Add($"Цената за всички куверти ще бъде {guests * 60} лева");
            }
            else if (radioButton3.Checked)
            {
                listBox1.Items.Add(result);
                listBox1.Items.Add("Шопска салата – Кавърма със свинско – Баклава");
                listBox1.Items.Add($"Цената за всички куверти ще бъде {guests * 52} лева");
            }
            else if (radioButton4.Checked)
            {
                listBox1.Items.Add(result);
                listBox1.Items.Add("Гръцка салата - бавно-печен свински врат - торта Гараш");
                listBox1.Items.Add($"Цената за всички куверти ще бъде {guests * 48} лева");
            }
            else
            {
                listBox1.Items.Add(result);
                listBox1.Items.Add("Редена салата - глиган на тиган - крем карамел");
                listBox1.Items.Add($"Цената за всички куверти ще бъде {guests * 55} лева");
            }
                listBox1.Items.Add($"За допълнителна информацията може да се обадите");
        }

        private void listBox1_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void button6_Click(object sender, EventArgs e)
        {
            
        }

        private void button6_Click_1(object sender, EventArgs e)
        {
            if(button5!=null)
            {

            }
        }
    }
}
