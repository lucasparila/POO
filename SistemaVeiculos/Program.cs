using SistemaVeiculos;
using System.Runtime.Intrinsics.Arm;

int veiculosGuardados = 0;
Veiculo[] iniciarGaragem(){
    int capacidadeGaragem = 10;
    return new Veiculo[10];
}
Veiculo[] guardarVeiculo(Veiculo[] veiculo, Veiculo v){

    veiculo[veiculosGuardados] = v;
    veiculosGuardados++;
    return veiculo;
}

void cadastroVeiculo(Veiculo[] veiculo)
{

    int opcao;
    do{
        Console.WriteLine("Qual é o tipo do veículo? 1 - Carro | 2 - Moto | 3 - Caminhão");
        opcao = int.Parse(Console.ReadLine()!);
    }while( opcao < 0 || opcao > 3 );

    if (opcao == 1)
    {
        Carro carro = new Carro();
        Console.WriteLine("Marca: ");
        carro.setMarca(Console.ReadLine()!);
        Console.WriteLine("Modelo: ");
        carro.setModelo(Console.ReadLine()!);
        Console.WriteLine("Ano: ");
        carro.setAno(int.Parse(Console.ReadLine()!));
        Console.WriteLine("Quantidade de portas: ");
        carro.setQuantidadePortas(int.Parse(Console.ReadLine()!));
        Console.WriteLine("Motor: ");
        carro.setMotor(float.Parse(Console.ReadLine()!));
        guardarVeiculo(veiculo, carro);
        Console.Clear();
    }
    else if (opcao == 2){
        Moto moto = new Moto();
        Console.WriteLine("Marca: ");
        moto.setMarca(Console.ReadLine()!);
        Console.WriteLine("Modelo: ");
        moto.setModelo(Console.ReadLine()!);
        Console.WriteLine("Ano: ");
        moto.setAno(int.Parse(Console.ReadLine()!));
        Console.WriteLine("Cilindrada: ");
        moto.setCilindrada(int.Parse(Console.ReadLine()!));
        Console.WriteLine("Combustível: ");
        moto.setCombustivel(Console.ReadLine()!);
        guardarVeiculo(veiculo, moto);
        Console.Clear();
    }
    else
    {
        Caminhao caminhao = new Caminhao();
        Console.WriteLine("Marca: ");
        caminhao.setMarca(Console.ReadLine()!);
        Console.WriteLine("Modelo: ");
        caminhao.setModelo(Console.ReadLine()!);
        Console.WriteLine("Ano: ");
        caminhao.setAno(int.Parse(Console.ReadLine()!));
        Console.WriteLine("Capacidade de Carga: ");
        caminhao.setCapacidadeCarga(int.Parse(Console.ReadLine()!));
        guardarVeiculo(veiculo, caminhao);
        Console.Clear();
    }
}

Veiculo[] veiculos = iniciarGaragem();

int opcao;
Console.WriteLine("Bem vindo à Garagem!");
Console.WriteLine("Gostaria de guardar um veículo? 1 - sim | 2 - não");
opcao = int.Parse(Console.ReadLine()!);

while(opcao == 1 && veiculosGuardados < 10) {
    cadastroVeiculo(veiculos);
    Console.WriteLine("Gostaria de cadastrar outro veiculo? 1 - sim | 2 - não");
    opcao = int.Parse(Console.ReadLine()!);
}

Console.WriteLine("Carros Guardados");
Console.WriteLine("____________________");
for (int i = 0; i < veiculos.Length; i++){
    veiculos[i].exibirInformacoes();
    Console.WriteLine("___________________");
}