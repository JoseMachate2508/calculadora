using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace calculadora
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
            lblDisplay.Text = "0";
        }

        // Números (0–9)
        private void btnNumber_Click(object sender, EventArgs e)
        {
            var txt = lblDisplay.Text;
            var btn = sender as System.Windows.Forms.Button;
            if (txt == "0")
                lblDisplay.Text = btn.Text;
            else
                lblDisplay.Text += btn.Text;
        }

        // Operadores (+ - * / %)
        private void btnOperator_Click(object sender, EventArgs e)
        {
            var txt = lblDisplay.Text;
            var op = (sender as System.Windows.Forms.Button).Text;

            // Evita dois operadores seguidos
            if (txt.EndsWith(" ") || txt == "0")
                return;

            lblDisplay.Text += " " + op + " ";
        }

        // Decimal
        private void btnDecimal_Click(object sender, EventArgs e)
        {
            var parts = lblDisplay.Text.Split(' ');
            var last = parts[parts.Length - 1];
            if (!last.Contains("."))
                lblDisplay.Text += ".";
        }

        // Backspace
        private void btnBack_Click(object sender, EventArgs e)
        {
            var txt = lblDisplay.Text;
            if (txt.Length <= 1)
            {
                lblDisplay.Text = "0";
                return;
            }

            // Remove espaço antes/depois se for operador
            if (txt.EndsWith(" "))
                txt = txt.Substring(0, txt.Length - 3);
            else
                txt = txt.Substring(0, txt.Length - 1);

            lblDisplay.Text = string.IsNullOrEmpty(txt) ? "0" : txt;
        }

        // Clear
        private void btnClear_Click(object sender, EventArgs e)
        {
            lblDisplay.Text = "0";
        }

        // Equals
        private void btnEquals_Click(object sender, EventArgs e)
        {
            try
            {
                // Usa DataTable().Compute para avaliar expressão simples
                var result = new DataTable().Compute(lblDisplay.Text, null);
                lblDisplay.Text = result.ToString();
            }
            catch
            {
                MessageBox.Show("Expressão inválida", "Erro",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                lblDisplay.Text = "0";
            }
        }
    }
}