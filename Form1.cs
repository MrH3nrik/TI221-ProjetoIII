// Henrique Nascimento Lopes - 25138

using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace apCalculadora
{
    public partial class FrmCalculadora : Form
    {

        double[] ValorDe = new double[26]; // A = 0, B = 1, C = 2, ..., Z = 25

        public FrmCalculadora()
        {
            InitializeComponent();
        }

        private bool TemPrecedencia(char operador1, char operador2)
        {
            switch (operador1)
            {
                case '(': return false;
                case '^': return operador2 != '(' && operador2 != '^';
                case '*': return operador2 != '(' && operador2 != '^';
                case '/': return operador2 != '(' && operador2 != '^'; 
                case '+': return operador2 == '+' || operador2 == '-' || operador2 == ')';
                case '-': return operador2 == '+' || operador2 == '-' || operador2 == ')';
                case ')': return false;
            }
            return false;
        }

        private bool EhOperador(char simbolo)
        {
            return simbolo == '(' || simbolo == ')' || simbolo == '+' ||
                   simbolo == '-' || simbolo == '*' || simbolo == '/' ||
                   simbolo == '^';
        }

        private string ConverterInfixaParaPosfixa(string cadeiaLida)
        {
            string resultado = "";
            char operadorComMaiorPrecedencia;
            PilhaLista<char> umaPilha = new PilhaLista<char>(); // Instancia a Pilha
            for (int indice = 0; indice < cadeiaLida.Length; indice++)
            {
                char simboloLido = cadeiaLida[indice];
                if (!EhOperador(simboloLido)) // not In [‘(‘,’)’,’+’,’-‘,’*’,’/’,’’]
                    resultado += simboloLido; // adiciona Operando no resultado
                else // símbolo é operador
                {
                    bool parar = false;
                    while (!parar && !umaPilha.EstaVazia 
                                  && TemPrecedencia(umaPilha.OTopo(), simboloLido))
                    {
                        operadorComMaiorPrecedencia = umaPilha.Desempilhar();
                        if (operadorComMaiorPrecedencia != '(' )
                            resultado += operadorComMaiorPrecedencia;

                        else
                            parar = true;
                    }
                    if (simboloLido != ')')
                        umaPilha.Empilhar(simboloLido);
                    else // fará isso QUANDO o Pilha[TOPO] = '('
                    {
                        while (!umaPilha.EstaVazia &&
                                umaPilha.OTopo() != '(')
                            resultado += umaPilha.Desempilhar();

                        if (!umaPilha.EstaVazia)
                            umaPilha.Desempilhar(); // remove '('
                    }
                }
            } // for
            while (!umaPilha.EstaVazia) // Descarrega a Pilha Para a Saída
            {
                operadorComMaiorPrecedencia = umaPilha.Desempilhar();
                if (operadorComMaiorPrecedencia != '(')
                    resultado += operadorComMaiorPrecedencia;
            }
            return resultado;
        }

        private double ValorDaSubExpressao(double operando1, char operador, double operando2)
        {
            switch (operador)
            {
                case '+': return operando1 + operando2;
                case '-': return operando1 - operando2;
                case '*': return operando1 * operando2;
                case '/':
                    if (operando2 == 0)
                    {
                        if (operando1 == 0)
                            throw new DivideByZeroException("Indeterminado");
                        throw new DivideByZeroException("Não existe divisão por zero!");
                    }
                    return operando1 / operando2;
                case '^':
                    if (operando1 == 0 && operando2 == 0)
                        throw new DivideByZeroException("Indeterminado");
                    return Math.Pow(operando1, operando2);
            }

            throw new Exception("Operador inválido");
        }

        private double ValorDaExpressaoPosfixa(string cadeiaPosfixa)
        {
            var umaPilha = new PilhaLista<double>();
            for (int atual = 0; atual < cadeiaPosfixa.Length; atual++)
            {
                char simbolo = cadeiaPosfixa[atual];
                if (!EhOperador(simbolo)) // É Operando
                    umaPilha.Empilhar(ValorDe[simbolo - 'A']);
                else
                {
                    double operando2 = umaPilha.Desempilhar();
                    double operando1 = umaPilha.Desempilhar();
                    double valorParcial = ValorDaSubExpressao(operando1, simbolo, operando2);
                    umaPilha.Empilhar(valorParcial);
                }
            }
            return umaPilha.Desempilhar(); // resultado final
        }

        private void FrmCalculadora_Load(object sender, EventArgs e)
        {

        }

        private void btnIgual_Click(object sender, EventArgs e)
        {
            try
            {
                string expressao = txtVisor.Text;           // toda a cadeia de caracteres no visor
                string infixa = ""; string posfixa = "";    // armazena a espressão com os números ('A', 'B', ...) e operadores
                string numero = "";                         // variável auxiliar para armazenar números com mais de um digito (> 9 e decimais)
                char atual = 'A';                           // inicia a contagem de letras a partir de 'A' para
                                                            // armazenar os números no vetor ValorDe

                // percorre a cadeia de caracteres
                for (int i = 0; i < expressao.Length; i++)
                {
                    char simbolo = expressao[i];
                    if (char.IsDigit(simbolo) || simbolo == '.')    //digito ou ponto que separa as casas decimais 
                        numero += simbolo;
                    else    // operador
                    {
                        if (!string.IsNullOrEmpty(numero))  // não é espaço vazio
                        {
                            ValorDe[atual - 'A'] = double.Parse(numero.Replace('.', ','));    // valor de A, B, ... recebe o número atual
                            numero = "";        // reinicia a variavel auxiliar 
                            infixa += atual;    // armazema o número atual na sequencia
                            atual++;            // avança a letra atual A -> B, B -> C, ...)
                        }
                        infixa += simbolo;      // armazena o operador na sequencia 
                    }
                }

                // último número que não foi armazenado ao fim do for
                if (numero != "")
                {
                    ValorDe[atual - 'A'] = double.Parse(numero.Replace('.', ','));
                    infixa += atual;
                }

                posfixa = ConverterInfixaParaPosfixa(infixa);   // converte a expressão infixa para posfixa
                double resultado = ValorDaExpressaoPosfixa(posfixa);   // calcula o valor da expressão posfixa
                lbSequencias.Text = "Infixa: " + infixa +
                                    "\nPós-fixa: " + posfixa;
                txtResultado.Text = resultado.ToString();
            }
            catch (Exception ex)
            {
                txtResultado.Text = $"Erro de sintaxe: {ex.Message}";      // caso o usuário digite uma expressão inválida
            }
        }

        private void btnApagar_Click(object sender, EventArgs e)
        {
            txtVisor.Text = "";
            txtResultado.Text = "";
            lbSequencias.Text = "Infixa: \nPós-fixa: ";
        }

        private void btnSimbolo_Click(object sender, EventArgs e)
        {
            Button botao = sender as Button;
            if (botao != null)
                txtVisor.Text += botao.Text;
        }
    }
}
