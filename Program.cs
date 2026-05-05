using System;

using System.Collections.Generic;

List<Despesa> ListaDespesas = new List<Despesa>();
bool executando = true;

while (executando)
{
    Console.WriteLine("Constrole Financeiro");
    Console.WriteLine("-----MENU-----");
    Console.WriteLine("1.Adicionar uma despesa");
    Console.WriteLine("2.Listar despesas");
    Console.WriteLine("3.Consultar Total");
    Console.WriteLine("4.Remover despesa");
    Console.WriteLine("5.Editar despesa");
    Console.WriteLine("0.Sair");
    Console.WriteLine("Escolha uma opção: ");
    string opcao = Console.ReadLine();

    switch (opcao)
    {
        case "1":
            while (true)
            {
                Console.WriteLine("Adicione sua despesa: ");
                string nomeDespesa = Console.ReadLine();
                if (string.IsNullOrWhiteSpace(nomeDespesa))
                {
                    Console.WriteLine("Erro.Tente novamente!");
                    continue;
                }

                double valorConvertido;

                while (true)
                {
                    Console.WriteLine("Defina o valor: ");
                    string valorDigitado = Console.ReadLine();
                    if (!double.TryParse(valorDigitado, out valorConvertido))
                    {
                        Console.WriteLine("Valor inválido. Tente novamente!.");
                        continue;
                    }
                    if (valorConvertido < 0)
                    {
                        Console.WriteLine("o valor não pode ser negativo.Tente novamente!");
                        continue;
                    }
                    break;
                }
                Despesa novaDespesa = new Despesa(nomeDespesa, valorConvertido);
                ListaDespesas.Add(novaDespesa);
                Console.WriteLine("Despesa adicionada!");
                break;

            }
            break;

        case "2":
            Console.WriteLine("Lista de despesas");
            if (ListaDespesas.Count == 0)
            {
                Console.WriteLine("Sua lista está vazia");

            }
            foreach (Despesa despesa in ListaDespesas)
            {
                Console.WriteLine($"{despesa.Nome}   -  R${despesa.Valor:F2}");
            }
            break;

        case "3":
            if (ListaDespesas.Count == 0)
            {
                Console.WriteLine("Sua lista está vazia");
                break;
            }


            double total = 0;
            Despesa maior = ListaDespesas[0];
            Despesa menor = ListaDespesas[0];



            foreach (Despesa despesa in ListaDespesas)
            {
                total += despesa.Valor;

            if ( despesa.Valor > maior.Valor)
            {
                maior = despesa;

            }
            if (despesa.Valor < menor.Valor)
            {
                menor = despesa;

            }

    }
            Console.WriteLine($"Total: R${total:F2}");
            Console.WriteLine($"Maior despesa: {maior.Nome} - R${maior.Valor:F2}");
            Console.WriteLine($"Menor despesa: {menor.Nome} - R${menor.Valor:F2}");
            break;
            
            

        case "4":
                
                if(ListaDespesas.Count == 0)
            {
                 Console.WriteLine("Sua lista está vazia");
                break;
            }
            for (int i = 0; i < ListaDespesas.Count; i++)
            {
                Console.WriteLine($"{i+1} - {ListaDespesas[i].Nome} - R${ListaDespesas[i].Valor:F2}");

            }

            Console.WriteLine("Digite o número que deseja remover");
            string remocao = Console.ReadLine();
            int numero;
            if (int.TryParse(remocao, out numero))
            {
                if (numero >= 1 && numero <= ListaDespesas.Count)
                {
                    int indice = numero - 1;
                    ListaDespesas.RemoveAt(indice);
                    Console.WriteLine("Despesa  removido com sucesso!");
                }
                else
                {
                    Console.WriteLine("Número inválido");
                }

            }
            else
            {
                Console.WriteLine("Digite um número válido");
            }
            break;

        case "5":

            if (ListaDespesas.Count == 0)
            {
                Console.WriteLine("Não há nada na sua lista");
                break;
            }
            
        
        for (int i = 0; i < ListaDespesas.Count; i++)
            {
                Console.WriteLine($"{i+1} - {ListaDespesas[i].Nome} - R${ListaDespesas[i].Valor:F2}");

            }

            Console.WriteLine("Digite o número que deseja editar");
            string entradaEditar = Console.ReadLine();
            int numeroEditar;
           
            if(int.TryParse(entradaEditar, out numeroEditar))
            {
                if (numeroEditar >= 1 && numeroEditar <= ListaDespesas.Count)
                {
                    int indice = numeroEditar - 1;

                 string nomeDespesa;
                   
                    while (true) {
                        Console.WriteLine("Digite um novo nome para sua despesa");
                        nomeDespesa = Console.ReadLine();
                        if (string.IsNullOrWhiteSpace(nomeDespesa) || double.TryParse(nomeDespesa, out _))
                        {
                            Console.WriteLine("Nome inválido. Digite novamente!");
                            continue;
                        }

                        break;
                    }

                    while (true)
                    {

                        Console.WriteLine("Digite um novo valor");
                        string nomeValor = Console.ReadLine();
                        double novoValor;

                        if (string.IsNullOrWhiteSpace(nomeValor))
                        {
                            Console.WriteLine("Erro");
                            continue;
                        }

                        if (!double.TryParse(nomeValor, out novoValor))
                        {
                            Console.WriteLine("Erro");
                            continue;

                        }
                        if (novoValor < 0)
                        {
                            Console.WriteLine("Erro");
                            continue;
                        }
                        
                        ListaDespesas[indice].Nome = nomeDespesa;
                        ListaDespesas[indice].Valor = novoValor;
                        Console.WriteLine("Atualizado com sucesso!");
                        break;
                    }
                }
             }
            break;   
        case "0":
            executando = false;
         
            Console.WriteLine("Programa encerrado");
            break;
        default:
            Console.WriteLine("Opção inválida");
            break;
    }

    
}
class Despesa
{
    public string Nome { get; set; }
    public double Valor { get; set; }
    public Despesa(string nome, double valor)
    {
        Nome = nome;
        Valor = valor;
    }



}

