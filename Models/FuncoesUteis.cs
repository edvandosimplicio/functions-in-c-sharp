using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection.Metadata.Ecma335;
using System.Threading.Tasks;

namespace Funcoes.Models
{
    public class FuncoesUteis
    {
        public static List<int> ObterNumerosUnicos(List<int> numeros)
        {
            List<int> numerosUnicos = [];

            int contador = 0;

            foreach (int numeroAtual in numeros)
            {
                contador = 0;

                foreach (int numeroComparado in numeros)
                {
                    if (numeroComparado == numeroAtual)
                    {
                        contador++;
                    }

                }
                if (contador == 1)
                {
                    numerosUnicos.Add(numeroAtual);
                }

            }
            return numerosUnicos;
        }

        public static bool ValidarEmail(String email)
        {
            int posicaoArroba = email.IndexOf('@');
            int posicaoPonto = email.IndexOf('.');

            bool contemArroba = posicaoArroba > 0;
            bool pontoAposArroba = posicaoPonto > posicaoArroba + 1;
            bool pontoNaoEhUltimo = posicaoPonto < email.Length - 1;

            return contemArroba && pontoAposArroba && pontoNaoEhUltimo;
        }

        public static int SomarAteN(int numero)
        {
            return numero * (numero + 1) / 2;
        }

        public static String InverterTexto(String texto)
        {
            String textoInvertido = "";

            for (int contador = texto.Length - 1; contador >= 0; contador--) {

                textoInvertido += texto[contador];
            }

            return textoInvertido;
        }
    }
}