using Microsoft.AspNetCore.Authorization;
using Microsoft.OpenApi;
using Swashbuckle.AspNetCore.SwaggerGen;

public class OperacoesSwagger : IOperationFilter
{
    public void Apply(OpenApiOperation operation, OperationFilterContext context)
    {
        operation.Summary = context.MethodInfo.Name switch
        {
            "Cadastrar" => "Cadastrar um leitor",
            "Login" => "Obter um token JWT",
            "Listar" => "Listar produtos",
            "Buscar" => "Consultar produto pelo ID",
            "Criar" => "Cadastrar produto",
            "Atualizar" => "Substituir os dados do produto",
            "Excluir" => "Excluir produto",
            _ => operation.Summary
        };
        var regras = context.ApiDescription.ActionDescriptor.EndpointMetadata
            .OfType<IAuthorizeData>().ToArray();
        if (regras.Length == 0) return;

        operation.Description = regras.Any(r => r.Roles == "Admin")
            ? "Somente administrador. Faça login e cole o token em Authorize."
            : "Disponível para leitores e administradores autenticados.";
        operation.Security = [new OpenApiSecurityRequirement
        {
            [new OpenApiSecuritySchemeReference("Bearer", context.Document)] = []
        }];
    }
}
