from django.db import connections
from typing import List, Tuple, Dict, Optional, Any
from core.models import SetorAtendimento

def get_setores_from_oracle() -> List[Tuple[int, str]]:
    """
    Recupera a lista de setores ativos do banco Oracle legado via ORM Mapeado.
    Retorna uma lista de tuplas (id, nome).
    """
    # Usando database routing para apontar para o Oracle no alias 'legacy'
    setores = SetorAtendimento.objects.using('legacy').filter(ie_situacao='A').order_by('ds_setor_atendimento')
    
    return [(setor.cd_setor_atendimento, setor.ds_setor_atendimento) for setor in setores]


def get_paciente_from_oracle(prontuario: str) -> Optional[Dict[str, str]]:
    """
    Busca informações do paciente no banco Oracle legado pelo número do prontuário.
    Retorna um dicionário {'nome': '...', 'local': '...'} ou None se não encontrado.
    """
    with connections["legacy"].cursor() as cursor:
        query = (
            "SELECT obter_nome_paciente(:prontuario) as nome, "
            "OBTER_NOME_SETOR(cd_setor_atendimento) as local "
            "FROM atendimento_paciente_v "
            "WHERE nr_atendimento = :prontuario"
        )
        # Oracle backend uses named parameters with correct syntax
        cursor.execute(query, {"prontuario": prontuario})
        row = cursor.fetchone()

        if row:
            # Assuming row order matches select: nome (0), local (1)
            # However, cursor.description could be used to map columns if needed.
            # Given the query structure, row[0] is nome, row[1] is local.
            return {"nome": row[0], "local": row[1]}
        return None
