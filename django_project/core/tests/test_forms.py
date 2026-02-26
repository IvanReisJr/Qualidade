from django.test import SimpleTestCase
from core.forms import NotificacaoForm

class NotificacaoFormTest(SimpleTestCase):
    def test_form_is_invalid_without_required_fields(self):
        # Formulário vazio deve dar erro nos campos required
        form = NotificacaoForm(data={})
        self.assertFalse(form.is_valid())
        self.assertIn("data_evento", form.errors)
        self.assertIn("descricao_evento", form.errors)
        self.assertIn("prontuario", form.errors)

    def test_form_is_valid_with_valid_data(self):
        # Passamos choices vazias no kwarg como view faria fallback
        form = NotificacaoForm(
            data={
                "data_evento": "2026-02-26T10:00",
                "descricao_evento": "Teste de evento adverso no hospital",
                "prontuario": "123456",
                "setor_notificante": "10",
                "setores_notificados": ["20"],
            },
            setores_choices=[(10, "Setor A"), (20, "Setor B")]
        )
        self.assertTrue(form.is_valid())
