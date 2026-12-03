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

        public static decimal CalcularPagamento(Permanencia tempoPermanencia)
        {

            decimal valorTotal = 0;

            DadosTarifa tarifaVigente = TarifaRepository.BuscarVigente();

            // Horas íncluidas 1 - 12 // Horas adicionais - 6 // Pernoite - 35 // Diária - 50

            if (tarifaVigente != null || tempoPermanencia != null)
            {
                if (tempoPermanencia.DiasPermanencia >= 1)
                {
                    valorTotal += tarifaVigente.ValorDiaria * tempoPermanencia.DiasPermanencia;
                }

                if (tempoPermanencia.HorasTotalPermanencia >= 1)
                {
                    valorTotal += tarifaVigente.ValorInicial;

                    if (tempoPermanencia.HorasTotalPermanencia > 1)
                    {
                        valorTotal += tarifaVigente.ValorHoraAdicional * tempoPermanencia.HorasTotalPermanencia - 1;
                    }
                }
            }


            if (tarifaVigente != null && tempoPermanencia != null)
            {
                // Calculo de diárias ---
                if (tempoPermanencia.DiasPermanencia >= 1)
                {
                    valorTotal += tarifaVigente.ValorDiaria * tempoPermanencia.DiasPermanencia;
                }

                // Cálculo das horas
                if (tempoPermanencia.HorasTotalPermanencia >= 1 && tempoPermanencia.MinutosPermanencia >= 15)
                {
                    valorTotal += tarifaVigente.ValorInicial;
                }




                return valorTotal;

            }

        }
    }
}
