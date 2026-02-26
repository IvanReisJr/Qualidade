from unittest.mock import patch, MagicMock
from django.test import SimpleTestCase
from core.services import get_paciente_from_oracle, get_setores_from_oracle


class ServicesTest(SimpleTestCase):

    @patch("core.services.connections")
    def test_get_paciente_from_oracle_found(self, mock_connections):
        """
        Testa se o serviço recupera corretamente os dados do paciente quando encontrado.
        """
        # Configura o mock do cursor
        mock_cursor = MagicMock()
        # O padrão é connections['legacy'].cursor() -> context manager
        mock_connections.__getitem__.return_value.cursor.return_value.__enter__.return_value = (
            mock_cursor
        )

        # Simula o retorno do fetchone (nome, local)
        mock_cursor.fetchone.return_value = ("Maria Silva", "Enfermaria 3")

        # Executa a função
        prontuario = "123456"
        resultado = get_paciente_from_oracle(prontuario)

        # Verificações
        self.assertIsNotNone(resultado)
        self.assertEqual(resultado["nome"], "Maria Silva")
        self.assertEqual(resultado["local"], "Enfermaria 3")

        # Verifica se o SQL foi chamado corretamente com o parâmetro nomeado
        mock_cursor.execute.assert_called_once()
        args, kwargs = mock_cursor.execute.call_args
        self.assertIn("SELECT obter_nome_paciente(:prontuario)", args[0])
        self.assertEqual(args[1], {"prontuario": prontuario})

    @patch("core.services.connections")
    def test_get_paciente_from_oracle_not_found(self, mock_connections):
        """
        Testa se o serviço retorna None quando o paciente não é encontrado.
        """
        mock_cursor = MagicMock()
        mock_connections.__getitem__.return_value.cursor.return_value.__enter__.return_value = (
            mock_cursor
        )

        # Simula retorno vazio
        mock_cursor.fetchone.return_value = None

        resultado = get_paciente_from_oracle("000000")
        self.assertIsNone(resultado)

    @patch("core.services.SetorAtendimento.objects.using")
    def test_get_setores_from_oracle(self, mock_using):
        """
        Testa se o serviço recupera e formata a lista de setores corretamente via ORM.
        """
        # Configurar mock chain do ORM: using('legacy').filter(...).order_by(...)
        mock_filter = MagicMock()
        mock_using.return_value.filter.return_value = mock_filter
        
        # Simular instâncias de SetorAtendimento retornadas do banco
        mock_setor_1 = MagicMock()
        mock_setor_1.cd_setor_atendimento = 10
        mock_setor_1.ds_setor_atendimento = "UTI Geral"
        
        mock_setor_2 = MagicMock()
        mock_setor_2.cd_setor_atendimento = 20
        mock_setor_2.ds_setor_atendimento = "Centro Cirúrgico"

        mock_setor_3 = MagicMock()
        mock_setor_3.cd_setor_atendimento = 30
        mock_setor_3.ds_setor_atendimento = "Pronto Socorro"

        mock_filter.order_by.return_value = [mock_setor_1, mock_setor_2, mock_setor_3]

        resultado = get_setores_from_oracle()

        self.assertEqual(len(resultado), 3)
        self.assertEqual(resultado[0], (10, "UTI Geral"))
        self.assertEqual(resultado[2], (30, "Pronto Socorro"))

        # Verifica se as camadas de Abstração do Model (QuerySet) foram chamadas direito
        mock_using.assert_called_once_with('legacy')
        mock_using.return_value.filter.assert_called_once_with(ie_situacao='A')
        mock_filter.order_by.assert_called_once_with('ds_setor_atendimento')
