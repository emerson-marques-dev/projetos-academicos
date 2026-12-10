from pathlib import Path

from sqlalchemy import create_engine

from config import get_db_url


SQL_FILE = Path("sql/views.sql")


def split_sql_statements(sql_text: str) -> list[str]:
    statements = []
    current = []
    for line in sql_text.splitlines():
        stripped = line.strip()
        if not stripped or stripped.startswith("--"):
            continue
        current.append(line)
        if stripped.endswith(";"):
            statements.append("\n".join(current).strip().rstrip(";"))
            current = []

    if current:
        statements.append("\n".join(current).strip().rstrip(";"))

    return [s for s in statements if s]


def main() -> None:
    if not SQL_FILE.exists():
        raise FileNotFoundError(f"Arquivo SQL nao encontrado: {SQL_FILE}")

    sql_text = SQL_FILE.read_text(encoding="utf-8")
    statements = split_sql_statements(sql_text)
    engine = create_engine(get_db_url())

    with engine.begin() as conn:
        for statement in statements:
            conn.exec_driver_sql(statement)

    print(f"Views aplicadas com sucesso. Total de comandos: {len(statements)}")


if __name__ == "__main__":
    main()
