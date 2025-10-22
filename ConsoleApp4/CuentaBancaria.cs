using System;

namespace ConsoleApp4
{
    public class CuentaBancaria
    {
        public string Titular { get; }
        private double saldo;

        public double Saldo => saldo;

        public CuentaBancaria(string titular, double saldoInicial)
        {
            Titular = titular ?? throw new ArgumentNullException(nameof(titular));
            if (saldoInicial < 0) throw new ArgumentException("El saldo inicial no puede ser negativo.", nameof(saldoInicial));
            saldo = saldoInicial;
        }

        public void Depositar(double monto)
        {
            if (monto <= 0)
            {
                Console.WriteLine("El monto a depositar debe ser mayor que cero.");
                return;
            }

            saldo += monto;
            Console.WriteLine($"Depósito: {monto:C2} realizado. Saldo actual: {saldo:C2}");
        }

        public void Retirar(double monto)
        {
            if (monto <= 0)
            {
                Console.WriteLine("El monto a retirar debe ser mayor que cero.");
                return;
            }

            if (monto > saldo)
            {
                Console.WriteLine($"Fondos insuficientes. Intentó retirar {monto:C2}, saldo disponible {saldo:C2}.");
                return;
            }

            saldo -= monto;
            Console.WriteLine($"Retiro: {monto:C2} realizado. Saldo restante: {saldo:C2}");
        }

        public void ConsultarSaldo()
        {
            Console.WriteLine($"Titular: {Titular} - Saldo actual: {saldo:C2}");
        }
    }
}