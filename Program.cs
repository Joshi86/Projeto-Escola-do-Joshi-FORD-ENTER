using System;
using System.Collections.Generic;

namespace Escola
{
    class Program
    {
        static List<Pessoa> pessoas = new List<Pessoa>();


        ////////////////////////////////////////// MATÉRIAS PRÉ-ADICIONADAS ///////////////////////////////////////////////

        private static void InicializarMateriasPadrao()
        {
            Professor profPadrao = new Professor();
            profPadrao.Nome = "Professor Padrão";
            profPadrao.CPF = "00000000000";
            profPadrao.Materias.Add("Matemática");
            profPadrao.Materias.Add("Português");
            profPadrao.Materias.Add("História");
            profPadrao.Materias.Add("Geografia");
            profPadrao.Materias.Add("Física");

            pessoas.Add(profPadrao);
        }
        static void Main(string[] args)
        {
            InicializarMateriasPadrao();
            int opcao = 0;

            while (true)

            ////////////////////////////////////////// MENU PRINCIPAL ///////////////////////////////////////////////
            {
                Console.Clear();

                Console.ForegroundColor = ConsoleColor.Yellow;
                Console.WriteLine("====== LOGIN ======\n");
                Console.WriteLine("1 - Aluno");
                Console.WriteLine("2 - Professor");
                Console.WriteLine("3 - Sair");
                Console.WriteLine("\n===================");

                Console.WriteLine("\nOlá, bem-vindo a escola do Joshi! Por favor, digite um número se desejar fazer login ou sair:");
                Console.ResetColor();

                // VALIDAÇÃO DE MENU

                while (!int.TryParse(Console.ReadLine(), out opcao) || opcao < 1 || opcao > 3)
                {
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.WriteLine("\nOpção não existe no menu! ");
                    Console.WriteLine("Digite uma opção válida:");
                    Console.ResetColor();
                }

                if (opcao == 1)
                    LoginAluno();
                else if (opcao == 2)
                    LoginProfessor();
                else if (opcao == 3)
                    break;
            }

            ////////////////////////////////////////// ALUNO ///////////////////////////////////////////////////

            static void LoginAluno()
            {
                Console.Clear();

                // VALIDAÇÃO DE NOME

                Console.ForegroundColor = ConsoleColor.Yellow;
                Console.Write("Digite seu Nome: ");
                Console.ResetColor();
                string nome = Console.ReadLine();

                while (string.IsNullOrWhiteSpace(nome) || nome.Any(c => !char.IsLetter(c) && c != ' '))
                {
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.Write("Nome inválido! Digite apenas letras: ");
                    Console.ResetColor();
                    nome = Console.ReadLine();
                }

                // VALIDAÇÃO DE CPF

                Console.ForegroundColor = ConsoleColor.Yellow;
                Console.Write("Digite seu CPF: ");
                Console.ResetColor();
                string cpf = Console.ReadLine();

                while (cpf.Length != 11 || !cpf.All(char.IsDigit))
                {
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.Write("CPF inválido! Digite 11 números: ");
                    Console.ResetColor();
                    cpf = Console.ReadLine();
                }

                Pessoa pessoaEncontrada = BuscarPessoaPorCpf(cpf);

                // VALIDAÇÃO DE LOGIN: CASO NOME NÃO SEJA IGUAL AO INFORMADO NO CADASTRO.

                if (pessoaEncontrada != null)
                {
                    if (!pessoaEncontrada.Nome.Equals(nome, StringComparison.OrdinalIgnoreCase))
                    {
                        Console.ForegroundColor = ConsoleColor.Red;
                        Console.WriteLine("\nEste Nome não corresponde ao CPF informado.");
                        Console.WriteLine("Verifique os dados e tente novamente.");
                        Console.ResetColor();
                        Console.ReadKey();
                        return;
                    }
                }

                Aluno aluno;

                // CASO EXISTÊNCIA DE USUÁRIO COM O MESMO CPF, O CADASTRO É IMPEDIDO. 

                if (pessoaEncontrada != null && !(pessoaEncontrada is Aluno))
                {
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.WriteLine("\nEsse CPF já está cadastrado como Professor. Não é possível criar um aluno com o mesmo CPF.");
                    Console.WriteLine("Tente novamente.");
                    Console.ResetColor();
                    Console.ReadKey();
                    return;
                }

                // CONFIRMAÇÃO DE LOGIN

                else if (pessoaEncontrada != null && pessoaEncontrada is Aluno)
                {
                    aluno = (Aluno)pessoaEncontrada;
                    Console.ForegroundColor = ConsoleColor.Yellow;
                    Console.WriteLine("Login realizado com sucesso!");
                    Thread.Sleep(1000);
                    Console.ResetColor();
                }

                // INFORMAÇÃO DE CADASTRO

                else
                {
                    Console.ForegroundColor = ConsoleColor.Yellow;
                    Console.WriteLine("Criando novo cadastro...");
                    Thread.Sleep(1000);
                    Console.ResetColor();

                    aluno = new Aluno();
                    aluno.Nome = nome;
                    aluno.CPF = cpf;

                    // VALIDAÇÃO DE DATA DE NASCIMENTO

                    Console.ForegroundColor = ConsoleColor.Yellow;
                    Console.Write("Digite sua Data de Nascimento (DD/MM/AAAA): ");
                    Console.ResetColor();
                    DateTime data;

                    while (!DateTime.TryParse(Console.ReadLine(), out data))
                    {
                        Console.ForegroundColor = ConsoleColor.Red;
                        Console.Write("Data inválida! Digite novamente: ");
                        Console.ResetColor();
                    }

                    aluno.DataNascimento = data;

                    pessoas.Add(aluno);

                    // CONFIRMAÇÃO DE CADASTRO 

                    Console.ForegroundColor = ConsoleColor.Yellow;
                    Console.WriteLine("Cadastro concluído com sucesso!");
                    Thread.Sleep(1000);
                    Console.ForegroundColor = ConsoleColor.Red;
                }

                ////////////////////////////////////////// MENU ALUNO ////////////////////////////////////////////

                int opcao = 0;

                while (true)

                {
                    Console.Clear();
                    Console.ForegroundColor = ConsoleColor.Yellow;
                    Console.WriteLine("========= MENU ALUNO =========\n");
                    Console.WriteLine("1 - Ver matérias disponíveis");
                    Console.WriteLine("2 - Ver notas e média");
                    Console.WriteLine("3 - Sair");
                    Console.WriteLine("\n==============================");


                    Console.WriteLine("\nDigite um número:");
                    Console.ResetColor();

                    // VALIDAÇÃO DE MENU

                    while (!int.TryParse(Console.ReadLine(), out opcao) || opcao < 1 || opcao > 3)
                    {
                        Console.ForegroundColor = ConsoleColor.Red;
                        Console.WriteLine("\nOpção não existe no menu! ");
                        Console.WriteLine("Digite uma opção válida:");
                        Console.ResetColor();
                    }

                    if (opcao == 1)
                    {
                        Console.Clear();

                        Console.ForegroundColor = ConsoleColor.Yellow;
                        MostrarMaterias();
                        Console.ForegroundColor = ConsoleColor.Yellow;
                        Console.WriteLine("\nDigite qualquer tecla para voltar:");
                        Console.ResetColor();
                        Console.ReadKey();
                    }

                    else if (opcao == 2)
                    {
                        Console.Clear();
                        Console.ForegroundColor = ConsoleColor.Yellow;
                        Console.WriteLine("========= NOTAS DO ALUNO =========\n");

                        if (aluno.Notas.Count == 0)
                        {
                            Console.WriteLine("Nenhuma nota foi atribuída ainda.");
                        }

                        else
                        {
                            foreach (var item in aluno.Notas)
                            {
                                Console.WriteLine($"{item.Key}: {item.Value}");
                            }

                            double media = aluno.CalcularMedia();

                            Console.WriteLine($"\nMédia geral: {media:F2}");
                        }
                        Console.WriteLine("\n==================================");
                        Console.WriteLine("\nDigite qualquer tecla para voltar.");
                        Console.ResetColor();
                        Console.ReadKey();
                    }

                    else if (opcao == 3)
                    {
                        break;
                    }

                }
            }

            ////////////////////////////////////////// PROFESSOR ////////////////////////////////////////////////////

            static void LoginProfessor()
            {
                Console.Clear();

                // VALIDAÇÃO DE NOME

                Console.ForegroundColor = ConsoleColor.Yellow;
                Console.Write("Digite seu Nome: ");
                Console.ResetColor();
                string nome = Console.ReadLine();

                while (string.IsNullOrWhiteSpace(nome) || nome.Any(c => !char.IsLetter(c) && c != ' '))
                {
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.Write("Nome inválido! Digite apenas letras: ");
                    Console.ResetColor();
                    nome = Console.ReadLine();
                }

                // VALIDAÇÃO DE CPF

                Console.ForegroundColor = ConsoleColor.Yellow;
                Console.Write("Digite seu CPF: ");
                Console.ResetColor();
                string cpf = Console.ReadLine();

                while (cpf.Length != 11 || !cpf.All(char.IsDigit))
                {
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.Write("CPF inválido! Digite 11 números: ");
                    Console.ResetColor();
                    cpf = Console.ReadLine();
                }

                Pessoa pessoaEncontrada = BuscarPessoaPorCpf(cpf);

                // VALIDAÇÃO DE LOGIN: CASO NOME NÃO SEJA IGUAL AO INFORMADO NO CADASTRO.

                if (pessoaEncontrada != null)
                {
                    if (!pessoaEncontrada.Nome.Equals(nome, StringComparison.OrdinalIgnoreCase))
                    {
                        Console.ForegroundColor = ConsoleColor.Red;
                        Console.WriteLine("\nEste Nome não corresponde ao CPF informado.");
                        Console.WriteLine("Verifique os dados e tente novamente.");
                        Console.ResetColor();
                        Console.ReadKey();
                        return;
                    }
                }

                Professor professor;

                // CASO EXISTÊNCIA DE USUÁRIO COM O MESMO CPF, O CADASTRO É IMPEDIDO. 

                if (pessoaEncontrada != null && !(pessoaEncontrada is Professor))
                {
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.WriteLine("\nEsse CPF já está cadastrado como Aluno. Não é possível criar um professor com o mesmo CPF.\n");
                    Console.WriteLine("\nTente novamente.");
                    Console.ReadKey();
                    Console.ResetColor();
                    return;
                }

                // CONFIRMAÇÃO DE LOGIN

                else if (pessoaEncontrada != null && pessoaEncontrada is Professor)
                {
                    professor = (Professor)pessoaEncontrada;
                    Console.ForegroundColor = ConsoleColor.Yellow;
                    Console.WriteLine("Login realizado com sucesso!");
                    Console.ResetColor();
                    Thread.Sleep(1000);
                }

                else
                {
                    // INFORMAÇÃO DE CADASTRO

                    Console.ForegroundColor = ConsoleColor.Yellow;
                    Console.WriteLine("Criando novo cadastro...");
                    Console.ResetColor();
                    Thread.Sleep(1000);

                    professor = new Professor();
                    professor.Nome = nome;
                    professor.CPF = cpf;

                    // VALIDAÇÃO DE DATA DE NASCIMENTO

                    Console.ForegroundColor = ConsoleColor.Yellow;
                    Console.Write("Digite sua Data de Nascimento (DD/MM/AAAA): ");
                    Console.ResetColor();
                    DateTime data;

                    while (!DateTime.TryParse(Console.ReadLine(), out data))
                    {
                        Console.ForegroundColor = ConsoleColor.Red;
                        Console.Write("Data inválida! Digite novamente: ");
                        Console.ResetColor();
                    }

                    professor.DataNascimento = data;

                    pessoas.Add(professor);

                    // CONFIRMAÇÃO DE CADASTRO

                    Console.ForegroundColor = ConsoleColor.Yellow;
                    Console.WriteLine("Cadastro concluído com sucesso!");
                    Console.ResetColor();
                    Thread.Sleep(1000);
                }

                static void MenuAlunosProfessor()
                {
                    Console.Clear();

                    MostrarAlunos();

                    if (!ExistemAlunos())
                    {
                        Console.ForegroundColor = ConsoleColor.Yellow;
                        Console.WriteLine("\nDigite qualquer tecla para voltar...");
                        Console.ResetColor();
                        Console.ReadKey();
                        return;
                    }

                    Console.ForegroundColor = ConsoleColor.Yellow;
                    Console.WriteLine("\n==============================");
                    Console.WriteLine("\n1 - Atribuir nota");
                    Console.WriteLine("2 - Voltar");

                    Console.WriteLine("\nDigite um número:");
                    Console.ResetColor();

                    int op;

                    // VALIDAÇÃO DE MENU

                    while (!int.TryParse(Console.ReadLine(), out op))
                    {
                        Console.ForegroundColor = ConsoleColor.Red;
                        Console.Write("Digite uma opção válida: ");
                        Console.ResetColor();
                    }

                    if (op == 1)
                    {
                        AtribuirNota();
                    }
                }

                static bool ExistemAlunos()
                {
                    foreach (Pessoa p in pessoas)
                    {
                        if (p is Aluno)
                        {
                            return true;
                        }
                    }

                    return false;
                }

                static void AtribuirNota()
                {
                    Console.Clear();

                    List<Aluno> alunos = new List<Aluno>();

                    foreach (Pessoa p in pessoas)
                    {
                        if (p is Aluno a)
                        {
                            alunos.Add(a);
                        }
                    }

                    MostrarAlunos();

                    int alunoIndex;

                    while (true)
                    {
                        Console.ForegroundColor = ConsoleColor.Yellow;
                        Console.Write("\nEscolha o número do aluno: ");
                        Console.ResetColor();

                        // VALIDAÇÃO DE MENU

                        if (!int.TryParse(Console.ReadLine(), out alunoIndex))
                        {
                            Console.ForegroundColor = ConsoleColor.Red;
                            Console.WriteLine("Digite apenas números.");
                            Console.ResetColor();
                            continue;

                        }

                        alunoIndex -= 1;

                        if (alunoIndex < 0 || alunoIndex >= alunos.Count)
                        {
                            Console.ForegroundColor = ConsoleColor.Red;
                            Console.WriteLine("Aluno não existe.");
                            Console.ResetColor();
                            continue;
                            continue;
                        }

                        break;
                    }

                    Aluno alunoEscolhido = alunos[alunoIndex];

                    Console.ForegroundColor = ConsoleColor.Yellow;
                    MostrarMaterias();

                    List<string> materias = new List<string>();

                    foreach (Pessoa p in pessoas)
                    {
                        if (p is Professor prof)
                        {
                            foreach (string m in prof.Materias)
                            {
                                materias.Add(m);
                            }
                        }
                    }

                    int materiaIndex; while (true)
                    {
                        Console.ForegroundColor = ConsoleColor.Yellow;
                        Console.Write("\nEscolha o número da matéria: ");
                        Console.ResetColor();

                        // VALIDAÇÃO DE MATÉRIAS

                        if (!int.TryParse(Console.ReadLine(), out materiaIndex))
                        {
                            Console.ForegroundColor = ConsoleColor.Red;
                            Console.WriteLine("Digite apenas números.");
                            Console.ResetColor();
                            continue;
                        }
                        materiaIndex -= 1;
                        if (materiaIndex < 0 || materiaIndex >= materias.Count)
                        {
                            Console.ForegroundColor = ConsoleColor.Red;
                            Console.WriteLine("Essa matéria não existe.");
                            Console.ResetColor(); 
                            continue;
                        }
                        break;
                    }

                    string materiaEscolhida = materias[materiaIndex];

                    Console.ForegroundColor = ConsoleColor.Yellow;
                    double nota;

                    while (true)
                    {
                        Console.Write("Digite a nota do aluno (De 0 a 10): ");

                        // VALIDAÇÃO DE NOTAS

                        if (!double.TryParse(Console.ReadLine(), out nota))
                        {
                            Console.ForegroundColor = ConsoleColor.Red;
                            Console.WriteLine("Digite apenas números.");
                            Console.ResetColor();
                            continue;
                        }

                        if (nota < 0 || nota > 10)
                        {
                            Console.ForegroundColor = ConsoleColor.Red;
                            Console.WriteLine("A nota deve estar entre 0 e 10.");
                            Console.ResetColor();
                            continue;
                        }

                        break;
                    }

                    nota = Math.Round(nota, 1);

                    alunoEscolhido.Notas[materiaEscolhida] = nota;

                    Console.ForegroundColor = ConsoleColor.Yellow;
                    Console.WriteLine("\nNota atribuída com sucesso!");
                    Console.ReadKey();
                }

                ////////////////////////////////////////// MENU PROFESSOR ////////////////////////////////////////////

                int opcao = 0;  

                while (true)
                {
                    Console.Clear();
                    Console.ForegroundColor = ConsoleColor.Yellow;
                    Console.WriteLine("===== MENU PROFESSOR =====\n");
                    Console.WriteLine("1 - Adicionar matéria");
                    Console.WriteLine("2 - Ver matérias");
                    Console.WriteLine("3 - Alunos Cadastrados/Atribuir Notas");
                    Console.WriteLine("4 - Ver salário");
                    Console.WriteLine("5 - Sair");
                    Console.WriteLine("\n==========================");

                    Console.WriteLine("\nDigite um número:");
                    Console.ResetColor();

                    // VALIDAÇÃO DE MENU

                    while (!int.TryParse(Console.ReadLine(), out opcao) || opcao < 1 || opcao > 5)
                    {
                        Console.ForegroundColor = ConsoleColor.Red;
                        Console.WriteLine("\nOpção não existe no menu! ");
                        Console.WriteLine("Digite uma opção válida:");
                        Console.ResetColor();
                    }

                    if (opcao == 1)
                    {
                        Console.Clear();

                        // LIMITE DE MATÉRIAS

                        if (professor.Materias.Count > 15)
                        {
                            Console.ForegroundColor = ConsoleColor.Red;
                            Console.WriteLine("Limite de matérias atingido.");
                            Console.ResetColor();
                        }

                        else
                        {
                            Console.ForegroundColor = ConsoleColor.Yellow;
                            Console.Write("Qual o nome da matéria que deseja adicionar?: ");
                            Console.ResetColor();
                            string materia = Console.ReadLine();
                            professor.AdicionarMateria(materia);
                        }

                        Console.ForegroundColor = ConsoleColor.Yellow;
                        Console.WriteLine("\nDigite qualquer tecla para voltar:");
                        Console.ResetColor();
                        Console.ReadKey();
                    }

                    else if (opcao == 2)
                    {
                        Console.Clear();

                        Console.ForegroundColor = ConsoleColor.Yellow;
                        Console.WriteLine("====== MATÉRIAS ADICIONADAS ======\n");
                        Console.ResetColor();

                        if (professor.Materias.Count == 0)
                        {
                            Console.ForegroundColor = ConsoleColor.Yellow;
                            Console.WriteLine("Nenhuma matéria cadastrada.\n");
                            Console.ResetColor();
                        }
                        else
                        {
                            Console.ForegroundColor = ConsoleColor.Yellow;
                            foreach (string m in professor.Materias)
                            {
                                Console.WriteLine(m);
                                Console.WriteLine();
                            }
                            Console.ResetColor();
                        }

                        Console.ForegroundColor = ConsoleColor.Yellow;
                        MostrarMaterias();
                        Console.ResetColor();
                        Console.ForegroundColor = ConsoleColor.Yellow;
                        Console.WriteLine("\nDigite qualquer tecla para voltar:");
                        Console.ResetColor();
                        Console.ReadKey();
                    }

                    else if (opcao == 3)
                    {
                        MenuAlunosProfessor();
                    }

                    else if (opcao == 4)
                    {
                        Console.Clear();

                        Console.ForegroundColor = ConsoleColor.Yellow;
                        Console.WriteLine($"Salário atual: {professor.Salario}");
                        Console.WriteLine("\nDigite qualquer tecla para voltar:");
                        Console.ResetColor();
                        Console.ReadKey();
                    }
                    else if (opcao == 5)
                        break;
                }
            }

            static Pessoa BuscarPessoaPorCpf(string cpf)
            {
                foreach (Pessoa p in pessoas)
                {
                    if (p.CPF == cpf)
                    {
                        return p;
                    }
                }

                return null;
            }

            static void MostrarAlunos()
            {
                Console.ForegroundColor = ConsoleColor.Yellow;
                Console.WriteLine("===== ALUNOS CADASTRADOS =====\n");

                List<Aluno> alunos = new List<Aluno>();

                foreach (Pessoa p in pessoas)
                {
                    if (p is Aluno a)
                    {
                        alunos.Add(a);
                    }
                }
                Console.ResetColor();

                if (alunos.Count == 0)
                {
                    Console.ForegroundColor = ConsoleColor.Yellow;
                    Console.WriteLine("Não existem alunos cadastrados.");
                    Console.ResetColor();
                    return;
                }

                for (int i = 0; i < alunos.Count; i++)
                {
                    Console.ForegroundColor = ConsoleColor.Yellow;
                    Console.WriteLine($"{i + 1} - {alunos[i].Nome} | CPF: {alunos[i].CPF}");
                    Console.ResetColor();
                }

            }


            static void MostrarMaterias()
            {
                Console.ForegroundColor = ConsoleColor.Yellow;
                Console.WriteLine("====== MATÉRIAS DISPONÍVEIS ======\n");

                List<string> listaMaterias = new List<string>();

                foreach (Pessoa p in pessoas)
                {
                    if (p is Professor prof)
                    {
                        foreach (string m in prof.Materias)
                        {
                            listaMaterias.Add(m);
                        }
                    }
                }

                for (int i = 0; i < listaMaterias.Count; i++)
                {
                    Console.WriteLine($"{i + 1} - {listaMaterias[i]}");
                }

                Console.WriteLine("\n==================================");

                Console.ResetColor();
            }
        }
    }
}
