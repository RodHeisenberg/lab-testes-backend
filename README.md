# Laboratório de Testes de Back-End – SENAI

Calculadora em C# com testes unitários xUnit e padrão AAA (Arrange, Act, Assert).

## Como executar

Requisito: SDK .NET 8 (ou ambiente compatível com o target net8.0).
No GitHub, abra Code > Codespaces > Create codespace on main. No terminal, na raiz do projeto:

```bash
dotnet --version
dotnet restore
dotnet run --project CalculadoraApp
dotnet test
```

Resultado esperado: cinco testes aprovados.

## Comandos básicos

| Comando | Finalidade |
|---|---|
| `dotnet --version` | Verificar a versão do .NET. |
| `dotnet new sln` | Criar uma solução. |
| `dotnet new console` | Criar o projeto principal. |
| `dotnet new xunit` | Criar o projeto de testes. |
| `dotnet sln add` | Adicionar projetos à solução. |
| `dotnet add reference` | Referenciar a aplicação no projeto de testes. |
| `dotnet test` | Compilar e executar os testes. |

## Atividade prática

1. Execute os cinco testes.
2. Em `CalculadoraApp/Calculadora.cs`, altere temporariamente `a + b` para `a - b` no método Somar.
3. Execute `dotnet test` e analise a falha.
4. Restaure a soma e execute novamente todos os testes.
5. Crie novos cenários com zero e valores negativos.

Não é necessário recriar os projetos: os arquivos de solução e configuração já estão incluídos.
