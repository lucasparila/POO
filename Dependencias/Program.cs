using POO;

Pessoa pessoa = new Pessoa();
pessoa.setNome("João");
pessoa.setIdade(25);
pessoa.setICpf("222.222.222-22");
pessoa.setAltura(1.75);

Console.WriteLine(pessoa.getNome());
Console.WriteLine(pessoa.getIdade());
Console.WriteLine(pessoa.getCpf());
Console.WriteLine(pessoa.getAltura());

Console.ReadKey();