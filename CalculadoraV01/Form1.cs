using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace CalculadoraV01
{
    public partial class Form1 : Form
    {

        decimal valor1 = 0;       // primeiro número digitado
        string operacao = "";     // operação escolhida: +, -, * ou /
        bool novoNumero = true;   // o próximo dígito começa um número novo?


        public Form1()
        {
            InitializeComponent();
        }

        private void Numero_Click(object sender, EventArgs e)
        {
            Button botao = (Button)sender;   // qual botão foi clicado?

            if (novoNumero || txtVisor.Text == "0")
            {
                txtVisor.Text = "";          // começa um número novo
                novoNumero = false;
            }
            txtVisor.Text += botao.Text;     // acrescenta o dígito
        }


        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void btnVirgula_Click(object sender, EventArgs e)
        {
            if (novoNumero)
            {
                txtVisor.Text = "0";
                novoNumero = false;
            }
            if (!txtVisor.Text.Contains(","))
                txtVisor.Text += ",";

        }

        private void Operacao_Click(object sender, EventArgs e)
        {
            Button botao = (Button)sender;
            valor1 = decimal.Parse(txtVisor.Text);   // texto → número
            operacao = botao.Text;                    // "+", "-", "*" ou "/"
            novoNumero = true;
        }

        private void btnigual_Click(object sender, EventArgs e)
        {
            if (operacao == "") return;   // nenhuma operação escolhida

            decimal valor2 = decimal.Parse(txtVisor.Text);
            decimal resultado = 0;

            switch (operacao)
            {
                case "+": resultado = valor1 + valor2; break;
                case "-": resultado = valor1 - valor2; break;
                case "*": resultado = valor1 * valor2; break;
                    // case "/" no próximo slide
            }
            switch (operacao)
            {
                // ... casos +, - e *
                case "/":
                    if (valor2 == 0)
                    {
                        MessageBox.Show("Não é possível dividir por zero.", "Erro",
                            MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }
                    resultado = valor1 / valor2;
                    break;
            }

            txtVisor.Text = resultado.ToString("0.##########");
            operacao = "";
            novoNumero = true;

        }

        private void btnLimpar_Click(object sender, EventArgs e)
        {
            valor1 = 0;
            operacao = "";
            txtVisor.Text = "0";
            novoNumero = true;

        }

        private void btnApagar_Click(object sender, EventArgs e)
        {
            if (novoNumero) return;    // não apaga um resultado

            txtVisor.Text = txtVisor.Text.Substring(0, txtVisor.Text.Length - 1);

            if (txtVisor.Text == "" || txtVisor.Text == "-")
            {
                txtVisor.Text = "0";
                novoNumero = true;
            }

        }
    }
}
