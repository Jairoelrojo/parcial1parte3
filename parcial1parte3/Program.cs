// Crear un programa para vender boletos de un cine
using System;
using System.Collections.Generic;

class Program
{
    static void Main()
    {
        List<Double> compra = new List<Double>();
        int seleccion = 0;
        double precio = 0;
        double pago = 0;
        int entradas = 0;
        int disponibles = 0;
        do
        {
            Console.WriteLine("|         CINES DELUXE        |");
            Console.WriteLine("| 1. REGISTRAR COMPRA         |");
            Console.WriteLine("| 2. VER ENTRADAS DISPONIBLES |");
            Console.WriteLine("1 3. MOSTRAR COBROS           |");
            Console.WriteLine("1 4. SALIR                    |");
            Console.WriteLine("<< Elija una Opción>>");
            seleccion = int.Parse(Console.ReadLine());

            switch (seleccion)
            {
                case 1:
                    
                        Console.WriteLine("| COMPRE SU TICKET |");
                        Console.WriteLine("| 1. SALA 2D       |");
                        Console.WriteLine("| 2. SALA 3D       |");
                        Console.WriteLine("1 3. SALA V. I . P.|");
                        Console.WriteLine("<< Elija Sala de Cine>>");

                        int sala = int.Parse(Console.ReadLine());

                        if (sala > 0 || sala < 4) // Validar Sala
                        {
                            if (sala == 1)
                            {
                                precio = 35;
                                disponibles = 60;
                            }
                            else if (sala == 2)
                            {
                                precio = 40;
                                disponibles = 40;
                            }
                            else if (sala == 3)
                            {
                                precio = 80;
                                disponibles = 20;
                            }
                        }
                        else
                        {
                            Console.WriteLine("<< Opción No Válida"); //Si no valida Sala
                        }

                        Console.WriteLine("| TIPO DE CLIENTE  |");
                        Console.WriteLine("| 1. ESTUDIANTE    |");
                        Console.WriteLine("| 2. ADULTO        |");
                        Console.WriteLine("| 3. ADULTO MAYOR  |");
                        Console.WriteLine("<< Elija una Opcion >>");
                        int cliente = int.Parse(Console.ReadLine());

                        if (cliente < 0 || cliente > 3) // Validar Cliente
                            Console.WriteLine("<< Opción No Válida >>");
                        else
                        {
                            if (cliente == 1) //Estudiante
                                precio = precio - (precio * 0.12);
                            else if (cliente == 2) // Adulto
                            precio = precio;
                            else if (cliente == 3) //Adulto Mayor
                            precio = precio - (precio * 0.15);
                        }

                        Console.WriteLine("¿Cuántas Entradas desea Comprar?");
                        entradas = int.Parse(Console.ReadLine());
                    pago = entradas * precio;

                        if (entradas < 0)
                            Console.WriteLine("Cantidad No Válida");
                            else if (entradas > disponibles)
                            {
                                Console.WriteLine("|ENTRADAS NO DISPONIBLES|");
                            }
                        else
                            {
                                Console.WriteLine($"{entradas} entradas Compradas");
                            }
                            compra.Add(entradas);

                        for (int i = 0; i < compra.Count; i++)
                            Console.WriteLine(compra[i]);
                        break;
                    

                case 2:
                    
                        disponibles = disponibles - entradas;
                        if (compra.Count == 0)
                        {
                            Console.WriteLine("No hay Registro de Ventas");
                            Console.WriteLine("DISPONIBILIDAD COMPLETA:");
                            Console.WriteLine("SALA 2D  - 60 DISPONIBLES");
                            Console.WriteLine("SALA 3D  - 40 DISPONIBLES");
                            Console.WriteLine("SALA VIP - 20 DISPONIBLES");
                        }
                        else
                        {
                            int sala2D = 60 - compra.Count;
                            int sala3D = 40 - compra.Count;
                            int salaVIP = 20 - compra.Count;
                            Console.WriteLine("Entradas Disponibles:");
                            Console.WriteLine("SALA 2D:"+ compra.Count);
                            Console.WriteLine("SALA 3D:"+ compra.Count);
                            Console.WriteLine("SALA VIP:"+ compra.Count);
                        }
                        break;
                    

                case 3:
                    
                        for (int i = 0; i < compra.Count; i++)
                            Console.WriteLine("Compra " + (1 + i) + compra[i]);
                        break;
                    

                case 4:
                    
                        Console.WriteLine("Saliendo...");
                        break;
                    
                default:
                    
                        Console.WriteLine("Opción No Válida");
                        break;
                    
            }

        } while (seleccion != 4);
    }

}