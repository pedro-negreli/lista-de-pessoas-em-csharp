    using System.Runtime.CompilerServices;

    class Pessoas
    {
        public string Nome { get; set; }

        public int Idade { get; set; }

        public string Faixa { get; private set; } = "sem faixa";



        public Pessoas(string nome, int idade)
        {
            Nome = nome;
            Idade = idade;
        }


        public void Exibir()
        {
            Console.WriteLine(Nome);
            Console.WriteLine(Idade);

            if (Idade < 11)
            {
                Faixa = "Criança";
            }
            else if (Idade < 18)
            {
                Faixa = "Adolecente";
            }
            else
            {
                Faixa = "Adulto";
            }
            Console.WriteLine(Faixa);
        }
        public static int Procura(string nome, List<Pessoas> pessoas)
        {


            for (int i = 0; i < pessoas.Count; i++)
            {
                bool acho = string.Equals(nome, pessoas[i].Nome, StringComparison.CurrentCultureIgnoreCase);

                if(acho)
                {
                    return i;
                }
            }
            return -1;

        }

        public static int Deseja(List<Pessoas> pessoas, int removn)
        {
            Console.WriteLine("Deseja Excluir");
            pessoas[removn].Exibir();
            Console.WriteLine("1-Sim\n2-Não");
            int.TryParse(Console.ReadLine(), out int esc);
            return esc;
        }
        public static void AlterarP(List<Pessoas> pessoas, int posicao, int alt)
        {
            switch (alt)
            {
                case 1:
                    Console.WriteLine("Digite a nova nome");
                    string novonome = Console.ReadLine() ?? "";

                    pessoas[posicao].Nome = novonome;

                    break;
                case 2:
                    Console.WriteLine("Digite a nova idade");
                    int.TryParse(Console.ReadLine(), out int nidade);

                    pessoas[posicao].Idade = nidade;
                    break;
                default:
                    Console.WriteLine("essa Opção não exite");
                    break;

            }
        }


    }

