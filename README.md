# Calculadora em C#

Calculadora de linha de comando feita em C# para praticar os fundamentos da linguagem. Ela realiza as quatro operações básicas e roda em loop até o usuário digitar `sair`.

## Funcionalidades

- Soma (`+`), subtração (`-`), multiplicação (`*`) e divisão (`/`)
- Validação da operação escolhida
- Validação das entradas numéricas, que pedem o valor de novo se forem inválidas
- Tratamento de divisão por zero
- Execução contínua até o usuário digitar `sair`

## Tecnologias

- C#
- .NET 6 ou superior (usa top-level statements)

## Como executar

Pré-requisito: ter o [.NET SDK](https://dotnet.microsoft.com/download) instalado.

```bash
git clone https://github.com/mariaandraddz/Calculadora.git
cd Calculadora
dotnet run
```

## O que este projeto pratica

- Top-level statements (`Program.cs` sem método `Main` explícito)
- `switch` expression e pattern matching (`is not`, `or`)
- Entrada de dados com `Console.ReadLine` e validação com `double.TryParse`
- Tratamento de exceções com `try/catch`
- Funções locais estáticas


## Autora

**Maria Eduarda Andrade 💜 **  
GitHub: [@mariaandraddz](https://github.com/mariaandraddz)
