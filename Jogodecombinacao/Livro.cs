using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Jogodecombinacao
{
    class Livro
    {
        // atributos
        string titulo;
        string autor;
        string ISBN;
        int paginas;
        float preco;
        int anoPublicacao;

        // métodos
        public static float CalcularDesconto(float valorOriginal, float percentualDesconto)
        {
            float valorComDesconto = valorOriginal - (valorOriginal * (percentualDesconto / 100));
            return valorComDesconto;
        }

        public static int verificarAtualidade(int ano)
        {
           if (ano < 2023) { 
                return 0; // livro antigo
           } else if (ano == 2023) {
                return 1; // livro atual
           } else {
                return 2; // livro futuro
            }

        }
    }
}
