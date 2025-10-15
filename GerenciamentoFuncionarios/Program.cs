
using GerenciamentoFuncionarios;

Funcionario[] criarVetor()
{
    Console.WriteLine("Informe quantos funcionarios quer cadastrar: ");
    int qtdFuncionarios = int.Parse(Console.ReadLine()!);

    return new Funcionario[qtdFuncionarios];
}
Funcionario[] preencheVetor(Funcionario[] funcionarios)
{
    for (int i = 0; i < funcionarios.Length; i++)
    {
        int opcao;
        do
        {
            Console.WriteLine("Qual o tipo de funcionário? 1 - CLT || 2 - PJ");
            opcao = int.Parse(Console.ReadLine()!);

        } while (opcao < 1 && opcao > 2);

        if (opcao == 1)
        {
            FuncionarioCLT clt = new FuncionarioCLT();
            Console.WriteLine("Nome: ");
            clt.setNome(Console.ReadLine()!);
            Console.WriteLine("Salario Base: ");
            clt.setSalarioBase(double.Parse(Console.ReadLine()!));
            Console.WriteLine("Bônus: ");
            clt.setBonus(double.Parse(Console.ReadLine()!));
            funcionarios[i] = clt;
            Console.WriteLine("------------------------------");
        }
        else
        {
            FuncionarioPJ pj = new FuncionarioPJ();
            Console.WriteLine("Nome: ");
            pj.setNome(Console.ReadLine()!);
            Console.WriteLine("Horas trabalhadas: ");
            pj.setHorasTrabalhadas(int.Parse(Console.ReadLine()!));
            Console.WriteLine("Valor da hora: ");
            pj.setValorHora(double.Parse(Console.ReadLine()!));
            funcionarios[i] = pj;
            Console.WriteLine("------------------------------");
        }
    }
    return funcionarios;

}

void exibirFuncionarios(Funcionario[] funcionarios)
{
    for (int i = 0; i < funcionarios.Length; i++)
    {
        funcionarios[i].exibirInfo();
        Console.WriteLine("--------------------------------------");
    }
}

Funcionario [] funcionarios = criarVetor();

funcionarios = preencheVetor(funcionarios);

exibirFuncionarios(funcionarios);
