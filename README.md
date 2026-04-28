# Restaurante API
API REST desenvolvida em ASP.NET Core seguindo os conceitos de Controllers, DTOs e Services.
Utiliza endpoints HTTP com status codes adequados (200, 201, 400, 403, 404).
Implementa upload de arquivos com IFormFile e multipart/form-data.
Aplica validação de dados com Data Annotations nos DTOs.
Utiliza Middleware para regras transversais de segurança via header X-Canal.
Possui integração entre entidades de domínio (Prato) e arquivos enviados.
Inclui endpoint de download de arquivos usando FileResult.
Usa ILogger para registro de operações e requisições.
A documentação da API é feita com Swagger/OpenAPI.
Alguns testes são realizados via curl devido ao uso de middleware não exposto no Swagger.
