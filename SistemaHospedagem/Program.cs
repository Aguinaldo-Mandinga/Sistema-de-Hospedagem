using System;
using System.Collections.Generic;
using SistemaHospedagem.Models;

class Program
{
    static void Main(string[] args)
    {
        List<Pessoa> hospedes = new List<Pessoa>
        {
            new Pessoa("Aguinaldo", "Manuel"),
            new Pessoa("Maria", "Silva")
        };

        Suite suite = new Suite("Premium", 2, 150m);

        Reserva reserva = new Reserva(12);
        reserva.CadastrarSuite(suite);
        reserva.CadastrarHospedes(hospedes);

        Console.WriteLine($"Hóspedes: {reserva.ObterQuantidadeHospedes()}");
        Console.WriteLine($"Valor total: {reserva.CalcularValorDiaria():C}");
    }
}
