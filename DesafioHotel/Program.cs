using DesafioHotel.Models;

List<Pessoa> hospedes = new List<Pessoa>();

Pessoa p1 = new Pessoa("Viterbo", "Diaz");
Pessoa p2 = new Pessoa("Alejandro", "Diaz");

hospedes.Add(p1);
hospedes.Add(p2);

Suite suite = new Suite("Premium", 2, 100M);

Reserva reserva = new Reserva(10);
reserva.CadastrarSuite(suite);
reserva.CadastrarHospedes(hospedes);

Console.WriteLine($"Hóspedes: {reserva.ObterQuantidadeHospedes()}");
Console.WriteLine($"Valor diária: {reserva.CalcularValorDiaria():C}");