import pandas as pd
import plotly.express as px
import streamlit as st
from sqlalchemy import create_engine

from config import get_db_url


st.set_page_config(page_title="Dashboard IoT", layout="wide")
engine = create_engine(get_db_url())


def load_data(view_name: str) -> pd.DataFrame:
    return pd.read_sql(f"SELECT * FROM {view_name}", engine)


st.title("Dashboard de Temperaturas IoT")
st.caption("Visualizacoes geradas a partir de views no PostgreSQL")

col1, col2 = st.columns(2)

with col1:
    st.subheader("Media de Temperatura por Dispositivo")
    df_avg_temp = load_data("avg_temp_por_dispositivo")
    fig1 = px.bar(
        df_avg_temp,
        x="device_id",
        y="avg_temp",
        hover_data=["total_leituras"],
        labels={"device_id": "Dispositivo", "avg_temp": "Temperatura Media"},
    )
    st.plotly_chart(fig1, width="stretch")

with col2:
    st.subheader("Leituras por Hora do Dia")
    df_leituras_hora = load_data("leituras_por_hora")
    fig2 = px.line(
        df_leituras_hora,
        x="hora",
        y="contagem",
        markers=True,
        labels={"hora": "Hora", "contagem": "Quantidade de Leituras"},
    )
    st.plotly_chart(fig2, width="stretch")

st.subheader("Temperaturas Maximas e Minimas por Dia")
df_temp_max_min = load_data("temp_max_min_por_dia")
fig3 = px.line(
    df_temp_max_min,
    x="data",
    y=["temp_max", "temp_min", "temp_media"],
    markers=False,
    labels={"value": "Temperatura", "data": "Data", "variable": "Metrica"},
)
st.plotly_chart(fig3, width="stretch")
