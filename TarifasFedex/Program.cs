using System;
using System.Collections.Generic;

namespace TarifasFedex
{
    internal class Program
    {
        // Tarifas Económico terrestre (ejemplo parcial, deberías cargar todas las filas)
        static Dictionary<(int peso, int zona), double> tarifasTerrestre = new Dictionary<(int, int), double>
        {
            { (1, 1), 69.72 }, { (1, 2), 71.44 }, { (1, 3), 76.07 }, { (1, 4), 82.14 }, { (1, 5), 85.90 }, { (1, 6), 94.91 }, { (1, 7), 99.71 }, { (1, 8), 110.75 },
            { (2, 1), 72.50 }, { (2, 2), 74.32 }, { (2, 3), 79.20 }, { (2, 4), 86.18 }, { (2, 5), 90.70 }, { (2, 6), 100.38 }, { (2, 7), 105.13 }, { (2, 8), 116.62 },
            { (3, 1), 75.30 }, { (3, 2), 77.19 }, { (3, 3), 82.33 }, { (3, 4), 90.22 }, { (3, 5), 94.75 }, { (3, 6), 105.85 }, { (3, 7), 110.54 }, { (3, 8), 122.51 },
            { (4, 1), 78.08 }, { (4, 2), 80.06 }, { (4, 3), 85.47 }, { (4, 4), 94.25 }, { (4, 5), 99.18 }, { (4, 6), 105.09 }, { (4, 7), 115.95 }, { (4, 8), 128.38 },
            { (5, 1), 80.87 }, { (5, 2), 82.94 }, { (5, 3), 88.60 }, { (5, 4), 98.29 }, { (5, 5), 103.61 }, { (5, 6), 116.79 }, { (5, 7), 121.35 }, { (5, 8), 134.27 },
            { (6, 1), 83.60 }, { (6, 2), 86.05 }, { (6, 3), 91.87 }, { (6, 4), 102.42 }, { (6, 5), 108.37 }, { (6, 6), 122.21 }, { (6, 7), 126.71 }, { (6, 8), 140.13 },
            { (7, 1), 86.33 }, { (7, 2), 89.16 }, { (7, 3), 95.13 }, { (7, 4), 106.56 }, { (7, 5), 113.15 }, { (7, 6), 127.64 }, { (7, 7), 132.08 }, { (7, 8), 145.98 },
            { (8, 1), 89.08 }, { (8, 2), 92.28 }, { (8, 3), 98.38 }, { (8, 4), 110.69 }, { (8, 5), 117.91 }, { (8, 6), 133.05 }, { (8, 7), 137.43 }, { (8, 8), 151.84 },
            { (9, 1), 91.81 }, { (9, 2), 95.39 }, { (9, 3), 101.64 }, { (9, 4), 114.83 }, { (9, 5), 122.69 }, { (9, 6), 138.47 }, { (9, 7), 142.79 }, { (9, 8), 157.69 },
            { (10, 1), 88.24 }, { (10, 2), 95.21 }, { (10, 3), 97.91 }, { (10, 4), 111.03 }, { (10, 5), 118.96 }, { (10, 6), 134.30 }, { (10, 7), 138.26 }, { (10, 8), 152.40 },
            { (16, 1), 106.06 }, { (16, 2), 112.43 }, { (16, 3), 118.10 }, { (16, 4), 135.56 }, { (16, 5), 145.98 }, { (16, 6), 166.86 }, { (16, 7), 170.75 }, { (16, 8), 188.04 },
            { (21, 1), 121.64 }, { (21, 2), 129.18 }, { (21, 3), 135.53 }, { (21, 4), 157.43 }, { (21, 5), 169.34 }, { (21, 6), 194.63 }, { (21, 7), 198.96 }, { (21, 8), 219.52 },
            { (26, 1), 139.17 }, { (26, 2), 146.68 }, { (26, 3), 155.58 }, { (26, 4), 182.98 }, { (26, 5), 195.30 }, { (26, 6), 224.81 }, { (26, 7), 231.17 }, { (26, 8), 254.40 },
            { (32, 1), 201.94 }, { (32, 2), 211.49 }, { (32, 3), 226.14 }, { (32, 4), 269.72 }, { (32, 5), 286.67 }, { (32, 6), 329.69 }, { (32, 7), 341.10 }, { (32, 8), 375.03 },
            { (33, 1), 206.33 }, { (33, 2), 216.00 }, { (33, 3), 231.30 }, { (33, 4), 276.44 }, { (33, 5), 293.90 }, { (33, 6), 337.58 }, { (33, 7), 349.68 }, { (33, 8), 384.43 },
            { (34, 1), 210.73 }, { (34, 2), 220.51 }, { (34, 3), 236.46 }, { (34, 4), 283.16 }, { (34, 5), 301.12 }, { (34, 6), 345.47 }, { (34, 7), 358.25 }, { (34, 8), 393.84 },
            { (35, 1), 215.12 }, { (35, 2), 225.01 }, { (35, 3), 241.62 }, { (35, 4), 289.88 }, { (35, 5), 308.35 }, { (35, 6), 353.36 }, { (35, 7), 366.82 }, { (35, 8), 403.24 },
            { (36, 1), 219.51 }, { (36, 2), 229.52 }, { (36, 3), 246.78 }, { (36, 4), 296.60 }, { (36, 5), 315.57 }, { (36, 6), 361.26 }, { (36, 7), 375.39 }, { (36, 8), 412.64 },
            { (37, 1), 223.91 }, { (37, 2), 234.03 }, { (37, 3), 251.94 }, { (37, 4), 303.33 }, { (37, 5), 322.80 }, { (37, 6), 369.15 }, { (37, 7), 383.97 }, { (37, 8), 422.05 },
            { (38, 1), 228.30 }, { (38, 2), 238.53 }, { (38, 3), 257.10 }, { (38, 4), 310.05 }, { (38, 5), 330.03 }, { (38, 6), 377.04 }, { (38, 7), 392.54 }, { (38, 8), 431.45 },
            { (39, 1), 232.69 }, { (39, 2), 243.04 }, { (39, 3), 262.26 }, { (39, 4), 316.77 }, { (39, 5), 337.25 }, { (39, 6), 384.94 }, { (39, 7), 401.11 }, { (39, 8), 440.85 },
            { (40, 1), 237.09 }, { (40, 2), 247.55 }, { (40, 3), 267.42 }, { (40, 4), 323.49 }, { (40, 5), 344.48 }, { (40, 6), 392.83 }, { (40, 7), 409.68 }, { (40, 8), 450.26 },
            { (41, 1), 241.48 }, { (41, 2), 252.05 }, { (41, 3), 272.59 }, { (41, 4), 330.21 }, { (41, 5), 351.70 }, { (41, 6), 400.72 }, { (41, 7), 418.26 }, { (41, 8), 459.66 },
            { (42, 1), 245.87 }, { (42, 2), 256.56 }, { (42, 3), 277.75 }, { (42, 4), 336.94 }, { (42, 5), 358.93 }, { (42, 6), 408.61 }, { (42, 7), 426.83 }, { (42, 8), 469.06 },
            { (43, 1), 250.27 }, { (43, 2), 261.07 }, { (43, 3), 282.91 }, { (43, 4), 343.66 }, { (43, 5), 366.15 }, { (43, 6), 416.51 }, { (43, 7), 435.40 }, { (43, 8), 478.47 },
            { (44, 1), 254.66 }, { (44, 2), 265.57 }, { (44, 3), 288.07 }, { (44, 4), 350.38 }, { (44, 5), 373.38 }, { (44, 6), 424.40 }, { (44, 7), 443.97 }, { (44, 8), 487.87 },
            { (45, 1), 259.05 }, { (45, 2), 270.08 }, { (45, 3), 293.23 }, { (45, 4), 357.10 }, { (45, 5), 380.61 }, { (45, 6), 432.29 }, { (45, 7), 452.55 }, { (45, 8), 497.27 },
        };

