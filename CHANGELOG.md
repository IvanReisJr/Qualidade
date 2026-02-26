# Changelog

Todas as mudanças notáveis deste projeto serão documentadas neste arquivo.

## [Unreleased]
### Adicionado
- **Projeto Django base**: Inicialização do backend `django_project` integrado ao template do legado `Ql_Notificacao_Notificacao.aspx`.
- **Integração Oracle**: Novo módulo em `core/services.py` contendo funções de comunicação mockáveis com o Oracle (`get_paciente_from_oracle`, `get_setores_from_oracle`) utilizando o wrapper `oracledb` em Thin Mode, contornando limitações do Cx_Oracle herdado.
- **Modelagem Relacional (SQL)**: Modelos Django adaptados para suprir as exigências das informações do Sistema de Qualidade (`TipoIncidente`, `Notificacao`, `NotificacaoItem`).
- **Clean Code & Design Patterns**: Adoção do padrão *Fat Form, Thin View* em `core/forms.py` para isolamento da lógica de salvamento e consistência dos objetos legados.
- **Ambiente de Desenvolvimento Automatizado**: 
  - CI de formatação contínua implementado com **Black** e **Flake8**.
  - Suíte local de **Pytest** para validações unitárias dos formulários e integrações legadas simuladas.
- **Dockerização (Windows Server Aware)**: 
  - `Dockerfile` configurado com base na imagem `python:3.12-slim`, otimizada para o driver `oracledb`, rodando com _Gunicorn_.
  - orquestração via `docker-compose.yml` para implantação simplificada em servidores locais subidos por WSL ou Hyper-V Linux Containers.

### Modificado
- (Legado aspx será descontinuado).

### Removido
- Removida dependência compulsória do _Oracle Instant Client_ nativo, migrando para o client Python `oracledb` no modo Thin para reduzir container de ~1.5GB para leveza do `-slim`. 
