# Pasta de Dados

Coloque aqui o arquivo CSV baixado do Kaggle com o nome:

`temperature_readings.csv`

Link do dataset:
https://www.kaggle.com/datasets/atulanandjha/temperature-readings-iot-devices

Se o nome do arquivo for diferente, execute a ingestao informando o caminho correto:

```bash
python src/ingest_data.py --csv data/NOME_DO_ARQUIVO.csv --if-exists replace
```
