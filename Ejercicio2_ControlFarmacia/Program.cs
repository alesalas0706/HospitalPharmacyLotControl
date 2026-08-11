using System;
using System.IO;
using System.Text.Json;
using System.Diagnostics;

namespace Ejercicio2_ControlFarmacia
{

    class Program
    {
        static void Main(string[] args)
        {
            string nombreArchivo = "lote_medicamento.json";
            Console.WriteLine("==SISTEMA DE CONTROL DE LOTES DE MEDICAMENTOS==");
            Console.WriteLine();

            //Registrar un medicamento con el stock inválido.
            Console.WriteLine("PRUEBA 1: Instanciar un medicamento con un stock fuera de rango.");
            try
            {
                //Se crea un medicamento válido
                Medicamento medicamentoValido = new Medicamento("LOT-9999", "Amoxcicilina 500mg", 8500, "PharmaCorp");
            }


            catch (StockMedicamentoInvalidoException ex)
            {

                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine($"[EXCEPCIÓN CAPTURADA]:{ex.Message}");
                Console.WriteLine($"Stock erróneo intentado: {ex.StockIngresado} unidades.");
                Console.ResetColor();
            }

            Console.WriteLine();
            Console.WriteLine("PRUEBA 2: Instanciar un medicamento válido y serializarlo en formarto JSON.");

            try
            {
                Medicamento medicamentoValido = new Medicamento("LOT-2026-X", "Paracetamol 500mg", 1500, "Laboratorios Centrales");

                JsonSerializerOptions opciones = new JsonSerializerOptions
                {
                    WriteIndented = true
                };
                string jsonTexto = JsonSerializer.Serialize(medicamentoValido, opciones);

                // Guardamos el JSON en el archivo
                File.WriteAllText(nombreArchivo, jsonTexto);

                //Color de éxito en verde.
                Console.ForegroundColor = ConsoleColor.Green;
                Console.WriteLine($"-> Lote registrado con éxito en: {Path.GetFullPath(nombreArchivo)}");
                Console.WriteLine();
                Console.WriteLine(jsonTexto);
                Console.ResetColor();
            }
            catch (Exception ex)
            {
                // Sale en rojo, si algo sale mal. 
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine($"[ERROR]: {ex.Message}");
                Console.ResetColor();
            }
            finally
            {

                Console.WriteLine("[FINALLY]: Proceso de serialización de lote concluido.");
            }

            Console.WriteLine();

            Console.WriteLine("PRUEBA 3: Logra leer el archivo.");
            try
            {
                string jsonLeido = File.ReadAllText(nombreArchivo);

                Medicamento medicamentoRecuperado = JsonSerializer.Deserialize<Medicamento>(jsonLeido);

                Console.ForegroundColor = ConsoleColor.Cyan;
                Console.WriteLine("-> Datos de lote restaurados exitosamente en memoria: ");

                Console.WriteLine($"   Código Lote     :{medicamentoRecuperado.CodigoLote}");
                Console.WriteLine($"   Nombre            : {medicamentoRecuperado.NombreMedicamento}");
                Console.WriteLine($"   Unidades en Stock : {medicamentoRecuperado.UnidadesStock}");
                Console.WriteLine($"   Laboratorio       : {medicamentoRecuperado.Laboratorio}");
                Console.ResetColor();
            }
            catch (FileNotFoundException)
            {

                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("[ERROR]: No se encontró el archivo JSON.");
                Console.ResetColor();
            }


            catch (JsonException ex)
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine($"[ERROR DE FORMATO JSON]: {ex.Message}");
                Console.ResetColor();
            }
            catch (IOException ex)
            {
                // En todo caso que haya un problema con la lectura del archivo.
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine($"[ERROR DE I/O]: {ex.Message}");
                Console.ResetColor();
            }
            finally
            {
                //Se ejecuta al final. 
                Console.WriteLine("[FINALLY]: Lectura y recuperación de lote finalizada.");
            }

            Console.WriteLine();
            Console.WriteLine("== FIN DEL SISTEMA ==");
            Console.ReadKey();

        }
    }
}
