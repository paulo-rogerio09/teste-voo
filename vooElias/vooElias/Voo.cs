using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace vooElias
{
    public class Voo
    {
        // Atributos privados (seguros)
        private int _numeroVoo;
        private DateTime _dataVoo;
        private bool[] _cadeiras; // true = ocupada, false = livre

        public Voo(int numeroVoo, DateTime dataVoo, int maxPassageiros)
        {
            _numeroVoo = numeroVoo;
            _dataVoo = dataVoo;
            _cadeiras = new bool[maxPassageiros]; // Inicializa todas as cadeiras como livres (false)
        }

        public int ProximoLivre()
        {
            for (int i = 0; i < _cadeiras.Length; i++)
            {
                if (_cadeiras[i] == false)
                {
                    return i + 1; // +1 porque a matriz começa em 0, mas a cadeira para o usuário começa em 1
                }
            }
            return -1; // Retorna -1 se o voo estiver totalmente lotado
        }

        public bool Verifica(int numeroCadeira)
        {
            // Subtrai 1 para acessar a posição correta na matriz
            return _cadeiras[numeroCadeira - 1];
        }

        public bool Ocupa(int numeroCadeira)
        {
            if (Verifica(numeroCadeira) == false) // Se não estiver ocupada
            {
                _cadeiras[numeroCadeira - 1] = true; // Marca como ocupada
                return true; // Sucesso
            }
            return false; // Falha (já estava ocupada)
        }

        public int Vagas()
        {
            int assentosLivres = 0;
            for (int i = 0; i < _cadeiras.Length; i++)
            {
                if (_cadeiras[i] == false)
                {
                    assentosLivres++;
                }
            }
            return assentosLivres;
        }

        public int GetVoo()
        {
            return _numeroVoo;
        }

        public DateTime GetData()
        {
            return _dataVoo;
        }
    }
}