        // Kilo adicional por zona
        static Dictionary<int, double> kiloAdicional = new Dictionary<int, double>
        {
            { 1, 4.39 }, { 2, 4.51 }, { 3, 5.16 }, { 4, 6.72 },
            { 5, 7.23 }, { 6, 7.89 }, { 7, 8.57 }, { 8, 9.40 }
        };

        // Rango de CP → Grupo (A–P en índices)
        static List<(int inicio, int fin, int grupo)> gruposPorCP = new List<(int, int, int)>
        {
            (50000, 57950, 1), // Estado de México → Grupo A
            (91000, 96998, 14), // Veracruz → Grupo N
            // TODO: agregar todos los demás rangos CP → grupo
        };

        // Matriz de cruce de grupos (A–P → zona final)
        // Matriz de cruce de grupos (A–P → zona final)
        // Índices: [grupoOrigen, grupoDestino] → zonaFinal
        static int[,] zonasCruce = new int[17, 17]
        {
    //   0  A  B  C  D  E  F  G  H  I  J  K  L  M  N  O  P   (Destino → columnas)
    {  0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0 }, // fila 0 sin usar
    {  0, 1, 4, 5, 6, 7, 7, 6, 6, 6, 7, 7, 8, 6, 4, 5, 6 }, // A (Origen)
    {  0, 4, 2, 5, 6, 6, 6, 6, 6, 6, 7, 7, 8, 6, 4, 5, 6 }, // B
    {  0, 5, 5, 3, 6, 6, 6, 6, 6, 6, 7, 7, 8, 6, 4, 5, 6 }, // C
    {  0, 6, 6, 6, 4, 7, 7, 6, 6, 6, 7, 7, 8, 6, 4, 5, 6 }, // D
    {  0, 7, 6, 6, 7, 5, 7, 6, 6, 6, 7, 7, 8, 6, 4, 5, 6 }, // E
    {  0, 7, 6, 6, 7, 7, 6, 6, 6, 6, 7, 7, 8, 6, 4, 5, 6 }, // F
    {  0, 6, 6, 6, 6, 6, 6, 4, 6, 6, 7, 7, 8, 6, 4, 5, 6 }, // G
    {  0, 6, 6, 6, 6, 6, 6, 6, 2, 6, 7, 7, 8, 6, 4, 5, 6 }, // H
    {  0, 6, 6, 6, 6, 6, 6, 6, 6, 3, 7, 7, 8, 6, 4, 5, 6 }, // I
    {  0, 7, 7, 7, 7, 7, 7, 7, 7, 7, 1, 7, 8, 6, 4, 5, 6 }, // J
    {  0, 7, 7, 7, 7, 7, 7, 7, 7, 7, 7, 2, 8, 6, 4, 5, 6 }, // K
    {  0, 8, 8, 8, 8, 8, 8, 8, 8, 8, 8, 8, 3, 6, 4, 5, 6 }, // L
    {  0, 6, 6, 6, 6, 6, 6, 6, 6, 6, 6, 6, 6, 4, 4, 5, 6 }, // M
    {  0, 4, 4, 4, 4, 4, 4, 4, 4, 4, 4, 4, 4, 4, 6, 5, 6 }, // N (ej. Veracruz)
    {  0, 5, 5, 5, 5, 5, 5, 5, 5, 5, 5, 5, 5, 5, 5, 7, 6 }, // O
    {  0, 6, 6, 6, 6, 6, 6, 6, 6, 6, 6, 6, 6, 6, 6, 6, 8 }, // P
        };


