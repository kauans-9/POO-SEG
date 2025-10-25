using tarefas;

Console.WriteLine ("=== TESTANDO ALTERAR ===");

Tarefa tarefa01 = new Tarefa();
Operacoes operacoes = new Operacoes();

tarefa01.Id = 3265;
tarefa01.Nome = "Fazer compras no mercado";
tarefa01.Descricao = "Comprar arroz, feijão, frutas e legumes";
operacoes.Alterar(tarefa01);

Console.WriteLine("Tarefa alterada com sucesso!");

Console.WriteLine("=== TESTANDO EXCLUIR ===");

operacoes.Excluir(3265);

Console.WriteLine("Tarefa excluída com sucesso!");