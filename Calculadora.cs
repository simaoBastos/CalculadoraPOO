using System;
using System.Collections.Generic;
using System.Text;

namespace CalculadoraPOO
{
    internal class Calculadora
    {
        private decimal _valorAnterior;
        private string _operacaoAtual;

        public void ArmazenarOperacao(decimal valor, string operacao)
        {
            if (!string.IsNullOrEmpty(_operacaoAtual))
            {
                _valorAnterior = Calcular(valor);
            }
            else
            {
                _valorAnterior = valor;
            }
            _operacaoAtual = operacao;
        }
        
        public decimal Calcular(decimal valorAtual)
        {
            switch (_operacaoAtual)
            {
                case "+":
                    return _valorAnterior + valorAtual;
                case "-":
                    return _valorAnterior - valorAtual;
                case "*":
                    return _valorAnterior * valorAtual;
                case "/":

                    if (valorAtual == 0)
                    {
                        throw new DivideByZeroException("Impossível dividir por zero.");
                    }

                    return _valorAnterior / valorAtual;
                default:
                    return valorAtual;
                    break;
            }
        }

        public void Limpar()
        {
            _valorAnterior = 0;
            _operacaoAtual = "";
        }

    }
}
