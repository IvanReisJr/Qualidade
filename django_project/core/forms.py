from django import forms
from typing import List, Tuple, Any


class NotificacaoForm(forms.Form):
    data_evento = forms.DateTimeField(
        label="Data do Evento",
        widget=forms.DateTimeInput(
            attrs={"type": "datetime-local", "class": "form-control"}
        ),
    )
    descricao_evento = forms.CharField(
        label="Descrição do Evento",
        widget=forms.Textarea(attrs={"class": "form-control", "rows": 4}),
    )
    prontuario = forms.CharField(
        label="Prontuário",
        max_length=50,
        widget=forms.TextInput(attrs={"class": "form-control"}),
    )
    nome_paciente = forms.CharField(
        label="Nome do Paciente",
        max_length=255,
        required=False,
        widget=forms.TextInput(attrs={"class": "form-control", "readonly": "readonly"}),
    )
    local_internacao = forms.CharField(
        label="Local de Internação",
        max_length=255,
        required=False,
        widget=forms.TextInput(attrs={"class": "form-control", "readonly": "readonly"}),
    )

    setor_notificante = forms.ChoiceField(
        label="Setor Notificante",
        choices=[],  # Populated in __init__
        widget=forms.Select(attrs={"class": "form-control"}),
    )
    setores_notificados = forms.MultipleChoiceField(
        label="Setores Notificados",
        choices=[],  # Populated in __init__
        widget=forms.SelectMultiple(attrs={"class": "form-control"}),
    )

    def __init__(self, *args, **kwargs):
        # Extract the choices passed from the view
        setores_choices: List[Tuple[int, str]] = kwargs.pop("setores_choices", [])

        super().__init__(*args, **kwargs)

        # Populate the choices
        self.fields["setor_notificante"].choices = setores_choices
        self.fields["setores_notificados"].choices = setores_choices

    def save(self, user=None, post_data=None):
        from .models import Notificacao, NotificacaoItem

        data = self.cleaned_data
        choices_dict = dict(self.fields["setor_notificante"].choices)

        setor_notificante_id = int(data["setor_notificante"])
        setor_notificante_nome = choices_dict.get(setor_notificante_id, "")

        setores_notificados_list = [
            {"id": int(sid), "nome": choices_dict.get(int(sid), "")}
            for sid in data["setores_notificados"]
        ]

        notificacao = Notificacao.objects.create(
            data_evento=data["data_evento"],
            descricao_evento=data["descricao_evento"],
            prontuario=data["prontuario"],
            nome_paciente=data["nome_paciente"],
            local_internacao=data["local_internacao"],
            setor_notificante_id=setor_notificante_id,
            setor_notificante_nome=setor_notificante_nome,
            setores_notificados=setores_notificados_list,
            criado_por=user if user and user.is_authenticated else None,
        )

        if post_data:
            for key, value in post_data.items():
                if key.startswith("incidente_"):
                    try:
                        tipo_id = int(key.split("_")[1])
                        complemento = post_data.get(f"complemento_{tipo_id}", "")
                        NotificacaoItem.objects.create(
                            notificacao=notificacao,
                            tipo_incidente_id=tipo_id,
                            complemento=complemento if complemento else None,
                        )
                    except ValueError:
                        continue

        return notificacao
