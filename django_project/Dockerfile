FROM python:3.12-slim

# Previne o Python de gravar arquivos .pyc e força o logging a ser realtime
ENV PYTHONDONTWRITEBYTECODE 1
ENV PYTHONUNBUFFERED 1

# Instala dependências nativas mínimas (ex: GCC se precisar compilar oracledb thick/postgres)
# Como estamos usando oracledb em THIN mode, não é necessário o Oracle Instant Client pesado!
RUN apt-get update && apt-get install -y --no-install-recommends \
    gcc libpq-dev \
    && rm -rf /var/lib/apt/lists/*

WORKDIR /app

COPY requirements.txt /app/
RUN pip install --no-cache-dir --upgrade pip && \
    pip install --no-cache-dir -r requirements.txt

COPY . /app/

# Define porta padrão
EXPOSE 8000

# Executa as migrations do SQLite default (se houver SQLite) no startup 
# e roda a aplicação através do Gunicorn.
CMD ["sh", "-c", "python manage.py migrate --noinput && gunicorn --bind 0.0.0.0:8000 --workers 3 config.wsgi:application"]
