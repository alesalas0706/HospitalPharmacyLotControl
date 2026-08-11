using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Text;

namespace Ejercicio2_ControlFarmacia
{
    public class Medicamento
    {
        //atributos
        public string CodigoLote { get; set; }
        public string NombreMedicamento { get; set; }
        public int UnidadesStock { get; set; }
        public string Laboratorio { get; set; }

        public Medicamento()
        {

        }
        public Medicamento(string codigoLote, string nombreMedicamento, int unidadesStock, string laboratorio)
        {
            //Esto lo que hace es que va a regular el stock y tampoco va a dejar que sea más de 5000 uni.
            if (unidadesStock < 0 || unidadesStock > 5000)
            {
                throw new StockMedicamentoInvalidoException($"El stock ingresado ({unidadesStock} unidades) no es válido. Debe estar entre 0 y 5,000 unidades.", unidadesStock);
            }
            this.CodigoLote = codigoLote;
            this.NombreMedicamento = nombreMedicamento;
            this.UnidadesStock = unidadesStock;
            this.Laboratorio = laboratorio;

            Debug.Assert(!string.IsNullOrEmpty(this.CodigoLote), "INVARIANTE VIOLADA: El código de lote no puede estar vacío.");

        }
    }
}
