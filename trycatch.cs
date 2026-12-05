using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _03122026
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // ============================================================
            // MANEJO DE ERRORES CON TRY - CATCH EN C#
            // ============================================================

            Console.WriteLine("===== TRY - CATCH EN C# =====\n");

            // ------------------------------------------------------------
            // 1. ¿Qué pasa sin try-catch?
            // Si ocurre un error (excepción) y nadie lo atrapa,
            // el programa se detiene. Por eso está comentado.
            // ------------------------------------------------------------
            Console.WriteLine("--- 1. Sin try-catch ---");
            Console.WriteLine("Si se ejecuta: int r = 10 / cero;  el programa se detiene.");
             int cero = 0;
            //int r = 10 / cero;   // Error: DivideByZeroException
            //Console.WriteLine();


            // ------------------------------------------------------------
            // 2. try-catch básico
            // try   -> código que puede fallar
            // catch -> lo que se hace si falla
            // ------------------------------------------------------------
            Console.WriteLine("--- 2. try-catch básico ---");
            try
            {
                
                int resultado = 10 / cero;
                Console.WriteLine("Esta línea nunca se ejecuta: " + resultado);
            }
            catch (Exception)
            {
                Console.WriteLine("Ocurrió un error, pero el programa continúa.");
            }
            Console.WriteLine();


            // ------------------------------------------------------------
            // 3. catch de un error específico
            // Se atrapa solo el tipo de error que esperamos.
            // FormatException: el texto no se puede convertir a número.
            // ------------------------------------------------------------
            Console.WriteLine("--- 3. catch específico ---");
            try
            {
                int numero = int.Parse("abc");
                Console.WriteLine(numero);
            }
            catch (FormatException)
            {
                Console.WriteLine("FormatException: \"abc\" no es un número.");
            }
            Console.WriteLine();


            // ------------------------------------------------------------
            // 4. Mostrar el mensaje del error
            // ex es una variable que guarda la información del error.
            // ex.Message trae la descripción del error.
            // ------------------------------------------------------------
            Console.WriteLine("--- 4. Mensaje del error (ex.Message) ---");
            try
            {
                int numero = int.Parse("12x");
                Console.WriteLine(numero);
            }
            catch (FormatException ex)
            {
                Console.WriteLine("Mensaje: " + ex.Message);
            }
            Console.WriteLine();


            // ------------------------------------------------------------
            // 5. Varios catch
            // Se revisan de arriba hacia abajo; entra al primero que coincida.
            // REGLA: del más específico al más general (Exception va al final).
            // ------------------------------------------------------------
            Console.WriteLine("--- 5. Varios catch ---");
            Console.Write("Escribe un número para dividir 100 entre él: ");
            string entrada5 = Console.ReadLine();
            try
            {
                int divisor = int.Parse(entrada5);
                int resultado = 100 / divisor;
                Console.WriteLine("100 / " + divisor + " = " + resultado);
            }
            catch (FormatException)
            {
                Console.WriteLine("Error: no escribiste un número.");
            }
            catch (OverflowException)
            {
                Console.WriteLine("Error: el número es demasiado grande para un int.");
            }
            catch (DivideByZeroException)
            {
                Console.WriteLine("Error: no se puede dividir entre cero.");
            }
            catch (Exception)
            {
                Console.WriteLine("Error general no previsto.");
            }
            Console.WriteLine();


            // ------------------------------------------------------------
            // 6. finally
            // Se ejecuta SIEMPRE: haya error o no.
            // ------------------------------------------------------------
            Console.WriteLine("--- 6. finally ---");

            Console.WriteLine("Caso A: sin error");
            try
            {
                int numero = int.Parse("25");
                Console.WriteLine("try: se convirtió " + numero);
            }
            catch (FormatException)
            {
                Console.WriteLine("catch: aquí no entra");
            }
            finally
            {
                Console.WriteLine("finally: se ejecuta");
            }

            Console.WriteLine("Caso B: con error");
            try
            {
                int numero = int.Parse("hola");
                Console.WriteLine("try: se convirtió " + numero);
            }
            catch (FormatException)
            {
                Console.WriteLine("catch: \"hola\" no es número");
            }
            finally
            {
                Console.WriteLine("finally: se ejecuta de todos modos");
            }
            Console.WriteLine();


            // ------------------------------------------------------------
            // 7. throw
            // Lanzamos un error nosotros mismos cuando un dato no es válido,
            // aunque C# no lo considere error.
            // ------------------------------------------------------------
            Console.WriteLine("--- 7. throw ---");
            Console.Write("Escribe tu edad: ");
            string entrada7 = Console.ReadLine();
            try
            {
                int edad = int.Parse(entrada7);

                if (edad < 0 || edad > 120)
                {
                    throw new Exception("La edad debe estar entre 0 y 120.");
                }

                Console.WriteLine("Edad registrada: " + edad);
            }
            catch (FormatException)
            {
                Console.WriteLine("Error: la edad debe ser un número.");
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error: " + ex.Message);
            }
            Console.WriteLine();


            // ------------------------------------------------------------
            // 8. try-catch dentro de un for
            // Si una vuelta falla, el ciclo NO se detiene; sigue con la siguiente.
            // ------------------------------------------------------------
            Console.WriteLine("--- 8. try-catch dentro de un for ---");
            for (int i = 3; i >= -2; i--)
            {
                try
                {
                    int resultado = 12 / i;
                    Console.WriteLine("12 / " + i + " = " + resultado);
                }
                catch (DivideByZeroException)
                {
                    Console.WriteLine("12 / " + i + " -> no se puede dividir entre cero, se continúa.");
                }
            }
            Console.WriteLine();


            // ------------------------------------------------------------
            // 9. try-catch con while
            // Se repite la lectura hasta que el usuario escriba un número válido.
            // ------------------------------------------------------------
            Console.WriteLine("--- 9. Validar con while ---");
            int numero9 = 0;
            bool valido = false;

            while (!valido)
            {
                Console.Write("Escribe un número entero: ");
                string entrada9 = Console.ReadLine();

                try
                {
                    numero9 = int.Parse(entrada9);
                    valido = true;
                }
                catch (FormatException)
                {
                    Console.WriteLine("Eso no es un número. Intenta de nuevo.");
                }
                catch (OverflowException)
                {
                    Console.WriteLine("El número es demasiado grande. Intenta de nuevo.");
                }
            }
            Console.WriteLine("Número capturado: " + numero9);
            Console.WriteLine();


            // ------------------------------------------------------------
            // 10. try-catch con do while (menú)
            // El menú se repite hasta elegir salir. Si el usuario escribe
            // algo que no es número, se atrapa el error y el menú sigue.
            // ------------------------------------------------------------
            Console.WriteLine("--- 10. Menú con do while ---");
            int opcion = 0;

            do
            {
                Console.WriteLine("1. Sumar dos números");
                Console.WriteLine("2. Dividir dos números");
                Console.WriteLine("3. Salir");
                Console.Write("Elige una opción: ");

                try
                {
                    opcion = int.Parse(Console.ReadLine());

                    if (opcion == 1)
                    {
                        Console.Write("Primer número: ");
                        int a = int.Parse(Console.ReadLine());
                        Console.Write("Segundo número: ");
                        int b = int.Parse(Console.ReadLine());
                        Console.WriteLine("Resultado: " + (a + b));
                    }
                    else if (opcion == 2)
                    {
                        Console.Write("Dividendo: ");
                        int a = int.Parse(Console.ReadLine());
                        Console.Write("Divisor: ");
                        int b = int.Parse(Console.ReadLine());
                        Console.WriteLine("Resultado: " + (a / b));
                    }
                    else if (opcion == 3)
                    {
                        Console.WriteLine("Saliendo del menú...");
                    }
                    else
                    {
                        Console.WriteLine("Opción no válida.");
                    }
                }
                catch (FormatException)
                {
                    Console.WriteLine("Error: debes escribir un número.");
                }
                catch (DivideByZeroException)
                {
                    Console.WriteLine("Error: no se puede dividir entre cero.");
                }
                finally
                {
                    Console.WriteLine("-----------------------");
                }

            } while (opcion != 3);

            Console.WriteLine("\n===== FIN DEL PROGRAMA =====");
        }
    }

}
