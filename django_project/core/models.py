from django.db import models
from django.contrib.auth.models import User


class TipoIncidente(models.Model):
    descricao = models.CharField(max_length=255)
    ativo = models.BooleanField(default=True)
    requer_complemento = models.BooleanField(default=False)
    parent = models.ForeignKey(
        "self", on_delete=models.CASCADE, null=True, blank=True, related_name="children"
    )

    def __str__(self):
        return self.descricao


class Notificacao(models.Model):
    data_evento = models.DateTimeField()
    descricao_evento = models.TextField()
    prontuario = models.CharField(max_length=50)
    nome_paciente = models.CharField(max_length=255)
    local_internacao = models.CharField(max_length=255)

    # Setor Notificante (Snapshot from Oracle)
    setor_notificante_id = models.IntegerField()
    setor_notificante_nome = models.CharField(max_length=255)

    # Setores Notificados (List of dicts from Oracle)
    setores_notificados = models.JSONField()  # [{'id': 1, 'nome': '...'}, ...]

    criado_por = models.ForeignKey(User, on_delete=models.SET_NULL, null=True)

    def __str__(self):
        return f"Notificacao {self.id} - {self.nome_paciente}"


class NotificacaoItem(models.Model):
    notificacao = models.ForeignKey(
        Notificacao, on_delete=models.CASCADE, related_name="itens"
    )
    tipo_incidente = models.ForeignKey(TipoIncidente, on_delete=models.PROTECT)
    complemento = models.CharField(max_length=255, blank=True, null=True)

    def __str__(self):
        return f"{self.notificacao.id} - {self.tipo_incidente.descricao}"


class SetorAtendimento(models.Model):
    """
    Modelo representativo da tabela SETOR_ATENDIMENTO do banco Oracle Legado.
    Este modelo não cria/altera tabelas via migrações (managed = False).
    Útil para consultar setores via ORM limpo na base do sistema.
    """
    cd_setor_atendimento = models.IntegerField(primary_key=True, db_column='CD_SETOR_ATENDIMENTO')
    ds_setor_atendimento = models.CharField(max_length=255, db_column='DS_SETOR_ATENDIMENTO')
    ie_situacao = models.CharField(max_length=1, db_column='IE_SITUACAO')

    class Meta:
        managed = False
        db_table = 'SETOR_ATENDIMENTO'

    def __str__(self):
        return self.ds_setor_atendimento
