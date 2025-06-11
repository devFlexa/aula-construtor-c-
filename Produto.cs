using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Aula_Constructor
{
    public class Produto
    {

        private string _nome;
        private double _valor;
        private int _quantidade;

        public string Nome
        {
            get { return _nome; }
            set
            {
                if (value != null && value.Length > 1)
                {
                    _nome = value;
                }
            }
        }
        public double Valor
        {
            get { return _valor; }
            set
            {
                if (value > 40)
                {
                    { _valor = value; }
                }
            }
        }
        public int Quantidade { get; set; }


        public Produto()
        {

        }

        public string GetNome()
        {
            return _nome;
        }

        public void SetNome(string nome)
        {
            if (nome != null && nome.Length > 1)
            {
                _nome = nome;
            }
        }

        public Produto(string nome, double valor, int quantidade)
        {
            _nome = nome;
            _valor = valor;
            _quantidade = quantidade;
        }

        public Produto(string nome, double valor)
        {
            _nome = nome;
            _valor = valor;
            _quantidade = 0;
        }
        public double Calcular()
        {
            return _valor * _quantidade;
        }

        public void AdicionarQuantidade(int quantidade)
        {
            _quantidade += quantidade;
        }

        public void RemoverQuantidade(int quantidade)
        {
            _quantidade -= quantidade;
        }

        public string Exibir()
        {
            return $"O produto {_nome}, tem no estoque: {_quantidade} somando o valor total de: {Calcular()}";
        }
        public override string ToString()
        {
            return $"Quantidade {_quantidade}";
        }
    }
}