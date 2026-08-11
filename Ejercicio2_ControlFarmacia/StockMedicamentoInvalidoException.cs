using System;
using System.Collections.Generic;
using System.Text;

namespace Ejercicio2_ControlFarmacia
{
    public class StockMedicamentoInvalidoException : Exception
    {
        public int StockIngresado{get;}

        // Constructor
        public StockMedicamentoInvalidoException(string mensaje, int stockIngresado): base(mensaje) 
        {
            StockIngresado=stockIngresado;
        }

    }

}


