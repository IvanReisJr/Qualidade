from django.urls import path
from django.views.generic import TemplateView
from . import views

urlpatterns = [
    path("nova/", views.NotificacaoCreateView.as_view(), name="notificacao_create"),
    path("buscar_paciente/", views.buscar_paciente, name="buscar_paciente"),
    path(
        "sucesso/",
        TemplateView.as_view(template_name="core/sucesso.html"),
        name="notificacao_success",
    ),
]
