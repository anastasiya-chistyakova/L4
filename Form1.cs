using System;
using L4;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace L4
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private int[] GetArrayFromInputs()
        {
            try
            {
                return new int[]
                {
                    int.Parse(textBox1.Text),
                    int.Parse(textBox2.Text),
                    int.Parse(textBox3.Text),
                    int.Parse(textBox4.Text),
                    int.Parse(textBox5.Text)
                };
            }
            catch
            {
                MessageBox.Show("Введите корректные числа во все поля.");
                return null;
            }
        }

        private void btnReverseCreateNew_Click(object sender, EventArgs e)
        {
            int[] arr = GetArrayFromInputs();
            if (arr == null) return;

            int[] reversed = new int[arr.Length];
            for (int i = 0; i < arr.Length; i++)
            {
                reversed[i] = arr[arr.Length - 1 - i];
            }

            lblOriginal.Text = "Исходный массив: " + string.Join(", ", arr);
            lblReversed.Text = "Реверс (новый массив): " + string.Join(", ", reversed);
        }

        private void btnReverseInPlace_Click(object sender, EventArgs e)
        {
            int[] arr = GetArrayFromInputs();
            if (arr == null) return;

            int n = arr.Length;
            for (int i = 0; i < n / 2; i++)
            {
                int temp = arr[i];
                arr[i] = arr[n - 1 - i];
                arr[n - 1 - i] = temp;
            }
            lblOriginal.Text = "Массив после реверса (in-place): " + string.Join(", ", arr);
            lblReversed.Text = "";
        }
    }
}