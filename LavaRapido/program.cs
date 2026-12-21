using LavaRapido;

List<Servico> servicos = new();
List<Registro> registros = new();
List<Veiculo> veiculos = new();

while (true)
{
    //menu
    Console.WriteLine("------------------------");
    Console.WriteLine("1 - Cadastrar serviço ");
    Console.WriteLine("2 - Listar serviços ");
    Console.WriteLine("3 - Registrar Atendimento ");
    Console.WriteLine("4 - Listar Atendimentos ");
    Console.WriteLine("5 - Faturamento do dia");
    Console.WriteLine("6 - Consulta Historico Placa");
    Console.WriteLine("7 - Sair ");
    Console.WriteLine("Insira a opção desejada ");
    Console.WriteLine("------------------------");
    string texto = Console.ReadLine();
    if(!int.TryParse(texto, out int opcao))
    {
        Console.WriteLine("Opção Invalida");
        continue;
    }
    

    switch (opcao) {

        case 1:

             Console.WriteLine("insira o nome do serviço");
             string tipo = Console.ReadLine();
             Console.WriteLine("insira o preço do serviço");
             string textopreco = Console.ReadLine();
             if(!decimal.TryParse(textopreco, out decimal preco))
                 {
                Console.WriteLine("Valor Inválido");
                continue;
                 }
             servicos.Add(new Servico { Tipo = tipo, Preco = preco });
            break;

        case 2:

            foreach (Servico s in servicos)
            {
         
                Console.WriteLine($"{s.Tipo} - R$ {s.Preco}");
            }
            break;

        case 3:
            Console.WriteLine("Insira a Placa");
            string textoplaca = Console.ReadLine();
            textoplaca = textoplaca.Trim().ToUpper();

            Veiculo? v = veiculos.Find(x => x.Placa == textoplaca);
            if (v == null)
            {
                Console.WriteLine("Insira o Modelo do Veiculo");
                string textomodelo = Console.ReadLine();
                textomodelo = textomodelo.ToUpper();

                v = new Veiculo { Placa = textoplaca, Modelo = textomodelo };

                veiculos.Add(v);

                Console.WriteLine($"Voce registrou o Veiculo {v.Placa} {v.Modelo}");
            }

            
            for (int i = 0; i < servicos.Count; i++)
            {
                Console.WriteLine($"{i} - {servicos[i].Tipo} {servicos[i].Preco}");
            }

            Console.WriteLine("Selecione o serviço desejado");

            string textoescolha = Console.ReadLine();
            if (!int.TryParse(textoescolha, out int escolha))
            {
                Console.WriteLine("Opcao invalida");
                continue;
            }
            if (escolha < 0 || escolha >= servicos.Count)
            {
                Console.WriteLine("Opcao invalida");
                continue;
            }

            Servico servicoEscolhido = servicos[escolha];

            decimal valorpadrao = servicoEscolhido.Preco;
            Console.WriteLine($"Preço sugerido: R${valorpadrao}. Digite outro valor ou aperte ENTER para confirmar");
            string confirmacao = Console.ReadLine();

            if (!string.IsNullOrWhiteSpace(confirmacao))
            {
                if (!decimal.TryParse(confirmacao, out decimal valorDigitado))
                {
                    Console.WriteLine("Valor inválido");
                    continue;
                }
                valorpadrao = valorDigitado;
            }

            Console.WriteLine("Qual a forma de pagamento:");
            Console.WriteLine("0 - PIX");
            Console.WriteLine("1 - CREDITO");
            Console.WriteLine("2 - DEBITO");
            Console.WriteLine("3 - DINHEIRO");
            string opcaoSelecionada = Console.ReadLine();
            if(!int.TryParse(opcaoSelecionada, out int numeroPagamento))
            {
                Console.WriteLine("Opcao Invalida");
                continue;
            }
            if(!Enum.IsDefined(typeof(FormaPagamento), numeroPagamento))
            {
                Console.WriteLine("Opcao Invalida");
                continue;
            }

            FormaPagamento pagamento = (FormaPagamento)numeroPagamento;


            registros.Add(new Registro { Veiculo = v, Servico = servicoEscolhido, ValorTotal = valorpadrao, DataHora = DateTime.Now, Pagamento = pagamento });

            Console.WriteLine("-------------------------------------------------------------------------------------------------------");
            Console.WriteLine($"Placa: {v.Placa} |Modelo: {v.Modelo} | Servico: {servicoEscolhido.Tipo} | Preço: R${valorpadrao} | Forma de Pagamento: {pagamento} ");
            Console.WriteLine("-------------------------------------------------------------------------------------------------------");

            break;
        case 4:

            foreach(Registro r in registros)
            {
                
                Console.WriteLine("-------------------------------------------------------------------------------------------------------------");
                Console.WriteLine($"Placa: {r.Veiculo.Placa} | Modelo: {r.Veiculo.Modelo} |Servico: {r.Servico.Tipo} | Total: R${r.ValorTotal}  | Data e Hora: {r.DataHora} | Forma de Pagamento: {r.Pagamento}");
                Console.WriteLine("-------------------------------------------------------------------------------------------------------------");
            }

            break;
        case 5:
            DateOnly apenasData = DateOnly.FromDateTime(DateTime.Now);
            

            decimal total = 0;
            int contador = 0;
            foreach(Registro r in registros)
            {
                DateOnly dataRegistro = DateOnly.FromDateTime(r.DataHora);
                if(dataRegistro == apenasData)
                {
                    total += r.ValorTotal;
                    contador += 1;
                }
                
            }
            Console.WriteLine($"foram atendidos {contador} veiculos na data de {apenasData}");
            Console.WriteLine($"o faturamento do dia {apenasData} é de:R${total}");
         
            break;
        case 6:
            
            Console.WriteLine("Insira a placa que deseja consultar:");
            string placaEscrita = Console.ReadLine();
            placaEscrita = placaEscrita.Trim().ToUpper();
            int contPlaca = 0;
            foreach(Registro r in registros)
            {
                if(placaEscrita == r.Veiculo.Placa)
                {
                    Console.WriteLine($"Placa: {r.Veiculo.Placa} | Modelo: {r.Veiculo.Modelo} |Servico: {r.Servico.Tipo} | Total: R${r.ValorTotal}  | Data e Hora: {r.DataHora} | Forma de Pagamento: {r.Pagamento}");
                    contPlaca += 1;
                }
            }
            if(contPlaca == 0)
            {
                Console.WriteLine("esse veiculo nunca foi registrado anteriormente");
                break;
            }
            Console.WriteLine($"o veiculo {placaEscrita} já veio {contPlaca} vezes");


            break;
    
        case 7: 
                //funcao sair
            return; 
    }


    

}

