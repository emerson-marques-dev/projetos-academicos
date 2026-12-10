import os
from urllib.parse import quote_plus

from dotenv import load_dotenv


load_dotenv()


def get_db_url() -> str:
    user = os.getenv("POSTGRES_USER", "postgres")
    password = quote_plus(os.getenv("POSTGRES_PASSWORD", "postgres"))
    host = os.getenv("POSTGRES_HOST", "localhost")
    port = os.getenv("POSTGRES_PORT", "5432")
    db_name = os.getenv("POSTGRES_DB", "iot_pipeline")
    return f"postgresql+psycopg2://{user}:{password}@{host}:{port}/{db_name}"


def get_table_name() -> str:
    return os.getenv("TABLE_NAME", "temperature_readings")


def get_default_csv_path() -> str:
    return os.getenv("CSV_PATH", "data/temperature_readings.csv")
