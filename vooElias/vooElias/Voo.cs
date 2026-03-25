using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace vooElias
{
    public class Voo
    {
       
        private int _numeroVoo;
        private DateTime _dataVoo;
        private bool[] _cadeiras; 

        public Voo(int numeroVoo, DateTime dataVoo, int maxPassageiros)
        {
            _numeroVoo = numeroVoo;
            _dataVoo = dataVoo;
            _cadeiras = new bool[maxPassageiros]; 
        }

        public int ProximoLivre()
        {
            for (int i = 0; i < _cadeiras.Length; i++)
            {
                if (_cadeiras[i] == false)
                {
                    return i + 1; 
                }
            }
            return -1; 
        }

        public bool Verifica(int numeroCadeira)
        {
            return _cadeiras[numeroCadeira - 1];
        }

        public bool Ocupa(int numeroCadeira)
        {
            if (Verifica(numeroCadeira) == false) 
            {
                _cadeiras[numeroCadeira - 1] = true; 
                return true; 
            }
            return false; 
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
