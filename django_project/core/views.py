from django.views.generic import FormView
from django.http import JsonResponse
from django.urls import reverse_lazy
from django.contrib import messages
from typing import Dict, Any

from .forms import NotificacaoForm
from .models import Notificacao, TipoIncidente, NotificacaoItem
from .services import get_setores_from_oracle, get_paciente_from_oracle


class NotificacaoCreateView(FormView):
    template_name = "core/notificacao_form.html"
    form_class = NotificacaoForm
    success_url = reverse_lazy("notificacao_success")  # Placeholder URL

    def get_form_kwargs(self) -> Dict[str, Any]:
        kwargs = super().get_form_kwargs()
        try:
            # Passa os choices dos setores para o formulário
            kwargs["setores_choices"] = get_setores_from_oracle()
        except Exception:
            # Em caso de erro no Oracle, passa lista vazia para não quebrar a view
            kwargs["setores_choices"] = []
        return kwargs

    def get_context_data(self, **kwargs):
        context = super().get_context_data(**kwargs)
        # Busca incidentes pais e pré-carrega os filhos para evitar N+1 queries
        context["tipos_incidentes"] = TipoIncidente.objects.filter(
            ativo=True, parent__isnull=True
        ).prefetch_related("children")
        return context

    def form_valid(self, form):
        notificacao = form.save(user=self.request.user, post_data=self.request.POST)
        messages.success(
            self.request, f"Notificação {notificacao.id} criada com sucesso!"
        )
        return super().form_valid(form)


def buscar_paciente(request):
    prontuario = request.GET.get("prontuario")
    if not prontuario:
        return JsonResponse({"error": "Prontuário não fornecido"}, status=400)

    try:
        paciente = get_paciente_from_oracle(prontuario)
        if paciente:
            return JsonResponse(paciente)
        else:
            return JsonResponse({"error": "Paciente não encontrado"}, status=404)
    except Exception as e:
        return JsonResponse({"error": "Erro ao consultar sistema legado"}, status=500)
