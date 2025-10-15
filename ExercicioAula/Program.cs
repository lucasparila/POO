using ExercicioAula;
// Crie um programa e adcione três objetos do tipo Pessoa em um vetor.
// O tipo Pessoa deve conter: nome, idade, sexo, altura e sobrenome. Crie os métodos gets e sets,
// assim como o método de exibir por completo cada um dos objetos cadastrados.

#region
/*
Pessoa[] pessoas = new Pessoa[3];

Pessoa pessoa1 = new Pessoa("João", "Nacimento", "Masculino", 43, 1.82);
Pessoa pessoa2 = new Pessoa("Maria", "Oliveira", "Feminino", 25, 1.62);
Pessoa pessoa3 = new Pessoa("Pedro", "Silva", "Msaculino", 27, 1.72);



pessoas[0] = pessoa1;
pessoas[1] = pessoa2;
pessoas[2] = pessoa3;

Console.WriteLine("Lista de pessoas cadastradas: ");
Console.WriteLine("-----------------------------");
for (int i = 0; i < 3; i++){
    Console.WriteLine(pessoas[i].ExibirDados());
}
*/
#endregion


Pessoa pessoa = new Pessoa();
pessoa.setNome("João");
pessoa.setSobrenome("Silva");
pessoa.setIdade(30);
pessoa.setSexo("M");
pessoa.setAltura(1.75);
pessoa.setEndereco (new Endereco("Rua a", 123, "Bairro B", null, "Araraquara", "SP", "123456-678", "BR"));
Console.WriteLine(pessoa.ExibirDados());