// using System;

// class CuentaBancaria
// {
//     private decimal saldo;
//     private string[] historial = new string[10]; // tamaño fijo
//     private int indice = 0;

//     public void Depositar(decimal monto)
//     {
//         saldo += monto;

//         historial[indice] = $"Depósito de {monto}";
//         indice++;
//     }

//     public void Retirar(decimal monto)
//     {
//         saldo -= monto;

//         historial[indice] = $"Retiro de {monto}";
//         indice++;
//     }

//     public void Transferir(decimal monto, string destino)
//     {
//         saldo -= monto;

//         historial[indice] = $"Transferencia de {monto} a {destino}";
//         indice++;
//     }

//     public void MostrarHistorial()
//     {
//         Console.WriteLine("Historial de transacciones:");

//         for (int i = 0; i < indice; i++)
//         {
//             Console.WriteLine(historial[i]);
//         }
//     }
// }

// class Program
// {
//     static void Main(string[] args)
//     {
//         CuentaBancaria cuenta = new CuentaBancaria();

//         cuenta.Depositar(100);
//         cuenta.Retirar(50);
//         cuenta.Transferir(200, "Juan");

//         cuenta.MostrarHistorial();
//     }
// }