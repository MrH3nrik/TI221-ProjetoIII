using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace apCalculadora
{
    public interface IStack<T>
    {
        void Empilhar(T item);
        T Desempilhar();
        T OTopo();
        int Tamanho { get; }
        bool EstaVazia { get; }
        List<T> Conteudo();
    }

}