        static int ObtenerGrupoPorCP(int cp)
        {
            foreach (var g in gruposPorCP)
                if (cp >= g.inicio && cp <= g.fin)
                    return g.grupo;
            return -1;
        }

        static int ObtenerZonaPorCruce(int grupoOrigen, int grupoDestino)
        {
            return zonasCruce[grupoOrigen, grupoDestino];
        }

        static void Main(string[] args)
        {
            Console.WriteLine("=== Cotizador FedEx (Económico terrestre) ===");

            Console.Write("Código Postal Origen: ");
            int cpOrigen = int.Parse(Console.ReadLine());

            Console.Write("Código Postal Destino: ");
            int cpDestino = int.Parse(Console.ReadLine());

            Console.Write("Peso físico (kg): ");
            double pesoFisico = double.Parse(Console.ReadLine());

            Console.Write("Largo (cm): ");
            double largo = double.Parse(Console.ReadLine());

            Console.Write("Ancho (cm): ");
            double ancho = double.Parse(Console.ReadLine());

            Console.Write("Alto (cm): ");
            double alto = double.Parse(Console.ReadLine());

            // Peso volumétrico
            double pesoVol = (largo * ancho * alto) / 5000;
            int pesoCobrado = (int)Math.Ceiling(Math.Max(pesoFisico, pesoVol));

            // Determinar grupos por CP
            int grupoOrigen = ObtenerGrupoPorCP(cpOrigen);
            int grupoDestino = ObtenerGrupoPorCP(cpDestino);

            if (grupoOrigen == -1 || grupoDestino == -1)
            {
                Console.WriteLine("❌ No se encontró el grupo para alguno de los códigos postales.");
                return;
            }

            // Cruce de grupos → zona final
            int zonaFinal = ObtenerZonaPorCruce(grupoOrigen, grupoDestino);

            if (zonaFinal == 0)
            {
                Console.WriteLine("❌ No se encontró la zona tarifaria para este cruce.");
                return;
            }

            // Buscar tarifa base
            double tarifaBase = 0;
            if (pesoCobrado <= 45)
            {
                if (tarifasTerrestre.ContainsKey((pesoCobrado, zonaFinal)))
                    tarifaBase = tarifasTerrestre[(pesoCobrado, zonaFinal)];
                else
                {
                    Console.WriteLine($"❌ No existe tarifa configurada para {pesoCobrado} kg en zona {zonaFinal}.");
                    return;
                }
            }
            else
            {
                tarifaBase = tarifasTerrestre[(45, zonaFinal)] +
                             (pesoCobrado - 45) * kiloAdicional[zonaFinal];
            }

            // Recargos
            double recargoCombustible = tarifaBase * 0.17;
            double subtotal = tarifaBase + recargoCombustible;
            double iva = subtotal * 0.16;
            double total = subtotal + iva;

            // Resultado
            Console.WriteLine("\n=== Resultado de cotización ===");
            Console.WriteLine($"Origen: {cpOrigen} → Grupo {grupoOrigen}");
            Console.WriteLine($"Destino: {cpDestino} → Grupo {grupoDestino}");
            Console.WriteLine($"Zona tarifaria final: {zonaFinal}");
            Console.WriteLine($"Peso físico: {pesoFisico} kg");
            Console.WriteLine($"Peso volumétrico: {pesoVol:F2} kg");
            Console.WriteLine($"Peso cobrado: {pesoCobrado} kg");
            Console.WriteLine($"Tarifa base: {tarifaBase:C}");
            Console.WriteLine($"Recargo combustible (17%): {recargoCombustible:C}");
            Console.WriteLine($"Subtotal: {subtotal:C}");
            Console.WriteLine($"IVA (16%): {iva:C}");
            Console.WriteLine($"Total a pagar: {total:C}");

            Console.WriteLine("\nPresiona una tecla para salir...");
            Console.ReadKey();
        }

    }
}
