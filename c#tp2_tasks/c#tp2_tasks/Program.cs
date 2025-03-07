using System;

class Program
{
    static void Main()
    {
       ///exercicio 1 e 2
        Console.Write("Digite sua data de nascimento (dd/mm/aaaa): ");
        DateTime dataNascimento;

        while (!DateTime.TryParse(Console.ReadLine(), out dataNascimento))
        {
            Console.Write("Formato inválido! Digite novamente (dd/mm/aaaa): ");
        }

        DateTime hoje = DateTime.Today;
        int anos = hoje.Year - dataNascimento.Year;
        int meses = hoje.Month - dataNascimento.Month;
        int dias = hoje.Day - dataNascimento.Day;

        if (dias < 0)
        {
            meses--;
            dias += DateTime.DaysInMonth(hoje.Year, hoje.Month == 1 ? 12 : hoje.Month - 1);
        }

        if (meses < 0)
        {
            anos--;
            meses += 12;
        }

        Console.WriteLine($"Idade: {anos} anos, {meses} meses e {dias} dias.");

        DateTime proximoAniversario = new DateTime(hoje.Year, dataNascimento.Month, dataNascimento.Day);
        if (proximoAniversario < hoje)
        {
            proximoAniversario = proximoAniversario.AddYears(1);
        }

        int diasFaltando = (proximoAniversario - hoje).Days;
        Console.WriteLine($"Faltam {diasFaltando} dias para o seu próximo aniversário!");

       ///exercicio 3
        DateTime data1, data2;

        Console.Write("\nDigite a primeira data (dd/mm/aaaa): ");
        while (!DateTime.TryParse(Console.ReadLine(), out data1))
        {
            Console.Write("Formato inválido! Digite novamente (dd/mm/aaaa): ");
        }

        Console.Write("Digite a segunda data (dd/mm/aaaa): ");
        while (!DateTime.TryParse(Console.ReadLine(), out data2))
        {
            Console.Write("Formato inválido! Digite novamente (dd/mm/aaaa): ");
        }

        
        if (data1 > data2)
        {
            (data1, data2) = (data2, data1);
        }

        int anosDiff = data2.Year - data1.Year;
        int mesesDiff = data2.Month - data1.Month;
        int diasDiff = data2.Day - data1.Day;

        if (diasDiff < 0)
        {
            mesesDiff--;
            diasDiff += DateTime.DaysInMonth(data2.Year, data2.Month == 1 ? 12 : data2.Month - 1);
        }

        if (mesesDiff < 0)
        {
            anosDiff--;
            mesesDiff += 12;
        }

        Console.WriteLine($"A diferença entre as datas é de {anosDiff} anos, {mesesDiff} meses e {diasDiff} dias.");

       ////exercicio 4
        Console.Write("Digite seu nome: ");
        string nome = Console.ReadLine();  // Lê o nome

        
        Console.Write("Digite sua idade: ");
        int idade;
        while (!int.TryParse(Console.ReadLine(), out idade))  
        {
            Console.Write("Idade inválida! Digite novamente: ");
        }

        
        Console.Write("Digite seu telefone: ");
        string telefone = Console.ReadLine();  // Lê o telefone

        
        Console.Write("Digite seu e-mail: ");
        string email = Console.ReadLine();  // Lê o e-mail

        
        Console.WriteLine("\n===== DADOS CADASTRADOS =====");
        Console.WriteLine($"Nome: {nome}");
        Console.WriteLine($"Idade: {idade} anos");
        Console.WriteLine($"Telefone: {telefone}");
        Console.WriteLine($"E-mail: {email}");
        Console.WriteLine("==============================");

        ////exercicio 5
        Console.Write("Digite a temperatura em Celsius: ");
        double celsius = double.Parse(Console.ReadLine());

        
        double fahrenheit = celsius * 9 / 5 + 32;
        double kelvin = celsius + 273.15;

        
        Console.WriteLine($"Temperatura em Fahrenheit: {fahrenheit:F2}°F");
        Console.WriteLine($"Temperatura em Kelvin: {kelvin:F2}K");

        ////exercicio 6
        Console.Write("Digite o seu peso (kg): ");
        double peso = double.Parse(Console.ReadLine());

        Console.Write("Digite a sua altura (m): ");
        double altura = double.Parse(Console.ReadLine());

        
        double imc = peso / (altura * altura);

        
        Console.WriteLine($"Seu IMC é: {imc:F2}");

        
        if (imc < 18.5)
        {
            Console.WriteLine("Classificação: Abaixo do peso");
        }
        else if (imc >= 18.5 && imc < 24.9)
        {
            Console.WriteLine("Classificação: Peso normal");
        }
        else if (imc >= 25 && imc < 29.9)
        {
            Console.WriteLine("Classificação: Sobrepeso");
        }
        else
        {
            Console.WriteLine("Classificação: Obesidade");
        }

        ////exercicio 7
        Console.Write("Digite um número inteiro: ");
        int numero = int.Parse(Console.ReadLine());

        
        if (numero % 2 == 0)
        {
            Console.WriteLine("O número é PAR.");
        }
        else
        {
            Console.WriteLine("O número é ÍMPAR.");
        }

        ////exercicio 8
        Console.Write("Digite uma nota entre 0 e 10: ");
        double nota = double.Parse(Console.ReadLine());

        
        if (nota < 0 || nota > 10)
        {
            Console.WriteLine("Nota inválida! Digite uma nota entre 0 e 10.");
        }
        else if (nota >= 0 && nota < 4)
        {
            Console.WriteLine("Classificação: Insuficiente");
        }
        else if (nota >= 4 && nota < 7)
        {
            Console.WriteLine("Classificação: Regular");
        }
        else if (nota >= 7 && nota < 9)
        {
            Console.WriteLine("Classificação: Bom");
        }
        else
        {
            Console.WriteLine("Classificação: Excelente");
        }

        ////exercicio 9
        Console.Write("Digite o seu salário bruto: ");
        double salarioBruto = double.Parse(Console.ReadLine());

        
        double descontoImposto = 0;
        if (salarioBruto <= 1500)
        {
            descontoImposto = salarioBruto * 0.05;
        }
        else if (salarioBruto <= 3000)
        {
            descontoImposto = salarioBruto * 0.10;
        }
        else if (salarioBruto <= 5000)
        {
            descontoImposto = salarioBruto * 0.15;
        }
        else
        {
            descontoImposto = salarioBruto * 0.20;
        }

        
        double salarioLiquido = salarioBruto - descontoImposto;

        
        Console.WriteLine($"Salário Bruto: R${salarioBruto:F2}");
        Console.WriteLine($"Desconto de Imposto: R${descontoImposto:F2}");
        Console.WriteLine($"Salário Líquido: R${salarioLiquido:F2}");

        ////exercicio 10
        Console.Write("Digite um número para a contagem regressiva: ");
        numero = int.Parse(Console.ReadLine());

        
        for (int i = numero; i >= 0; i--)
        {
            Console.Write(i);
            if (i > 0)
            {
                Console.Write(", ");
            }
        }
        Console.WriteLine();

        ////exercicio 11
        Console.Write("Digite um número para ver sua tabuada: ");
        numero = int.Parse(Console.ReadLine());

        
        for (int i = 1; i <= 10; i++)
        {
            Console.WriteLine($"{numero} x {i} = {numero * i}");
        }

        ////exercicio 12
        Random random = new Random();
        int numeroSecreto = random.Next(1, 101);  
        int palpite = 0;
        int tentativas = 0;

        
        while (palpite != numeroSecreto)
        {
            Console.Write("Adivinhe o número (1 a 100): ");
            palpite = int.Parse(Console.ReadLine());
            tentativas++;

            if (palpite < numeroSecreto)
            {
                Console.WriteLine("O número é maior.");
            }
            else if (palpite > numeroSecreto)
            {
                Console.WriteLine("O número é menor.");
            }
            else
            {
                Console.WriteLine($"Parabéns! Você acertou em {tentativas} tentativas.");
            }
        }
    }
}


