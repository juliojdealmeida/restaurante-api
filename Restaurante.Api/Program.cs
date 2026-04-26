using Restaurante.Api.Middlewares;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllers();

// Swagger / OpenAPI
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

/*
 * Swagger habilitado sempre.
 * Antes ele estava condicionado ao ambiente Development,
 * e como você está rodando em Production, /swagger não existia.
 */
app.UseSwagger();
app.UseSwaggerUI();

/*
 * IMPORTANTE (ambiente corporativo):
 * HTTPS local costuma falhar por certificado/política.
 * Comentamos para evitar redirecionamento quebrado.
 */
// app.UseHttpsRedirection();

/*
 * Ordem dos middlewares importa:
 * o primeiro entra primeiro e sai por último.
 */

// ===============================
// AULA_02 – Exercício 3
// Middlewares A, B, C
// Usados para demonstrar ordem de entrada e saída
// ===============================
app.UseMiddleware<A_atendente>();
app.UseMiddleware<B_mesa>();
app.UseMiddleware<C_cliente>();

// ===============================
// AULA_02 – Exercício 1
// Middleware que exige o header X-Turma em rotas /api
// (já existente no projeto)
// ===============================
app.UseMiddleware<XTurmaMiddleware>();

// ===============================
// AULA_02 – Exercício 2
// Middleware que bloqueia POST /api/pedidos fora do horário
// ===============================
app.UseMiddleware<Atendimento_Inicio_Fim>();

// ===============================
// Middleware de apoio (tracking)
// ===============================
app.UseMiddleware<RequestTrackingMiddleware>();

// Middleware já existente no projeto
app.UseMiddleware<BloqueioHeaderMiddleware>();

app.UseAuthorization();

/*
 * Rota convencional para Cardápio (menu)
 */
app.MapControllerRoute(
    name: "menu",
    pattern: "menu/{action=Index}/{id?}",
    defaults: new { controller = "Cardapio" }
);

/*
 * Controllers com Attribute Routing (/api/...)
 */
app.MapControllers();

app.Run();

// Exercício 3 - Explicação: A ordem de retorno dos middlewares é inversa à ordem de entrada porque cada middleware chama o próximo utilizando await _next(context). A execução funciona como uma pilha: o primeiro middleware chama o segundo, que chama o terceiro; quando a requisição retorna, o último middleware executa primeiro, seguido pelos anteriores em ordem inversa.