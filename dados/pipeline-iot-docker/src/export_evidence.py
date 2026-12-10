from pathlib import Path

import matplotlib.pyplot as plt
import pandas as pd
from sqlalchemy import create_engine

from config import get_db_url


def main() -> None:
    output_dir = Path("images")
    output_dir.mkdir(parents=True, exist_ok=True)

    engine = create_engine(get_db_url())

    df_avg_temp = pd.read_sql("SELECT * FROM avg_temp_por_dispositivo", engine)
    plt.figure(figsize=(14, 8))
    plt.bar(df_avg_temp["device_id"], df_avg_temp["avg_temp"], color="#1f77b4")
    plt.title("Media de Temperatura por Dispositivo")
    plt.xlabel("Dispositivo")
    plt.ylabel("Temperatura Media")
    plt.xticks(rotation=45, ha="right")
    plt.tight_layout()
    plt.savefig(output_dir / "print_01_media_por_dispositivo.png", dpi=150)
    plt.close()

    df_leituras_hora = pd.read_sql("SELECT * FROM leituras_por_hora", engine)
    plt.figure(figsize=(14, 8))
    plt.plot(df_leituras_hora["hora"], df_leituras_hora["contagem"], marker="o", color="#ff7f0e")
    plt.title("Leituras por Hora do Dia")
    plt.xlabel("Hora")
    plt.ylabel("Quantidade de Leituras")
    plt.grid(alpha=0.3)
    plt.tight_layout()
    plt.savefig(output_dir / "print_02_leituras_por_hora.png", dpi=150)
    plt.close()

    df_temp_max_min = pd.read_sql("SELECT * FROM temp_max_min_por_dia", engine)
    plt.figure(figsize=(14, 8))
    plt.plot(df_temp_max_min["data"], df_temp_max_min["temp_max"], label="temp_max", color="#d62728")
    plt.plot(df_temp_max_min["data"], df_temp_max_min["temp_min"], label="temp_min", color="#2ca02c")
    plt.plot(df_temp_max_min["data"], df_temp_max_min["temp_media"], label="temp_media", color="#9467bd")
    plt.title("Temperaturas Maximas e Minimas por Dia")
    plt.xlabel("Data")
    plt.ylabel("Temperatura")
    plt.legend()
    plt.grid(alpha=0.3)
    plt.tight_layout()
    plt.savefig(output_dir / "print_03_temp_max_min_por_dia.png", dpi=150)
    plt.close()

    print("Evidencias geradas em images/")


if __name__ == "__main__":
    main()