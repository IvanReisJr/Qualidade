from decouple import config

DATABASES = {
    "default": {
        "ENGINE": "django.db.backends.postgresql",
        "NAME": config("DB_NAME"),
        "USER": config("DB_USER"),
        "PASSWORD": config("DB_PASSWORD"),
        "HOST": config("DB_HOST", default="localhost"),
        "PORT": config("DB_PORT", default="5432"),
    },
    "legacy": {
        "ENGINE": "django.db.backends.oracle",
        "NAME": config("ORACLE_DB_NAME"),
        "USER": config("ORACLE_DB_USER"),
        "PASSWORD": config("ORACLE_DB_PASSWORD"),
        "HOST": config("ORACLE_DB_HOST", default="localhost"),
        "PORT": config("ORACLE_DB_PORT", default="1521"),
    },
}
