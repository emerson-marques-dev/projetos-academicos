import argparse
from pathlib import Path

import pandas as pd
from sqlalchemy import DateTime, Float, String, create_engine, text

from config import get_db_url, get_default_csv_path, get_table_name


REQUIRED_OUTPUT_COLUMNS = ["device_id", "temperature", "reading_time"]


def find_column_name(df: pd.DataFrame, candidates: list[str]) -> str | None:
    normalized = {c.lower().strip(): c for c in df.columns}
    for candidate in candidates:
        if candidate in normalized:
            return normalized[candidate]
    return None


def normalize_dataframe(df: pd.DataFrame) -> pd.DataFrame:
    device_col = find_column_name(
        df,
        ["device_id", "device", "room_id/id", "room_id", "room id", "id"],
    )
    temp_col = find_column_name(df, ["temperature", "temp", "value"])
    time_col = find_column_name(
        df,
        [
            "reading_time",
            "timestamp",
            "datetime",
            "noted_date",
            "noted date",
            "date",
            "time",
        ],
    )

    missing = []
    if device_col is None:
        missing.append("device_id")
    if temp_col is None:
        missing.append("temperature")
    if time_col is None:
        missing.append("reading_time/timestamp")

    if missing:
        raise ValueError(f"Colunas obrigatorias nao encontradas no CSV: {', '.join(missing)}")

    output = pd.DataFrame()
    output["device_id"] = df[device_col].astype(str).str.strip()
    output["temperature"] = pd.to_numeric(df[temp_col], errors="coerce")
    # The source dataset commonly stores values as day-first (e.g. 08-12-2018 09:30).
    output["reading_time"] = pd.to_datetime(
        df[time_col],
        errors="coerce",
        utc=False,
        dayfirst=True,
    )

    output = output.dropna(subset=REQUIRED_OUTPUT_COLUMNS)
    output = output.drop_duplicates(subset=["device_id", "reading_time"]) 

    return output


def ingest_csv(csv_path: Path, if_exists: str = "replace") -> None:
    table_name = get_table_name()
    engine = create_engine(get_db_url())

    if not csv_path.exists():
        raise FileNotFoundError(f"Arquivo CSV nao encontrado: {csv_path}")

    print(f"Lendo CSV: {csv_path}")
    raw_df = pd.read_csv(csv_path)
    print(f"Linhas lidas: {len(raw_df)}")

    clean_df = normalize_dataframe(raw_df)
    print(f"Linhas validas apos limpeza: {len(clean_df)}")

    if clean_df.empty:
        raise ValueError("Nenhum dado valido para inserir no banco")

    # When replacing data, drop table with CASCADE to remove dependent views first.
    write_mode = if_exists
    if if_exists == "replace":
        with engine.begin() as conn:
            conn.execute(text(f"DROP TABLE IF EXISTS {table_name} CASCADE"))
        write_mode = "append"

    clean_df.to_sql(
        table_name,
        engine,
        if_exists=write_mode,
        index=False,
        chunksize=5000,
        method="multi",
        dtype={
            "device_id": String(100),
            "temperature": Float(),
            "reading_time": DateTime(),
        },
    )

    with engine.connect() as conn:
        total_rows = conn.execute(text(f"SELECT COUNT(*) FROM {table_name}"))
        count = total_rows.scalar_one()

    print(f"Carga concluida na tabela '{table_name}'. Total de linhas na tabela: {count}")


def parse_args() -> argparse.Namespace:
    parser = argparse.ArgumentParser(description="Ingestao de dados IoT para PostgreSQL")
    parser.add_argument(
        "--csv",
        default=get_default_csv_path(),
        help="Caminho do arquivo CSV com leituras de temperatura",
    )
    parser.add_argument(
        "--if-exists",
        default="replace",
        choices=["replace", "append"],
        help="Comportamento se a tabela ja existir",
    )
    return parser.parse_args()


def main() -> None:
    args = parse_args()
    ingest_csv(Path(args.csv), if_exists=args.if_exists)


if __name__ == "__main__":
    main()
