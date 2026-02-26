from django.core.management.base import BaseCommand
from core.models import TipoIncidente

class Command(BaseCommand):
    help = "Popula o banco com os tipos de incidentes básicos para o formulário"

    def handle(self, *args, **kwargs):
        self.stdout.write("Criando tipos de incidentes básicos...")

        # Pais (Grupos maiores)
        # Lendo do legado, identificamos grupos que se comportam como "Pai"
        # baseados na função ch_Classificacao() em Javascript.
        pai_cirurgia = TipoIncidente.objects.create(descricao="Cirurgia", ativo=True)
        pai_suporte_vida = TipoIncidente.objects.create(descricao="Equipamento de suporte à vida", ativo=True)
        pai_erro_med = TipoIncidente.objects.create(descricao="Erro de medicação", ativo=True)
        pai_parto_sem_assistencia = TipoIncidente.objects.create(descricao="Parto sem assistência", ativo=True)
        pai_queda = TipoIncidente.objects.create(descricao="Queda", ativo=True)
        pai_geral = TipoIncidente.objects.create(descricao="Outros Tipos Comuns", ativo=True)

        itens_gerais = [
            ("Demora na avaliação das Especialidades", False),
            ("Circulação de pessoas sem identificação", False),
            ("Erro na administração de hemoderivados", False),
            ("Acidente do colaborador com material biológico", False),
            ("Reações transfusionais", False),
            ("Morte ou dano relacionado à falta / demora no atendimento", False),
            ("Transmissão cruzada de infecção por multirresistentes", False),
            ("Desabastecimento de gases (ar comprimido / oxigênio medicinal)", False),
            ("Erro de dieta (Especificar)", True), # Tem textbox
            ("Queimadura", False),
            ("Lesão por pressão", False),
            ("Flebite", False),
            ("Infusão de solução enteral em via parenteral", False),
            ("Extubação acidental", False),
            ("Lesões de septo nasal provocadas por CPAP", False),
            ("Incêndio", False),
            ("Perda ou dano de dispositivo (SNE, TOT, AVP, TQT, etc.)", False),
            ("Material / medicamento com validade vencida", False),
            ("Broncoaspiração", False),
            ("Sequestro de RN", False),
            ("Troca de RN", False),
            ("Falha na identificação de bebês", False),
            ("Demora na entrega de exames laboratoriais", False),
            ("Parto no leito", False),
            ("Outros (Especificar)", True), # Tem Textbox
            ("Falta de luz com falha no gerador", False),
            ("Material/produto/saneante", False),
            ("Equipamento Médico", False),
            ("Medicamento", False),
        ]

        for desc, req_comp in itens_gerais:
            TipoIncidente.objects.create(descricao=desc, parent=pai_geral, requer_complemento=req_comp)

        # Cirurgia (Qst9) -> Filhos Qst10 e Qst11
        TipoIncidente.objects.create(descricao="paciente errado", parent=pai_cirurgia)
        TipoIncidente.objects.create(descricao="sítio errado", parent=pai_cirurgia)

        # Suporte à vida (Qst33) -> Filhos Qst34 e Qst35
        TipoIncidente.objects.create(descricao="Falha", parent=pai_suporte_vida)
        TipoIncidente.objects.create(descricao="Falta", parent=pai_suporte_vida)

        # Erro de Medicação (Qst14) -> Filhos 19, 16, 17, 15, 18
        TipoIncidente.objects.create(descricao="dose", parent=pai_erro_med)
        TipoIncidente.objects.create(descricao="droga", parent=pai_erro_med)
        TipoIncidente.objects.create(descricao="horário", parent=pai_erro_med)
        TipoIncidente.objects.create(descricao="paciente", parent=pai_erro_med)
        TipoIncidente.objects.create(descricao="via", parent=pai_erro_med)

        # Parto sem Assistência (Qst42) -> Filhos 45, 43, 44
        TipoIncidente.objects.create(descricao="anestesista", parent=pai_parto_sem_assistencia)
        TipoIncidente.objects.create(descricao="obstetra", parent=pai_parto_sem_assistencia)
        TipoIncidente.objects.create(descricao="pediatra", parent=pai_parto_sem_assistencia)

        # Queda (Qst22) -> Filhos Qst23, Qst24
        TipoIncidente.objects.create(descricao="paciente", parent=pai_queda)
        TipoIncidente.objects.create(descricao="outro", parent=pai_queda)

        self.stdout.write(self.style.SUCCESS("Tipos de incidentes criados com sucesso!"))
