using System;
using System.Collections.Generic;
using System.IO;

Console.WriteLine("R.A: 2025106462 - Vinicius Biazzetto ");
Console.WriteLine("R.A:   - Anelise Alves ");
Console.WriteLine("R.A:   - Miguel \n");

string nomeArquivo = $"cadastro_{DateTime.Now:yyyy_MM_dd}.txt";
List<string> lista = new();

try
{
    
    if (!File.Exists(nomeArquivo))
    {
        File.Create(nomeArquivo).Close();
        Console.WriteLine($"Arquivo criado: {nomeArquivo}");
    }
    else
    {
        Console.WriteLine($"Arquivo existente carregado: {nomeArquivo}");
    }

    
    lista = new List<string>(File.ReadAllLines(nomeArquivo));
}
catch (Exception ex)
{
    Console.WriteLine($"Erro ao acessar o arquivo: {ex.Message}");
}

int  opcao = -1;
do
{
    try
    {
        Console.WriteLine("\n--- MENU ---");
        Console.WriteLine("1 - Listar registros");
        Console.WriteLine("2 - Inserir novo registro");
        Console.WriteLine("3 - Alterar registro");
        Console.WriteLine("4 - Excluir registro");
        Console.WriteLine("0 - Sair");
        Console.Write("Escolha uma opção: ");

        if (!int.TryParse(Console.ReadLine(), out opcao))
            opcao = -1;

        switch (opcao)
        {
            case 1: 
                Listar(lista);
                break;
            case 2:
                Inserir(lista, nomeArquivo);
                break;
            case 3:
                Alterar(lista, nomeArquivo);
                break;
            case 4: 
                Excluir(lista, nomeArquivo); 
                break;
            case 0: 
                Console.WriteLine("Saindo..."); 
                break;
            default: 
                Console.WriteLine("Opção inválida!");
                break;
        }
    }
    catch (Exception ex)
    {
        Console.WriteLine($"Erro: {ex.Message}");
    }

}
 while (opcao != 0);



void Listar(List<string> lista)
{
    Console.WriteLine("\n--- LISTA DE REGISTROS ---");
    if (lista.Count == 0)
    {
        Console.WriteLine("Nenhum registro encontrado.");
        return;
    }

    for (int i = 0; i < lista.Count; i++)
        Console.WriteLine($"{i + 1}. {lista[i]}");
}

void Inserir(List<string> lista, string arquivo)
{
    Console.Write("\nDigite o novo registro: ");
    string novo = Console.ReadLine();

    if (!string.IsNullOrWhiteSpace(novo))
    {
        lista.Add(novo);
        Salvar(lista, arquivo);
        Console.WriteLine("Registro inserido com sucesso!");
    }
    else
    {
        Console.WriteLine("Registro inválido!");
    }
}

void Alterar(List<string> lista, string arquivo)
{
    Listar(lista);
    if (lista.Count == 0) return;

    Console.Write("\nDigite o número do registro que deseja alterar: ");
    if (int.TryParse(Console.ReadLine(), out int indice) && indice > 0 && indice <= lista.Count)
    {
        Console.Write("Digite o novo valor: ");
        string novo = Console.ReadLine();

        lista[indice - 1] = novo;
        Salvar(lista, arquivo);
        Console.WriteLine("Registro alterado com sucesso!");
    }
    else
    {
        Console.WriteLine("Número inválido!");
    }
}

void Excluir(List<string> lista, string arquivo)
{
    Listar(lista);
    if (lista.Count == 0) return;

    Console.Write("\nDigite o número do registro que deseja excluir: ");
    if (int.TryParse(Console.ReadLine(), out int indice) && indice > 0 && indice <= lista.Count)
    {
        lista.RemoveAt(indice - 1);
        Salvar(lista, arquivo);
        Console.WriteLine("Registro excluído com sucesso!");
    }
    else
    {
        Console.WriteLine("Número inválido!");
    }
}

void Salvar(List<string> lista, string arquivo)
{
    try
    {
        File.WriteAllLines(arquivo, lista);
    }
    catch (Exception ex)
    {
        Console.WriteLine($"Erro ao salvar o arquivo: {ex.Message}");
    }
}
