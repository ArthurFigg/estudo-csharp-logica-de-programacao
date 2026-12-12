# Estudo de C#: lógica de programação

Doze exercícios de lógica de programação em **C# (.NET 9)**, executados no terminal, originalmente feitos como trabalho acadêmico. Todos ficam em um único `Main`, um depois do outro.

## Exercícios

| Nº | O que o programa faz |
|---|---|
| 1 e 2 | Lê a data de nascimento, calcula a idade em anos, meses e dias e quantos dias faltam para o próximo aniversário |
| 3 | Lê duas datas e calcula a diferença entre elas em anos, meses e dias |
| 4 | Lê nome, idade, telefone e e-mail e exibe os dados cadastrados |
| 5 | Converte temperatura de Celsius para Fahrenheit e Kelvin |
| 6 | Calcula o IMC a partir de peso e altura e mostra a classificação |
| 7 | Diz se um número inteiro é par ou ímpar |
| 8 | Classifica uma nota de 0 a 10 (Insuficiente, Regular, Bom, Excelente) |
| 9 | Calcula o desconto de imposto por faixa de salário (5%, 10%, 15% ou 20%) e o salário líquido |
| 10 | Contagem regressiva a partir de um número |
| 11 | Tabuada de um número, de 1 a 10 |
| 12 | Jogo de adivinhar um número sorteado entre 1 e 100, contando as tentativas |

## Como executar

Instale o SDK do .NET 9. A partir da raiz do repositório:

```bash
cd "c#tp2_tasks/c#tp2_tasks"
dotnet run
```

O programa pede os dados pelo terminal, um exercício por vez.

## Conceitos praticados

`Console.ReadLine` e `Console.WriteLine`, conversão de tipos (`int.Parse`, `double.Parse`, `DateTime.TryParse`), `DateTime`, condicionais (`if` / `else if`), laços `for` e `while`, `Random` e formatação de números (`:F2`).

## Limitações

- Os exercícios 5 a 12 usam `int.Parse` e `double.Parse` sem tratamento de erro: digitar texto onde se espera número encerra o programa com exceção. Só as datas (1 a 3) e a idade (4) validam a entrada e pedem de novo.
- Não há testes automatizados, e tudo está num único arquivo (`Program.cs`).
- O programa não foi executado nesta revisão; a descrição vem da leitura do código.
