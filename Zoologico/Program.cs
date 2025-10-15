using System.Security.AccessControl;
using Zoologico;

Animal[] criarVetor(){
    Console.WriteLine("Quantos animais serão cadastrados?");
    int qtd = int.Parse(Console.ReadLine()!);
    return new Animal[qtd];
}
Animal[] preencherVetor(Animal[] animais )
{
    string nome;
    int idade;
    int opcao = -1;
    for (int i = 0; i < animais.Length; i++)
    {
       
        do{
            Console.WriteLine("Qual é o animal? 0 - cachorro || 1 - gato || 3 - Leão");
            opcao = int.Parse(Console.ReadLine()!);

        } while (opcao < 0 || opcao > 3);

        Console.WriteLine("Digite o nome: ");
        nome =Console.ReadLine()!;
        Console.WriteLine("Digite a idade: ");
        idade = int.Parse(Console.ReadLine()!);

        if (opcao == 0){
            Cachorro cachorro = new Cachorro(nome, idade);
            animais[i] = cachorro;
        }else if(opcao == 1)
        {
            Gato gato = new Gato(nome, idade);
            
            animais[i] = gato;
        }
        else
        {
            Leao leao = new Leao(nome, idade);
            animais[i] = leao;
        }

        Console.Clear();
    }
    return animais;
}

void exibirAnimais(Animal[] animais )
{
    Console.WriteLine("Animais Cadastrados");
    Console.WriteLine("--------------------");
    for(int i = 0; i < animais.Length; i++)
    {
        Console.Write(animais[i].ToString());
        Console.Write("Comportamento: ");
        Console.WriteLine(animais[i].emitirSom());
        Console.WriteLine("--------------------");
    }

}

Animal[] animais = criarVetor();
animais = preencherVetor(animais);
exibirAnimais(animais);