List<Pessoas> pessoas = new List<Pessoas>();




int opcao;
string nome;
int idade;

do
{
    Console.WriteLine("Escolha uma opção\n1 - Adicionar pessoa\n2 - Exibir\n3 - Deletar\n4 - Alterar\n5 - sair");
    int.TryParse(Console.ReadLine(), out opcao);

    switch (opcao)
    {
        case 1:
            nome = "";
            idade = 0;
            Console.WriteLine("Adicione o novo nome: ");
            nome = Console.ReadLine() ?? "";
            Console.WriteLine($"Adicione a idade do {nome}: ");
            int.TryParse(Console.ReadLine(), out idade);

            pessoas.Add(new Pessoas(nome, idade));
            break;
        case 2:
            for (int i = 0; i < pessoas.Count; i++)
            {
                Console.WriteLine($"posição {i}");
                pessoas[i].Exibir();
                Console.WriteLine("--------------------------------------------");
            }
            break;
        case 3:
            Console.WriteLine("1 - Deletar por nome\n2 - Deletar por posição começando por 0");
            int.TryParse(Console.ReadLine(), out int ou);
            switch (ou)
            {
                case 1:

                    Console.Write("Digite o nome para remover: ");
                    string comp = Console.ReadLine() ?? "";
                    int removev = Pessoas.Procura(comp, pessoas);

                    if (removev >= 0)
                    {
                        int esc = Pessoas.Deseja(pessoas, removev);
                        if (esc == 1)
                        {
                            pessoas.RemoveAt(removev);
                        }
                        else if (esc == 2)
                        {
                            continue;
                        }
                        else
                        {
                            Console.WriteLine("essa escolha não exite");
                        }
                    }
                    else
                    {
                        Console.WriteLine("Pessoa não encontrada");
                    }
                    break;
                case 2:
                    Console.WriteLine("digite a posição");
                    int.TryParse(Console.ReadLine(), out int removn);
                    if (removn >= 0 && removn < pessoas.Count)
                    {
                        int esc = Pessoas.Deseja(pessoas, removn);
                        if (esc == 1)
                        {
                            pessoas.RemoveAt(removn);
                        }
                        else if (esc == 2)
                        {
                            continue;
                        }
                        else
                        {
                            Console.WriteLine("essa escolha não exite");
                        }
                    }
                    else
                    {
                        Console.WriteLine("pessoa não existe");
                    }
                    break;
                   
                 }
            break;
            case 4:
            Console.WriteLine("Pesquisar pelo\n1 - nome\n2 - Posição");
            int.TryParse(Console.ReadLine(), out int op);
                switch(op)
                {
                case 1:
                    Console.Write("Digite o nome para remover: ");
                    string p = Console.ReadLine() ?? "";
                    int acho = Pessoas.Procura(p,pessoas);
                    if(acho >= 0)
                    {
                        Console.WriteLine("Você que Alterar\n1 - nome\n2 - idade");
                        int.TryParse(Console.ReadLine(), out int alt);
                        Pessoas.AlterarP(pessoas, acho, alt);
                    }
                    else
                    {
                        Console.WriteLine("Pessoa não encontrada");
                    }


                    break;
                case 2:
                    Console.WriteLine("Digite a Posição");
                    int.TryParse(Console.ReadLine(), out int posicao);
                    if (posicao >= 0 && posicao < pessoas.Count)
                    {
                        Console.WriteLine("Você que Alterar\n1 - nome\n2 - idade");
                        int.TryParse(Console.ReadLine(), out int alt);
                        Pessoas.AlterarP(pessoas, posicao, alt);
                    }
                    else
                    {
                        Console.WriteLine("Pessoa não encontrada");
                    }
                    break;
                default:
                    Console.WriteLine("essa escolha não exite");
                    break;
                        
                }
                break;
        case 5:
            break;
        default:
            Console.WriteLine("essa Opção não exite");
            break;
    }


} while (opcao != 5);

