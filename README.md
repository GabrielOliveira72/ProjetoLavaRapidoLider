# LavaRápido

Sistema para registrar os atendimentos de um lava rápido: qual carro entrou, qual serviço foi feito, quanto foi cobrado, como foi pago e quando.

O projeto nasceu de um problema real: o lava rápido da minha família controla os atendimentos sem um sistema. Como conheço o negócio por dentro, as regras foram tiradas da prática, e não inventadas.

> \*\*Estado atual:\*\* aplicação de console em C#, com os dados guardados em memória (eles se perdem ao fechar o programa). A próxima etapa é a persistência com banco de dados SQLite.

## Funcionalidades

|Opção do menu|O que faz|
|-|-|
|1 - Cadastrar serviço|Cadastra um serviço com nome e preço de tabela|
|2 - Listar serviços|Mostra os serviços cadastrados|
|3 - Registrar atendimento|Registra a placa, o serviço, o valor cobrado e a forma de pagamento|
|4 - Listar atendimentos|Mostra todos os atendimentos com data e hora|
|5 - Faturamento do dia|Quantidade de atendimentos e total faturado hoje|
|6 - Histórico por placa|Todos os atendimentos de um veículo e quantas vezes ele veio|

## Regras de negócio

* **O veículo é identificado pela placa.** O lava rápido não coleta o nome do cliente, então não há cadastro de pessoa. Se a placa já existe, o sistema reaproveita o veículo e não pede o modelo de novo.
* **A placa é padronizada** (maiúsculas, sem espaços nas pontas), para que `abc1234` e `ABC1234` sejam o mesmo carro.
* **O preço do serviço é uma sugestão.** O funcionário pode alterar o valor no momento do atendimento (por exemplo, quando o carro está mais sujo). Apertar Enter mantém o preço de tabela.
* **O valor cobrado fica gravado no atendimento.** Se o preço de tabela mudar depois, o histórico continua mostrando o que foi cobrado na época.
* **A forma de pagamento é uma lista fechada** (Pix, Crédito, Débito, Dinheiro), para os relatórios não terem valores escritos de formas diferentes.
* **Entradas inválidas não derrubam o programa.** Texto no lugar de número, opções inexistentes e valores inválidos são recusados com uma mensagem.

## Tecnologias

* C# e .NET 10
* Programação orientada a objetos (classes `Servico`, `Veiculo` e `Registro`, e o enum `FormaPagamento`)
* Coleções genéricas (`List<T>`)
* Git e GitHub para controle de versão

## Estrutura

```
LavaRapido/
├── program.cs         # Menu e fluxo do programa
├── Servico.cs         # Serviço oferecido e seu preço de tabela
├── Veiculo.cs         # Veículo identificado pela placa
├── Registro.cs        # Atendimento: veículo, serviço, valor, data e pagamento
└── FormaPagamento.cs  # Formas de pagamento aceitas
```

## Como executar

Requisito: [.NET 10 SDK](https://dotnet.microsoft.com/download).

```bash
git clone <endereço deste repositório>
cd LavaRapido
dotnet run
```

Ou abra a solução no Visual Studio e execute com F5.

## Próximos passos

* \[x] Console com menu e classes
* \[x] Validação de entradas e regras de negócio
* \[ ] Separar a lógica do menu em métodos e classes
* \[ ] Persistir os dados com SQLite (tabelas `Veiculos`, `Servicos` e `Atendimentos`)
* \[ ] Testes unitários das regras de negócio
* \[ ] API web com ASP.NET Core

## Autor

Gabriel Oliveira Estudante de Ciência da Computação no Centro Universitário Senac.

