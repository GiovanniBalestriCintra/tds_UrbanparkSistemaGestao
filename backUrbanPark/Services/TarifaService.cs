using backUrbanPark.Model;
using backUrbanPark.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace backUrbanPark.Services
{
    public class TarifaService
    {

        public static decimal CalcularPagamento(int qtdDias, int qtdHoras, int qtdMinutos)
        {

            decimal valorTotal = 0;

            DadosTarifa tarifaVigente = TarifaRepository.BuscarVigente();

            // Horas íncluidas 1 - 12 // Horas adicionais - 6 // Pernoite - 35 // Diária - 50


            if (tarifaVigente != null)
            {
                // Calculo de diárias ---
                if (qtdDias >= 1)
                {
                    valorTotal += tarifaVigente.ValorDiaria * qtdDias;
                }

                //Minutos adicionais
                if (qtdMinutos >= 15)
                {
                    valorTotal += tarifaVigente.ValorHoraAdicional;
                }

                // Cálculo das horas
                if (qtdHoras >= 1)
                {
                    //Valor primaira hora
                    valorTotal += tarifaVigente.ValorInicial;

                    int horasAdicionais = qtdHoras - 1;

                    valorTotal += tarifaVigente.ValorHoraAdicional * horasAdicionais;

                }

            }

            return valorTotal;
        }

    } // Classe

} // namespace
