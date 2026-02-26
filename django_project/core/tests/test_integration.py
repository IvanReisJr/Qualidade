import pytest
from django.test import TestCase
from django.db import OperationalError
from core.services import get_setores_from_oracle

# Marca todos os testes neste arquivo como testes de integração.
pytestmark = pytest.mark.integration


@pytest.mark.django_db(databases=["default", "legacy"])
@pytest.mark.skip(reason="Banco Oracle não disponível no CI Local")
class LegacyDBIntegrationTest(TestCase):
    """
    Testes de integração que dependem de uma conexão real com o banco de dados
    legado (Oracle). Estes testes são mais lentos e devem ser executados
    separadamente dos testes unitários.
    """
    databases = {'default', 'legacy'}

    def test_oracle_connection_and_get_setores(self):
        """
        Verifica se a conexão com o banco 'legacy' está ativa e se a função
        get_setores_from_oracle consegue retornar dados.
        """
        try:
            resultado = get_setores_from_oracle()

            # A asserção principal é que a chamada não levanta uma exceção.
            # Verificamos também se o tipo de retorno está correto (uma lista).
            self.assertIsInstance(resultado, list)

        except OperationalError as e:
            # Se a conexão falhar, o teste falhará com uma mensagem clara.
            self.fail(f"Falha na conexão com o banco de dados Oracle 'legacy': {e}")
        except Exception as e:
            self.fail(
                f"Um erro inesperado ocorreu ao testar a conexão com o Oracle: {e}"
            )
